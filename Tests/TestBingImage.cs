using System;
using System.Drawing;
using System.IO;
using BingImage;

internal static class TestBingImage
{
    private static void Main()
    {
        using (BingImageDownloader downloader = new BingImageDownloader("de-DE"))
        {
            downloader.LoadFeed();
            Console.WriteLine("COUNT: " + downloader.Count);
            for (int i = 0; i < downloader.Count && i < 8; i++)
            {
                BingImageItem item = downloader[i];
                Console.WriteLine("  " + item.startdate + " | " + item.DisplayTitle);
            }

            string image = downloader.DownloadImage(0);
            using (Image bitmap = Image.FromFile(image))
            {
                Console.WriteLine("IMAGE: " + image + " " + bitmap.Width + "x" + bitmap.Height);
            }

            string archive = Path.Combine(Path.GetTempPath(), "BingImageTest");
            bool created;
            string target = downloader.Archive(0, archive, out created);
            Console.WriteLine("ARCHIVE: " + target + " created=" + created);
            Console.WriteLine("META: " + File.Exists(Path.ChangeExtension(target, ".txt")));
        }
    }
}
