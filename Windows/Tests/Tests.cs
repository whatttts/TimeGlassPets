// Runs the real app on Windows: draws every look, drags it with the mouse, uses its menu, and measures CPU.
// Tests.exe <path to TimeGlassPets.exe> <output folder>
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using D = System.Drawing;

namespace TimeGlassPets
{
    static class Tests
    {
        [StructLayout(LayoutKind.Sequential)] struct Rc { public int L, T, R, B; public int W => R - L; public int H => B - T; public override string ToString() => $"({L},{T}) {W}x{H}"; }
        delegate bool EnumProc(IntPtr h, IntPtr l);
        [DllImport("user32.dll")] static extern bool EnumWindows(EnumProc f, IntPtr l);
        [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
        [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
        [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Rc r);
        [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
        [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);
        [DllImport("user32.dll")] static extern void mouse_event(uint f, int x, int y, int d, IntPtr e);

        [DllImport("ntdll.dll")] static extern int NtSuspendProcess(IntPtr p);
        [DllImport("ntdll.dll")] static extern int NtResumeProcess(IntPtr p);

        const string Key = @"Software\TimeGlassPets";
        static int failed;
        static string exe, output;
        static void Check(string name, bool ok) { Console.WriteLine((ok ? "ok    " : "FAIL  ") + name); if (!ok) failed++; }
        static void Set(params (string, object)[] values)
        {
            Registry.CurrentUser.DeleteSubKeyTree(Key, false);
            using (var k = Registry.CurrentUser.CreateSubKey(Key)) foreach (var (n, v) in values) k.SetValue(n, v.ToString());
        }
        static string Get(string n) { using (var k = Registry.CurrentUser.OpenSubKey(Key)) return k?.GetValue(n)?.ToString(); }

        static (Process, IntPtr) Launch()
        {
            var p = Process.Start(exe);
            for (var i = 0; i < 100; i++)
            {
                Thread.Sleep(100);
                var found = IntPtr.Zero;
                EnumWindows((h, l) =>
                {
                    GetWindowThreadProcessId(h, out var pid);
                    var s = new StringBuilder(100); GetWindowText(h, s, 100);
                    if (pid == p.Id && IsWindowVisible(h) && s.ToString() == "TimeGlassPets") found = h;
                    return true;
                }, IntPtr.Zero);
                if (found != IntPtr.Zero) { Thread.Sleep(700); return (p, found); }
                if (p.HasExited) throw new Exception("the app exited with code " + p.ExitCode);
            }
            throw new Exception("no window");
        }
        static void Stop(Process p) { if (!p.HasExited) p.Kill(); p.WaitForExit(); }
        static Rc Frame(IntPtr h) { GetWindowRect(h, out var r); return r; }
        /// <summary>Drags; if an app is given, it hangs from before the press until most of the way.</summary>
        static void Drag(int x, int y, int dx, int dy, Process hang = null)
        {
            SetCursorPos(x, y); Thread.Sleep(150);
            if (hang != null) NtSuspendProcess(hang.Handle);
            mouse_event(2, 0, 0, 0, IntPtr.Zero); Thread.Sleep(150);
            for (var i = 1; i <= 15; i++) { if (i == 12 && hang != null) { NtResumeProcess(hang.Handle); Thread.Sleep(300); } SetCursorPos(x + dx * i / 15, y + dy * i / 15); Thread.Sleep(20); }
            Thread.Sleep(150);
            mouse_event(4, 0, 0, 0, IntPtr.Zero); Thread.Sleep(400);
        }
        static void Click(uint down, uint up) { mouse_event(down, 0, 0, 0, IntPtr.Zero); Thread.Sleep(30); mouse_event(up, 0, 0, 0, IntPtr.Zero); }
        static D.Bitmap Grab(Rc r)
        {
            var b = new D.Bitmap(r.W, r.H);
            using (var g = D.Graphics.FromImage(b)) g.CopyFromScreen(r.L, r.T, 0, 0, b.Size);
            return b;
        }
        static bool Same(D.Bitmap a, D.Bitmap b)
        {
            for (var y = 0; y < a.Height; y++) for (var x = 0; x < a.Width; x++) if (a.GetPixel(x, y) != b.GetPixel(x, y)) return false;
            return true;
        }
        static AutomationElement Find(int pid, ControlType type, string name)
        {
            var c = new AndCondition(new PropertyCondition(AutomationElement.ProcessIdProperty, pid), new PropertyCondition(AutomationElement.ControlTypeProperty, type),
                name == null ? System.Windows.Automation.Condition.TrueCondition : (System.Windows.Automation.Condition)new PropertyCondition(AutomationElement.NameProperty, name));
            for (var i = 0; i < 30; i++)
            {
                foreach (AutomationElement top in AutomationElement.RootElement.FindAll(TreeScope.Children, new PropertyCondition(AutomationElement.ProcessIdProperty, pid)))
                {
                    var e = top.FindFirst(TreeScope.Subtree, c);
                    if (e != null) return e;
                }
                Thread.Sleep(100);
            }
            throw new Exception("not found: " + (name ?? type.ProgrammaticName));
        }
        static void Invoke(AutomationElement e) => ((InvokePattern)e.GetCurrentPattern(InvokePattern.Pattern)).Invoke();
        static void Menu(IntPtr h) { var r = Frame(h); SetCursorPos(r.L + r.W / 2, r.T + r.H / 2); Thread.Sleep(150); Click(8, 16); Thread.Sleep(700); }

        static void Save(string name, int w, int h, Action<DrawingContext> draw)
        {
            var v = new DrawingVisual();
            using (var dc = v.RenderOpen())
            {
                dc.DrawRectangle(new LinearGradientBrush(Colors2.Rgb(0.45, 0.40, 0.78), Colors2.Rgb(0.98, 0.72, 0.80), new Point(0, 1), new Point(1, 0)), null, new Rect(0, 0, w, h));
                draw(dc);
            }
            var b = new RenderTargetBitmap(w, h, 96, 96, PixelFormats.Pbgra32); b.Render(v);
            var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(b));
            using (var f = File.Create(Path.Combine(output, name))) e.Save(f);
        }
        static BitmapSource Look(Theme theme, double seconds, string pet = "dog", int sand = 0, double width = 420)
        {
            var v = new TimerView { Theme = theme, Pet = pet, SandIndex = sand, ShowTile = false, ElapsedBefore = seconds };
            if (seconds >= 3600) { v.Finished = true; v.StartedAt = null; }
            v.SetWidth(width);
            v.Measure(new Size(v.Width, v.Height)); v.Arrange(new Rect(0, 0, v.Width, v.Height)); v.UpdateLayout();
            var b = new RenderTargetBitmap((int)v.Width, (int)v.Height, 96, 96, PixelFormats.Pbgra32); b.Render(v);
            return b;
        }

        [STAThread]
        static int Main(string[] args)
        {
            exe = Path.GetFullPath(args[0]); output = Path.GetFullPath(args[1]); Directory.CreateDirectory(output);
            try
            {
                // "look" and "speed" can run at the same time on two computers
                if (args[2] == "look") { Pictures(); Parsing(); Mouse(); Dialog(); }
                else { Cpu(); Finish(); }
            }
            catch (Exception e) { Console.WriteLine(e); failed++; }
            foreach (var p in Process.GetProcessesByName("TimeGlassPets")) p.Kill();
            Console.WriteLine(failed == 0 ? "ALL OK" : failed + " FAILED");
            return failed;
        }

        static void Pictures()
        {
            Save("themes.png", 1500, 1426, dc =>
            {
                for (var row = 0; row < 5; row++)
                {
                    var i = 0;
                    foreach (var s in new[] { 2.0, 902, 1802, 2702, 3600 }) dc.DrawImage(Look((Theme)row, s), new Rect(60 + 290 * i++, 8 + 283 * row, 187, 280));
                }
            });
            Save("animals.png", 1260, 580, dc =>
            {
                var all = Pets.All;
                for (var i = 0; i < all.Length; i++) dc.DrawImage(Look(Theme.Hourglass, 1500.3, all[i].id, i % Sand.All.Length), new Rect(i % 7 * 180 + (i < 7 ? 0 : 90), i < 7 ? 10 : 300, 180, 270));
            });
        }

        static void Parsing()
        {
            var cases = new Dictionary<string, int?> { ["45"] = 45, [" 7 "] = 7, ["1:30"] = 90, ["0:20"] = 20, ["10:00"] = 600, ["600"] = 600, ["0"] = null, ["601"] = null, ["-5"] = null, [""] = null, ["abc"] = null, ["1:75"] = null, ["1:"] = null, [":30"] = null, ["1:2:3"] = null, ["99999999999999"] = null, ["0:0"] = null };
            var bad = cases.Where(c => TimerView.ParseMinutes(c.Key) != c.Value).Select(c => c.Key).ToList();
            Check($"reads typed times ({cases.Count} cases) {string.Join(",", bad)}", bad.Count == 0);
        }

        static void Mouse()
        {
            Set();
            var (p, h) = Launch();
            Rc a = Frame(h);
            Check($"starts at 84x126: {a}", a.W == 84 && a.H == 126);
            Check("always on top", (GetWindowLong(h, -20) & 8) != 0);
            var again = Process.Start(exe);
            Check("a second copy closes itself", again.WaitForExit(8000) && !p.HasExited);

            Drag(a.L + 42, a.T + 60, -300, 200);
            Rc b = Frame(h);
            Check($"drag moves it: {b}", Math.Abs(b.L - (a.L - 300)) <= 2 && Math.Abs(b.T - (a.T + 200)) <= 2 && b.W == a.W);
            Drag(b.L + 5, b.B - 5, -60, 90);
            Rc c = Frame(h);
            Check($"corner drag grows it, opposite corner stays: {c}", c.W == 144 && c.H == 216 && c.R == b.R && c.T == b.T);
            Drag(c.R - 5, c.T + 5, -900, 500);
            Rc d = Frame(h);
            Check($"smallest size: {d}", d.W == 56 && d.H == 84 && d.L == c.L && d.B == c.B);
            Drag(d.R - 5, d.T + 5, 60, -90, p);
            Rc e = Frame(h);
            Check($"grows back in full, even if the app hangs at the press: {e}", e.W == 116 && e.H == 174);
            Check("place and size are saved", Get("width") == "116" && Get("left") == e.L.ToString() && Get("top") == e.T.ToString());

            SetCursorPos(e.L + e.W / 2, e.T + e.H / 2); Thread.Sleep(600);
            Click(2, 4); Thread.Sleep(60); Click(2, 4); Thread.Sleep(700);
            var one = Grab(e); Thread.Sleep(2200); var two = Grab(e);
            Check("double-click pauses", Same(one, two));
            Thread.Sleep(600);
            Click(2, 4); Thread.Sleep(60); Click(2, 4); Thread.Sleep(700);
            one = Grab(e); Thread.Sleep(2200); two = Grab(e);
            Check("double-click resumes", !Same(one, two));

            Menu(h);
            Grab(new Rc { L = Math.Max(0, e.L - 200), T = Math.Max(0, e.T - 100), R = Math.Max(0, e.L - 200) + 700, B = Math.Max(0, e.T - 100) + 560 }).Save(Path.Combine(output, "menu.png"));
            Stop(p);
            (p, h) = Launch();
            Check($"comes back in the same place: {Frame(h)}", Frame(h).ToString() == e.ToString());
            Stop(p);
            foreach (var theme in new[] { 0, 1, 2, 3, 4 })
            {
                Set(("theme", theme), ("width", 210), ("left", 300), ("top", 200));
                (p, h) = Launch(); SetCursorPos(400, 300); Thread.Sleep(500);
                var f = Frame(h);
                Grab(new Rc { L = f.L - 40, T = f.T - 40, R = f.R + 40, B = f.B + 40 }).Save(Path.Combine(output, $"desktop-{theme}.png"));
                Stop(p);
            }
            Set(("left", 90000), ("top", 90000));
            (p, h) = Launch();
            Check($"returns to the screen if the old place is gone: {Frame(h)}", Frame(h).L < 20000);
            Stop(p);
        }

        static void Dialog()
        {
            Set(("left", 300), ("top", 200));
            var (p, h) = Launch();
            Menu(h);
            Invoke(Find(p.Id, ControlType.MenuItem, "Custom…"));
            var edit = (ValuePattern)Find(p.Id, ControlType.Edit, null).GetCurrentPattern(ValuePattern.Pattern);
            Check("dialog starts with the current time", edit.Current.Value == "60");
            Grab(new Rc { L = 200, T = 100, R = 1000, B = 700 }).Save(Path.Combine(output, "dialog.png"));
            edit.SetValue("abc"); Invoke(Find(p.Id, ControlType.Button, "Start")); Thread.Sleep(400);
            edit.SetValue("1:10"); Invoke(Find(p.Id, ControlType.Button, "Start")); Thread.Sleep(400);
            Check("a typed time is used after a bad one is refused", Get("minutes") == "70");
            Menu(h);
            ((ExpandCollapsePattern)Find(p.Id, ControlType.MenuItem, "Theme").GetCurrentPattern(ExpandCollapsePattern.Pattern)).Expand();
            Invoke(Find(p.Id, ControlType.MenuItem, "New Year Confetti")); Thread.Sleep(400);
            Check("a theme is picked from the menu", Get("theme") == "3");
            Menu(h);
            Check("the menu shows the typed time", Find(p.Id, ControlType.MenuItem, "Custom… (70 min)") != null);
            Invoke(Find(p.Id, ControlType.MenuItem, "Quit"));
            Check("Quit closes it", p.WaitForExit(5000));
            if (!p.HasExited) Stop(p);
        }

        static void Cpu()
        {
            SetCursorPos(5, 5);
            foreach (var width in new[] { 84, 420 })
                foreach (var theme in new[] { 0, 1, 2, 3, 4 })
                {
                    Set(("theme", theme), ("width", width), ("left", 300), ("top", 60), ("minutes", 15));
                    var (p, h) = Launch();
                    Thread.Sleep(3500);
                    Measure(p, $"{(Theme)theme} at {width}");
                    Stop(p);
                }
        }
        static void Measure(Process p, string name)
        {
            p.Refresh(); var t0 = p.TotalProcessorTime; var w = Stopwatch.StartNew();
            Thread.Sleep(12000);
            p.Refresh(); var cpu = (p.TotalProcessorTime - t0).TotalMilliseconds / w.ElapsedMilliseconds * 100;
            Console.WriteLine($"cpu   {name}: {cpu:0.00}% of one core, {cpu / Environment.ProcessorCount:0.00}% as Task Manager shows it, {p.WorkingSet64 >> 20} MB");
            Check($"{name} stays under 2%", cpu / Environment.ProcessorCount < 2);
        }

        /// <summary>Lets a real minute run out, then looks at each New Year theme's ending.</summary>
        static void Finish()
        {
            Set(("theme", 4), ("width", 420), ("left", 300), ("top", 60), ("minutes", 1));
            var (p, h) = Launch(); var f = Frame(h);
            Thread.Sleep(63000);
            Grab(f).Save(Path.Combine(output, "finished-4.png"));
            Measure(p, "RainbowSheep at 420, finished");
            foreach (var (theme, name) in new[] { (2, "New Year Sunrise"), (3, "New Year Confetti") })
            {
                Menu(h);
                ((ExpandCollapsePattern)Find(p.Id, ControlType.MenuItem, "Theme").GetCurrentPattern(ExpandCollapsePattern.Pattern)).Expand();
                Invoke(Find(p.Id, ControlType.MenuItem, name)); SetCursorPos(5, 5); Thread.Sleep(900);
                Grab(f).Save(Path.Combine(output, $"finished-{theme}.png"));
                Measure(p, $"{(Theme)theme} at 420, finished");
            }
            Stop(p);
        }
    }
}
