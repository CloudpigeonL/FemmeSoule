using System;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

// One running instance of the standalone pet owns this counter. All on-disk
// and clock values use TimeSpan ticks (100 ns). Do not store a last-open date.
internal sealed class PetUsage : IDisposable
{
    [DllImport("kernel32.dll", ExactSpelling = true)]
    private static extern bool QueryUnbiasedInterruptTime(out long ticks);

    private static Func<long> CreateClock()
    {
        // This monotonic Windows clock skips sleep and hibernation.
        try {
            long first;
            if (QueryUnbiasedInterruptTime(out first)) {
                return delegate {
                    long ticks;
                    return QueryUnbiasedInterruptTime(out ticks) ? ticks - first : 0L;
                };
            }
        } catch (EntryPointNotFoundException) { }
          catch (DllNotFoundException) { }
        var fallback = Stopwatch.StartNew();
        return () => fallback.Elapsed.Ticks;
    }

    private static string DataDirectory(string app)
    {
#if TEST_WINDOW || PET_AUDIT
        return null;
#else
        var root = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        return String.IsNullOrEmpty(root) ? null : Path.Combine(root, app, "StandaloneN");
#endif
    }

    private readonly Func<long> clock;
    private readonly string path, legacyPath;
    private readonly Timer timer;
    private readonly object gate = new object();
    private readonly object sampleGate = new object();
    private long previous, elapsed;
    private bool loaded, validPrimary, disposed;
    private volatile bool saved;

    internal PetUsage() : this(DataDirectory("FemmeSoule"), CreateClock(), 30000, DataDirectory("FanXuner")) { }
    internal PetUsage(string directory) : this(directory, CreateClock(), 30000) { }

    // An injected elapsed clock and a scratch directory allow deterministic
    // checks without touching the user's real usage history.
    internal PetUsage(string directory, Func<long> elapsedClock, int intervalMs, string legacyDirectory = null)
    {
        clock = elapsedClock;
        if (String.IsNullOrEmpty(directory)) return;
        path = Path.Combine(directory, "usage.txt");
        if (!String.IsNullOrEmpty(legacyDirectory))
            legacyPath = Path.Combine(legacyDirectory, "usage.txt");
        try { if (Load()) Save(false); }
        catch (IOException) { }
        catch (UnauthorizedAccessException) { }
        timer = new Timer(delegate { Save(false); }, null, intervalMs, intervalMs);
    }

    internal bool Saved { get { return saved; } }

    internal TimeSpan Session { get { return TimeSpan.FromTicks(Sample(false)); } }

    private long Sample(bool final)
    {
        // The panel never waits behind the timer's file I/O.
        lock (sampleGate) {
            if (!disposed) elapsed = Math.Max(elapsed, clock());
            if (final) disposed = true;
            return elapsed;
        }
    }

    internal TimeSpan Total
    {
        get {
            long current = Session.Ticks;
            return TimeSpan.FromTicks(current + Math.Min(Interlocked.Read(ref previous), long.MaxValue - current));
        }
    }

    private static bool Read(string file, out long value, out bool missing)
    {
        missing = false;
        value = 0;
        try {
            return long.TryParse(File.ReadAllText(file).Trim(), NumberStyles.None,
                                 CultureInfo.InvariantCulture, out value);
        }
        catch (FileNotFoundException) { missing = true; return false; }
        catch (DirectoryNotFoundException) { missing = true; return false; }
    }

    // Read errors (e.g. a locked file) leave loaded=false. Retry before any
    // save so an inaccessible existing total can never be replaced with zero.
    // Return true when the imported total should be persisted immediately.
    private bool Load()
    {
        long value;
        bool missing;
        validPrimary = Read(path, out value, out missing);
        if (!validPrimary) {
            bool backupMissing;
            if (!Read(path + ".bak", out value, out backupMissing)) value = 0;
            missing = missing && backupMissing;
        }
        // Only import on first use. Never merge totals or write to the old directory.
        bool imported = false;
        if (missing && legacyPath != null) {
            bool absent;
            if (!Read(legacyPath, out value, out absent)) {
                bool backupAbsent;
                imported = Read(legacyPath + ".bak", out value, out backupAbsent);
                missing = absent && backupAbsent;
            } else {
                imported = true;
            }
        }
        Interlocked.Exchange(ref previous, value);
        loaded = true;
        saved = !imported && (validPrimary || missing);
        return imported;
    }

    private void Save(bool final)
    {
        lock (gate) {
            if (disposed) return;
            if (final) {
                if (timer != null) timer.Dispose();
                Sample(true);
            }
            if (path == null) return;
            try {
                if (!loaded) Load();
                Directory.CreateDirectory(Path.GetDirectoryName(path));
                string temp = path + ".tmp";
                string text = Total.Ticks.ToString(CultureInfo.InvariantCulture);
                using (var stream = new FileStream(temp, FileMode.Create, FileAccess.Write, FileShare.None)) {
                    byte[] bytes = System.Text.Encoding.ASCII.GetBytes(text);
                    stream.Write(bytes, 0, bytes.Length);
                    stream.Flush(true);
                }
                if (File.Exists(path)) File.Replace(temp, path, validPrimary ? path + ".bak" : null);
                else File.Move(temp, path);
                validPrimary = saved = true;
            }
            catch (IOException) { saved = false; }
            catch (UnauthorizedAccessException) { saved = false; }
        }
    }

    public void Dispose() { Save(true); }
}
