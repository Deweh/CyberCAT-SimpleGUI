
using CP2077SaveEditor.Localization;

namespace CP2077SaveEditor
{
    partial class ModNodeDetails
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ModNodeDetails));
            lbl_AttachmentName = new System.Windows.Forms.Label();
            txt_AttachmentId = new System.Windows.Forms.TextBox();
            lbl_ModName = new System.Windows.Forms.Label();
            txt_ModId = new System.Windows.Forms.TextBox();
            applyCloseButton = new ModernButton();
            unknown1Box = new System.Windows.Forms.TextBox();
            label4 = new System.Windows.Forms.Label();
            unknown2Box = new System.Windows.Forms.TextBox();
            label6 = new System.Windows.Forms.Label();
            unknown3Box = new System.Windows.Forms.TextBox();
            label8 = new System.Windows.Forms.Label();
            lbl_AttachmentId = new System.Windows.Forms.Label();
            lbl_ModId = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            resolvedItemLabel = new System.Windows.Forms.LinkLabel();
            unknown4Box = new System.Windows.Forms.TextBox();
            label9 = new System.Windows.Forms.Label();
            lbl_LootItemId = new System.Windows.Forms.Label();
            txt_LootItemId = new System.Windows.Forms.TextBox();
            lbl_LootItemName = new System.Windows.Forms.Label();
            btn_MaxLevel = new ModernButton();
            txt_AttachmentName = new System.Windows.Forms.TextBox();
            txt_ModName = new System.Windows.Forms.TextBox();
            txt_LootItemName = new System.Windows.Forms.TextBox();
            SuspendLayout();
            // 
            // lbl_AttachmentName
            // 
            lbl_AttachmentName.AutoSize = true;
            lbl_AttachmentName.Location = new System.Drawing.Point(24, 15);
            lbl_AttachmentName.Name = "lbl_AttachmentName";
            lbl_AttachmentName.Size = new System.Drawing.Size(101, 13);
            lbl_AttachmentName.TabIndex = 0;
            lbl_AttachmentName.Text = Localizer.T("ModNodeDetails.AttachmentName");
            // 
            // txt_AttachmentId
            // 
            txt_AttachmentId.Location = new System.Drawing.Point(131, 40);
            txt_AttachmentId.Name = "txt_AttachmentId";
            txt_AttachmentId.Size = new System.Drawing.Size(231, 22);
            txt_AttachmentId.TabIndex = 2;
            txt_AttachmentId.TextChanged += txt_AttachmentId_TextChanged;
            // 
            // lbl_ModName
            // 
            lbl_ModName.AutoSize = true;
            lbl_ModName.Location = new System.Drawing.Point(59, 71);
            lbl_ModName.Name = "lbl_ModName";
            lbl_ModName.Size = new System.Drawing.Size(66, 13);
            lbl_ModName.TabIndex = 3;
            lbl_ModName.Text = Localizer.T("ModNodeDetails.ModName");
            // 
            // txt_ModId
            // 
            txt_ModId.Location = new System.Drawing.Point(131, 96);
            txt_ModId.Name = "txt_ModId";
            txt_ModId.Size = new System.Drawing.Size(231, 22);
            txt_ModId.TabIndex = 5;
            txt_ModId.TextChanged += txt_ModId_TextChanged;
            // 
            // applyCloseButton
            // 
            applyCloseButton.BackColor = System.Drawing.Color.White;
            applyCloseButton.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            applyCloseButton.ClickEffectEnabled = true;
            applyCloseButton.DefaultColor = System.Drawing.Color.White;
            applyCloseButton.HoverColor = System.Drawing.Color.LightGray;
            applyCloseButton.Location = new System.Drawing.Point(12, 320);
            applyCloseButton.Name = "applyCloseButton";
            applyCloseButton.Size = new System.Drawing.Size(350, 25);
            applyCloseButton.TabIndex = 9;
            applyCloseButton.Text = Localizer.T("Common.ApplyClose");
            applyCloseButton.TextColor = System.Drawing.SystemColors.ControlText;
            applyCloseButton.TextFont = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            applyCloseButton.Click += applyCloseButton_Click;
            // 
            // unknown1Box
            // 
            unknown1Box.Location = new System.Drawing.Point(131, 180);
            unknown1Box.Name = "unknown1Box";
            unknown1Box.Size = new System.Drawing.Size(231, 22);
            unknown1Box.TabIndex = 12;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(12, 183);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(113, 13);
            label4.TabIndex = 10;
            label4.Text = Localizer.T("ModNodeDetails.Unknown1");
            // 
            // unknown2Box
            // 
            unknown2Box.Location = new System.Drawing.Point(131, 211);
            unknown2Box.Name = "unknown2Box";
            unknown2Box.Size = new System.Drawing.Size(231, 22);
            unknown2Box.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(12, 214);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(113, 13);
            label6.TabIndex = 13;
            label6.Text = Localizer.T("ModNodeDetails.Unknown2");
            // 
            // unknown3Box
            // 
            unknown3Box.Location = new System.Drawing.Point(131, 242);
            unknown3Box.Name = "unknown3Box";
            unknown3Box.Size = new System.Drawing.Size(180, 22);
            unknown3Box.TabIndex = 18;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(43, 245);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(82, 13);
            label8.TabIndex = 16;
            label8.Text = Localizer.T("ModNodeDetails.RequiredLevel");
            // 
            // lbl_AttachmentId
            // 
            lbl_AttachmentId.AutoSize = true;
            lbl_AttachmentId.Location = new System.Drawing.Point(42, 43);
            lbl_AttachmentId.Name = "lbl_AttachmentId";
            lbl_AttachmentId.Size = new System.Drawing.Size(83, 13);
            lbl_AttachmentId.TabIndex = 19;
            lbl_AttachmentId.Text = Localizer.T("ModNodeDetails.AttachmentId");
            // 
            // lbl_ModId
            // 
            lbl_ModId.AutoSize = true;
            lbl_ModId.Location = new System.Drawing.Point(77, 99);
            lbl_ModId.Name = "lbl_ModId";
            lbl_ModId.Size = new System.Drawing.Size(48, 13);
            lbl_ModId.TabIndex = 20;
            lbl_ModId.Text = Localizer.T("ModNodeDetails.ModId");
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(90, 304);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(35, 13);
            label7.TabIndex = 21;
            label7.Text = Localizer.T("ModNodeDetails.Stats");
            // 
            // resolvedItemLabel
            // 
            resolvedItemLabel.AutoSize = true;
            resolvedItemLabel.Location = new System.Drawing.Point(131, 304);
            resolvedItemLabel.Name = "resolvedItemLabel";
            resolvedItemLabel.Size = new System.Drawing.Size(35, 13);
            resolvedItemLabel.TabIndex = 22;
            resolvedItemLabel.TabStop = true;
            resolvedItemLabel.Text = Localizer.T("Common.None");
            resolvedItemLabel.LinkClicked += resolvedItemLabel_LinkClicked;
            // 
            // unknown4Box
            // 
            unknown4Box.Location = new System.Drawing.Point(131, 272);
            unknown4Box.Name = "unknown4Box";
            unknown4Box.Size = new System.Drawing.Size(231, 22);
            unknown4Box.TabIndex = 24;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(25, 275);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(100, 13);
            label9.TabIndex = 23;
            label9.Text = Localizer.T("ModNodeDetails.AppearanceName");
            // 
            // lbl_LootItemId
            // 
            lbl_LootItemId.AutoSize = true;
            lbl_LootItemId.Location = new System.Drawing.Point(56, 155);
            lbl_LootItemId.Name = "lbl_LootItemId";
            lbl_LootItemId.Size = new System.Drawing.Size(69, 13);
            lbl_LootItemId.TabIndex = 26;
            lbl_LootItemId.Text = Localizer.T("ModNodeDetails.LootItemId");
            // 
            // txt_LootItemId
            // 
            txt_LootItemId.Location = new System.Drawing.Point(131, 152);
            txt_LootItemId.Name = "txt_LootItemId";
            txt_LootItemId.Size = new System.Drawing.Size(231, 22);
            txt_LootItemId.TabIndex = 25;
            txt_LootItemId.TextChanged += txt_LootItemId_TextChanged;
            // 
            // lbl_LootItemName
            // 
            lbl_LootItemName.AutoSize = true;
            lbl_LootItemName.Location = new System.Drawing.Point(38, 127);
            lbl_LootItemName.Name = "lbl_LootItemName";
            lbl_LootItemName.Size = new System.Drawing.Size(87, 13);
            lbl_LootItemName.TabIndex = 28;
            lbl_LootItemName.Text = Localizer.T("ModNodeDetails.LootItemName");
            // 
            // btn_MaxLevel
            // 
            btn_MaxLevel.BackColor = System.Drawing.Color.White;
            btn_MaxLevel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            btn_MaxLevel.ClickEffectEnabled = true;
            btn_MaxLevel.DefaultColor = System.Drawing.Color.White;
            btn_MaxLevel.HoverColor = System.Drawing.Color.LightGray;
            btn_MaxLevel.Location = new System.Drawing.Point(317, 242);
            btn_MaxLevel.Name = "btn_MaxLevel";
            btn_MaxLevel.Size = new System.Drawing.Size(45, 22);
            btn_MaxLevel.TabIndex = 10;
            btn_MaxLevel.Text = Localizer.T("Common.None");
            btn_MaxLevel.TextColor = System.Drawing.SystemColors.ControlText;
            btn_MaxLevel.TextFont = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            btn_MaxLevel.Click += btn_MaxLevel_Click;
            // 
            // txt_AttachmentName
            // 
            txt_AttachmentName.Location = new System.Drawing.Point(131, 12);
            txt_AttachmentName.Name = "txt_AttachmentName";
            txt_AttachmentName.Size = new System.Drawing.Size(231, 22);
            txt_AttachmentName.TabIndex = 29;
            txt_AttachmentName.TextChanged += txt_AttachmentName_TextChanged;
            // 
            // txt_ModName
            // 
            txt_ModName.Location = new System.Drawing.Point(131, 68);
            txt_ModName.Name = "txt_ModName";
            txt_ModName.Size = new System.Drawing.Size(231, 22);
            txt_ModName.TabIndex = 30;
            txt_ModName.TextChanged += txt_ModName_TextChanged;
            // 
            // txt_LootItemName
            // 
            txt_LootItemName.Location = new System.Drawing.Point(131, 124);
            txt_LootItemName.Name = "txt_LootItemName";
            txt_LootItemName.Size = new System.Drawing.Size(231, 22);
            txt_LootItemName.TabIndex = 31;
            txt_LootItemName.TextChanged += txt_LootItemName_TextChanged;
            // 
            // ModNodeDetails
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            ClientSize = new System.Drawing.Size(374, 356);
            Controls.Add(txt_LootItemName);
            Controls.Add(txt_ModName);
            Controls.Add(txt_AttachmentName);
            Controls.Add(btn_MaxLevel);
            Controls.Add(lbl_LootItemName);
            Controls.Add(lbl_LootItemId);
            Controls.Add(txt_LootItemId);
            Controls.Add(unknown4Box);
            Controls.Add(label9);
            Controls.Add(resolvedItemLabel);
            Controls.Add(label7);
            Controls.Add(lbl_ModId);
            Controls.Add(lbl_AttachmentId);
            Controls.Add(unknown3Box);
            Controls.Add(label8);
            Controls.Add(unknown2Box);
            Controls.Add(label6);
            Controls.Add(unknown1Box);
            Controls.Add(label4);
            Controls.Add(applyCloseButton);
            Controls.Add(txt_ModId);
            Controls.Add(lbl_ModName);
            Controls.Add(txt_AttachmentId);
            Controls.Add(lbl_AttachmentName);
            Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            Name = "ModNodeDetails";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = Localizer.T("ModNodeDetails.Title");
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lbl_AttachmentName;
        private System.Windows.Forms.TextBox txt_AttachmentId;
        private System.Windows.Forms.Label lbl_ModName;
        private System.Windows.Forms.TextBox txt_ModId;
        private ModernButton applyCloseButton;
        private System.Windows.Forms.TextBox unknown1Box;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox unknown2Box;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox unknown3Box;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbl_AttachmentId;
        private System.Windows.Forms.Label lbl_ModId;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.LinkLabel resolvedItemLabel;
        private System.Windows.Forms.TextBox unknown4Box;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbl_LootItemId;
        private System.Windows.Forms.TextBox txt_LootItemId;
        private System.Windows.Forms.Label lbl_LootItemName;
        private ModernButton btn_MaxLevel;
        private System.Windows.Forms.TextBox txt_AttachmentName;
        private System.Windows.Forms.TextBox txt_ModName;
        private System.Windows.Forms.TextBox txt_LootItemName;
    }
}