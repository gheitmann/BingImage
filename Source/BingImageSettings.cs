using System;
using System.IO;
using MediaPortal.Profile;

namespace BingImage
{
    internal sealed class BingImageSettings
    {
        private const string Section = "BingImage";

        internal string Market { get; set; }
        internal string ArchiveFolder { get; set; }
        internal bool ShowInfoOnStart { get; set; }

        internal BingImageSettings()
        {
            Market = "de-DE";
            ArchiveFolder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                "Bing Image");
            ShowInfoOnStart = true;
        }

        internal static BingImageSettings Load()
        {
            BingImageSettings settings = new BingImageSettings();
            try
            {
                using (Settings reader = new MPSettings())
                {
                    settings.Market = reader.GetValueAsString(Section, "market", settings.Market);
                    settings.ArchiveFolder = reader.GetValueAsString(Section, "archiveFolder", settings.ArchiveFolder);
                    settings.ShowInfoOnStart = reader.GetValueAsBool(Section, "showInfo", settings.ShowInfoOnStart);
                }
            }
            catch
            {
                // Keep defaults when MediaPortal.xml is not available yet.
            }

            if (string.IsNullOrEmpty(settings.Market))
            {
                settings.Market = "de-DE";
            }
            if (string.IsNullOrEmpty(settings.ArchiveFolder))
            {
                settings.ArchiveFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyPictures),
                    "Bing Image");
            }
            return settings;
        }

        internal void Save()
        {
            using (Settings writer = new MPSettings())
            {
                writer.SetValue(Section, "market", Market);
                writer.SetValue(Section, "archiveFolder", ArchiveFolder);
                writer.SetValue(Section, "showInfo", ShowInfoOnStart);
            }
        }
    }
}
