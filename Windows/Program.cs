using System;
using System.Threading;
using System.Windows;

namespace TimeGlassPets
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            using (var only = new Mutex(true, "TimeGlassPets.whatttts", out var first))
            {
                if (!first) return;   // already on the screen
                new Application().Run(new WidgetWindow());
                GC.KeepAlive(only);
            }
        }
    }
}
