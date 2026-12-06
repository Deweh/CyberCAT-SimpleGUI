using System;
using System.Collections.Generic;
using System.Linq;
using CP2077SaveEditor.Localization;
using System.Text.Json;
using System.Windows.Forms;
using CP2077SaveEditor.Utils;

namespace CP2077SaveEditor
{
    public partial class AddFact : Form
    {
        private Action<string> callbackFunc;
        private SaveFileHelper activeSaveFile;

        public AddFact()
        {
            InitializeComponent();
        }

        public void LoadFactDialog(Action<string> callback, object _saveFile)
        {
            callbackFunc = callback;
            activeSaveFile = (SaveFileHelper)_saveFile;
            factTypeBox.SelectedIndex = 0;
            this.ShowDialog();
        }

        private void addFactButton_Click(object sender, EventArgs e)
        {
            if (factTypeBox.SelectedIndex == 1)
            {
                if (!uint.TryParse(factEntryBox.Text, out _))
                {
                    MessageBox.Show(Localizer.T("AddFact.HashInvalid"));
                    return;
                }
                activeSaveFile.AddFactByHash(uint.Parse(factEntryBox.Text), (uint)factValueUpDown.Value);
            } else {
                var factsList = JsonSerializer.Deserialize<Dictionary<uint, string>>(CP2077SaveEditor.Properties.Resources.Facts);
                if (!factsList.Values.Contains(factEntryBox.Text))
                {
                    MessageBox.Show(Localizer.T("AddFact.FactNotFound", factEntryBox.Text));
                    return;
                }
                activeSaveFile.AddFactByName(factEntryBox.Text, (uint)factValueUpDown.Value);
            }

            callbackFunc("");
            ChangeTracker.MarkChanged();
            this.Close();
        }
    }
}
