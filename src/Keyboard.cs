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
    static string[] hints={"ㄅㄉˇˋㄓˊ˙ㄚㄞㄢㄦ","ㄆㄊㄍㄐㄔㄗㄧㄛㄟㄣ","ㄇㄋㄎㄑㄕㄘㄨㄜㄠㄤ","ㄈㄌㄏㄒㄖㄙㄩㄝㄡㄥ"};
    static int[] counts={14,14,13,12};
    List<Rectangle> boxes=new List<Rectangle>();
    static int[] pixels;
    static List<Rectangle> Detect(Bitmap picture){
        int w=picture.Width,h=picture.Height;
        
        if(pixels==null || pixels.Length!=w*h)pixels=new int[w*h];
        int[] p=pixels;
        var data=picture.LockBits(new Rectangle(0,0,w,h),ImageLockMode.ReadOnly,PixelFormat.Format32bppRgb);
        try{Marshal.Copy(data.Scan0,p,0,p.Length);}finally{picture.UnlockBits(data);}
        // Default theme separator. Ignore the outer desktop window border.
        Func<int,int,bool> gap=(x,y)=>(p[y*w+x]&0xffffff)==0x23262e;
        var result=new List<Rectangle>();
        int start=-1,row=0;
        for(int y=0;y<h;y++){
            int n=0;
            for(int x=w/8;x<7*w/8;x+=11) if(gap(x,y))n++;
            if(n<w*.056){if(start<0)start=y;continue;}
            int height=y-start, top=start;start=-1;
            if(top<0||height<24||height>w/7)continue;
            var keys=new List<Rectangle>();
             // Pointer glow may obscure one scan line. Try the opposite edge too.
            foreach(int scan in new[]{top+height/10,y-1-height/10,top+2,y-3,top+height/2}){
            keys.Clear();
            int left=-1;
            for(int x=2;x<w-1;x++){
                if(x<w-2&&!gap(x,scan)){if(left<0)left=x;}
                else if(left>=0){
                    if(x-left>w/48)keys.Add(new Rectangle(left,top,x-left,height));
                    left=-1;
                }
            }
            if(keys.Count>0 && keys[0].Left==2)keys.RemoveAt(0);
            if(keys.Count>0 && keys[keys.Count-1].Right==w-2)keys.RemoveAt(keys.Count-1);
            // Only infer internal separators when the measured width fits 2 or 3 regular keys.
            int missing=counts[row]-keys.Count;
            if(missing>0 && missing<=2){
                var inner=keys.Skip(1).Take(keys.Count-2).Select(k=>k.Width).OrderBy(v=>v).ToArray();
                int unit=inner[inner.Length/2];
                for(int idx=1;idx<keys.Count-1 && missing>0;idx++){
                    Rectangle merged=keys[idx];
                    int parts=(int)Math.Round((double)merged.Width/unit);
                    if(parts<2||parts>missing+1)continue;
                    int gapWidth=Math.Max(2,(int)Math.Round(unit*.032));
                    if(Math.Abs(merged.Width-parts*unit-(parts-1)*gapWidth)>4)continue;
                    keys.RemoveAt(idx);
                    for(int j=0;j<parts;j++){
                        int a=(merged.Width+gapWidth)*j/parts;
                        int b=(merged.Width+gapWidth)*(j+1)/parts-gapWidth;
                        keys.Insert(idx+j,new Rectangle(merged.Left+a,top,b-a,height));
                    }
                    missing-=parts-1;idx+=parts-1;
                }
            }
            if(keys.Count==counts[row] && keys.Skip(1).Take(hints[row].Length).All(k=>Math.Abs(k.Width-keys[1].Width)<=4))break;
            }
            if(keys.Count!=counts[row]){row=0;result.Clear();continue;}
            if(row==3){
                // Active Shift can merge into the background, leaving a narrow margin in its place.
                if(keys[0].Width < keys[1].Width*1.6 || keys[11].Width < keys[1].Width*1.6)return null;
                // Active Shift has blue legends, or the Shift faces merge with the gaps.
                int blue=0; foreach(var k in new[]{keys[0],keys[11]})
                    for(int j=k.Top;j<k.Bottom;j++)for(int i=k.Left;i<k.Right;i++){
                        int rgb=p[j*w+i];if((rgb&255)>180&&((rgb>>16)&255)<90 && ++blue>55)return null;
                    }
            }
            for(int i=1;i<=hints[row].Length;i++){
                if(Math.Abs(keys[i].Width-keys[1].Width)>4)return null;
                result.Add(keys[i]);
            }
            if(++row==4)return result;
        }
        return null;
    }
}
