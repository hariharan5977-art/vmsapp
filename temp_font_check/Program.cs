// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");
using System; using System.Drawing.Text; class Program { static void Main() { var fonts = new PrivateFontCollection(); fonts.AddFontFile(@"d:\project - Copy\VmsDesktopSolution\Vms.Desktop\Resources\Fonts\EurostileExtendedBlack.ttf"); Console.WriteLine(fonts.Families[0].Name); } }
