using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using static TimeGlassPets.Colors2;

namespace TimeGlassPets
{
    sealed class Sand
    {
        public string Name; public Color[] Colors; public Color Cap, Ear;
        public static Sand[] All => new[]
        {
            new Sand { Name = "Pastel", Colors = new[] { Rgb(0.74, 0.66, 0.98), Rgb(1, 0.62, 0.76), Rgb(1, 0.80, 0.70) }, Cap = Rgb(1, 0.72, 0.80), Ear = Rgb(1, 0.52, 0.66) },
            new Sand { Name = "Mint", Colors = new[] { Rgb(0.40, 0.80, 0.78), Rgb(0.58, 0.90, 0.76), Rgb(0.86, 0.97, 0.76) }, Cap = Rgb(0.66, 0.90, 0.82), Ear = Rgb(0.36, 0.74, 0.68) },
            new Sand { Name = "Ocean", Colors = new[] { Rgb(0.30, 0.42, 0.90), Rgb(0.34, 0.68, 0.96), Rgb(0.62, 0.92, 0.98) }, Cap = Rgb(0.62, 0.80, 0.98), Ear = Rgb(0.32, 0.56, 0.92) },
            new Sand { Name = "Sunset", Colors = new[] { Rgb(0.72, 0.32, 0.66), Rgb(0.98, 0.48, 0.42), Rgb(1, 0.78, 0.40) }, Cap = Rgb(1, 0.68, 0.52), Ear = Rgb(0.92, 0.40, 0.42) },
            new Sand { Name = "Gold", Colors = new[] { Rgb(0.90, 0.62, 0.20), Rgb(0.98, 0.78, 0.32), Rgb(1, 0.92, 0.60) }, Cap = Rgb(0.98, 0.84, 0.50), Ear = Rgb(0.88, 0.62, 0.24) },
            new Sand { Name = "Cherry blossom", Colors = new[] { Rgb(0.98, 0.58, 0.70), Rgb(1, 0.76, 0.84), Rgb(1, 0.92, 0.94) }, Cap = Rgb(1, 0.82, 0.88), Ear = Rgb(0.96, 0.54, 0.68) },
        };
    }

    /// <summary>Everything is drawn on a 140 x 210 canvas, with the clock text in the bottom 34.</summary>
    static class Scenes
    {
        public static readonly Rect Canvas = new Rect(0, 0, 140, 210);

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
    }

    /// <summary>The New Year themes. Most of this is drawn with y growing downward from the top of the canvas.</summary>
    static class NewYear
    {
        public static readonly Color[] Party = { Rgb(1, 0.42, 0.55), Rgb(1, 0.83, 0.30), Rgb(0.37, 0.83, 1), Rgb(0.69, 0.55, 1), Rgb(0.48, 0.90, 0.58) };
        static readonly Color Gold = Party[1];

        /// <summary>Draws with y growing downward, from a line at the given height.</summary>
        static Action<Brushwork> Down(double height, Action<Brushwork> draw) => b =>
        {
            b.Dc.PushTransform(new MatrixTransform(1, 0, 0, -1, 0, height));
            draw(b);
            b.Dc.Pop();
        };
        static void Dot(this Brushwork b, double x, double y, double r, Color c, double? ry = null) => b.Oval(x - r, y - (ry ?? r), 2 * r, 2 * (ry ?? r), c);
        static void Arc(this Brushwork b, double x, double y, double r, double from, double to, double w, Color c)
        {
            Point At(double degrees) => new Point(x + r * Math.Cos(degrees * Math.PI / 180), y + r * Math.Sin(degrees * Math.PI / 180));
            var g = new StreamGeometry();
            using (var s = g.Open()) { s.BeginFigure(At(from), false, false); s.ArcTo(At(to), new Size(r, r), 0, false, SweepDirection.Clockwise, true, true); }
            g.Freeze();
            b.Dc.DrawGeometry(null, Brushwork.Line(c, w), g);
        }

