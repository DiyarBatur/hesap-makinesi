using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Calculator
{
    internal static class Artwork
    {
        public static Color Ink(string hex) { return ColorTranslator.FromHtml("#" + hex); }

        public static GraphicsPath Round(float x, float y, float w, float h, float r)
        {
            var p = new GraphicsPath();
            float d = 2*r;
            p.AddArc(x, y, d, d, 180, 90);
            p.AddArc(x+w-d, y, d, d, 270, 90);
            p.AddArc(x+w-d, y+h-d, d, d, 0, 90);
            p.AddArc(x, y+h-d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }

        public static void Heart(Graphics g, float x, float y, float size, Color color)
        {
            var state = g.Save();
            g.TranslateTransform(x,y);
            g.ScaleTransform(size/32f,size/32f);
            using(var path = new GraphicsPath())
            using(var fill = new SolidBrush(color))
            {
                path.AddBezier(16,31, -18,9, 10,-7, 16,7);
                path.AddBezier(16,7, 22,-7, 50,9, 16,31);
                g.FillPath(fill,path);
            }
            g.Restore(state);
        }

        public static void Star(Graphics g, float x, float y, float r, Color color)
        {
            using(var fill = new SolidBrush(color))
                g.FillPolygon(fill,new[]{ new PointF(x,y-r), new PointF(x+r*.22f,y-r*.22f),
                    new PointF(x+r*.8f,y),new PointF(x+r*.22f,y+r*.22f),new PointF(x,y+r),
                    new PointF(x-r*.22f,y+r*.22f),new PointF(x-r*.8f,y),new PointF(x-r*.22f,y-r*.22f) });
        }

        public static void Cherries(Graphics g, float x, float y, float size)
        {
            var state=g.Save();
            g.TranslateTransform(x,y);
            g.ScaleTransform(size/100f,size/100f);
            g.SmoothingMode=SmoothingMode.AntiAlias;
            using(var stem=new Pen(Ink("628569"),4))
            using(var leaf=new SolidBrush(Ink("7BA27A")))
            using(var p=new GraphicsPath())
            {
                stem.StartCap=stem.EndCap=LineCap.Round;
                g.DrawBezier(stem,25,60,43,44,48,34,54,12);
                g.DrawBezier(stem,74,66,73,34,64,27,54,12);
                p.AddBezier(55,17,44,-3,22,6,12,16);
                p.AddBezier(12,16,30,27,46,30,55,17);
                g.FillPath(leaf,p);
            }
            using(var ribbon=new Pen(Ink("FF85AC"),5))
            {
                g.DrawBezier(ribbon,55,19,30,-9,27,36,55,19);
                g.DrawBezier(ribbon,55,19,80,-16,90,27,55,19);
                g.DrawBezier(ribbon,55,19,35,23,39,41,24,36);
                g.DrawBezier(ribbon,55,19,74,19,77,44,89,32);
            }
            Heart(g,1,46,48,Ink("E62960"));
            Heart(g,50,52,48,Ink("BD154E"));
            using(var shine=new Pen(Ink("FFD9E7"),4))
            {
                shine.StartCap=shine.EndCap=LineCap.Round;
                g.DrawArc(shine,9,56,15,15,185,74);
                g.DrawArc(shine,58,62,15,15,185,74);
            }
            g.Restore(state);
        }
    }

    internal class CherryMark : Control
    {
        protected override void OnPaint(PaintEventArgs e)
        {
            Artwork.Cherries(e.Graphics,0,0,Width);
        }
    }
}
