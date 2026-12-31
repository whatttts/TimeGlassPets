using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using static TimeGlassPets.Colors2;

namespace TimeGlassPets
{
    enum Theme { Hourglass, Christmas, Sunrise, Confetti, RainbowSheep }   // saved as numbers; add new ones at the end

    /// <summary>
    /// Each part is an image. Parts are only redrawn when they change; moving things (snow, fireworks,
    /// the waving arm) just move an image or swap in a cached one. Images are made at their exact size
    /// and placed on whole pixels, so Windows can copy them without scaling, which keeps CPU use low.
    /// </summary>
    sealed class TimerView : Canvas
    {
        public double Total = 3600, ElapsedBefore;
        public DateTime? StartedAt = DateTime.UtcNow;
        public bool Finished, ShowTile = true;
        public Theme Theme = Theme.Hourglass;
        public string Pet = "dog";
        public int SandIndex;
        public double PixelScale = 1;

        readonly Image scene = Part(), air = Part(), rays = Part(), sun = Part(), sea = Part(), figure = Part(), clock = Part();
        readonly Canvas sky = new Canvas();
        readonly Image[] fireworks = NewYear.Bursts.Select(_ => Part()).ToArray();
        static readonly double[] BesideFace = { 26, 36, 98, 106, 31, 101 }, BelowFace = { 50, 58, 72, 80, 65, 86 };
        readonly Image[] flakes = Enumerable.Range(0, 12).Select(_ => Part()).ToArray();
        readonly Path grips = new Path { Stroke = new SolidColorBrush(White(0.95)), StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, IsHitTestVisible = false, Visibility = Visibility.Hidden };
        readonly Dictionary<string, BitmapSource> cache = new Dictionary<string, BitmapSource>();
        readonly Dictionary<Image, string> shown = new Dictionary<Image, string>();

        static Image Part()
        {
            var i = new Image { Stretch = Stretch.Fill, IsHitTestVisible = false };
            RenderOptions.SetBitmapScalingMode(i, BitmapScalingMode.NearestNeighbor);
            return i;
        }

        public TimerView()
        {
            Background = new SolidColorBrush(Color.FromArgb(1, 255, 255, 255));   // so every part can be grabbed
            ClipToBounds = true;
            foreach (var part in new[] { air, rays, sun, sea }) sky.Children.Add(part);
            Children.Add(scene); Children.Add(sky);
            foreach (var f in fireworks) Children.Add(f);
            Children.Add(figure);
            foreach (var f in flakes) Children.Add(f);
            Children.Add(clock); Children.Add(grips);
        }

        public double Elapsed => Math.Min(Total, ElapsedBefore + (StartedAt.HasValue ? Math.Max(0, (DateTime.UtcNow - StartedAt.Value).TotalSeconds) : 0));
        double Unit => Width / Scenes.Canvas.Width;

        public void SetWidth(double width)
        {
            Width = width; Height = width * Scenes.Canvas.Height / Scenes.Canvas.Width;
            var g = new StreamGeometry();
            double inset = 3, arm = Math.Max(5, width * 0.07);
            using (var c = g.Open())
                foreach (var (x, sx) in new[] { (inset, 1), (Width - inset, -1) })
                    foreach (var (y, sy) in new[] { (inset, 1), (Height - inset, -1) })
                    {
                        c.BeginFigure(new Point(x + arm * sx, y), false, false);
                        c.LineTo(new Point(x, y), true, true); c.LineTo(new Point(x, y + arm * sy), true, true);
                    }
            grips.Data = g;
            grips.StrokeThickness = Math.Max(1.5, width * 0.012);
            Update();
        }
        public bool ShowGrips { set { grips.Visibility = value ? Visibility.Visible : Visibility.Hidden; } }

        void Show(string key, Image target, Rect area, bool keep, Action<Picture> draw, double zoom = 1)
        {
            if (shown.TryGetValue(target, out var old) && old == key) return;
            shown[target] = key;
            if (!cache.TryGetValue(key, out var image))
            {
                image = Picture.Render(area, Unit * PixelScale * zoom, draw);
                if (keep) cache[key] = image;
            }
            target.Source = image;
        }
        /// <summary>Places a part given in canvas units with y up, inside a parent of the given height.</summary>
        void Place(FrameworkElement e, Rect area, double parentHeight)
        {
            double Snap(double v) => Math.Round(v * Unit * PixelScale) / PixelScale;
            double w = Picture.Pixels(area.Width * Unit * PixelScale) / PixelScale, h = Picture.Pixels(area.Height * Unit * PixelScale) / PixelScale;
            double x = Snap(area.X), y = Snap(parentHeight - area.Bottom);
            if (e.Width != w) e.Width = w;
            if (e.Height != h) e.Height = h;
            if (GetLeft(e) != x) SetLeft(e, x);
            if (GetTop(e) != y) SetTop(e, y);
        }

