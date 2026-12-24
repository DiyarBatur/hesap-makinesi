using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Calculator;
class IconBuilder {
    static void Main() {
        using(var f=new BinaryWriter(File.Create("Kiraz.ico"))) {
            f.Write((short)0); f.Write((short)1); f.Write((short)5);
            int offset=86;
            foreach(int n in new[]{16,32,48,64,256}) {
                using(var b=new Bitmap(n,n))
                using(var g=Graphics.FromImage(b))
                using(var ms=new MemoryStream()) {
                    g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    using(var path=Artwork.Round(0,0,n,n,n*.24f))
                    using(var fill=new SolidBrush(Artwork.Ink("FFE4EF"))) g.FillPath(fill,path);
                    Artwork.Cherries(g,n*.04f,n*.035f,n*.92f);
                    b.Save(ms,ImageFormat.Png);
                    f.Write((byte)n);f.Write((byte)n);f.Write((short)0);f.Write((short)1);f.Write((short)32);
                    f.Write((int)ms.Length);f.Write(offset);
                    long pos=f.BaseStream.Position;
                    f.BaseStream.Position=offset; f.Write(ms.ToArray());
                    offset+=(int)ms.Length;f.BaseStream.Position=pos;
                }
            }
        }
    }
}
