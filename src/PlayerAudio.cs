using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

// Read only the stream state of the verified client on active render endpoints.
// No microphone, loopback recording or system volume access.
public static class PlayerAudio {
    [ComImport,Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")]class Devices{}
    [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("A95664D2-9614-4F35-A746-DE8DB63617E6")]
    interface Enumerator{void List(int flow,uint mask,out Collection result);}
    [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("0BD7A1BE-7A1A-44DB-8397-CC5392387B5E")]
    interface Collection{void Count(out int n);void Item(int n,out Device result);}
    [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("D666063F-1587-4E43-81F1-B948E807363F")]
    interface Device{void Activate(ref Guid iid,uint context,IntPtr options,[MarshalAs(UnmanagedType.Interface)]out Manager result);}
    [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F")]
    interface Manager{void Slot0();void Slot1();void Sessions(out Sessions result);}
    [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8")]
    interface Sessions{void Count(out int n);void Item(int i,[MarshalAs(UnmanagedType.IUnknown)]out object control);}
    [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("BFB7FF88-7239-4FC9-8FA2-07C950BE9C6D")]
    interface Session{
        void State(out int state);void Slot1();void Slot2();void Slot3();void Slot4();void Slot5();
        void Slot6();void Slot7();void Slot8();void Slot9();void Slot10();void Pid(out int id);
    }
    static void Release(object item){if(item!=null)Marshal.ReleaseComObject(item);}
    [ComImport,InterfaceType(ComInterfaceType.InterfaceIsIUnknown),Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064")]
    interface Meter{void Peak(out float value);}
    public static int Active(string exe){
        Collection list=null;Enumerator enumerator=null;
        try{
            enumerator=(Enumerator)new Devices();
            enumerator.List(0,1,out list);
            int count;list.Count(out count);
            for(int i=0;i<count;i++){
                Device device=null;Manager m=null;Sessions sessions=null;
                try{
                    list.Item(i,out device);
                    var id=typeof(Manager).GUID;
                    device.Activate(ref id,23,IntPtr.Zero,out m);
                    m.Sessions(out sessions);
                    int length;sessions.Count(out length);
                    for(int j=0;j<length;j++){
                        object item=null;
                        try{
                            sessions.Item(j,out item);
                            var s=(Session)item;
                            int pid,state;s.Pid(out pid);
                            if(pid<=0)continue;
                            using(var p=Process.GetProcessById(pid)){
                                if(!p.ProcessName.Equals("cloudmusic",StringComparison.OrdinalIgnoreCase)||
                                  !String.Equals(p.MainModule.FileName,exe,StringComparison.OrdinalIgnoreCase))continue;
                                s.State(out state);
                                if(state==1){
                                    var meter=(Meter)item;float peak;
                                    for(int k=0;k<5;k++){
                                        if(k!=0)System.Threading.Thread.Sleep(32);
                                        meter.Peak(out peak);
                                        if(peak>0.000001f)return 1;
                                    }
                                }
                            }
                        }catch(Exception){ }finally{Release(item);}
                    }
                }catch(COMException){ }finally{Release(sessions);Release(m);Release(device);}
            }
            return 0;
        }catch(Exception){return -1;}finally{Release(list);Release(enumerator);}
    }
}
