using System;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using static TimeGlassPets.Lang;

namespace TimeGlassPets
{
    /// <summary>Settings live in HKEY_CURRENT_USER\Software\TimeGlassPets.</summary>
    static class Settings
    {
        const string Key = @"Software\TimeGlassPets";
        public static string Get(string name) { using (var k = Registry.CurrentUser.OpenSubKey(Key)) return k?.GetValue(name)?.ToString(); }
        public static int? GetInt(string name) => int.TryParse(Get(name), out var v) ? v : (int?)null;
        public static void Set(string name, object value) { using (var k = Registry.CurrentUser.CreateSubKey(Key)) k?.SetValue(name, value.ToString()); }
    }

    sealed class WidgetWindow : Window
    {
        [StructLayout(LayoutKind.Sequential)] struct Pt { public int X, Y; }
        [StructLayout(LayoutKind.Sequential)] struct Rc { public int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)] struct MonitorInfo { public int Size; public Rc Monitor, Work; public int Flags; }
        [DllImport("user32.dll")] static extern bool GetCursorPos(out Pt p);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Rc r);
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr after, int x, int y, int w, int hh, uint flags);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(Pt p, uint flags);
        [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr h, uint flags);
        [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr m, ref MonitorInfo i);
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
        const uint NoActivateNoZ = 0x0010 | 0x0004;

        public const double MinWide = 56, MaxWide = 420, Ratio = 1.5;
        static readonly int[] Presets = { 15, 30, 60, 90, 120 };
        readonly TimerView view = new TimerView();
        readonly DispatcherTimer timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(125) };
        IntPtr handle;
        (Rc frame, Pt mouse, int x, int y)? drag;

        double Dpi => PresentationSource.FromVisual(this)?.CompositionTarget?.TransformToDevice.M11 ?? 1;

        public WidgetWindow()
        {
            Title = "TimeGlassPets";
            WindowStyle = WindowStyle.None; ResizeMode = ResizeMode.NoResize; AllowsTransparency = true;
            Background = Brushes.Transparent; Opacity = 0.85;
            Topmost = true; ShowInTaskbar = false; ShowActivated = false; UseLayoutRounding = false;
            WindowStartupLocation = WindowStartupLocation.Manual;

            var theme = Settings.GetInt("theme") ?? 0;
            view.Theme = theme >= 0 && theme <= 2 ? (Theme)theme : Theme.Hourglass;
            view.SandIndex = Math.Min(Sand.All.Length - 1, Math.Max(0, Settings.GetInt("sand") ?? 0));
            var pet = Settings.Get("pet");
            if (Pets.All.Any(a => a.id == pet)) view.Pet = pet;
            var minutes = Settings.GetInt("minutes") ?? 60;
            if (minutes >= 1 && minutes <= TimerView.MaxMinutes) view.Total = minutes * 60;

            Width = Clamp(Settings.GetInt("width") ?? 84); Height = Math.Round(Width * Ratio);
            var work = SystemParameters.WorkArea;
            Left = work.Right - Width - 16; Top = work.Top + 16;
            Content = view;
            SizeChanged += (s, e) =>
            {
                view.SetWidth(ActualWidth);
                timer.Interval = TimeSpan.FromMilliseconds(ActualWidth > 210 ? 200 : 125);   // big sizes cost more to draw
            };
            MouseEnter += (s, e) => view.ShowGrips = true;
            MouseLeave += (s, e) => { if (drag == null) view.ShowGrips = false; };
            timer.Tick += (s, e) => view.Tick();
        }

        static double Clamp(double w) => Math.Round(Math.Min(MaxWide, Math.Max(MinWide, w)));

        protected override void OnSourceInitialized(EventArgs e)
        {
            base.OnSourceInitialized(e);
            handle = new WindowInteropHelper(this).Handle;
            SetWindowLong(handle, -20, GetWindowLong(handle, -20) | 0x80);   // tool window: stays out of Alt+Tab
            // Go back to the last position (in screen pixels), if it is still on a screen
            int? x = Settings.GetInt("left"), y = Settings.GetInt("top");
            if (x.HasValue && y.HasValue)
            {
                var center = new Pt { X = x.Value + (int)(Width * Dpi / 2), Y = y.Value + (int)(Height * Dpi / 2) };
                if (MonitorFromPoint(center, 0) != IntPtr.Zero) SetWindowPos(handle, IntPtr.Zero, x.Value, y.Value, 0, 0, NoActivateNoZ | 0x0001);
            }
            view.PixelScale = Dpi;
            view.SetWidth(Width);
            timer.Start();
        }
        protected override void OnDpiChanged(DpiScale oldDpi, DpiScale newDpi)
        {
            base.OnDpiChanged(oldDpi, newDpi);
            view.PixelScale = newDpi.DpiScaleX;
            view.Reset();
        }

        void SavePlace()
        {
            GetWindowRect(handle, out var r);
            Settings.Set("left", r.Left); Settings.Set("top", r.Top); Settings.Set("width", (int)Math.Round(ActualWidth));
        }

        /// <summary>Which corner a point is on (-1 or 1 on each axis; y grows downward), or null.</summary>
        (int x, int y)? CornerAt(Point p)
        {
            var reach = Math.Min(24, Math.Max(14, ActualWidth * 0.14));
            int x = p.X < reach ? -1 : p.X > ActualWidth - reach ? 1 : 0, y = p.Y < reach ? -1 : p.Y > ActualHeight - reach ? 1 : 0;
            return x != 0 && y != 0 ? (x, y) : ((int, int)?)null;
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
            if (e.ClickCount == 2) { view.Toggle(); return; }
            if (CornerAt(e.GetPosition(this)) is (int x, int y))
            {
                GetWindowRect(handle, out var r); GetCursorPos(out var m);
                if (CaptureMouse()) drag = (r, m, x, y);
            }
            else if (e.ButtonState == MouseButtonState.Pressed) { DragMove(); SavePlace(); }
        }
        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (drag == null)
            {
                var c = CornerAt(e.GetPosition(this));
                Cursor = c == null ? null : c.Value.x == c.Value.y ? Cursors.SizeNWSE : Cursors.SizeNESW;
                return;
            }
            var d = drag.Value;
            GetCursorPos(out var m);
            // Keeps the shape, and the opposite corner in place
            double scale = Dpi, grow = ((m.X - d.mouse.X) * d.x + (m.Y - d.mouse.Y) * d.y * Ratio) / (1 + Ratio * Ratio);
            var wide = Clamp((d.frame.Right - d.frame.Left + grow) / scale);
            int w = (int)Math.Round(wide * scale), h = (int)Math.Round(wide * Ratio * scale);
            SetWindowPos(handle, IntPtr.Zero, d.x > 0 ? d.frame.Left : d.frame.Right - w, d.y > 0 ? d.frame.Top : d.frame.Bottom - h, w, h, NoActivateNoZ);
        }
        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e) { base.OnMouseLeftButtonUp(e); ReleaseMouseCapture(); }
        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            base.OnLostMouseCapture(e);
            if (drag == null) return;
            drag = null;
            SavePlace(); view.Reset();
            view.ShowGrips = IsMouseOver;
        }

        /// <summary>Resizes around the center, staying on the screen.</summary>
        void Resize(double wide)
        {
            GetWindowRect(handle, out var r);
            var info = new MonitorInfo { Size = Marshal.SizeOf(typeof(MonitorInfo)) };
            GetMonitorInfo(MonitorFromWindow(handle, 2), ref info);
            int w = (int)Math.Round(wide * Dpi), h = (int)Math.Round(wide * Ratio * Dpi);
            var x = Math.Max(info.Work.Left, Math.Min((r.Left + r.Right - w) / 2, info.Work.Right - w));
            var y = Math.Max(info.Work.Top, Math.Min((r.Top + r.Bottom - h) / 2, info.Work.Bottom - h));
            SetWindowPos(handle, IntPtr.Zero, x, y, w, h, NoActivateNoZ);
            UpdateLayout();
            SavePlace(); view.Reset();
        }

        void Start(int minutes) { Settings.Set("minutes", minutes); view.Start(minutes); }

        protected override void OnMouseRightButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseRightButtonUp(e);
            var m = new ContextMenu();
            void Add(ItemsControl menu, string title, Action action, bool on = false)
            {
                var i = new MenuItem { Header = title, IsChecked = on };
                i.Click += (s, a) => { a.Handled = true; action(); };
                menu.Items.Add(i);
            }
            MenuItem Sub(string title) { var i = new MenuItem { Header = title }; m.Items.Add(i); return i; }

            Add(m, view.StartedAt.HasValue ? L("Pause", "일시정지") : L("Start", "시작"), view.Toggle);
            Add(m, L("Restart", "다시 시작"), view.Restart);
            m.Items.Add(new Separator());
            var now = (int)view.Total / 60;
            foreach (var (t, name) in new[] { (15, L("15 minutes", "15분")), (30, L("30 minutes", "30분")), (60, L("1 hour", "1시간")), (90, L("1 hour 30 minutes", "1시간 30분")), (120, L("2 hours", "2시간")) })
                Add(m, name, () => Start(t), now == t);
            var custom = !Presets.Contains(now);
            Add(m, L("Custom…", "직접 입력…") + (custom ? L($" ({now} min)", $" ({now}분)") : ""), AskMinutes, custom);
            m.Items.Add(new Separator());
            var themes = Sub(L("Theme", "테마"));
            foreach (var (t, name) in new[] { (Theme.Hourglass, L("Hourglass", "모래시계")), (Theme.Christmas, L("Christmas", "크리스마스")), (Theme.NewYear, L("New Year", "새해")) })
                Add(themes, name, () => { view.Theme = t; Settings.Set("theme", (int)t); view.Reset(); }, view.Theme == t);
            var sizes = Sub(L("Size", "크기"));
            foreach (var (w, name) in new[] { (60, L("Small", "작게")), (84, L("Medium", "보통")), (126, L("Large", "크게")), (210, L("Extra large", "아주 크게")) })
                Add(sizes, name, () => Resize(w), (int)Math.Round(ActualWidth) == w);
            if (view.Theme == Theme.Hourglass)
            {
                var sands = Sub(L("Sand color", "모래 색"));
                for (var i = 0; i < Sand.All.Length; i++) { var n = i; Add(sands, Sand.All[i].Name, () => { view.SandIndex = n; Settings.Set("sand", n); view.Reset(); }, n == view.SandIndex); }
                var pets = Sub(L("Animal", "동물"));
                foreach (var (id, name) in Pets.All) Add(pets, name, () => { view.Pet = id; Settings.Set("pet", id); view.Reset(); }, id == view.Pet);
            }
            m.Items.Add(new Separator());
            Add(m, L("Quit", "종료"), Close);
            m.Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint;
            m.PlacementTarget = this;
            m.IsOpen = true;
        }

        void AskMinutes()
        {
            var box = new TextBox { Text = ((int)view.Total / 60).ToString(), Margin = new Thickness(0, 10, 0, 14), Padding = new Thickness(4) };
            var ok = new Button { Content = L("Start", "시작"), IsDefault = true, MinWidth = 80, Padding = new Thickness(8, 4, 8, 4) };
            var cancel = new Button { Content = L("Cancel", "취소"), IsCancel = true, MinWidth = 80, Padding = new Thickness(8, 4, 8, 4), Margin = new Thickness(8, 0, 0, 0) };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Children = { ok, cancel } };
            var note = new TextBlock { TextWrapping = TextWrapping.Wrap, Text = L("Enter minutes from 1 to 600, like 45, or hours and minutes, like 1:30.", "1~600분 사이로 입력하세요. 45처럼 분으로, 또는 1:30처럼 시간:분으로 적을 수 있습니다.") };
            var dialog = new Window
            {
                Title = L("How long?", "몇 분으로 할까요?"), SizeToContent = SizeToContent.Height, Width = 320, ResizeMode = ResizeMode.NoResize,
                WindowStartupLocation = WindowStartupLocation.CenterScreen, Topmost = true, ShowInTaskbar = false,
                Content = new StackPanel { Margin = new Thickness(16), Children = { note, box, buttons } },
            };
            ok.Click += (s, e) =>
            {
                if (TimerView.ParseMinutes(box.Text) is int m) { Start(m); dialog.DialogResult = true; }
                else { SystemSounds.Beep.Play(); box.Focus(); box.SelectAll(); }
            };
            dialog.Loaded += (s, e) => { dialog.Activate(); box.Focus(); box.SelectAll(); };
            dialog.ShowDialog();
        }
    }
}
