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
    static int TestMain(string[] args){
            var dir=Directory.CreateDirectory(Path.Combine(Path.GetTempPath(),"Zhuyin-"+Guid.NewGuid())).FullName;
            startup=Path.Combine(dir,"Test.lnk");prefs=Path.Combine(dir,"prefs.txt");
            SetLogin(true);
            if(!EnabledAtLogin())throw new Exception("Shortcut missing");
            SetLogin(false);
            if(File.Exists(startup))throw new Exception("Shortcut not removed");
            using(var f=new Overlay()){
                f.scale=3;f.ink=2;f.plate=true;f.SavePrefs();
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
