using System;
using System.Drawing;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;
using MediaPortal.Configuration;

namespace BingImage
{
    [PluginIcons("BingImage.PluginIcon.png", "BingImage.PluginIconDisabled.png")]
    public class BingImageWindow : GUIWindow, ISetupForm
    {
        private const int WindowId = 3356;

        [SkinControl(3)] protected GUIImage photo = null;
        [SkinControl(4)] protected GUITextControl titleLabel = null;
        [SkinControl(5)] protected GUITextScrollUpControl infoLabel = null;
        [SkinControl(6)] protected GUIImage infoBackground = null;
        [SkinControl(7)] protected GUILabelControl statusLabel = null;

        private BingImageSettings settings;
        private BingImageDownloader downloader;
        private int imageIndex;
        private bool infoVisible;

        public BingImageWindow()
        {
            GetID = WindowId;
        }

        public override int GetID
        {
            get { return WindowId; }
            set { }
        }

        public override bool Init()
        {
            return Load(GUIGraphicsContext.Skin + @"\BingImage.xml");
        }

        protected override void OnPageLoad()
        {
            base.OnPageLoad();
            settings = BingImageSettings.Load();
            infoVisible = settings.ShowInfoOnStart;
            imageIndex = 0;
            LoadImages();
            SetInfoVisible(infoVisible);
        }

        protected override void OnPageDestroy(int newWindowId)
        {
            if (downloader != null)
            {
                downloader.Dispose();
                downloader = null;
            }
            base.OnPageDestroy(newWindowId);
        }

        private void LoadImages()
        {
            if (downloader != null)
            {
                downloader.Dispose();
                downloader = null;
            }

            GUIWaitCursor.Show();
            try
            {
                downloader = new BingImageDownloader(settings.Market);
                downloader.LoadFeed();
                imageIndex = 0;
                DisplayImage();
            }
            catch (Exception error)
            {
                ShowMessage("Bing Image", "Could not load the Bing feed:\n" + error.Message);
            }
            finally
            {
                GUIWaitCursor.Hide();
            }
        }

        private void DisplayImage()
        {
            if (downloader == null || downloader.Count == 0)
            {
                return;
            }

            try
            {
                BingImageItem item = downloader[imageIndex];
                string file = downloader.DownloadImage(imageIndex);
                photo.SetFileName(file);
                photo.Refresh();
                GUIPropertyManager.SetProperty("#BingImage.Title", item.DisplayTitle);
                GUIPropertyManager.SetProperty("#BingImage.Copyright", item.copyright ?? string.Empty);
                GUIPropertyManager.SetProperty("#BingImage.Date", item.DisplayDate);
                GUIPropertyManager.SetProperty("#BingImage.Market", settings.Market);
                GUIPropertyManager.SetProperty("#BingImage.Image", file);
                GUIPropertyManager.SetProperty("#BingImage.Index", (imageIndex + 1).ToString());
                GUIPropertyManager.SetProperty("#BingImage.Count", downloader.Count.ToString());
                titleLabel.Label = item.DisplayTitle;
                infoLabel.Label = BuildInfo(item);
                if (statusLabel != null)
                {
                    statusLabel.Label = settings.Market + "  |  " + item.DisplayDate +
                                        "  |  " + (imageIndex + 1) + "/" + downloader.Count;
                }
            }
            catch (Exception error)
            {
                ShowMessage("Bing Image", "Could not load the image:\n" + error.Message);
            }
        }

        private static string BuildInfo(BingImageItem item)
        {
            string copyright = item.copyright ?? string.Empty;
            string text = copyright.Trim();
            if (!string.IsNullOrEmpty(item.copyrightlink))
            {
                text += "\n\nSource: " + item.copyrightlink;
            }
            text += "\n\nINFO: title/copyright   REC: archive   MENU: region   LEFT/RIGHT: day";
            return text;
        }

