using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using static TimeGlassPets.Colors2;
using static TimeGlassPets.Lang;

namespace TimeGlassPets
{
    sealed class Sand
    {
        public string Name; public Color[] Colors; public Color Cap, Ear;
        public static Sand[] All => new[]
        {
            new Sand { Name = L("Pastel", "파스텔"), Colors = new[] { Rgb(0.74, 0.66, 0.98), Rgb(1, 0.62, 0.76), Rgb(1, 0.80, 0.70) }, Cap = Rgb(1, 0.72, 0.80), Ear = Rgb(1, 0.52, 0.66) },
            new Sand { Name = L("Mint", "민트"), Colors = new[] { Rgb(0.40, 0.80, 0.78), Rgb(0.58, 0.90, 0.76), Rgb(0.86, 0.97, 0.76) }, Cap = Rgb(0.66, 0.90, 0.82), Ear = Rgb(0.36, 0.74, 0.68) },
            new Sand { Name = L("Ocean", "바다"), Colors = new[] { Rgb(0.30, 0.42, 0.90), Rgb(0.34, 0.68, 0.96), Rgb(0.62, 0.92, 0.98) }, Cap = Rgb(0.62, 0.80, 0.98), Ear = Rgb(0.32, 0.56, 0.92) },
            new Sand { Name = L("Sunset", "노을"), Colors = new[] { Rgb(0.72, 0.32, 0.66), Rgb(0.98, 0.48, 0.42), Rgb(1, 0.78, 0.40) }, Cap = Rgb(1, 0.68, 0.52), Ear = Rgb(0.92, 0.40, 0.42) },
            new Sand { Name = L("Gold", "금색"), Colors = new[] { Rgb(0.90, 0.62, 0.20), Rgb(0.98, 0.78, 0.32), Rgb(1, 0.92, 0.60) }, Cap = Rgb(0.98, 0.84, 0.50), Ear = Rgb(0.88, 0.62, 0.24) },
            new Sand { Name = L("Cherry blossom", "벚꽃"), Colors = new[] { Rgb(0.98, 0.58, 0.70), Rgb(1, 0.76, 0.84), Rgb(1, 0.92, 0.94) }, Cap = Rgb(1, 0.82, 0.88), Ear = Rgb(0.96, 0.54, 0.68) },
        };
    }

    /// <summary>Everything is drawn on a 140 x 210 canvas, with the clock text in the bottom 34.</summary>
    static class Scenes
    {
        public static readonly Rect Canvas = new Rect(0, 0, 140, 210);
        public static readonly Rect SeaFrame = new Rect(8, 36, 124, 166);

        public static void Hourglass(Picture pic, double p, Sand sand, bool flowing)
        {
            const double cx = 70, top = 182, bottom = 42, neck = 112, w = 40, n = 2.5, half = top - neck;
            Point At(double x, double y) => new Point(x, y);
            var glass = new StreamGeometry();
            using (var g = glass.Open())
            {
                g.BeginFigure(At(cx - w, top), true, true);
                g.LineTo(At(cx + w, top), true, true);
                g.BezierTo(At(cx + w, top - 40), At(cx + n, neck + 20), At(cx + n, neck), true, true);
                g.BezierTo(At(cx + n, neck - 20), At(cx + w, bottom + 40), At(cx + w, bottom), true, true);
                g.LineTo(At(cx - w, bottom), true, true);
                g.BezierTo(At(cx - w, bottom + 40), At(cx - n, neck - 20), At(cx - n, neck), true, true);
                g.BezierTo(At(cx - n, neck + 20), At(cx - w, top - 40), At(cx - w, top), true, true);
            }
            glass.Freeze();
            pic.Plain(b =>
            {
                b.Dc.DrawGeometry(Brushwork.Fill(White(0.1)), null, glass);
                b.Dc.PushClip(glass);
                double left = (half - 8) * Math.Sqrt(1 - p), pile = (half - 8) * (1 - Math.Sqrt(1 - p));
                if (left > 0) b.Dc.DrawRectangle(Brushwork.Upward(neck, half, sand.Colors), null, new Rect(0, neck, 140, left));
                if (pile > 0) b.Dc.DrawRectangle(Brushwork.Upward(bottom, half, sand.Colors), null, new Rect(0, bottom, 140, pile));
                if (flowing && p < 1) b.Box(cx - 0.8, bottom + pile, 1.6, neck - bottom - pile, sand.Colors[1]);
                b.Dc.Pop();
            });
            pic.Shadowed(b => b.Dc.DrawGeometry(null, Brushwork.Line(White(0.9), 2), glass));
            pic.Plain(b =>
            {
                foreach (var d in new[] { -1.0, 1.0 })   // caps, with cat ears on top
                {
                    b.Poly(sand.Cap, (cx + d * 42, top + 4), (cx + d * 36, top + 20), (cx + d * 18, top + 4));
                    b.Poly(sand.Ear, (cx + d * 37, top + 6), (cx + d * 34.5, top + 15), (cx + d * 25, top + 6));
                }
                b.Box(cx - w - 6, top, 2 * w + 12, 6, sand.Cap, 3);
                b.Box(cx - w - 6, bottom - 6, 2 * w + 12, 6, sand.Cap, 3);
            });
        }

