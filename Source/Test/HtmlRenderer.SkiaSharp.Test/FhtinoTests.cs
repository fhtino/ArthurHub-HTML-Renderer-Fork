using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TheArtOfDev.HtmlRenderer.SkiaSharp;

namespace HtmlRenderer.SkiaSharp.Test
{

    [TestClass]
    [DoNotParallelize]
    public sealed class FhtinoTests
    {

        private static string destFolder = ".";

        [ClassInitialize]
        public static async Task Init(TestContext context)
        {
            destFolder = Path.GetFullPath(@".\fhtino_output");
            Directory.CreateDirectory(destFolder);
        }


        [TestMethod]
        [DataRow("fhtino_table_align.html")]
        [DataRow("fhtino_table_bordercollapse.html")]
        [DataRow("fhtino_table_inside_table.html")]
        [DataRow("fhtino_meteo_367_2026_A.html")]
        [DataRow("fhtino_meteo_367_2026_A_V2.html")]
        [DataRow("fhtino_fonts.html")]
        [DataRow("fhtino_table_borders.html")]              
        public async Task MyHtml(string fileName)
        {
            Environment.SetEnvironmentVariable("FHTINO_CHANGE", "1");

            int maxHeight = 2000;
            int maxWidth = 600;

            string sourcefullPath = Path.GetFullPath($@"..\..\..\fhtino_files\{fileName}");
            Console.WriteLine(sourcefullPath);

            string sampleHtml = File.ReadAllText(sourcefullPath);
            sampleHtml = sampleHtml.Replace("###FILENAME###", fileName);

            using var image = await HtmlRender.RenderToImageAsync(
               sampleHtml,
               SKSizeI.Empty,
               new SKSizeI(maxWidth, maxHeight),
               SKColors.White
               );

            using var rendered = SKBitmap.FromImage(image);
            using var imageData = image.Encode(SKEncodedImageFormat.Png, 100);

            File.WriteAllBytes(Path.Combine(destFolder, $"{fileName}.out.png"), imageData.ToArray());            
        }


        [TestMethod]
        [DataRow(false, 0, 0, 300, 200)]
        [DataRow(false, 300, 0, 300, 200)]
        [DataRow(false, 300, 200, 300, 200)]
        [DataRow(true, 0, 0, 300, 200)]
        [DataRow(true, 300, 0, 300, 200)]
        [DataRow(true, 300, 200, 300, 200)]
        public async Task ImageSize(bool smallText, int minWidth, int minHeight, int maxWidth, int maxHeight)
        {
            string html = smallText ? "<html><body>Hello World</body></html>" :
                                      "<html><body>Lorem ipsum dolor sit amet, consectetur adipiscing elit. Vestibulum sed quam eleifend, suscipit ex et, consectetur tortor.</body></html>";

            using var image = await HtmlRender.RenderToImageAsync(
               html,
               new SKSizeI(minWidth, minHeight),
               new SKSizeI(maxWidth, maxHeight),
               SKColors.White
               );

            using var rendered = SKBitmap.FromImage(image);
            using var imageData = image.Encode(SKEncodedImageFormat.Png, 100);
            string fileName = $"ImageSizeTest_{(smallText ? "S" : "L")}_{minWidth}_{minHeight}_{maxWidth}_{maxHeight}";

            File.WriteAllBytes(Path.Combine(destFolder, $"{fileName}.out.png"), imageData.ToArray());
        }


        [TestMethod]
        [DataRow("370_2026_L.html")]
        [DataRow("370_2026_L_zoom_13.html")]
        public async Task MeteoHtml(string fileName)
        {
            string html = File.ReadAllText(Path.GetFullPath($@"..\..\..\fhtino_files\meteo\{fileName}"));

            using var image = await HtmlRender.RenderToImageAsync(
               html,
               new SKSizeI(500, 10),
               new SKSizeI(500, 2000),
               SKColors.White
               );

            using var rendered = SKBitmap.FromImage(image);
            using var imageData = image.Encode(SKEncodedImageFormat.Png, 100);

            File.WriteAllBytes(Path.Combine(destFolder, $"{Path.GetFileNameWithoutExtension(fileName)}.HtmlRenderer.png"), imageData.ToArray());
        }

    }

}
