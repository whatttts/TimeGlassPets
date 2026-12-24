using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;

namespace TimeGlassPets
{
    static class Lang
    {
        public static bool Korean = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ko";
        public static string L(string en, string ko) => Korean ? ko : en;
    }

    static class Colors2
    {
        public static Color Rgb(double r, double g, double b, double a = 1) => Color.FromArgb(B(a), B(r), B(g), B(b));
        static byte B(double v) => (byte)Math.Round(Math.Min(1, Math.Max(0, v)) * 255);
        public static Color White(double a = 1) => Rgb(1, 1, 1, a);
        public static readonly Color Ink = Rgb(0.25, 0.17, 0.16);
        public static Color Fade(Color c, double a) => Color.FromArgb(B(a), c.R, c.G, c.B);
        public static Color Mix(Color a, Color b, double t)
        {
            t = Math.Min(1, Math.Max(0, t));
            byte M(byte x, byte y) => (byte)Math.Round(x + (y - x) * t);
            return Color.FromArgb(M(a.A, b.A), M(a.R, b.R), M(a.G, b.G), M(a.B, b.B));
        }
    }

    /// <summary>Drawing helpers. The y axis points up, as in the Mac version, so both share the same coordinates.</summary>
    sealed class Brushwork
    {
        public readonly DrawingContext Dc;
        public Brushwork(DrawingContext dc) { Dc = dc; }

        public static Brush Fill(Color c) { var b = new SolidColorBrush(c); b.Freeze(); return b; }
        public static Pen Line(Color c, double w)
        {
            var p = new Pen(Fill(c), w) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round };
            p.Freeze();
            return p;
        }
        public static Geometry Shape(params (double x, double y)[] points)
        {
            var g = new StreamGeometry();
            using (var c = g.Open())
            {
                c.BeginFigure(new Point(points[0].x, points[0].y), true, true);
                c.PolyLineTo(points.Skip(1).Select(p => new Point(p.x, p.y)).ToList(), true, true);
            }
            g.Freeze();
            return g;
        }
        public static Brush Upward(double y, double height, params Color[] colors)
        {
            var b = new LinearGradientBrush { MappingMode = BrushMappingMode.Absolute, StartPoint = new Point(0, y), EndPoint = new Point(0, y + height) };
            for (var i = 0; i < colors.Length; i++) b.GradientStops.Add(new GradientStop(colors[i], i / (double)(colors.Length - 1)));
            b.Freeze();
            return b;
        }

        public void Oval(double x, double y, double w, double h, Color c) =>
            Dc.DrawEllipse(Fill(c), null, new Point(x + w / 2, y + h / 2), w / 2, h / 2);
        /// <summary>The same oval on both sides of x = 0; x is the left edge of the right-hand one.</summary>
        public void Ovals(double x, double y, double w, double h, Color c) { Oval(x, y, w, h, c); Oval(-x - w, y, w, h, c); }
        public void Box(double x, double y, double w, double h, Color c, double radius = 0)
        {
            if (w > 0 && h > 0) Dc.DrawRoundedRectangle(Fill(c), null, new Rect(x, y, w, h), radius, radius);
        }
        public void Limb(double x1, double y1, double x2, double y2, double w, Color c) => Dc.DrawLine(Line(c, w), new Point(x1, y1), new Point(x2, y2));
        public void Poly(Color c, double round, params (double x, double y)[] points) => Dc.DrawGeometry(Fill(c), round > 0 ? Line(c, round) : null, Shape(points));
        public void Poly(Color c, params (double x, double y)[] points) => Poly(c, 2, points);
        public void Polys(Color c, params (double x, double y)[] points)
        {
            Poly(c, points);
            Poly(c, points.Select(p => (-p.x, p.y)).ToArray());
        }
    }

    /// <summary>A picture made of groups. A group can have a soft shadow that follows its outline.</summary>
    sealed class Picture
    {
        public static readonly Color Black = Color.FromRgb(0, 0, 0);
        readonly ContainerVisual root = new ContainerVisual(), flipped = new ContainerVisual(), upright = new ContainerVisual();
        readonly Rect area;
        readonly double scale;

        Picture(Rect area, double scale)
        {
            this.area = area; this.scale = scale;
            flipped.Transform = new MatrixTransform(scale, 0, 0, -scale, -area.X * scale, area.Bottom * scale);
            upright.Transform = new ScaleTransform(scale, scale);
            root.Children.Add(flipped);
            root.Children.Add(upright);
        }

        /// <summary>Renders an area (in canvas units, y up) with the given pixels per unit.</summary>
        public static BitmapSource Render(Rect area, double scale, Action<Picture> draw)
        {
            var p = new Picture(area, scale);
            draw(p);
            var bitmap = new RenderTargetBitmap(Pixels(area.Width * scale), Pixels(area.Height * scale), 96, 96, PixelFormats.Pbgra32);
            bitmap.Render(p.root);
            bitmap.Freeze();
            return bitmap;
        }

        /// <summary>Whole pixels needed for a length.</summary>
        public static int Pixels(double length) => Math.Max(1, (int)Math.Ceiling(length - 1e-6));

        static Effect Shadow(Color color, double opacity) =>
            new DropShadowEffect { BlurRadius = 4, ShadowDepth = 0, Color = color, Opacity = opacity, RenderingBias = RenderingBias.Quality };

        public void Plain(Action<Brushwork> draw) => Add(draw, null);
        public void Shadowed(Action<Brushwork> draw, double opacity = 0.8) => Add(draw, Shadow(Black, opacity));
        public void Shadowed(Action<Brushwork> draw, Color color, double opacity) => Add(draw, Shadow(color, opacity));
        void Add(Action<Brushwork> draw, Effect effect)
        {
            var v = new DrawingVisual { Effect = effect };
            using (var dc = v.RenderOpen()) draw(new Brushwork(dc));
            flipped.Children.Add(v);
        }

        /// <summary>Centers text in the picture, shrinking it if it is too wide.</summary>
        public void Text(string text, double size, double maxWidth)
        {
            FormattedText f;
            do
            {
                f = new FormattedText(text, CultureInfo.CurrentUICulture, FlowDirection.LeftToRight,
                    new Typeface(new FontFamily("Segoe UI, Malgun Gothic"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal), size, Brushes.White, scale);
                size -= 1;
            } while (f.Width > maxWidth && size > 6);
            var v = new DrawingVisual { Effect = Shadow(Black, 0.9) };
            using (var dc = v.RenderOpen()) dc.DrawText(f, new Point((area.Width - f.Width) / 2, (area.Height - f.Height) / 2));
            upright.Children.Add(v);
        }
    }
}