        /// <summary>The green drains out of a glass tree. Ornaments light up as the green drops below them, and the star lights up at the end.</summary>
        public static void Christmas(Picture pic, double p)
        {
            const double cx = 64;
            pic.Shadowed(b => b.Oval(2, 32, 136, 18, Rgb(0.95, 0.98, 1)));
            var tiers = new (double y, double w, double h, double shade)[] { (54, 50, 56, 0), (90, 40, 50, 0.12), (124, 29, 46, 0.24) };
            Geometry Tier((double y, double w, double h, double shade) t) => Brushwork.Shape((cx - t.w, t.y), (cx + t.w, t.y), (cx, t.y + t.h));
            Geometry Tree(double round)
            {
                Geometry all = Geometry.Empty;
                foreach (var t in tiers)
                {
                    var shape = Tier(t);
                    all = Geometry.Combine(all, shape, GeometryCombineMode.Union, null, 0.02, ToleranceType.Absolute);
                    all = Geometry.Combine(all, shape.GetWidenedPathGeometry(Brushwork.Line(White(), round), 0.02, ToleranceType.Absolute), GeometryCombineMode.Union, null, 0.02, ToleranceType.Absolute);
                }
                return all;
            }
            pic.Shadowed(b => b.Box(cx - 6, 42, 12, 10, Rgb(0.50, 0.33, 0.24), 1));
            var outline = Geometry.Combine(Tree(8), Tree(5), GeometryCombineMode.Exclude, null, 0.02, ToleranceType.Absolute);
            pic.Shadowed(b => b.Dc.DrawGeometry(Brushwork.Fill(White()), null, outline));
            double floor = 51.5, level = floor + (172.5 - floor) * (1 - p);
            pic.Plain(b =>
            {
                b.Dc.PushClip(new RectangleGeometry(new Rect(0, floor, 140, Math.Max(0, level - floor))));
                foreach (var t in tiers)
                {
                    var c = Mix(Rgb(0.13, 0.45, 0.32), Rgb(0.40, 0.75, 0.50), t.shade);
                    b.Dc.DrawGeometry(Brushwork.Fill(c), Brushwork.Line(c, 5), Tier(t));
                }
                b.Dc.Pop();
            });
            pic.Shadowed(b =>
            {
                foreach (var t in tiers) for (var i = -2; i <= 2; i++) b.Oval(cx + i * t.w * 0.42 - t.w * 0.2, t.y - 5, t.w * 0.4, 6.5, Rgb(0.97, 0.99, 1));
            });
            pic.Plain(b =>
            {
                var spots = new (double x, double y)[] { (-32, 64), (-11, 63), (12, 65), (33, 63), (-20, 77), (3, 80), (22, 77), (-20, 101), (2, 100), (20, 104), (-9, 134), (9, 136) };
                var bulbs = new[] { Rgb(1, 0.36, 0.36), Rgb(1, 0.82, 0.32), Rgb(0.45, 0.80, 1), Rgb(1, 0.60, 0.82) };
                for (var i = 0; i < spots.Length; i++)
                {
                    var c = bulbs[i % bulbs.Length]; double x = cx + spots[i].x, y = spots[i].y;
                    if (y > level || p >= 1)
                    {
                        b.Oval(x - 7, y - 7, 14, 14, Fade(c, 0.30));
                        b.Oval(x - 4, y - 4, 8, 8, c);
                        b.Oval(x - 2, y + 0.5, 2.6, 2.6, White(0.9));
                    }
                    else b.Oval(x - 3.5, y - 3.5, 7, 7, Mix(c, Rgb(0.12, 0.28, 0.24), 0.68));
                }
                if (p >= 1) b.Oval(cx - 20, 154, 40, 40, Rgb(1, 0.88, 0.40, 0.35));
            });
            var star = Enumerable.Range(0, 10).Select(i =>
            {
                double a = i * Math.PI / 5 + Math.PI / 2, r = i % 2 == 0 ? 12 : 5.5;
                return (cx + Math.Cos(a) * r, 174 + Math.Sin(a) * r);
            }).ToArray();
            pic.Shadowed(b => b.Poly(p >= 1 ? Rgb(1, 0.90, 0.35) : Rgb(0.90, 0.74, 0.38), star));

            void Gift(double x, double y, double w, double h, Color c, Color ribbon) => pic.Shadowed(b =>
            {
                b.Box(x, y, w, h, c, 1.5);
                b.Box(x - 1.5, y + h - 4, w + 3, 5, Mix(c, White(), 0.18), 1.5);
                b.Box(x + w / 2 - 1.8, y, 3.6, h + 1, ribbon);
                double mid = x + w / 2, t = y + h + 1;
                b.Poly(ribbon, (mid, t), (mid - 6, t + 5), (mid - 6, t)); b.Poly(ribbon, (mid, t), (mid + 6, t + 5), (mid + 6, t));
            });
            Gift(27, 39, 20, 19, Rgb(0.36, 0.56, 0.90), Rgb(1, 0.95, 0.80));
            Gift(6, 36, 22, 15, Rgb(0.90, 0.30, 0.34), Rgb(1, 0.85, 0.40));
            Gift(46, 35, 17, 13, Rgb(0.98, 0.78, 0.36), Rgb(0.86, 0.26, 0.32));
        }

