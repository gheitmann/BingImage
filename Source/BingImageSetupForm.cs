using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MediaPortal.Dialogs;
using MediaPortal.GUI.Library;

namespace BingImage
{
    internal sealed class BingImageSetupForm : Form
    {
        private readonly BingImageSettings settings;
        private readonly ComboBox marketBox;
        private readonly TextBox folderBox;
        private readonly CheckBox showInfoBox;

        internal BingImageSetupForm(BingImageSettings settings)
        {
            this.settings = settings;
            Text = "Bing Image Settings";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            MaximizeBox = false;
            MinimizeBox = false;
            ClientSize = new Size(520, 190);

            Label marketLabel = new Label();
            marketLabel.Text = "Bing region:";
            marketLabel.SetBounds(16, 18, 150, 22);
            Controls.Add(marketLabel);

            marketBox = new ComboBox();
            marketBox.DropDownStyle = ComboBoxStyle.DropDownList;
            marketBox.SetBounds(180, 16, 320, 24);
            foreach (MarketOption option in MarketOption.All)
            {
                marketBox.Items.Add(option);
                if (option.Code == settings.Market)
                {
                    marketBox.SelectedItem = option;
                }
            }
            if (marketBox.SelectedIndex < 0 && marketBox.Items.Count > 0)
            {
                marketBox.SelectedIndex = 0;
            }
            Controls.Add(marketBox);

            Label folderLabel = new Label();
            folderLabel.Text = "Archive folder:";
            folderLabel.SetBounds(16, 56, 150, 22);
            Controls.Add(folderLabel);

            folderBox = new TextBox();
            folderBox.Text = settings.ArchiveFolder;
            folderBox.SetBounds(180, 54, 240, 24);
            Controls.Add(folderBox);

            Button browse = new Button();
            browse.Text = "...";
            browse.SetBounds(430, 53, 70, 26);
            browse.Click += delegate
            {
                using (FolderBrowserDialog dialog = new FolderBrowserDialog())
                {
                    dialog.SelectedPath = folderBox.Text;
                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        folderBox.Text = dialog.SelectedPath;
                    }
                }
            };
            Controls.Add(browse);

            showInfoBox = new CheckBox();
            showInfoBox.Text = "Show title and copyright when the window opens";
            showInfoBox.Checked = settings.ShowInfoOnStart;
            showInfoBox.SetBounds(180, 92, 320, 24);
            Controls.Add(showInfoBox);

            Button ok = new Button();
            ok.Text = "OK";
            ok.SetBounds(310, 140, 90, 28);
            ok.Click += delegate
            {
                MarketOption selected = marketBox.SelectedItem as MarketOption;
                settings.Market = selected == null ? "de-DE" : selected.Code;
                settings.ArchiveFolder = folderBox.Text.Trim();
                settings.ShowInfoOnStart = showInfoBox.Checked;
                settings.Save();
                DialogResult = DialogResult.OK;
                Close();
            };
            Controls.Add(ok);

            Button cancel = new Button();
            cancel.Text = "Cancel";
            cancel.SetBounds(410, 140, 90, 28);
            cancel.DialogResult = DialogResult.Cancel;
            Controls.Add(cancel);

            AcceptButton = ok;
            CancelButton = cancel;
            ok.Select();
        }
    }

    internal sealed class MarketOption
    {
        internal static readonly MarketOption[] All =
        {
            new MarketOption("de-DE", "Germany (de-DE)"),
            new MarketOption("en-US", "United States (en-US)"),
            new MarketOption("en-GB", "United Kingdom (en-GB)"),
            new MarketOption("en-AU", "Australia (en-AU)"),
            new MarketOption("en-CA", "Canada (en-CA)"),
            new MarketOption("fr-FR", "France (fr-FR)"),
            new MarketOption("ja-JP", "Japan (ja-JP)"),
            new MarketOption("zh-CN", "China (zh-CN)")
        };

        internal string Code { get; private set; }
        private readonly string display;

        private MarketOption(string code, string display)
        {
            Code = code;
            this.display = display;
        }

        public override string ToString()
        {
            return display;
        }
    }
}
