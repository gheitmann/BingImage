using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Web.Script.Serialization;

namespace BingImage
{
    internal sealed class BingImageItem
    {
        public string startdate { get; set; }
        public string url { get; set; }
        public string urlbase { get; set; }
        public string copyright { get; set; }
        public string copyrightlink { get; set; }
        public string title { get; set; }

        internal string DisplayTitle
        {
            get
            {
                if (!string.IsNullOrEmpty(title))
                {
                    return WebUtility.HtmlDecode(title).Trim();
                }
                if (!string.IsNullOrEmpty(copyright))
                {
                    string text = WebUtility.HtmlDecode(copyright).Trim();
                    int bracket = text.IndexOf(" (", StringComparison.Ordinal);
                    if (bracket > 0)
                    {
                        text = text.Substring(0, bracket);
                    }
                    if (!string.IsNullOrEmpty(text))
                    {
                        return text;
                    }
                }
                return startdate;
            }
        }

        internal string DisplayDate
        {
            get
            {
                DateTime date;
                if (DateTime.TryParseExact(startdate, "yyyyMMdd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out date))
                {
                    return date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);
                }
                return startdate;
            }
        }

        internal string FullImageUrl
        {
            get
            {
                if (string.IsNullOrEmpty(url))
                {
                    return string.Empty;
                }
                if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                {
                    return url;
                }
                return "https://www.bing.com" + url;
            }
        }
    }

    internal sealed class BingImageResponse
    {
        public List<BingImageItem> images { get; set; }
    }

    internal sealed class BingImageDownloader : IDisposable
    {
        private readonly string market;
        private readonly string cacheFolder;
        private readonly WebClient client;
        private List<BingImageItem> items;

        internal BingImageDownloader(string market)
        {
            this.market = market;
            cacheFolder = Path.Combine(Path.GetTempPath(), "BingImage", market);
            client = new WebClient();
            client.Headers.Add("user-agent", "BingImage-MediaPortal/1.0 (+https://github.com/gheitmann/BingImage)");
        }

        internal int Count
        {
            get { return items == null ? 0 : items.Count; }
        }

        internal BingImageItem this[int index]
        {
            get { return items[index]; }
        }

        internal void LoadFeed()
        {
            string url = "https://www.bing.com/HPImageArchive.aspx?format=js&idx=0&n=8&mkt=" +
                         Uri.EscapeDataString(market);
            client.Encoding = Encoding.UTF8;
            string json = client.DownloadString(url);
            BingImageResponse response = new JavaScriptSerializer().Deserialize<BingImageResponse>(json);
            if (response == null || response.images == null || response.images.Count == 0)
            {
                throw new InvalidOperationException("Bing returned no images for " + market + ".");
            }
            items = response.images;
        }

        internal string DownloadImage(int index)
        {
            BingImageItem item = items[index];
            if (string.IsNullOrEmpty(item.FullImageUrl))
            {
                throw new InvalidOperationException("The Bing entry has no image URL.");
            }

            if (!Directory.Exists(cacheFolder))
            {
                Directory.CreateDirectory(cacheFolder);
            }

            string file = Path.Combine(cacheFolder, item.startdate + ".jpg");
            if (File.Exists(file) && new FileInfo(file).Length > 0)
            {
                return file;
            }

            string temp = file + ".tmp";
            client.DownloadFile(item.FullImageUrl, temp);
            if (new FileInfo(temp).Length == 0)
            {
                File.Delete(temp);
                throw new IOException("The downloaded Bing image is empty.");
            }
            if (File.Exists(file))
            {
                File.Delete(file);
            }
            File.Move(temp, file);
            return file;
        }

        internal string Archive(int index, string folder, out bool created)
        {
            BingImageItem item = items[index];
            string image = DownloadImage(index);
            if (!Directory.Exists(folder))
            {
                Directory.CreateDirectory(folder);
            }

            string target = Path.Combine(folder, item.startdate + "_" + market + ".jpg");
            created = !File.Exists(target);
            if (created)
            {
                File.Copy(image, target);
            }

            string metadata = Path.Combine(folder, item.startdate + "_" + market + ".txt");
            StringBuilder text = new StringBuilder();
            text.AppendLine("Bing Image of the Day");
            text.AppendLine("Date: " + item.DisplayDate);
            text.AppendLine("Market: " + market);
            text.AppendLine("Title: " + item.DisplayTitle);
            text.AppendLine("Copyright: " + WebUtility.HtmlDecode(item.copyright ?? string.Empty).Trim());
            text.AppendLine("Image: " + item.FullImageUrl);
            if (!string.IsNullOrEmpty(item.copyrightlink))
            {
                text.AppendLine("Source: " + item.copyrightlink);
            }
            File.WriteAllText(metadata, text.ToString(), new UTF8Encoding(false));
            return target;
        }

        public void Dispose()
        {
            client.Dispose();
        }
    }
}
