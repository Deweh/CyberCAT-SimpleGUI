using System;
using System.Windows.Forms;
using CP2077SaveEditor.Localization;
using CP2077SaveEditor.Views;
using WolvenKit.RED4.Save.Classes;
using CP2077SaveEditor.Utils;

namespace CP2077SaveEditor
{
    public partial class ModNodeDetails : Form
    {
        private ItemSlotPart activeNode;
        private Func<bool> callbackFunc;
        private SaveFileHelper activeSaveFile;

        private bool _autoUpdate;

        public ModNodeDetails()
        {
            InitializeComponent();
        }

        private void txt_AttachmentName_TextChanged(object sender, EventArgs e)
        {
            if (_autoUpdate)
            {
                return;
            }

            var id = (WolvenKit.RED4.Types.TweakDBID)txt_AttachmentName.Text;

            _autoUpdate = true;
            txt_AttachmentId.Text = ((ulong)id).ToString();
            _autoUpdate = false;
        }

        private void txt_AttachmentId_TextChanged(object sender, EventArgs e)
        {
            if (_autoUpdate || !ulong.TryParse(txt_AttachmentId.Text, out var parsedId))
            {
                return;
            }

            _autoUpdate = true;
            txt_AttachmentName.Text = ((WolvenKit.RED4.Types.TweakDBID)parsedId).GetResolvedText() ?? "";
            _autoUpdate = false;
        }

        private void txt_ModName_TextChanged(object sender, EventArgs e)
        {
            if (_autoUpdate)
            {
                return;
            }

            var id = (WolvenKit.RED4.Types.TweakDBID)txt_ModName.Text;

            _autoUpdate = true;
            txt_ModId.Text = ((ulong)id).ToString();
            _autoUpdate = false;
        }

        private void txt_ModId_TextChanged(object sender, EventArgs e)
        {
            if (_autoUpdate || !ulong.TryParse(txt_ModId.Text, out var parsedId))
            {
                return;
            }

            _autoUpdate = true;
            txt_ModName.Text = ((WolvenKit.RED4.Types.TweakDBID)parsedId).GetResolvedText() ?? "";
            _autoUpdate = false;
        }

        private void txt_LootItemName_TextChanged(object sender, EventArgs e)
        {
            if (_autoUpdate)
            {
                return;
            }

            var id = (WolvenKit.RED4.Types.TweakDBID)txt_LootItemName.Text;

            _autoUpdate = true;
            txt_LootItemId.Text = ((ulong)id).ToString();
            _autoUpdate = false;
        }

        private void txt_LootItemId_TextChanged(object sender, EventArgs e)
        {
            if (_autoUpdate || !ulong.TryParse(txt_LootItemId.Text, out var parsedId))
            {
                return;
            }

            _autoUpdate = true;
            txt_LootItemName.Text = ((WolvenKit.RED4.Types.TweakDBID)parsedId).GetResolvedText() ?? "";
            _autoUpdate = false;
        }

        public void LoadNode(ItemSlotPart node, Func<bool> callback, object saveFileObj)
        {
            activeNode = node;
            callbackFunc = callback;
            activeSaveFile = (SaveFileHelper)saveFileObj;

            txt_AttachmentId.Text = ((ulong)node.AttachmentSlotTdbId).ToString();
            txt_ModId.Text = ((ulong)node.ItemInfo.ItemId.Id).ToString();
            txt_LootItemId.Text = ((ulong)node.ItemAdditionalInfo.LootItemPoolId).ToString();

            unknown1Box.Text = node.Unknown2.ToString();
            unknown2Box.Text = node.ItemAdditionalInfo.Unknown2.ToString();
            unknown3Box.Text = node.ItemAdditionalInfo.RequiredLevel.ToString();
            unknown4Box.Text = node.AppearanceName;

            object resolvedStats = null;

            if (Global.StatsSystemEnabled)
            {
                resolvedStats = activeSaveFile.GetStatsFromItemId(node.ItemInfo.ItemId);
            }

            if (resolvedStats != null)
            {
                resolvedItemLabel.Text = Localizer.T("ModNodeDetails.ViewDetails");
            }
            else
            {
                resolvedItemLabel.Enabled = false;
            }

            this.Text = node.AttachmentSlotTdbId.ResolvedText + " :: " + node.ItemInfo.ItemId.Id.ResolvedText;
            this.ShowDialog();
        }

        private void applyCloseButton_Click(object sender, EventArgs e)
        {
            try
            {
                ulong.Parse(txt_AttachmentId.Text);
                ulong.Parse(txt_ModId.Text);
                ulong.Parse(txt_LootItemId.Text);
                uint.Parse(unknown1Box.Text);
                uint.Parse(unknown2Box.Text);
                float.Parse(unknown3Box.Text);
            }
            catch (Exception)
            {
                MessageBox.Show(Localizer.T("ModNodeDetails.InvalidValue"));
                return;
            }

            activeNode.AttachmentSlotTdbId = ulong.Parse(txt_AttachmentId.Text);
            activeNode.ItemInfo.ItemId.Id = ulong.Parse(txt_ModId.Text);
            activeNode.ItemAdditionalInfo.LootItemPoolId = ulong.Parse(txt_LootItemId.Text);
            activeNode.Unknown2 = uint.Parse(unknown1Box.Text);
            activeNode.ItemAdditionalInfo.Unknown2 = uint.Parse(unknown2Box.Text);
            activeNode.ItemAdditionalInfo.RequiredLevel = float.Parse(unknown3Box.Text);
            activeNode.AppearanceName = unknown4Box.Text;

            callbackFunc.Invoke();
            ChangeTracker.MarkChanged();
            this.Close();
        }

        private void resolvedItemLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var statsForm = new StatsForm();
            if (activeNode.ItemInfo.ItemId.Id.IsResolvable)
            {
                statsForm.Init(activeNode.ItemInfo.ItemId.Id.ResolvedText!, activeSaveFile.GetStatsFromItemId(activeNode.ItemInfo.ItemId));
            }
            else
            {
                statsForm.Init(((ulong)activeNode.ItemInfo.ItemId.Id).ToString(), activeSaveFile.GetStatsFromItemId(activeNode.ItemInfo.ItemId));
            }

        }

        private void btn_MaxLevel_Click(object sender, EventArgs e)
        {
            unknown3Box.Text = float.MaxValue.ToString();
        }
    }
}
