using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using static TimeGlassPets.Colors2;
using static TimeGlassPets.Lang;

namespace TimeGlassPets
{
    static class Pets
    {
        /// <summary>The twelve zodiac animals, plus the cat. Santa belongs to the Christmas theme and isn't in the menu.</summary>
        public static (string id, string name)[] All => new[]
        {
            ("rat", L("Rat", "쥐")), ("ox", L("Ox", "소")), ("tiger", L("Tiger", "호랑이")), ("rabbit", L("Rabbit", "토끼")),
            ("dragon", L("Dragon", "용")), ("snake", L("Snake", "뱀")), ("horse", L("Horse", "말")), ("sheep", L("Sheep", "양")),
            ("monkey", L("Monkey", "원숭이")), ("rooster", L("Rooster", "닭")), ("dog", L("Dog", "강아지")), ("pig", L("Pig", "돼지")),
            ("cat", L("Cat", "고양이")),
        };
        public static readonly Rect Area = new Rect(-30, -5, 60, 68);
        public static readonly Rect CraneArea = new Rect(-31, -25, 68, 52);

        static readonly Dictionary<string, (Color fur, Color dark)> Furs = new Dictionary<string, (Color, Color)>
        {
            ["rat"] = (Rgb(0.76, 0.77, 0.83), Rgb(0.60, 0.61, 0.70)),
            ["ox"] = (Rgb(0.76, 0.55, 0.40), Rgb(0.55, 0.37, 0.26)),
            ["tiger"] = (Rgb(1.00, 0.70, 0.32), Rgb(0.33, 0.22, 0.18)),
            ["rabbit"] = (Rgb(1.00, 0.97, 0.96), Rgb(0.95, 0.88, 0.88)),
            ["dragon"] = (Rgb(0.48, 0.80, 0.62), Rgb(0.25, 0.60, 0.48)),
            ["snake"] = (Rgb(0.66, 0.84, 0.42), Rgb(0.44, 0.66, 0.27)),
            ["horse"] = (Rgb(0.80, 0.56, 0.37), Rgb(0.40, 0.25, 0.18)),
            ["sheep"] = (Rgb(1.00, 0.98, 0.94), Rgb(0.86, 0.72, 0.58)),
            ["monkey"] = (Rgb(0.66, 0.45, 0.32), Rgb(0.50, 0.33, 0.23)),
            ["rooster"] = (Rgb(1.00, 0.97, 0.90), Rgb(0.20, 0.45, 0.42)),
            ["dog"] = (Rgb(0.98, 0.93, 0.85), Rgb(0.72, 0.50, 0.34)),
            ["pig"] = (Rgb(1.00, 0.76, 0.80), Rgb(0.95, 0.56, 0.65)),
            ["cat"] = (Rgb(1.00, 0.77, 0.48), Rgb(0.93, 0.56, 0.27)),
            ["santa"] = (Rgb(0.86, 0.18, 0.20), Rgb(0.66, 0.10, 0.14)),
        };