        static Visibility Seen(bool on) => on ? Visibility.Visible : Visibility.Collapsed;

        public void Reset() { cache.Clear(); shown.Clear(); Update(); }

        public void Tick()
        {
            if (!Finished && Elapsed >= Total)
            {
                Finished = true; ElapsedBefore = Total; StartedAt = null;
                SystemSounds.Exclamation.Play();
            }
            if (StartedAt.HasValue || Finished) Update();
        }

        public void Update()
        {
            if (double.IsNaN(Width) || Width <= 0) return;
            double now = Elapsed, t = Finished ? now + DateTime.UtcNow.TimeOfDay.TotalSeconds : now;
            var step = (int)(now / Total * 400);
            var p = Finished ? 1 : step / 400.0;
            var running = StartedAt.HasValue;
            var tall = Scenes.Canvas.Height;

            Place(scene, Scenes.Canvas, tall);
            Show($"scene {Theme} {SandIndex} {step} {Finished} {running}", scene, Scenes.Canvas, false, pic =>
            {
                if (ShowTile) pic.Plain(b => b.Box(0, 0, 140, 210, Rgb(0.1, 0.1, 0.1, 0.06), 18));
                if (Theme == Theme.Hourglass) Scenes.Hourglass(pic, p, Sand.All[SandIndex], running);
                if (Theme == Theme.Christmas) Scenes.Christmas(pic, p);
                if (Theme == Theme.Confetti) NewYear.Confetti(pic, p);
            });

            sky.Visibility = Seen(Theme == Theme.Sunrise);
            if (Theme == Theme.Sunrise)
            {
                var f = NewYear.SkyFrame;
                Place(sky, f, tall);
                if (!(sky.Clip is RectangleGeometry clip) || clip.Rect.Width != sky.Width)
                    sky.Clip = new RectangleGeometry(new Rect(0, 0, sky.Width, sky.Height), 16 * Unit, 16 * Unit);
                void Inside(Image part, Rect area, double x, double y) => Place(part, new Rect(area.X + x - f.X, area.Y + y - f.Y, area.Width, area.Height), f.Height);
                Inside(air, f, 0, 0);
                Show($"air {step} {Finished}", air, f, false, pic => NewYear.Sky(pic, p));
                Inside(rays, NewYear.RayArea, 70, NewYear.SunHeight(p));
                var turn = (int)(t * 0.15 / (Math.PI / 6) * 8) % 8;   // the twelve rays look the same every twelfth of a turn
                Show($"rays {step} {Finished} {turn}", rays, NewYear.RayArea, false, pic => NewYear.Rays(pic, p, turn * Math.PI / 48));
                Inside(sun, NewYear.SunArea, 70, NewYear.SunHeight(p));
                Show($"sun {step} {Finished}", sun, NewYear.SunArea, false, pic => NewYear.Sun(pic, p));
                Inside(sea, NewYear.SeaFrame, 0, 0);
                Show($"sea {step} {Finished}", sea, NewYear.SeaFrame, false, pic => NewYear.Sea(pic, p));
            }

            // Waves for 1.5s every 5s, and nonstop when finished
            var phase = t % 5;
            var waving = Finished || (running && phase < 1.5);
            var swing = waving ? (int)Math.Round(Math.Sin(phase * 4 * Math.PI / 1.5) * 3) : 9;
            // The big sheep hops instead: high when finished
            var hop = waving ? Math.Abs(Math.Sin(phase * 2 * Math.PI / 1.5)) * (Finished ? 7 : 2.5) : 0;
            if (Theme == Theme.RainbowSheep)
            {
                var a = NewYear.SheepArea;
                Place(figure, new Rect(a.X + 6, a.Y + hop, a.Width, a.Height), tall);
                Show($"rainbow sheep {step} {Finished}", figure, a, false, pic => NewYear.RainbowSheep(pic, p));
            }
            else if (Theme == Theme.Sunrise || Theme == Theme.Confetti)
            {
                var a = NewYear.PartySheepArea;
                Place(figure, new Rect(a.X + 114, a.Y + 59, a.Width, a.Height), tall);
                Show($"party sheep {swing}", figure, a, true, pic => NewYear.PartySheep(pic, swing == 9 ? -0.7 : 0.5 + swing / 3.0 * 0.4));
            }
            else
            {
                var who = Theme == Theme.Christmas ? "santa" : Pet;
                var a = Pets.Area;
                Place(figure, new Rect(a.X + 110, a.Y + 37, a.Width, a.Height), tall);
                Show($"{who} {swing}", figure, a, true, pic => pic.Shadowed(b => Pets.Draw(b, who, swing == 9 ? -0.9 : 0.75 + swing / 3.0 * 0.4)));
            }

            var small = new Rect(0, 0, 4, 4);
            for (var i = 0; i < flakes.Length; i++)
            {
                var seen = false;
                if (Theme == Theme.Christmas)
                {
                    seen = true;
                    double size = 7 + i % 3 * 2, fall = (t * (9 + i % 4 * 2) + i * 47) % 164, x = i * 53 % 128 + 4 + Math.Sin(t * 0.8 + i) * 4;
                    Place(flakes[i], new Rect(x, 200 - fall, size, size), tall);
                    Show($"flake {size}", flakes[i], new Rect(0, 0, 11, 11), true, pic => pic.Shadowed(b => b.Oval(2.5, 2.5, 6, 6, White()), Rgb(0.25, 0.40, 0.65), 0.8), size / 11);
                }
                else if (Theme == Theme.Confetti)   // pieces falling through the neck
                {
                    var y = 104 + (t * 50 + i * 11) % 66;
                    seen = i < 6 && running && y <= NewYear.ConfettiTop(p) - 2;
                    if (seen)
                    {
                        var c = i % 5;
                        Place(flakes[i], new Rect(60 + Math.Sin(i * 2 + t * 3) * 1.5, 206 - y, 4, 4), tall);
                        Show($"piece {c}", flakes[i], small, true, pic => pic.Plain(b => b.Box(0, 0, 4, 4, NewYear.Party[c])));
                    }
                }
                else if (Theme == Theme.RainbowSheep)   // bubbles rising beside and below the face
                {
                    var beside = i % 2 == 0;
                    double low = beside ? 56 : 50, high = beside ? 116 : 76, x = (beside ? BesideFace : BelowFace)[i / 2];
                    var y = low + (t * (6 + i % 3 * 2) + i * 27) % (high - low);
                    seen = y <= 33 + 115 * p;
                    if (seen)
                    {
                        Place(flakes[i], new Rect(x + 4, y + hop, 4, 4), tall);
                        Show("bubble", flakes[i], small, true, pic => pic.Plain(b => b.Oval(0.2, 0.2, 3.6, 3.6, White(0.8))));
                    }
                }
                flakes[i].Visibility = Seen(seen);
            }

            // Fireworks grow and fade when a New Year theme finishes
            for (var i = 0; i < fireworks.Length; i++)
            {
                var on = Finished && Theme >= Theme.Sunrise;
                fireworks[i].Visibility = Seen(on);
                if (!on) continue;
                const int frames = 16;
                var frame = (int)((t * 0.45 + i * 0.23) % 1 * frames);
                double k = (frame + 0.5) / frames, zoom = NewYear.Bursts[i].r / 18 * (1 - Math.Pow(1 - k, 3)), r = 20 * zoom;
                var color = NewYear.Party[i];
                Place(fireworks[i], new Rect(NewYear.Bursts[i].x - r, NewYear.Bursts[i].y - r, 2 * r, 2 * r), tall);
                fireworks[i].Opacity = k < 0.7 ? 1 : (1 - k) / 0.3;
                Show($"burst {i} {frame}", fireworks[i], NewYear.BurstArea, true, pic => NewYear.Burst(pic, color), zoom);
            }

            var left = (int)Math.Ceiling(Total - now);
            var text = $"{left / 60:00}:{left % 60:00}";
            if (Finished)
                text = Theme == Theme.Hourglass ? "Done!" : Theme == Theme.Christmas ? "Merry Christmas!" : "Happy New Year!";
            else if (!running) text = "II " + text;
            var band = new Rect(0, 0, 140, 34);
            Place(clock, new Rect(0, 2, 140, 34), tall);
            Show($"clock {text}", clock, band, false, pic => pic.Text(text, 20, 132));
        }

        public void Toggle()
        {
            if (Finished) { Restart(); return; }
            if (StartedAt.HasValue) { ElapsedBefore = Elapsed; StartedAt = null; } else StartedAt = DateTime.UtcNow;
            Update();
        }
        public void Restart() { ElapsedBefore = 0; StartedAt = DateTime.UtcNow; Finished = false; Update(); }
        public void Start(int minutes) { Total = minutes * 60; Restart(); }

        public const int MaxMinutes = 600;
        /// <summary>Reads whole minutes ("45") or hours and minutes ("1:30").</summary>
        public static int? ParseMinutes(string text)
        {
            var parts = text.Trim().Split(':');
            var numbers = new List<int>();
            foreach (var part in parts)
            {
                if (part.Length == 0 || part.Length > 4 || !part.All(c => c >= '0' && c <= '9')) return null;
                numbers.Add(int.Parse(part));
            }
            if (numbers.Count > 2 || (numbers.Count == 2 && numbers[1] > 59)) return null;
            var m = numbers.Count == 1 ? numbers[0] : numbers[0] * 60 + numbers[1];
            return m >= 1 && m <= MaxMinutes ? m : (int?)null;
        }
    }
}
