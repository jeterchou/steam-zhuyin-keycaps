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
    static readonly Color[] colors={Color.FromArgb(173,223,250),Color.White,Color.FromArgb(255,216,111),Color.FromArgb(116,240,191),Color.FromArgb(255,175,196)};
    static readonly string[] names={"冰晶藍","純粹白","琥珀黃","薄荷綠","櫻花粉"};
    static readonly int[] sizes={80,100,120,140};
    int scale=1, ink=0;
    bool plate;
    bool[] bright=new bool[41];
    static string prefs=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"SteamZhuyinKeycaps","appearance.txt");
    static string startup=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Startup),"Steam Zhuyin Keycaps.lnk");
    static void WriteShortcut(string path, string target){
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic link=shell.CreateShortcut(path);
        link.TargetPath=target;
        link.Arguments="--login";
        link.WorkingDirectory=Path.GetDirectoryName(target);
        link.Description="Steam Zhuyin Keycaps";
        link.Save();
    }
    static bool EnabledAtLogin(){
        if(!File.Exists(startup))return false;
        dynamic shell=Activator.CreateInstance(Type.GetTypeFromProgID("WScript.Shell"));
        dynamic link=shell.CreateShortcut(startup);
        return string.Equals((string)link.TargetPath,Application.ExecutablePath,StringComparison.OrdinalIgnoreCase);
    }
    static void SetLogin(bool enable){
        if(EnabledAtLogin()){
            if(!enable)File.Delete(startup);
            return;
        }
        if(!enable)return;
        if(File.Exists(startup))
            throw new IOException("????????????????????");

        // Stage on the same volume, outside the Startup folder's launchable files.
        var staging=Path.Combine(Path.GetDirectoryName(startup),"Zhuyin-"+Guid.NewGuid());
        Directory.CreateDirectory(staging);
        var stagedLink=Path.Combine(staging,"Startup.lnk");
        try{
            WriteShortcut(stagedLink,Application.ExecutablePath);
            // Move refuses to overwrite a shortcut created in the meantime.
            File.Move(stagedLink,startup);
        }finally{
            File.Delete(stagedLink);
            Directory.Delete(staging);
        }
    }
    void ReadPrefs(){
        try{
            if(!File.Exists(prefs))return;
            var a=File.ReadAllText(prefs).Split(',');
            int i,j;
            if(a.Length==3&&int.TryParse(a[0],out i)&&int.TryParse(a[1],out j)&&i>=0&&i<sizes.Length&&j>=0&&j<colors.Length){
                scale=i;ink=j;plate=a[2]=="1";
            }
        }catch(IOException){}catch(UnauthorizedAccessException){}
    }
    void SaveSettings(int newScale,int newInk,bool newPlate,bool? enableLogin){
        // Each change can be retried independently if the other write fails.
        if(enableLogin.HasValue)SetLogin(enableLogin.Value);
        var value=newScale+","+newInk+","+(newPlate?"1":"0");
        if(!File.Exists(prefs)||File.ReadAllText(prefs)!=value){
            Directory.CreateDirectory(Path.GetDirectoryName(prefs));
            var tmp=prefs+"."+Guid.NewGuid()+".tmp";
            try{
                File.WriteAllText(tmp,value);
                if(File.Exists(prefs))File.Replace(tmp,prefs,null);
                else File.Move(tmp,prefs);
            }finally{if(File.Exists(tmp))File.Delete(tmp);}
        }
        scale=newScale;ink=newInk;plate=newPlate;
    }
    Form dialog;
    void Settings(){
        if(dialog!=null){dialog.Activate();return;}
        try { ShowSettings(); }
        finally { dialog=null; }
    }
    void ShowSettings(){
        using(var d=new Form()){
            dialog=d;
            d.Icon=Icon;
            d.Text="Steam Zhuyin Keycaps  ·  0.2.2-beta";
            d.BackColor=Color.FromArgb(242,246,250);
            d.ForeColor=Color.FromArgb(21,39,59);
            d.Font=new Font("Microsoft JhengHei UI",10);
            d.ClientSize=new Size(390,407);d.StartPosition=FormStartPosition.CenterScreen;
            d.FormBorderStyle=FormBorderStyle.FixedDialog;d.MaximizeBox=false;d.MinimizeBox=false;d.TopMost=true;
            var preview=new Panel{Left=22,Top=63,Width=346,Height=82,BackColor=Color.FromArgb(27,39,54)};
            var sz=new ComboBox{AccessibleName="注音大小",Left=22,Top=181,Width=158,DropDownStyle=ComboBoxStyle.DropDownList};
            var co=new ComboBox{AccessibleName="注音顏色",Left=207,Top=181,Width=161,DropDownStyle=ComboBoxStyle.DropDownList};
            foreach(int n in sizes)sz.Items.Add(n+" %");
            co.Items.AddRange(names);sz.SelectedIndex=scale;co.SelectedIndex=ink;
            var bg=new CheckBox{Left=22,Top=226,Width=344,Text="為注音加上深藍底色",Checked=plate};
            var login=new CheckBox{Left=22,Top=263,Width=344,Text="登入 Windows 時自動啟動"};
            try{login.Checked=EnabledAtLogin();}catch(Exception){login.Enabled=false;login.Text="無法讀取登入捷徑";}
            var save=new Button{Text="儲存",Left=272,Top=350,Width=96,Height=36};
            var cancel=new Button{Text="取消",Left=166,Top=350,Width=96,Height=36,DialogResult=DialogResult.Cancel};
            d.Controls.AddRange(new Control[]{preview,sz,co,bg,login,save,cancel,
                new Label{Left=22,Top=154,Text="注音大小"},new Label{Left=207,Top=154,Text="注音顏色"},
                new Label{Left=22,Top=300,Width=350,Text="透明底的反白鍵會自動使用深色注音。"}});
            d.Controls.Add(new Label {Left=19,Top=14,Width=260,Height=36,Text="注音鍵帽設定",Font=new Font("Microsoft JhengHei UI",15,FontStyle.Bold)});
            d.Controls.Add(new Label {Left=275,Top=24,Width=96,Text="即時預覽",TextAlign=ContentAlignment.TopRight});
            save.FlatStyle=FlatStyle.Flat;save.FlatAppearance.BorderSize=0;
            save.BackColor=Color.FromArgb(0,103,112);save.ForeColor=Color.White;
            cancel.FlatStyle=FlatStyle.Flat;cancel.FlatAppearance.BorderColor=Color.LightSlateGray;
            d.AcceptButton=save;d.CancelButton=cancel;
            preview.Paint+=(s,e)=>{
                for(int i=0;i<3;i++){
                    var k=new Rectangle(6+113*i,7,108,68);
                    e.Graphics.FillRectangle(i==1?Brushes.White:Brushes.Black,k);
                    using(var f=new Font("Segoe UI",17))e.Graphics.DrawString("su3"[i].ToString(),f,i==1?Brushes.Black:Brushes.White,k.Left+44,27);
                    DrawHint(e.Graphics,k,"ㄋㄧˇ"[i],i==1,sz.SelectedIndex,co.SelectedIndex,bg.Checked);
                }
            };
            sz.SelectedIndexChanged+=(s,e)=>preview.Invalidate();co.SelectedIndexChanged+=(s,e)=>preview.Invalidate();bg.CheckedChanged+=(s,e)=>preview.Invalidate();
            save.Click+=(s,e)=>{
                try{
                    SaveSettings(sz.SelectedIndex,co.SelectedIndex,bg.Checked,login.Enabled?(bool?)login.Checked:null);
                    Invalidate();d.Close();
                }catch(Exception ex){
                    MessageBox.Show(d,ex.Message+"\r\n\r\n????????????????????????","?????");
                }
            };
            d.ShowDialog();
        }
    }
    static Rectangle DrawHint(Graphics g,Rectangle k,char ch,bool light,int sz,int co,bool bg){
        float px=Math.Min(Math.Min(k.Height*.38f,k.Width*.26f),Math.Max(sz==0?12:14,Math.Min(30,k.Height*.28f*sizes[sz]/100)));
        using(var f=new Font("Microsoft JhengHei UI",px,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var brush=new SolidBrush(light&&!bg?Color.FromArgb(15,36,62):colors[co]))
        using(var fmt=new StringFormat(){Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center,FormatFlags=StringFormatFlags.NoWrap}){
            g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.SingleBitPerPixelGridFit;
            int side=f.Height+1;
            var r=new Rectangle(k.Left+2,k.Bottom-side-2,side,side);
            if(bg)g.FillRectangle(Brushes.MidnightBlue,r);
            g.DrawString(ch.ToString(),f,brush,r,fmt);
            return r;
        }
    }
    protected override void OnPaint(PaintEventArgs e){
        if(boxes.Count!=41)return;
        int i=0;
        foreach(char ch in string.Concat(hints)){
            DrawHint(e.Graphics,boxes[i],ch,bright[i],scale,ink,plate);i++;
        }
    }
}