        /// <summary>Sits facing the viewer; the origin is the bottom center. arm is the waving arm's angle in radians.</summary>
        public static void Draw(Brushwork b, string id, double arm)
        {
            var (fur, dark) = Furs[id];
            Color pinkSkin = Rgb(1, 0.62, 0.70), cream = Rgb(1, 0.93, 0.84), gold = Rgb(0.98, 0.80, 0.36), white = White(), red = Rgb(0.92, 0.25, 0.25);
            double ax = Math.Cos(arm) * 13, ay = Math.Sin(arm) * 13;
            var sides = new[] { -1.0, 1.0 };

            if (id == "snake")
            {
                b.Limb(12, 5, 14 + ax * 0.8, 6 + ay * 0.8, 5, fur);   // the tail tip waves instead of an arm
                b.Oval(-19, -1, 36, 13, dark); b.Oval(-18, 0, 34, 12, fur);
                b.Oval(-14, 8, 27, 12, dark); b.Oval(-13, 9, 25, 11, fur);
                b.Limb(-1, 15, 0, 24, 11, fur);
            }
            else
            {
                switch (id)   // tail
                {
                    case "rat": b.Limb(9, 4, 19, 6, 2.2, pinkSkin); b.Limb(19, 6, 23, 12, 2.2, pinkSkin); break;
                    case "rooster": b.Limb(8, 8, 23, 12, 5, dark); b.Limb(8, 8, 22, 18, 5, dark); b.Limb(8, 8, 18, 23, 5, dark); break;
                    case "rabbit": case "sheep": b.Oval(9, 2, 10, 10, fur); break;
                    case "tiger": b.Limb(10, 5, 20, 10, 5, fur); b.Limb(18, 9, 20, 10, 5, dark); break;
                    case "dragon": b.Poly(fur, (8, 2), (24, 8), (9, 10)); b.Poly(gold, (21, 4), (27, 10), (19, 11)); break;
                    case "horse": b.Limb(10, 6, 19, 8, 6, dark); b.Limb(19, 8, 20, 2, 5, dark); break;
                    case "pig": b.Limb(11, 6, 16, 9, 2.5, dark); b.Limb(16, 9, 14, 12, 2.5, dark); break;
                    case "santa": break;
                    default: b.Limb(10, 5, 19, 10, 5, dark); break;
                }
                if (id == "sheep") { b.Oval(-15, 4, 11, 11, fur); b.Oval(-15, 12, 11, 11, fur); b.Oval(4, 4, 11, 11, fur); b.Oval(4, 12, 11, 11, fur); }
                b.Oval(-12, 0, 24, 27, fur);   // body
                if (id == "santa")
                {
                    b.Box(-3, 1, 6, 20, white, 3);
                    b.Box(-12, 8, 24, 4, Ink);
                    b.Box(-3, 7, 6, 6, gold, 1);
                }
                else b.Oval(-6, 4, 12, 15, id == "dragon" ? Rgb(1, 0.92, 0.62) : White(0.6));
                var feet = id == "santa" ? Ink : id == "rooster" ? Rgb(0.98, 0.65, 0.25) : id == "ox" || id == "horse" || id == "sheep" ? dark : fur;
                b.Ovals(2, -1, 11, 7, feet);
            }

            switch (id)   // ears and horns behind the head
            {
                case "rat": b.Ovals(5, 34, 15, 15, dark); b.Ovals(8, 37, 9, 9, pinkSkin); break;
                case "ox": b.Ovals(12, 30, 11, 7, dark); b.Polys(cream, (5, 40), (14, 50), (13, 38)); break;
                case "tiger": b.Ovals(4, 35, 11, 11, fur); b.Ovals(6.5, 37.5, 6, 6, dark); break;
                case "rabbit": b.Ovals(2.5, 36, 9, 24, fur); b.Ovals(4.7, 39, 4.6, 17, pinkSkin); break;
                case "dragon":
                    foreach (var s in sides) { b.Limb(s * 7, 40, s * 11, 52, 3, gold); b.Limb(s * 9, 46, s * 15, 49, 2.5, gold); }
                    b.Polys(dark, (12, 24), (21, 30), (13, 35));
                    break;
                case "horse": b.Polys(fur, (5, 40), (10, 50), (13, 38)); b.Oval(-6, 38, 12, 11, dark); break;
                case "monkey": b.Ovals(11, 24, 11, 12, fur); b.Ovals(13.5, 26.5, 6, 7, cream); break;
                case "rooster": b.Oval(-9, 39, 7.5, 9, red); b.Oval(-3.5, 41, 7.5, 9, red); b.Oval(2, 39, 7.5, 9, red); break;
                case "pig": b.Polys(dark, (4, 40), (13, 47), (14, 34)); break;
                case "cat": b.Polys(dark, (4, 40), (12, 46), (13, 34)); break;
                case "sheep":
                    for (var i = 0; i < 9; i++)
                    {
                        var a = i / 9.0 * 2 * Math.PI;
                        b.Oval(Math.Cos(a) * 13 - 6, 31 + Math.Sin(a) * 11 - 6, 12, 12, fur);
                    }
                    break;
            }

            if (id == "sheep") { b.Oval(-12, 18, 24, 23, cream); b.Ovals(10, 25, 10, 6, dark); b.Oval(-7, 36, 14, 9, fur); }
            else b.Oval(-15, 18, 30, 25, id == "santa" ? Rgb(1, 0.85, 0.74) : fur);

            switch (id)   // markings
            {
                case "dog": b.Ovals(10, 20, 9, 19, dark); break;
                case "tiger":
                    b.Limb(0, 41, 0, 36, 2, dark); b.Limb(-4.5, 40.5, -3.5, 37, 2, dark); b.Limb(4.5, 40.5, 3.5, 37, 2, dark);
                    foreach (var s in sides) b.Limb(s * 14, 33, s * 11, 32, 2, dark);
                    b.Oval(-6, 20, 12, 8, white);
                    break;
                case "cat": foreach (var x in new[] { -3.5, 0, 3.5 }) b.Limb(x, 41, x, 38, 1.8, dark); break;
                case "ox": b.Oval(-10, 18, 20, 11, cream); break;
                case "horse": b.Oval(-9, 17, 18, 12, cream); b.Poly(dark, (-5, 43), (6, 43), (-1, 35)); break;
                case "monkey": b.Ovals(0, 25, 11, 12, cream); b.Oval(-10, 19, 20, 12, cream); break;
                case "dragon": b.Polys(gold, (0, 41), (3, 45), (6, 40)); b.Oval(-8, 19, 16, 9, Rgb(0.70, 0.92, 0.76)); break;
                case "santa":
                    b.Oval(-14, 10, 28, 18, white); b.Ovals(5, 18, 11, 12, white);
                    b.Poly(fur, (-13, 38), (13, 38), (8, 50), (15, 53), (0, 56));
                    b.Box(-16, 35, 32, 7, white, 3.5);
                    b.Oval(12, 48, 9, 9, white);
                    break;
            }

            b.Ovals(4, 28, 4, 5, Ink);   // face
            b.Ovals(6.5, 23.5, 5, 3, Rgb(1, 0.50, 0.58, 0.75));
            switch (id)
            {
                case "pig": b.Oval(-6, 21, 12, 8.5, dark); b.Ovals(1.2, 23.4, 2.2, 3.6, Rgb(0.72, 0.32, 0.42)); break;
                case "ox": case "horse": case "dragon": b.Ovals(2, 23.5, 2.4, 2.4, dark); break;
                case "rooster": b.Ovals(0, 17.5, 4.5, 7, red); b.Poly(Rgb(0.98, 0.70, 0.25), (-4, 27.5), (4, 27.5), (0, 21.5)); break;
                case "snake":
                    var tongue = Rgb(0.90, 0.25, 0.32);
                    b.Limb(0, 21, 0, 16.5, 1.3, tongue); b.Limb(0, 17, -2, 15, 1.3, tongue); b.Limb(0, 17, 2, 15, 1.3, tongue);
                    b.Limb(-3, 23, 3, 23, 1.2, dark);
                    break;
                case "santa": b.Oval(-2.8, 24, 5.6, 4.6, Rgb(0.96, 0.58, 0.52)); b.Ovals(0, 21, 7, 3.6, Rgb(0.93, 0.93, 0.95)); break;
                case "dog": case "tiger": case "monkey": b.Oval(-2.2, 25, 4.4, 3.2, Ink); break;
                default: b.Oval(-2.2, 25, 4.4, 3.2, Rgb(0.95, 0.42, 0.52)); break;
            }

            if (id == "snake") return;
            var wide = id == "rooster" ? 8 : 6;   // one arm rests on the hourglass, the other waves
            b.Limb(-9, 14, -19, 18, wide, fur);
            b.Limb(9, 14, 9 + ax, 14 + ay, wide, fur);
            if (id == "santa") { b.Oval(-23, 15, 7, 7, white); b.Oval(5.5 + ax, 10.5 + ay, 7, 7, white); }
            if (id == "ox" || id == "horse") b.Oval(6.2 + ax, 11.2 + ay, 5.6, 5.6, dark);
        }