        public override void OnAction(MediaPortal.GUI.Library.Action action)
        {
            base.OnAction(action);

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_PREVIOUS_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_STEP_BACK)
            {
                GUIWindowManager.ShowPreviousWindow();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_LEFT)
            {
                if (downloader != null && imageIndex + 1 < downloader.Count)
                {
                    imageIndex++;
                    DisplayImage();
                }
                else
                {
                    ShowMessage("Bing Image", "No older image is available. Bing provides eight days.");
                }
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_MOVE_RIGHT)
            {
                if (downloader != null && imageIndex > 0)
                {
                    imageIndex--;
                    DisplayImage();
                }
                else
                {
                    ShowMessage("Bing Image", "This is the current Bing image.");
                }
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_INFO)
            {
                infoVisible = !infoVisible;
                SetInfoVisible(infoVisible);
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_RECORD)
            {
                ArchiveCurrent();
                return;
            }

            if (action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_CONTEXT_MENU ||
                action.wID == MediaPortal.GUI.Library.Action.ActionType.ACTION_SHOW_ACTIONMENU)
            {
                SelectMarket();
            }
        }

        private void SetInfoVisible(bool visible)
        {
            if (infoBackground != null)
            {
                infoBackground.Visible = visible;
            }
            if (titleLabel != null)
            {
                titleLabel.Visible = visible;
            }
            if (infoLabel != null)
            {
                infoLabel.Visible = visible;
            }
            infoVisible = visible;
        }

        private void ArchiveCurrent()
        {
            if (downloader == null || downloader.Count == 0)
            {
                return;
            }

            try
            {
                bool created;
                string file = downloader.Archive(imageIndex, settings.ArchiveFolder, out created);
                ShowMessage("Bing Image",
                    created ? "Image archived:\n" + file : "Image is already archived:\n" + file);
            }
            catch (Exception error)
            {
                ShowMessage("Bing Image", "Could not archive the image:\n" + error.Message);
            }
        }

        private void SelectMarket()
        {
            GUIDialogSelect dialog = (GUIDialogSelect)GUIWindowManager.GetWindow(
                (int)GUIWindow.Window.WINDOW_DIALOG_SELECT);
            if (dialog == null)
            {
                return;
            }

            dialog.Reset();
            dialog.SetHeading("Bing region");
            foreach (MarketOption option in MarketOption.All)
            {
                dialog.Add(option.ToString());
            }
            dialog.EnableButton(true);
            dialog.DoModal(GetID);

            string selectedLabel = dialog.SelectedLabelText;
            if (!string.IsNullOrEmpty(selectedLabel))
            {
                for (int i = 0; i < MarketOption.All.Length; i++)
                {
                    if (MarketOption.All[i].ToString() == selectedLabel)
                    {
                        settings.Market = MarketOption.All[i].Code;
                        settings.Save();
                        LoadImages();
                        break;
                    }
                }
            }
        }

        private void ShowMessage(string heading, string line)
        {
            GUIDialogOK dialog = (GUIDialogOK)GUIWindowManager.GetWindow(
                (int)GUIWindow.Window.WINDOW_DIALOG_OK);
            if (dialog == null)
            {
                return;
            }
            dialog.SetHeading(heading);
            dialog.SetLine(1, line);
            dialog.DoModal(GetID);
        }

        #region ISetupForm

        public string PluginName()
        {
            return "Bing Image";
        }

        public string Description()
        {
            return "Daily Bing image with regional selection and archive.";
        }

        public string Author()
        {
            return "Backdrop project";
        }

        public void ShowPlugin()
        {
            BingImageSettings current = BingImageSettings.Load();
            using (BingImageSetupForm form = new BingImageSetupForm(current))
            {
                form.ShowDialog();
            }
        }

        public bool CanEnable()
        {
            return true;
        }

        public int GetWindowId()
        {
            return WindowId;
        }

        public bool DefaultEnabled()
        {
            return true;
        }

        public bool HasSetup()
        {
            return true;
        }

        public bool GetHome(out string strButtonText, out string strButtonImage,
            out string strButtonImageFocus, out string strPictureImage)
        {
            strButtonText = PluginName();
            strButtonImage = string.Empty;
            strButtonImageFocus = string.Empty;
            strPictureImage = string.Empty;
            return true;
        }

        #endregion
    }
}
