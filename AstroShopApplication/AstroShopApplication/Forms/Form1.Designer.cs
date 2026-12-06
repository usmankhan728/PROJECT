namespace AstroShopApplication
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Admin = new Button();
            Customer = new Button();
            Exit = new Button();
            PnlLogin = new ReaLTaiizor.Controls.CrownSectionPanel();
            thunderLabel1 = new ReaLTaiizor.Controls.ThunderLabel();
            textbox3 = new ReaLTaiizor.Controls.BigTextBox();
            textbox2 = new ReaLTaiizor.Controls.AloneTextBox();
            textbox1 = new ReaLTaiizor.Controls.AloneTextBox();
            pnlButton = new ReaLTaiizor.Controls.CyberButton();
            pnlButton1 = new ReaLTaiizor.Controls.CyberButton();
            PanelLabel2 = new ReaLTaiizor.Controls.HeaderLabel();
            PanelLabel1 = new ReaLTaiizor.Controls.HeaderLabel();
            cyberTextBox1 = new ReaLTaiizor.Controls.CyberTextBox();
            PnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // Admin
            // 
            Admin.Font = new Font("Showcard Gothic", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Admin.Location = new Point(354, 337);
            Admin.Name = "Admin";
            Admin.Size = new Size(192, 88);
            Admin.TabIndex = 0;
            Admin.Text = "Admin";
            Admin.UseVisualStyleBackColor = true;
            Admin.Click += Admin_Click;
            // 
            // Customer
            // 
            Customer.Font = new Font("Showcard Gothic", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Customer.Location = new Point(552, 337);
            Customer.Name = "Customer";
            Customer.Size = new Size(192, 88);
            Customer.TabIndex = 1;
            Customer.Text = "Customer";
            Customer.UseVisualStyleBackColor = true;
            Customer.Click += Customer_Click;
            // 
            // Exit
            // 
            Exit.Location = new Point(1003, 632);
            Exit.Name = "Exit";
            Exit.Size = new Size(112, 34);
            Exit.TabIndex = 2;
            Exit.Text = "Exit";
            Exit.UseVisualStyleBackColor = true;
            Exit.Click += Exit_Click;
            // 
            // PnlLogin
            // 
            PnlLogin.AutoScrollMargin = new Size(0, 5);
            PnlLogin.BackColor = SystemColors.ScrollBar;
            PnlLogin.BackgroundImageLayout = ImageLayout.Center;
            PnlLogin.BorderStyle = BorderStyle.Fixed3D;
            PnlLogin.Controls.Add(thunderLabel1);
            PnlLogin.Controls.Add(textbox3);
            PnlLogin.Controls.Add(textbox2);
            PnlLogin.Controls.Add(textbox1);
            PnlLogin.Controls.Add(pnlButton);
            PnlLogin.Controls.Add(pnlButton1);
            PnlLogin.Controls.Add(PanelLabel2);
            PnlLogin.Controls.Add(PanelLabel1);
            PnlLogin.Cursor = Cursors.SizeNESW;
            PnlLogin.Location = new Point(256, 250);
            PnlLogin.Name = "PnlLogin";
            PnlLogin.SectionHeader = null;
            PnlLogin.SectionHeaderColor = Color.Empty;
            PnlLogin.SectionHeaderTextColor = Color.Empty;
            PnlLogin.Size = new Size(594, 373);
            PnlLogin.TabIndex = 3;
            PnlLogin.Visible = false;
            // 
            // thunderLabel1
            // 
            thunderLabel1.BackColor = Color.Transparent;
            thunderLabel1.ForeColor = Color.WhiteSmoke;
            thunderLabel1.Location = new Point(204, 237);
            thunderLabel1.Name = "thunderLabel1";
            thunderLabel1.Size = new Size(159, 47);
            thunderLabel1.TabIndex = 9;
            thunderLabel1.Text = "💵📚💸📚💵👋🎉🎉";
            // 
            // textbox3
            // 
            textbox3.BackColor = Color.Transparent;
            textbox3.Font = new Font("Tahoma", 11F);
            textbox3.ForeColor = Color.DimGray;
            textbox3.Image = null;
            textbox3.Location = new Point(135, 315);
            textbox3.MaxLength = 32767;
            textbox3.Multiline = false;
            textbox3.Name = "textbox3";
            textbox3.ReadOnly = true;
            textbox3.Size = new Size(330, 50);
            textbox3.TabIndex = 8;
            textbox3.TextAlignment = HorizontalAlignment.Left;
            textbox3.UseSystemPasswordChar = false;
            // 
            // textbox2
            // 
            textbox2.BackColor = Color.Transparent;
            textbox2.EnabledCalc = true;
            textbox2.Font = new Font("Segoe UI", 9F);
            textbox2.ForeColor = Color.FromArgb(124, 133, 142);
            textbox2.Location = new Point(78, 166);
            textbox2.MaxLength = 32767;
            textbox2.MultiLine = false;
            textbox2.Name = "textbox2";
            textbox2.ReadOnly = false;
            textbox2.Size = new Size(427, 44);
            textbox2.TabIndex = 7;
            textbox2.TextAlign = HorizontalAlignment.Left;
            textbox2.UseSystemPasswordChar = false;
            // 
            // textbox1
            // 
            textbox1.BackColor = Color.Transparent;
            textbox1.EnabledCalc = true;
            textbox1.Font = new Font("Segoe UI", 9F);
            textbox1.ForeColor = Color.FromArgb(124, 133, 142);
            textbox1.Location = new Point(78, 68);
            textbox1.MaxLength = 32767;
            textbox1.MultiLine = false;
            textbox1.Name = "textbox1";
            textbox1.ReadOnly = false;
            textbox1.Size = new Size(427, 44);
            textbox1.TabIndex = 6;
            textbox1.TextAlign = HorizontalAlignment.Left;
            textbox1.UseSystemPasswordChar = false;
            // 
            // pnlButton
            // 
            pnlButton.Alpha = 20;
            pnlButton.AutoValidate = AutoValidate.Disable;
            pnlButton.BackColor = Color.Transparent;
            pnlButton.Background = true;
            pnlButton.Background_WidthPen = 4F;
            pnlButton.BackgroundPen = true;
            pnlButton.ColorBackground = Color.FromArgb(37, 52, 68);
            pnlButton.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            pnlButton.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            pnlButton.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            pnlButton.ColorLighting = Color.FromArgb(29, 200, 238);
            pnlButton.ColorPen_1 = Color.FromArgb(37, 52, 68);
            pnlButton.ColorPen_2 = Color.FromArgb(41, 63, 86);
            pnlButton.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            pnlButton.Effect_1 = true;
            pnlButton.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            pnlButton.Effect_1_Transparency = 25;
            pnlButton.Effect_2 = true;
            pnlButton.Effect_2_ColorBackground = Color.White;
            pnlButton.Effect_2_Transparency = 20;
            pnlButton.Font = new Font("Arial", 11F);
            pnlButton.ForeColor = Color.FromArgb(245, 245, 245);
            pnlButton.Lighting = false;
            pnlButton.LinearGradient_Background = false;
            pnlButton.LinearGradientPen = false;
            pnlButton.Location = new Point(480, 323);
            pnlButton.Name = "pnlButton";
            pnlButton.PenWidth = 15;
            pnlButton.Rounding = true;
            pnlButton.RoundingInt = 70;
            pnlButton.Size = new Size(106, 42);
            pnlButton.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            pnlButton.TabIndex = 5;
            pnlButton.Tag = "Cyber";
            pnlButton.TextButton = "Exit";
            pnlButton.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            pnlButton.Timer_Effect_1 = 5;
            pnlButton.Timer_RGB = 300;
            pnlButton.Click += pnlButton_Click;
            // 
            // pnlButton1
            // 
            pnlButton1.Alpha = 20;
            pnlButton1.BackColor = Color.Transparent;
            pnlButton1.Background = true;
            pnlButton1.Background_WidthPen = 4F;
            pnlButton1.BackgroundPen = true;
            pnlButton1.ColorBackground = Color.FromArgb(37, 52, 68);
            pnlButton1.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            pnlButton1.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            pnlButton1.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            pnlButton1.ColorLighting = Color.FromArgb(29, 200, 238);
            pnlButton1.ColorPen_1 = Color.FromArgb(37, 52, 68);
            pnlButton1.ColorPen_2 = Color.FromArgb(41, 63, 86);
            pnlButton1.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            pnlButton1.Effect_1 = true;
            pnlButton1.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            pnlButton1.Effect_1_Transparency = 25;
            pnlButton1.Effect_2 = true;
            pnlButton1.Effect_2_ColorBackground = Color.White;
            pnlButton1.Effect_2_Transparency = 20;
            pnlButton1.Font = new Font("Arial", 11F);
            pnlButton1.ForeColor = Color.FromArgb(245, 245, 245);
            pnlButton1.Lighting = false;
            pnlButton1.LinearGradient_Background = false;
            pnlButton1.LinearGradientPen = false;
            pnlButton1.Location = new Point(4, 323);
            pnlButton1.Name = "pnlButton1";
            pnlButton1.PenWidth = 15;
            pnlButton1.Rounding = true;
            pnlButton1.RoundingInt = 70;
            pnlButton1.Size = new Size(107, 42);
            pnlButton1.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            pnlButton1.TabIndex = 4;
            pnlButton1.Tag = "Cyber";
            pnlButton1.TextButton = "OK";
            pnlButton1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            pnlButton1.Timer_Effect_1 = 5;
            pnlButton1.Timer_RGB = 300;
            pnlButton1.Click += pnlButton1_Click;
            // 
            // PanelLabel2
            // 
            PanelLabel2.AutoSize = true;
            PanelLabel2.BackColor = Color.DimGray;
            PanelLabel2.BorderStyle = BorderStyle.Fixed3D;
            PanelLabel2.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
            PanelLabel2.ForeColor = Color.FromArgb(255, 255, 255);
            PanelLabel2.Location = new Point(231, 126);
            PanelLabel2.Name = "PanelLabel2";
            PanelLabel2.Size = new Size(118, 28);
            PanelLabel2.TabIndex = 1;
            PanelLabel2.Text = "Password";
            // 
            // PanelLabel1
            // 
            PanelLabel1.AutoSize = true;
            PanelLabel1.BackColor = Color.DimGray;
            PanelLabel1.BorderStyle = BorderStyle.Fixed3D;
            PanelLabel1.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
            PanelLabel1.ForeColor = Color.FromArgb(255, 255, 255);
            PanelLabel1.Location = new Point(231, 37);
            PanelLabel1.Name = "PanelLabel1";
            PanelLabel1.Size = new Size(119, 28);
            PanelLabel1.TabIndex = 0;
            PanelLabel1.Text = "Name     :";
            // 
            // cyberTextBox1
            // 
            cyberTextBox1.Alpha = 20;
            cyberTextBox1.BackColor = Color.Silver;
            cyberTextBox1.Background_WidthPen = 5F;
            cyberTextBox1.BackgroundPen = true;
            cyberTextBox1.ColorBackground = Color.FromArgb(37, 52, 68);
            cyberTextBox1.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            cyberTextBox1.ColorLighting = Color.FromArgb(29, 200, 238);
            cyberTextBox1.ColorPen_1 = Color.FromArgb(29, 200, 238);
            cyberTextBox1.ColorPen_2 = Color.FromArgb(37, 52, 68);
            cyberTextBox1.CyberTextBoxStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            cyberTextBox1.Font = new Font("Arial", 54F);
            cyberTextBox1.ForeColor = Color.FromArgb(245, 245, 245);
            cyberTextBox1.Lighting = false;
            cyberTextBox1.LinearGradientPen = false;
            cyberTextBox1.Location = new Point(12, -7);
            cyberTextBox1.Name = "cyberTextBox1";
            cyberTextBox1.PenWidth = 15;
            cyberTextBox1.RGB = false;
            cyberTextBox1.Rounding = true;
            cyberTextBox1.RoundingInt = 60;
            cyberTextBox1.Size = new Size(1124, 216);
            cyberTextBox1.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            cyberTextBox1.TabIndex = 4;
            cyberTextBox1.Tag = "Cyber";
            cyberTextBox1.TextButton = "🎉ASTRO SHOP💸";
            cyberTextBox1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            cyberTextBox1.Timer_RGB = 300;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1148, 678);
            Controls.Add(cyberTextBox1);
            Controls.Add(PnlLogin);
            Controls.Add(Exit);
            Controls.Add(Customer);
            Controls.Add(Admin);
            Name = "Form1";
            Text = "Form1";
            PnlLogin.ResumeLayout(false);
            PnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button Admin;
        private Button Customer;
        private Button Exit;
        private ReaLTaiizor.Controls.CrownSectionPanel PnlLogin;
        private ReaLTaiizor.Controls.HeaderLabel PanelLabel2;
        private ReaLTaiizor.Controls.HeaderLabel PanelLabel1;
        private ReaLTaiizor.Controls.CyberButton pnlButton1;
        private ReaLTaiizor.Controls.CyberButton pnlButton;
        private ReaLTaiizor.Controls.AloneTextBox textbox1;
        private ReaLTaiizor.Controls.BigTextBox textbox3;
        private ReaLTaiizor.Controls.AloneTextBox textbox2;
        private ReaLTaiizor.Controls.CyberTextBox cyberTextBox1;
        private ReaLTaiizor.Controls.ThunderLabel thunderLabel1;
    }
}
