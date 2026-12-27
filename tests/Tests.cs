using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Diagnostics;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.IO;
using System.Linq;

partial class Overlay {
    static void ExpectIOException(Action operation){
        try { operation(); }
        catch(IOException) { return; }
        throw new Exception("Expected an I/O failure");
    }

    static void TestSettings(Overlay form){
        form.SaveSettings(3,2,true,true);
        if(!EnabledAtLogin())throw new Exception("Shortcut missing");
        var shortcutTime=File.GetLastWriteTimeUtc(startup);
        var prefsTime=File.GetLastWriteTimeUtc(prefs);
        using(var heldLink=new FileStream(startup,FileMode.Open,FileAccess.Read,FileShare.Read))
        using(var heldPrefs=new FileStream(prefs,FileMode.Open,FileAccess.Read,FileShare.Read)){
            form.SaveSettings(3,2,true,true);
        }
        if(File.GetLastWriteTimeUtc(startup)!=shortcutTime||File.GetLastWriteTimeUtc(prefs)!=prefsTime)
            throw new Exception("Repeated save rewrote an unchanged file");

        using(var heldPrefs=new FileStream(prefs,FileMode.Open,FileAccess.Read,FileShare.Read)){
            ExpectIOException(()=>form.SaveSettings(1,4,false,false));
        }
        if(File.Exists(startup)||File.ReadAllText(prefs)!="3,2,1"||form.scale!=3)
            throw new Exception("Unexpected state after blocked preference write");
        using(var restarted=new Overlay()){
            restarted.ReadPrefs();
            restarted.SaveSettings(1,4,false,false);
            restarted.SaveSettings(1,4,false,false);
            if(File.Exists(startup)||File.ReadAllText(prefs)!="1,4,0"||restarted.ink!=4)
                throw new Exception("Retry after restart did not complete the save");
        }

        WriteShortcut(startup,Path.Combine(Environment.SystemDirectory,"notepad.exe"));
        var foreignShortcut=File.ReadAllBytes(startup);
        ExpectIOException(()=>form.SaveSettings(3,2,true,true));
        if(!File.ReadAllBytes(startup).SequenceEqual(foreignShortcut)||File.ReadAllText(prefs)!="1,4,0")
            throw new Exception("Failed enable changed existing settings or a foreign shortcut");
        SetLogin(false);
        if(!File.ReadAllBytes(startup).SequenceEqual(foreignShortcut))
            throw new Exception("Disable removed a foreign shortcut");
        File.Delete(startup);
        form.SaveSettings(3,2,true,true);
        if(!EnabledAtLogin())throw new Exception("Enable retry did not create shortcut");
        SetLogin(false);
        SetLogin(false);
        if(File.Exists(startup))throw new Exception("Shortcut not removed");
        Console.WriteLine("PASS: repeated saves and shortcut changes, blocked writes and retry after restart");
    }

    static int TestMain(string[] args){
            var dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"Zhuyin-"+Guid.NewGuid())).FullName;
            startup=Path.Combine(dir,"Test.lnk");prefs=Path.Combine(dir,"prefs.txt");
            using(var f=new Overlay()){
                TestSettings(f);
                f.scale=1;f.ink=0;f.plate=false;f.ReadPrefs();
                if(f.scale!=3||f.ink!=2||!f.plate)throw new InvalidDataException();
                using(var image=new Bitmap(150,100))using(var g=Graphics.FromImage(image)){
                    foreach(int height in new[]{42,53,63,82})foreach(int size in Enumerable.Range(0,4))
                    foreach(int color in Enumerable.Range(0,5))foreach(char ch in string.Concat(hints)){
                        var key=new Rectangle(0,0,2*height,height);
                        g.Clear(Color.Black);var r=DrawHint(g,key,ch,false,size,color,false);
                        if(!key.Contains(r)||!Enumerable.Range(r.Top,r.Height).Any(y=>Enumerable.Range(r.Left,r.Width).Any(x=>image.GetPixel(x,y).ToArgb()==colors[color].ToArgb())))throw new InvalidDataException("Missing "+ch);
                    }
                }
            }
            File.Delete(prefs);Directory.Delete(dir);
            Console.WriteLine("PASS: temporary shortcut, preference round trip, 3280 glyph cases");
            using(var blank=new Bitmap(1280,360))if(Detect(blank)!=null)throw new Exception("False detection");
            foreach(string arg in args){
                using(var b=new Bitmap(arg)){
                    var keys=Detect(b);
                    int expected=Path.GetFileName(arg).ToLowerInvariant().Contains("shift")?0:41;
                    if((keys==null?0:keys.Count)!=expected)throw new Exception("Detection: "+arg);
                    if(keys!=null && keys.Any(k=>!new Rectangle(Point.Empty,b.Size).Contains(k)))throw new Exception("Bounds: "+arg);
                    Console.WriteLine("PASS: {0} {1}",Path.GetFileName(arg),expected);
                }
            }
            return 0;
    }
    public static int RunTests(string[] args){return TestMain(args);}
}
class Tests {
    [STAThread] static int Main(string[] args){
        try{return Overlay.RunTests(args);}catch(Exception e){Console.Error.WriteLine(e);return 1;}
    }
}
