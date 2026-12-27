using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.IO;
using System.Linq;

[assembly:System.Reflection.AssemblyTitle("Steam Zhuyin Keycaps")]
[assembly:System.Reflection.AssemblyProduct("Steam Zhuyin Keycaps")]
[assembly:System.Reflection.AssemblyVersion("0.2.0.0")]
[assembly:System.Reflection.AssemblyInformationalVersion("0.2.0-beta")]

partial class Overlay : Form {
    [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
    [DllImport("user32.dll")] static extern IntPtr FindWindow(string cls,string title);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out int pid);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out RECT r);
    struct RECT {public int l,t,r,b;}
    protected override bool ShowWithoutActivation {get{return true;}}
    protected override CreateParams CreateParams {
        get {var c=base.CreateParams;c.ExStyle|=0x080800A0;return c;}
    }
    static bool Steam(IntPtr h){
        int pid;GetWindowThreadProcessId(h,out pid);
        if(pid==0)return false;
        using(var proc=Process.GetProcessById(pid))return proc.ProcessName=="steamwebhelper"||proc.ProcessName=="steam";
    }
    static Rectangle Area(){
        foreach(string title in new[]{"Steam 輸入螢幕鍵盤","Steam Big Picture 模式","Steam Input On-Screen Keyboard","Steam Big Picture Mode"}){
            IntPtr h=FindWindow(null,title);RECT r;
            if(h==IntPtr.Zero||!IsWindowVisible(h)||IsIconic(h)||!GetWindowRect(h,out r))continue;
            if(title.Contains("Big Picture")&&GetForegroundWindow()!=h)continue;
            if(!Steam(h))continue;
            var rect=Rectangle.FromLTRB(r.l,Math.Max(r.t,r.b-(r.r-r.l)/3),r.r,r.b);
            if(rect.Width>=640&&rect.Height>=150&&SystemInformation.VirtualScreen.Contains(rect))return rect;
        }
        return Rectangle.Empty;
    }

    Bitmap frame;
    Graphics screen;
    void ReleaseFrame(){
        if(screen!=null)screen.Dispose();
        if(frame!=null)frame.Dispose();
        screen=null;frame=null;pixels=null;
    }
    protected override void Dispose(bool disposing){
        if(disposing)ReleaseFrame();
        base.Dispose(disposing);
    }
    bool UpdateKeys(){
        var rect=Area();
        if(rect.IsEmpty){ReleaseFrame();return false;}
        if(frame==null || frame.Size!=rect.Size || screen==null){
            ReleaseFrame();
            frame=new Bitmap(rect.Width,rect.Height,PixelFormat.Format32bppRgb);
            screen=Graphics.FromImage(frame);
        }
        screen.CopyFromScreen(rect.Location,Point.Empty,rect.Size);
        var next=Detect(frame);
        if(next==null)return false;
        bool changed=false;
        for(int i=0;i<next.Count;i++){
            var k=next[i];
            bool lit=frame.GetPixel(k.Right-7,k.Top+7).GetBrightness()>.78f;
            if(lit!=bright[i]){bright[i]=lit;changed=true;}
        }
        if(changed||!Visible||Bounds!=rect||!boxes.SequenceEqual(next)){
            boxes=next;Bounds=rect;Show();Invalidate();Update();
        }
        return true;
    }
    void OpenOnce(object sender,EventArgs e){((Timer)sender).Tick-=OpenOnce;Settings();}
    Overlay(){
        FormBorderStyle=FormBorderStyle.None;ShowInTaskbar=false;TopMost=true;StartPosition=FormStartPosition.Manual;
        BackColor=TransparencyKey=Color.Magenta;AutoScaleMode=AutoScaleMode.None;
    }

    [STAThread] static void Main(string[] args){
        SetProcessDPIAware();
        bool first;
        using(var mutex=new System.Threading.Mutex(true,@"Local\SteamZhuyinKeycaps014",out first)){
            if(!first){
                if(!args.Contains("--login"))MessageBox.Show("注音鍵帽已在執行。請雙擊通知區圖示開啟設定。","Steam Zhuyin Keycaps");
                return;
            }
            using(var icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath))
            using(var form=new Overlay())
            using(var tray=new NotifyIcon())
            using(var timer=new Timer()){
                form.Icon=icon;
                form.ReadPrefs();
                tray.Icon=icon;tray.Text="Steam 注音鍵帽 0.2.0-beta";
                tray.ContextMenu=new ContextMenu();
                tray.ContextMenu.MenuItems.Add("設定…",(s,e)=>form.Settings());
                tray.DoubleClick+=(s,e)=>form.Settings();
                if(args.Contains("--settings"))timer.Tick+=form.OpenOnce;
                tray.ContextMenu.MenuItems.Add("結束注音鍵帽",(s,e)=>Application.Exit());
                tray.Visible=true;
                timer.Interval=250;
                timer.Tick+=(s,e)=>{
                    bool active=false;
                    try{active=form.UpdateKeys();}
                    catch(Exception){form.ReleaseFrame();}
                    if(!active)form.Hide();
                    timer.Interval=active?250:form.frame==null?1200:500;
                };
                timer.Start();
                try{Application.Run();}finally{tray.Visible=false;}
            }
        }
    }
}

