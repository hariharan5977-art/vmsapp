using System;
using System.Drawing;
using System.IO;

class Program
{
    static void Main()
    {
        string inputPath = @"d:\project - Copy\VmsDesktopSolution\Vms.Desktop\Resources\app_icon.png";
        string outputPath = @"d:\project - Copy\VmsDesktopSolution\Vms.Desktop\Resources\app_icon.ico";

        if (!File.Exists(inputPath)) { Console.WriteLine("Input not found"); return; }

        using (Bitmap bitmap = new Bitmap(inputPath))
        {
            using (Bitmap scaled = new Bitmap(bitmap, new Size(256, 256)))
            {
                IntPtr hIcon = scaled.GetHicon();
                using (Icon icon = Icon.FromHandle(hIcon))
                {
                    using (FileStream fs = new FileStream(outputPath, FileMode.Create))
                    {
                        // Note: Standard Icon.Save only saves one icon. 
                        // For a better installer, a multi-size icon is preferred, but this will work for now.
                        icon.Save(fs);
                    }
                }
            }
        }
        Console.WriteLine("Icon created successfully at " + outputPath);
    }
}