        static readonly Geometry Glass = MakeGlass();
        static Geometry MakeGlass()
        {
            var g = new StreamGeometry();
            using (var s = g.Open())
            {
                s.BeginFigure(new Point(22, 46), true, true);
                s.BezierTo(new Point(22, 84), new Point(56, 92), new Point(58, 106), true, true);
                s.BezierTo(new Point(56, 120), new Point(22, 128), new Point(22, 168), true, true);
                s.LineTo(new Point(102, 168), true, true);
                s.BezierTo(new Point(102, 128), new Point(68, 120), new Point(66, 106), true, true);
                s.BezierTo(new Point(68, 92), new Point(102, 84), new Point(102, 46), true, true);
            }
            g.Freeze();
            return g;
        }

        /// <summary>Top of the confetti pile at the bottom of the glass (y grows downward).</summary>
        public static double ConfettiTop(double p) => 168 - 54 * Math.Pow(p, 0.8);

        /// <summary>An hourglass in a party hat; confetti drops from the top half to the bottom half, piece by piece.</summary>
        public static void Confetti(Picture pic, double p)
        {
            pic.Plain(Down(210, b =>
            {
                b.Dc.DrawGeometry(Brushwork.Fill(White(0.16)), null, Glass);
                b.Dc.PushClip(Glass);
                void Pieces(double bottom, double level)
                {
                    for (var r = 0; r < 11; r++)
                        for (var i = 0; i < 14; i++)
                        {
                            double x = 20 + r % 2 * 3 + i * 6.4, y = bottom - 3 - r * 5.2;
                            if (y <= level + (i * 7 + r * 3) % 9 / 2.0 - 2) continue;   // an uneven surface
                            var m = Matrix.Identity;
                            m.Rotate((i * 2.3 + r * 1.7) % 3 * 180 / Math.PI); m.Translate(x, y);
                            b.Dc.PushTransform(new MatrixTransform(m));
                            b.Box(-3.4, -2.6, 6.8, 5.2, Party[(i * 3 + r * 2) % 5]);
                            b.Dc.Pop();
                        }
                }
                if (p < 1) Pieces(105, 50 + 54 * Math.Pow(p, 1.5));
                Pieces(168, ConfettiTop(p));
                b.Dc.Pop();
            }));
            pic.Shadowed(Down(210, b => b.Dc.DrawGeometry(null, Brushwork.Line(White(), 3), Glass)));
            pic.Shadowed(Down(210, b =>
            {
                b.Poly(Rgb(1, 0.35, 0.51), (46, 41), (62, 11), (78, 41));
                b.Dot(54, 34, 2.6, Gold); b.Dot(67, 35, 2.6, Party[2]); b.Dot(62, 24, 2.4, White());
                b.Dot(62, 10, 5, Gold);
                b.Limb(18, 45, 106, 45, 7, Gold); b.Limb(18, 170, 106, 170, 7, Gold);
            }));
        }

        public static readonly Rect SheepArea = new Rect(-4, 30, 138, 130);
        static readonly Geometry Body = MakeBody(), Outline = Without(Body.GetWidenedPathGeometry(Brushwork.Line(White(), 7), 0.02, ToleranceType.Absolute), Body);
        static Geometry Without(Geometry a, Geometry b) { var g = Geometry.Combine(a, b, GeometryCombineMode.Exclude, null, 0.02, ToleranceType.Absolute); g.Freeze(); return g; }
        static Geometry MakeBody()
        {
            Geometry all = Geometry.Empty;
            void Join(Geometry g) => all = Geometry.Combine(all, g, GeometryCombineMode.Union, null, 0.02, ToleranceType.Absolute);
            foreach (var (x, y, r) in new (double, double, double)[] { (38, 92, 21), (64, 80, 23), (92, 90, 21), (104, 114, 20), (92, 138, 21), (64, 144, 22), (36, 136, 21), (24, 114, 19), (64, 112, 36) })
                Join(new EllipseGeometry(new Point(x, y), r, r));
            foreach (var x in new[] { 38, 80 }) Join(new RectangleGeometry(new Rect(x, 150, 12, 22)));
            all.Freeze();
            return all;
        }

