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
using static TimeGlassPets.Lang;

namespace TimeGlassPets
{
    enum Theme { Hourglass, Christmas, NewYear }

    /// <summary>
    /// Each part is an image. Parts are only redrawn when they change; moving things (snow, cranes,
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

        readonly Image scene = Part(), sea = Part(), figure = Part(), clock = Part();
        readonly Canvas sky = new Canvas();
        readonly Image[] cranes = { Part(), Part() };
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
            sky.Children.Add(sea);
            foreach (var c in cranes) sky.Children.Add(c);
            Children.Add(scene); Children.Add(sky); Children.Add(figure);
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
            });

            sky.Visibility = Theme == Theme.NewYear ? Visibility.Visible : Visibility.Collapsed;
            if (Theme == Theme.NewYear)
            {
                var f = Scenes.SeaFrame;
                Place(sky, f, tall);
                if (!(sky.Clip is RectangleGeometry clip) || clip.Rect.Width != sky.Width)
                    sky.Clip = new RectangleGeometry(new Rect(0, 0, sky.Width, sky.Height), 16 * Unit, 16 * Unit);
                Place(sea, new Rect(0, 0, f.Width, f.Height), f.Height);
                Show($"sea {step} {Finished}", sea, f, false, pic => Scenes.Sea(pic, p));
                for (var i = 0; i < cranes.Length; i++)
                {
                    var size = i == 0 ? 0.95 : 0.6;
                    var a = Pets.CraneArea;
                    var x = (t * 11 + (i == 0 ? 70 : 28)) % 210 - 45;
                    var y = (i == 0 ? 112 : 132) + Math.Sin(t * 0.7 + i) * 4;
                    Place(cranes[i], new Rect(x + a.X * size, y + a.Y * size, a.Width * size, a.Height * size), f.Height);
                    var flap = (int)Math.Round(Math.Sin(t * 3.4 + i) * 4);
                    Show($"crane {i} {flap}", cranes[i], a, true, pic => pic.Shadowed(b => Pets.DrawCrane(b, flap / 4.0 * 0.85 + 0.1), 0.35), size);
                }
            }

            figure.Visibility = Theme == Theme.NewYear ? Visibility.Collapsed : Visibility.Visible;
            if (Theme != Theme.NewYear)
            {
                // Waves for 1.5s every 5s, and nonstop when finished
                var phase = t % 5;
                var waving = Finished || (running && phase < 1.5);
                var swing = waving ? (int)Math.Round(Math.Sin(phase * 4 * Math.PI / 1.5) * 3) : 9;
                var who = Theme == Theme.Christmas ? "santa" : Pet;
                var a = Pets.Area;
                Place(figure, new Rect(a.X + 110, a.Y + 37, a.Width, a.Height), tall);
                Show($"{who} {swing}", figure, a, true, pic => pic.Shadowed(b => Pets.Draw(b, who, swing == 9 ? -0.9 : 0.75 + swing / 3.0 * 0.4)));
            }

            for (var i = 0; i < flakes.Length; i++)
            {
                flakes[i].Visibility = Theme == Theme.Christmas ? Visibility.Visible : Visibility.Collapsed;
                if (Theme != Theme.Christmas) continue;
                double size = 7 + i % 3 * 2, fall = (t * (9 + i % 4 * 2) + i * 47) % 164, x = i * 53 % 128 + 4 + Math.Sin(t * 0.8 + i) * 4;
                Place(flakes[i], new Rect(x, 200 - fall, size, size), tall);
                Show($"flake {size}", flakes[i], new Rect(0, 0, 11, 11), true, pic => pic.Shadowed(b => b.Oval(2.5, 2.5, 6, 6, White()), Rgb(0.25, 0.40, 0.65), 0.8), size / 11);
            }

            var left = (int)Math.Ceiling(Total - now);
            var text = $"{left / 60:00}:{left % 60:00}";
            if (Finished)
                text = Theme == Theme.Hourglass ? L("Done!", "완료!") : Theme == Theme.Christmas ? L("Merry Christmas!", "메리 크리스마스!") : L("Happy New Year!", "새해 복 많이!");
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
