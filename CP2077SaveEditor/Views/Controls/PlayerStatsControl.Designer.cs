using CP2077SaveEditor.Localization;

namespace CP2077SaveEditor.Views.Controls
{
    partial class PlayerStatsControl
    {
        /// <summary> 
        /// Erforderliche Designervariable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Verwendete Ressourcen bereinigen.
        /// </summary>
        /// <param name="disposing">True, wenn verwaltete Ressourcen gelöscht werden sollen; andernfalls False.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Vom Komponenten-Designer generierter Code

        /// <summary> 
        /// Erforderliche Methode für die Designerunterstützung. 
        /// Der Inhalt der Methode darf nicht mit dem Code-Editor geändert werden.
        /// </summary>
        private void InitializeComponent()
        {
            additionalPlayerStatsButton = new ModernButton();
            soloUpDown = new System.Windows.Forms.NumericUpDown();
            shinobiUpDown = new System.Windows.Forms.NumericUpDown();
            netrunnerUpDown = new System.Windows.Forms.NumericUpDown();
            assassineUpDown = new System.Windows.Forms.NumericUpDown();
            perkPointsUpDown = new System.Windows.Forms.NumericUpDown();
            attrPointsUpDown = new System.Windows.Forms.NumericUpDown();
            lifePathBox = new System.Windows.Forms.ComboBox();
            lifePathPictureBox = new System.Windows.Forms.PictureBox();
            coolUpDown = new System.Windows.Forms.NumericUpDown();
            intelligenceUpDown = new System.Windows.Forms.NumericUpDown();
            technicalAbilityUpDown = new System.Windows.Forms.NumericUpDown();
            bodyUpDown = new System.Windows.Forms.NumericUpDown();
            reflexesUpDown = new System.Windows.Forms.NumericUpDown();
            streetCredUpDown = new System.Windows.Forms.NumericUpDown();
            levelUpDown = new System.Windows.Forms.NumericUpDown();
            techieUpDown = new System.Windows.Forms.NumericUpDown();
            relicUpDown = new System.Windows.Forms.NumericUpDown();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            label3 = new System.Windows.Forms.Label();
            label4 = new System.Windows.Forms.Label();
            label5 = new System.Windows.Forms.Label();
            label6 = new System.Windows.Forms.Label();
            label7 = new System.Windows.Forms.Label();
            label8 = new System.Windows.Forms.Label();
            label9 = new System.Windows.Forms.Label();
            label10 = new System.Windows.Forms.Label();
            label11 = new System.Windows.Forms.Label();
            label12 = new System.Windows.Forms.Label();
            label13 = new System.Windows.Forms.Label();
            label14 = new System.Windows.Forms.Label();
            label15 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)soloUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)shinobiUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)netrunnerUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)assassineUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)perkPointsUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)attrPointsUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)lifePathPictureBox).BeginInit();
            ((System.ComponentModel.ISupportInitialize)coolUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)intelligenceUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)technicalAbilityUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)bodyUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)reflexesUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)streetCredUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)levelUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)techieUpDown).BeginInit();
            ((System.ComponentModel.ISupportInitialize)relicUpDown).BeginInit();
            SuspendLayout();
            // 
            // additionalPlayerStatsButton
            // 
            additionalPlayerStatsButton.BackColor = System.Drawing.Color.LightGray;
            additionalPlayerStatsButton.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            additionalPlayerStatsButton.ClickEffectEnabled = true;
            additionalPlayerStatsButton.DefaultColor = System.Drawing.Color.LightGray;
            additionalPlayerStatsButton.HoverColor = System.Drawing.Color.Silver;
            additionalPlayerStatsButton.Location = new System.Drawing.Point(366, 411);
            additionalPlayerStatsButton.Name = "additionalPlayerStatsButton";
            additionalPlayerStatsButton.Size = new System.Drawing.Size(124, 24);
            additionalPlayerStatsButton.TabIndex = 58;
            additionalPlayerStatsButton.Text = Localizer.T("PlayerStats.EditAdditionalStats");
            additionalPlayerStatsButton.TextColor = System.Drawing.SystemColors.ControlText;
            additionalPlayerStatsButton.TextFont = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            additionalPlayerStatsButton.Click += additionalPlayerStatsButton_Click;
            // 
            // soloUpDown
            // 
            soloUpDown.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            soloUpDown.Location = new System.Drawing.Point(704, 253);
            soloUpDown.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            soloUpDown.Name = "soloUpDown";
            soloUpDown.Size = new System.Drawing.Size(31, 19);
            soloUpDown.TabIndex = 50;
            // 
            // shinobiUpDown
            // 
            shinobiUpDown.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            shinobiUpDown.Location = new System.Drawing.Point(704, 225);
            shinobiUpDown.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            shinobiUpDown.Name = "shinobiUpDown";
            shinobiUpDown.Size = new System.Drawing.Size(31, 19);
            shinobiUpDown.TabIndex = 49;
            // 
            // netrunnerUpDown
            // 
            netrunnerUpDown.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            netrunnerUpDown.Location = new System.Drawing.Point(704, 198);
            netrunnerUpDown.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            netrunnerUpDown.Name = "netrunnerUpDown";
            netrunnerUpDown.Size = new System.Drawing.Size(31, 19);
            netrunnerUpDown.TabIndex = 47;
            // 
            // assassineUpDown
            // 
            assassineUpDown.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            assassineUpDown.Location = new System.Drawing.Point(704, 169);
            assassineUpDown.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            assassineUpDown.Name = "assassineUpDown";
            assassineUpDown.Size = new System.Drawing.Size(31, 19);
            assassineUpDown.TabIndex = 46;
            // 
            // perkPointsUpDown
            // 
            perkPointsUpDown.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            perkPointsUpDown.Location = new System.Drawing.Point(44, 310);
            perkPointsUpDown.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            perkPointsUpDown.Name = "perkPointsUpDown";
            perkPointsUpDown.Size = new System.Drawing.Size(45, 25);
            perkPointsUpDown.TabIndex = 45;
            // 
            // attrPointsUpDown
            // 
            attrPointsUpDown.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            attrPointsUpDown.Location = new System.Drawing.Point(44, 266);
            attrPointsUpDown.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            attrPointsUpDown.Name = "attrPointsUpDown";
            attrPointsUpDown.Size = new System.Drawing.Size(45, 25);
            attrPointsUpDown.TabIndex = 44;
            // 
            // lifePathBox
            // 
            lifePathBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            lifePathBox.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            lifePathBox.FormattingEnabled = true;
            lifePathBox.Location = new System.Drawing.Point(366, 191);
            lifePathBox.Name = "lifePathBox";
            lifePathBox.Size = new System.Drawing.Size(124, 21);
            lifePathBox.TabIndex = 43;
            lifePathBox.SelectedIndexChanged += lifePathBox_SelectedIndexChanged;
            // 
            // lifePathPictureBox
            // 
            lifePathPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            lifePathPictureBox.Location = new System.Drawing.Point(366, 217);
            lifePathPictureBox.Name = "lifePathPictureBox";
            lifePathPictureBox.Size = new System.Drawing.Size(124, 188);
            lifePathPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            lifePathPictureBox.TabIndex = 42;
            lifePathPictureBox.TabStop = false;
            // 
            // coolUpDown
            // 
            coolUpDown.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            coolUpDown.Location = new System.Drawing.Point(583, 448);
            coolUpDown.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            coolUpDown.Name = "coolUpDown";
            coolUpDown.Size = new System.Drawing.Size(45, 27);
            coolUpDown.TabIndex = 38;
            coolUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // intelligenceUpDown
            // 
            intelligenceUpDown.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            intelligenceUpDown.Location = new System.Drawing.Point(279, 448);
            intelligenceUpDown.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            intelligenceUpDown.Name = "intelligenceUpDown";
            intelligenceUpDown.Size = new System.Drawing.Size(45, 27);
            intelligenceUpDown.TabIndex = 41;
            intelligenceUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // technicalAbilityUpDown
            // 
            technicalAbilityUpDown.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            technicalAbilityUpDown.Location = new System.Drawing.Point(583, 159);
            technicalAbilityUpDown.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            technicalAbilityUpDown.Name = "technicalAbilityUpDown";
            technicalAbilityUpDown.Size = new System.Drawing.Size(45, 27);
            technicalAbilityUpDown.TabIndex = 40;
            technicalAbilityUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // bodyUpDown
            // 
            bodyUpDown.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            bodyUpDown.Location = new System.Drawing.Point(282, 159);
            bodyUpDown.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            bodyUpDown.Name = "bodyUpDown";
            bodyUpDown.Size = new System.Drawing.Size(45, 27);
            bodyUpDown.TabIndex = 39;
            bodyUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // reflexesUpDown
            // 
            reflexesUpDown.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            reflexesUpDown.Location = new System.Drawing.Point(425, 73);
            reflexesUpDown.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            reflexesUpDown.Name = "reflexesUpDown";
            reflexesUpDown.Size = new System.Drawing.Size(45, 27);
            reflexesUpDown.TabIndex = 37;
            reflexesUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // streetCredUpDown
            // 
            streetCredUpDown.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            streetCredUpDown.Location = new System.Drawing.Point(116, 25);
            streetCredUpDown.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            streetCredUpDown.Name = "streetCredUpDown";
            streetCredUpDown.Size = new System.Drawing.Size(45, 27);
            streetCredUpDown.TabIndex = 36;
            streetCredUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // levelUpDown
            // 
            levelUpDown.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            levelUpDown.Location = new System.Drawing.Point(15, 25);
            levelUpDown.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            levelUpDown.Name = "levelUpDown";
            levelUpDown.Size = new System.Drawing.Size(45, 27);
            levelUpDown.TabIndex = 35;
            levelUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // techieUpDown
            // 
            techieUpDown.Font = new System.Drawing.Font("Segoe UI", 6.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            techieUpDown.Location = new System.Drawing.Point(704, 279);
            techieUpDown.Maximum = new decimal(new int[] { 60, 0, 0, 0 });
            techieUpDown.Name = "techieUpDown";
            techieUpDown.Size = new System.Drawing.Size(31, 19);
            techieUpDown.TabIndex = 51;
            // 
            // relicUpDown
            // 
            relicUpDown.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            relicUpDown.Location = new System.Drawing.Point(44, 354);
            relicUpDown.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            relicUpDown.Name = "relicUpDown";
            relicUpDown.Size = new System.Drawing.Size(45, 25);
            relicUpDown.TabIndex = 59;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(741, 169);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(83, 15);
            label1.TabIndex = 60;
            label1.Text = Localizer.T("PlayerStats.AttributeHeadhunter");
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(741, 198);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(74, 15);
            label2.TabIndex = 61;
            label2.Text = Localizer.T("PlayerStats.AttributeNetrunner");
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new System.Drawing.Point(741, 229);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(53, 15);
            label3.TabIndex = 62;
            label3.Text = Localizer.T("PlayerStats.AttributeShinobi");
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new System.Drawing.Point(741, 257);
            label4.Name = "label4";
            label4.Size = new System.Drawing.Size(37, 15);
            label4.TabIndex = 63;
            label4.Text = Localizer.T("PlayerStats.AttributeSolo");
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new System.Drawing.Point(741, 283);
            label5.Name = "label5";
            label5.Size = new System.Drawing.Size(61, 15);
            label5.TabIndex = 64;
            label5.Text = Localizer.T("PlayerStats.AttributeEngineer");
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new System.Drawing.Point(417, 55);
            label6.Name = "label6";
            label6.Size = new System.Drawing.Size(57, 15);
            label6.TabIndex = 65;
            label6.Text = Localizer.T("PlayerStats.Reflexes");
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new System.Drawing.Point(285, 141);
            label7.Name = "label7";
            label7.Size = new System.Drawing.Size(38, 15);
            label7.TabIndex = 66;
            label7.Text = Localizer.T("PlayerStats.Body");
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new System.Drawing.Point(259, 430);
            label8.Name = "label8";
            label8.Size = new System.Drawing.Size(83, 15);
            label8.TabIndex = 67;
            label8.Text = Localizer.T("PlayerStats.Intelligence");
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new System.Drawing.Point(545, 141);
            label9.Name = "label9";
            label9.Size = new System.Drawing.Size(113, 15);
            label9.TabIndex = 68;
            label9.Text = Localizer.T("PlayerStats.TechnicalAbility");
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new System.Drawing.Point(586, 430);
            label10.Name = "label10";
            label10.Size = new System.Drawing.Size(39, 15);
            label10.TabIndex = 69;
            label10.Text = Localizer.T("PlayerStats.Cool");
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new System.Drawing.Point(95, 270);
            label11.Name = "label11";
            label11.Size = new System.Drawing.Size(106, 15);
            label11.TabIndex = 70;
            label11.Text = Localizer.T("PlayerStats.AttributePoints");
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new System.Drawing.Point(95, 314);
            label12.Name = "label12";
            label12.Size = new System.Drawing.Size(77, 15);
            label12.TabIndex = 71;
            label12.Text = Localizer.T("PlayerStats.PerkPoints");
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new System.Drawing.Point(95, 358);
            label13.Name = "label13";
            label13.Size = new System.Drawing.Size(80, 15);
            label13.TabIndex = 72;
            label13.Text = Localizer.T("PlayerStats.RelicPoints");
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new System.Drawing.Point(66, 31);
            label14.Name = "label14";
            label14.Size = new System.Drawing.Size(38, 15);
            label14.TabIndex = 73;
            label14.Text = Localizer.T("PlayerStats.Level");
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new System.Drawing.Point(167, 31);
            label15.Name = "label15";
            label15.Size = new System.Drawing.Size(76, 15);
            label15.TabIndex = 74;
            label15.Text = Localizer.T("PlayerStats.StreetCred");
            // 
            // PlayerStatsControl
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.White;
            BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(relicUpDown);
            Controls.Add(additionalPlayerStatsButton);
            Controls.Add(techieUpDown);
            Controls.Add(soloUpDown);
            Controls.Add(shinobiUpDown);
            Controls.Add(netrunnerUpDown);
            Controls.Add(assassineUpDown);
            Controls.Add(perkPointsUpDown);
            Controls.Add(attrPointsUpDown);
            Controls.Add(lifePathBox);
            Controls.Add(lifePathPictureBox);
            Controls.Add(coolUpDown);
            Controls.Add(intelligenceUpDown);
            Controls.Add(technicalAbilityUpDown);
            Controls.Add(bodyUpDown);
            Controls.Add(reflexesUpDown);
            Controls.Add(streetCredUpDown);
            Controls.Add(levelUpDown);
            Name = "PlayerStatsControl";
            Size = new System.Drawing.Size(851, 548);
            ((System.ComponentModel.ISupportInitialize)soloUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)shinobiUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)netrunnerUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)assassineUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)perkPointsUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)attrPointsUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)lifePathPictureBox).EndInit();
            ((System.ComponentModel.ISupportInitialize)coolUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)intelligenceUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)technicalAbilityUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)bodyUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)reflexesUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)streetCredUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)levelUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)techieUpDown).EndInit();
            ((System.ComponentModel.ISupportInitialize)relicUpDown).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ModernButton additionalPlayerStatsButton;
        private System.Windows.Forms.NumericUpDown techieUpDown;
        private System.Windows.Forms.NumericUpDown soloUpDown;
        private System.Windows.Forms.NumericUpDown shinobiUpDown;
        private System.Windows.Forms.NumericUpDown netrunnerUpDown;
        private System.Windows.Forms.NumericUpDown assassineUpDown;
        private System.Windows.Forms.NumericUpDown perkPointsUpDown;
        private System.Windows.Forms.NumericUpDown attrPointsUpDown;
        private System.Windows.Forms.ComboBox lifePathBox;
        private System.Windows.Forms.PictureBox lifePathPictureBox;
        private System.Windows.Forms.NumericUpDown coolUpDown;
        private System.Windows.Forms.NumericUpDown intelligenceUpDown;
        private System.Windows.Forms.NumericUpDown technicalAbilityUpDown;
        private System.Windows.Forms.NumericUpDown bodyUpDown;
        private System.Windows.Forms.NumericUpDown reflexesUpDown;
        private System.Windows.Forms.NumericUpDown streetCredUpDown;
        private System.Windows.Forms.NumericUpDown levelUpDown;
        private System.Windows.Forms.NumericUpDown relicUpDown;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
    }
}
