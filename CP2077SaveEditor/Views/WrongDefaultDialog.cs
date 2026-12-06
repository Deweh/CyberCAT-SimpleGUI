using System;
using System.Windows.Forms;
using CP2077SaveEditor.Localization;

namespace CP2077SaveEditor
{
    public partial class WrongDefaultDialog : Form
    {
        public WrongDefaultDialog(string className, string prop, object value)
        {
            InitializeComponent();
            errorBox.Text = Localizer.T("WrongDefault.ReportIssue") + Environment.NewLine +
                            "WrongDefaultValue" + Environment.NewLine + 
                            Localizer.T("WrongDefault.ClassName") + className + Environment.NewLine + 
                            Localizer.T("WrongDefault.Property") + prop + Environment.NewLine +
                            Localizer.T("WrongDefault.Value") + value;
        }

        private void continueButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void cancelButton_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}