        /// <summary>A big hollow sheep that fills with a rainbow from the feet up, and smiles with closed eyes when full.</summary>
        public static void RainbowSheep(Picture pic, double p)
        {
            pic.Shadowed(Down(210, b => b.Dc.DrawGeometry(Brushwork.Fill(White()), null, Outline)));
            pic.Plain(Down(210, b =>
            {
                b.Dc.DrawGeometry(Brushwork.Fill(Rgb(0.24, 0.20, 0.43, 0.55)), null, Body);
                const double top = 57, bottom = 172;
                var level = bottom - (bottom - top) * p;
                var water = new List<(double, double)> { (0, bottom + 2) };
                for (var x = 0; x <= 140; x += 4) water.Add((x, level + (p > 0 && p < 1 ? Math.Sin(x * 0.13 + p * 60) * 1.8 : 0)));
                water.Add((140, bottom + 2));
                b.Dc.PushClip(Body);
                b.Dc.DrawGeometry(Brushwork.Upward(top, bottom - top, Party[0], Rgb(1, 0.60, 0.35), Gold, Party[4], Party[2], Party[3]), null, Brushwork.Shape(water.ToArray()));
                b.Dc.Pop();

                b.Dot(33, 92, 8, Rgb(1, 0.79, 0.68), 5); b.Dot(95, 92, 8, Rgb(1, 0.79, 0.68), 5);
                b.Dot(64, 99, 23, Rgb(1, 0.89, 0.81), 20);
                b.Dot(50, 80, 8, White()); b.Dot(64, 76, 9, White()); b.Dot(78, 80, 8, White());
                foreach (var x in new[] { 55, 73 })
                    if (p >= 1) b.Arc(x, 99, 3.5, 180, 360, 2.2, Ink); else b.Dot(x, 97, 2.7, Ink);
                b.Dot(49, 105, 4, Rgb(1, 0.62, 0.68), 3); b.Dot(79, 105, 4, Rgb(1, 0.62, 0.68), 3);
                b.Arc(64, 103, 4, 8, 172, 2.2, Ink);
                b.Dot(64, 124, 6, Gold); b.Dot(64, 126, 1.4, Rgb(0.54, 0.35, 0.06));
            }));
        }

        /// <summary>Position of the framed view in the sunrise theme, and of the sea in it.</summary>
        public static readonly Rect SkyFrame = new Rect(6, 36, 128, 166), SeaFrame = new Rect(6, 30, 128, 52);
        public static readonly Rect SunArea = new Rect(-30, -30, 60, 60), RayArea = new Rect(-60, -60, 120, 120);
        /// <summary>Height of the middle of the sun: from just under the horizon to high in the sky.</summary>
        public static double SunHeight(double p) => 68 + 88 * p;

        public static void Sky(Picture pic, double p) => pic.Plain(b =>
        {
            b.Dc.DrawRectangle(Brushwork.Upward(80, 124, Mix(Rgb(0.28, 0.20, 0.43), Rgb(1, 0.84, 0.51), p), Mix(Rgb(0.09, 0.09, 0.26), Rgb(0.36, 0.75, 0.98), p)), null, new Rect(0, 80, 140, 124));
            var stars = new[] { (16, 190), (38, 176), (27, 154), (58, 193), (74, 170), (96, 188), (112, 160), (124, 180), (52, 142), (92, 144), (18, 126), (120, 130) };
            for (var i = 0; i < stars.Length; i++) b.Dot(stars[i].Item1, stars[i].Item2, i % 3 == 0 ? 1.5 : 1, White(0.9 - p * 1.7));
        });
        public static void Rays(Picture pic, double p, double turn) => pic.Plain(b =>
        {
            for (var i = 0; i < 12; i++)
            {
                double a = i * Math.PI / 6 + turn, tip = 46 + p * 12;
                (double, double) To(double r, double side) => (Math.Cos(a) * r - Math.Sin(a) * side, Math.Sin(a) * r + Math.Cos(a) * side);
                b.Poly(Rgb(1, 0.90, 0.54, 0.25 + 0.45 * p), 0, To(30, -5), To(tip, 0), To(30, 5));
            }
        });
        public static void Sun(Picture pic, double p) => pic.Plain(Down(0, b =>
        {
            var brown = Rgb(0.48, 0.23, 0.06);
            b.Dot(0, 0, 25, Mix(Rgb(1, 0.38, 0.27), Rgb(1, 0.78, 0.20), p));
            foreach (var d in new[] { -1, 1 }) { b.Dot(d * 8, -2, 2.4, brown); b.Dot(d * 14, 4, 3.4, Rgb(1, 0.56, 0.48)); }
            b.Arc(0, 2, 5, 8, 172, 1.8, brown);
        }));
        public static void Sea(Picture pic, double p) => pic.Plain(b =>
        {
            b.Box(0, 30, 140, 52, Mix(Rgb(0.15, 0.16, 0.36), Rgb(0.25, 0.67, 0.86), p));
            for (var i = 0; i < 5; i++)
            {
                double w = 36 - i * 4 + (i % 2 == 0 ? 4 : 0);
                b.Box(70 - w / 2, 74 - i * 8, w, 2.6, Fade(Mix(Rgb(1, 0.51, 0.35), Rgb(1, 0.91, 0.59), p), 0.75), 1.3);
            }
        });

