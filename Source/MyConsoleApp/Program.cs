using SkiaSharp;

namespace MyConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var tf1 = SKTypeface.CreateDefault();
            var tf2 = SKTypeface.Default;
            var fontCount = SKFontManager.Default.FontFamilyCount;


            Console.WriteLine(Environment.OSVersion);
            Console.WriteLine(fontCount);
            Console.WriteLine(tf1.FamilyName);
        }
    }
}
