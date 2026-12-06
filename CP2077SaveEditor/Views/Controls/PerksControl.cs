using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CP2077SaveEditor.Localization;
using CP2077SaveEditor.Utils;
using static WolvenKit.RED4.Types.Enums;

namespace CP2077SaveEditor.Views.Controls
{
    /// <summary>
    /// Edits the perks of the 2.0 attribute trees.
    /// </summary>
    public class PerksControl : UserControl, IGameControl
    {
        private static readonly (string Attribute, string Label)[] s_attributes =
        {
            ("Body", "Body"),
            ("Reflexes", "Reflexes"),
            ("TechnicalAbility", "Technical Ability"),
            ("Intelligence", "Intelligence"),
            ("Cool", "Cool"),
            ("Espionage", "Relic (Phantom Liberty)"),
        };

        private static readonly string[] s_tierOrder = { "Novice", "Adept", "Expert", "Master" };

        private readonly MainForm _parentForm;

        private readonly ComboBox _attribute;
        private readonly CheckBox _usePoints;
        private readonly Label _points;
        private readonly ListView _list;
        private readonly NumericUpDown _level;

        private PerkHelper _perks;

        public PerksControl(MainForm parentForm)
        {
            _parentForm = parentForm;
            _parentForm.PropertyChanged += OnParentFormPropertyChanged;

            _attribute = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200, Location = new Point(3, 5) };
            _attribute.Items.AddRange(s_attributes.Select(x => (object)x.Label).ToArray());
            _attribute.SelectedIndexChanged += (_, _) => FillList();

            _usePoints = new CheckBox { Text = Localizer.T("Perks.UsePoints"), Checked = true, AutoSize = true, Location = new Point(215, 7) };
            var toolTip = new ToolTip();
            toolTip.SetToolTip(_usePoints, Localizer.T("Perks.UsePointsTooltip"));

            _points = new Label { AutoSize = true, Location = new Point(340, 8) };

            var top = new Panel { Dock = DockStyle.Top, Height = 32 };
            top.Controls.AddRange(new Control[] { _attribute, _usePoints, _points });

            _list = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                HideSelection = false
            };
            _list.Columns.Add(Localizer.T("Perks.ColumnPerk"), 380);
            _list.Columns.Add(Localizer.T("Perks.ColumnTier"), 140);
            _list.Columns.Add(Localizer.T("Perks.ColumnLevel"), 80);
            _list.DoubleClick += (_, _) => ToggleSelected();
            _list.SelectedIndexChanged += (_, _) => UpdateLevelInput();

            var levelLabel = new Label { Text = Localizer.T("Perks.LevelLabel"), AutoSize = true, Location = new Point(3, 9) };
            _level = new NumericUpDown { Width = 60, Location = new Point(48, 6), Maximum = 3 };

            var setButton = new Button { Text = Localizer.T("Perks.SetLevel"), AutoSize = true, Location = new Point(115, 4) };
            setButton.Click += (_, _) => SetLevel(_list.SelectedItems.Cast<ListViewItem>(), _ => (int)_level.Value);

            var maxAllButton = new Button { Text = Localizer.T("Perks.MaxAll"), AutoSize = true, Location = new Point(220, 4) };
            maxAllButton.Click += (_, _) => SetLevel(_list.Items.Cast<ListViewItem>(), perk => perk.MaxLevel);

            var removeAllButton = new Button { Text = Localizer.T("Perks.RemoveAll"), AutoSize = true, Location = new Point(305, 4) };
            removeAllButton.Click += (_, _) =>
            {
                if (MessageBox.Show(Localizer.T("Perks.RemoveEveryPerkQuestion", _attribute.Text), Localizer.T("Menu.Perks"), MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    SetLevel(_list.Items.Cast<ListViewItem>(), _ => 0);
                }
            };

            var hint = new Label
            {
                Text = Localizer.T("Perks.Hint"),
                AutoSize = true,
                ForeColor = SystemColors.GrayText,
                Location = new Point(400, 9)
            };

            var bottom = new Panel { Dock = DockStyle.Bottom, Height = 34 };
            bottom.Controls.AddRange(new Control[] { levelLabel, _level, setButton, maxAllButton, removeAllButton, hint });

            Controls.Add(_list);
            Controls.Add(top);
            Controls.Add(bottom);
        }

        public string GameControlName => "Perks";
        public string Icon => "";

        private void OnParentFormPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_parentForm.ActiveSaveFile) && _parentForm.ActiveSaveFile != null)
            {
                this.InvokeIfRequired(Init);
            }
        }

        private void Init()
        {
            _perks = new PerkHelper(_parentForm.ActiveSaveFile.GetPlayerDevelopmentData());

            if (_attribute.SelectedIndex == -1)
            {
                _attribute.SelectedIndex = 0; // Triggers FillList
            }
            else
            {
                FillList();
            }
        }

        private void FillList()
        {
            if (_perks == null || _attribute.SelectedIndex == -1)
            {
                return;
            }

            var attribute = s_attributes[_attribute.SelectedIndex].Attribute;

            _list.BeginUpdate();
            _list.Items.Clear();
            var perks = ResourceHelper.Perks
                .Where(x => x.Attribute == attribute)
                .OrderBy(x => Array.IndexOf(s_tierOrder, x.Tier) is var index and >= 0 ? index : s_tierOrder.Length)
                .ThenBy(ResourceHelper.GetPerkName, StringComparer.CurrentCultureIgnoreCase);

            foreach (var perk in perks)
            {
                var level = _perks.GetLevel(perk);
                _list.Items.Add(new ListViewItem(new[] { ResourceHelper.GetPerkName(perk), perk.Tier, $"{level} / {perk.MaxLevel}" })
                {
                    Tag = perk,
                    ForeColor = level > 0 ? SystemColors.ControlText : SystemColors.GrayText
                });
            }
            _list.EndUpdate();

            UpdatePoints();
        }

        private void UpdatePoints()
        {
            _points.Text = Localizer.T("Perks.UnspentPoints",
                _perks.GetUnspentPoints(gamedataDevelopmentPointType.Primary),
                _perks.GetUnspentPoints(gamedataDevelopmentPointType.Espionage));
        }

        private void UpdateLevelInput()
        {
            if (_list.SelectedItems.Count > 0 && _list.SelectedItems[0].Tag is PerkRecord perk)
            {
                _level.Maximum = perk.MaxLevel;
                _level.Value = _perks.GetLevel(perk);
            }
        }

        private void ToggleSelected()
        {
            SetLevel(_list.SelectedItems.Cast<ListViewItem>(), perk => _perks.GetLevel(perk) < perk.MaxLevel ? perk.MaxLevel : 0);
        }

        private void SetLevel(IEnumerable<ListViewItem> rows, Func<PerkRecord, int> level)
        {
            if (_perks == null)
            {
                return;
            }

            foreach (var perk in rows.Select(x => x.Tag).OfType<PerkRecord>().ToList())
            {
                _perks.SetLevel(perk, level(perk), _usePoints.Checked);
                ChangeTracker.MarkChanged();
            }

            var selected = _list.SelectedIndices.Cast<int>().ToList();
            FillList();
            foreach (var index in selected)
            {
                _list.Items[index].Selected = true;
            }
        }
    }
}