        public static readonly Rect PartySheepArea = new Rect(-27, -26, 52, 58);
        /// <summary>A small sheep in a red scarf with a bell. arm turns the waving arm; the origin is the middle of the body.</summary>
        public static void PartySheep(Picture pic, double arm) => pic.Shadowed(Down(0, b =>
        {
            Color wool = Rgb(1, 0.98, 0.94), dark = Rgb(0.29, 0.25, 0.28);
            double cos = Math.Cos(arm), sin = Math.Sin(arm);
            b.Box(-7, 14, 4, 8, dark); b.Box(3, 14, 4, 8, dark);
            b.Limb(-12, 2, -12 - cos * 8 + sin * 3, 2 - sin * 8 - cos * 3, 7, wool);
            b.Dot(-12 - cos * 11 + sin * 4, 2 - sin * 11 - cos * 4, 3, dark);
            foreach (var (x, y, r) in new (double, double, double)[] { (-9, 4, 8), (9, 4, 8), (-7, 11, 7), (7, 11, 7), (0, 8, 11) }) b.Dot(x, y, r, wool);
            b.Dot(-14, -10, 4, Rgb(0.94, 0.71, 0.60), 3); b.Dot(14, -10, 4, Rgb(0.94, 0.71, 0.60), 3);
            foreach (var (x, y, r) in new (double, double, double)[] { (-8, -17, 6), (0, -20, 7), (8, -17, 6), (-11, -11, 5), (11, -11, 5) }) b.Dot(x, y, r, wool);
            b.Dot(0, -9, 10, Rgb(1, 0.89, 0.81), 9);
            foreach (var d in new[] { -1, 1 }) { b.Dot(d * 4, -10, 1.5, Ink); b.Dot(d * 7, -6, 2, Rgb(1, 0.62, 0.68)); }
            b.Arc(0, -7, 2.2, 12, 168, 1, Ink);
            b.Box(-9, -1, 18, 4, Rgb(0.91, 0.25, 0.31), 1); b.Dot(0, 2, 2.6, Gold);
        }));

        public static readonly Rect BurstArea = new Rect(-20, -20, 40, 40);
        /// <summary>Where fireworks go off when the time is up: x, y and radius.</summary>
        public static readonly (double x, double y, double r)[] Bursts = { (24, 184, 19), (116, 180, 18), (70, 191, 15), (15, 138, 13), (126, 132, 13) };
        public static void Burst(Picture pic, Color c) => pic.Plain(b =>
        {
            for (var i = 0; i < 12; i++)
            {
                var a = i * Math.PI / 6;
                b.Limb(Math.Cos(a) * 10, Math.Sin(a) * 10, Math.Cos(a) * 18, Math.Sin(a) * 18, 1.8, c);
                b.Dot(Math.Cos(a + 0.26) * 14, Math.Sin(a + 0.26) * 14, 1.1, White());
            }
        });
    }
}