        /// <summary>The sun sinks into the sea as the time runs out.</summary>
        public static void Sea(Picture pic, double p) => pic.Plain(b =>
        {
            const double horizon = 92, r = 25, cx = 70;
            var sunY = 174 - p * (174 - (horizon - r - 2));
            b.Dc.DrawRectangle(Brushwork.Upward(horizon, 112, Mix(Rgb(1, 0.86, 0.58), Rgb(0.98, 0.52, 0.42), p), Mix(Rgb(1, 0.68, 0.56), Rgb(0.66, 0.36, 0.60), p),
                Mix(Rgb(0.70, 0.62, 0.88), Rgb(0.22, 0.20, 0.46), p)), null, new Rect(0, horizon, 140, 112));
            b.Dc.PushClip(new RectangleGeometry(new Rect(-10, horizon, 160, 120)));
            b.Oval(cx - r - 16, sunY - r - 16, 2 * (r + 16), 2 * (r + 16), Rgb(1, 0.90, 0.60, 0.14));
            b.Oval(cx - r - 8, sunY - r - 8, 2 * (r + 8), 2 * (r + 8), Rgb(1, 0.90, 0.60, 0.22));
            b.Oval(cx - r, sunY - r, 2 * r, 2 * r, Mix(Rgb(1, 0.46, 0.28), Rgb(0.94, 0.24, 0.24), p));
            var hill = Rgb(0.36, 0.27, 0.48);
            b.Poly(hill, (-6, horizon), (14, horizon + 17), (24, horizon + 11), (42, horizon));
            b.Poly(hill, (108, horizon), (126, horizon + 12), (146, horizon));
            b.Dc.Pop();
            b.Dc.DrawRectangle(Brushwork.Upward(30, horizon - 30, Mix(Rgb(0.16, 0.36, 0.62), Rgb(0.10, 0.14, 0.36), p), Mix(Rgb(0.98, 0.64, 0.52), Rgb(0.50, 0.34, 0.58), p)),
                null, new Rect(0, 30, 140, horizon - 30));
            var glow = Rgb(1, 0.82, 0.52, 0.75 * (1 - p * 0.8));
            for (var i = 0; i < 6; i++)
            {
                var even = i % 2 == 0;
                var w = 40 - i * 4.5 + (even ? 6 : 0);
                b.Box(cx - w / 2 + (even ? 2 : -3), horizon - 5 - i * 7, w, 2.4, glow, 1.2);
            }
            foreach (var (x, y, w) in new (double, double, double)[] { (16, 76, 16), (104, 80, 18), (22, 56, 22), (98, 60, 20), (54, 44, 26), (108, 44, 14) })
                b.Box(x, y, w, 1.6, White(0.32), 0.8);
        });
    }
}