        /// <summary>A red-crowned crane flying right; flap runs from -1 (wings down) to 1 (wings up).</summary>
        public static void DrawCrane(Brushwork b, double flap)
        {
            var black = Rgb(0.16, 0.15, 0.20);
            void Wing(double dx, Color c)
            {
                (double x, double y) front = (6 + dx, 2), back = (-9 + dx, 1), tip = (-5 + dx, 2 + flap * 21);
                (double, double) To((double x, double y) p, double t) => (p.x + (tip.x - p.x) * t, p.y + (tip.y - p.y) * t);
                b.Poly(c, front, tip, back);
                b.Poly(black, To(front, 0.62), tip, To(back, 0.45));
            }
            b.Limb(-11, -1, -28, -4, 1.2, black); b.Limb(-11, 0, -28, -2, 1.2, black);
            Wing(5, Rgb(0.86, 0.87, 0.93));
            b.Oval(-17, -4, 11, 6, black);
            b.Oval(-13, -5, 24, 10, White());
            b.Limb(9, 1, 21, 7, 3.2, black);
            b.Limb(24, 8, 33, 7, 1.6, Rgb(0.78, 0.70, 0.45));
            b.Oval(19, 5, 7.5, 6.5, White());
            b.Oval(20, 9, 5, 3, Rgb(0.90, 0.16, 0.18));
            Wing(0, White());
        }
    }
}
