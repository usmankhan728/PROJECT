namespace AstroShopApplication.Forms
{
    partial class AdminForm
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
            bigLabel1 = new ReaLTaiizor.Controls.BigLabel();
            adminbtn4 = new ReaLTaiizor.Controls.CyberButton();
            adminbtn2 = new ReaLTaiizor.Controls.CyberButton();
            adminbtn3 = new ReaLTaiizor.Controls.CyberButton();
            adminbtn1 = new ReaLTaiizor.Controls.CyberButton();
            ProductsTable = new DataGridView();
            name = new DataGridViewTextBoxColumn();
            price = new DataGridViewTextBoxColumn();
            warranty = new DataGridViewTextBoxColumn();
            discount = new DataGridViewTextBoxColumn();
            deliveryCharges = new DataGridViewTextBoxColumn();
            headerLabel1 = new ReaLTaiizor.Controls.HeaderLabel();
            AdminExitBtn = new ReaLTaiizor.Controls.CyberButton();
            AddPanel = new Panel();
            saveBtn = new ReaLTaiizor.Controls.Button();
            TextBoxPrice = new ReaLTaiizor.Controls.DreamTextBox();
            TextBoxCharges = new ReaLTaiizor.Controls.DreamTextBox();
            dungeonLabel1 = new ReaLTaiizor.Controls.DungeonLabel();
            TextBoxDiscount = new ReaLTaiizor.Controls.DreamTextBox();
            TextBoxWarranty = new ReaLTaiizor.Controls.DreamTextBox();
            TextBoxName = new ReaLTaiizor.Controls.DreamTextBox();
            metroLabel5 = new ReaLTaiizor.Controls.MetroLabel();
            metroLabel4 = new ReaLTaiizor.Controls.MetroLabel();
            metroLabel3 = new ReaLTaiizor.Controls.MetroLabel();
            metroLabel2 = new ReaLTaiizor.Controls.MetroLabel();
            metroLabel1 = new ReaLTaiizor.Controls.MetroLabel();
            RemovePanel = new Panel();
            spaceBorderLabel1 = new ReaLTaiizor.Controls.SpaceBorderLabel();
            label1 = new Label();
            TextBoxRemove = new TextBox();
            button2 = new Button();
            button1 = new Button();
            UpdatePanel = new Panel();
            textBoxUpdatePrice = new TextBox();
            label3 = new Label();
            spaceBorderLabel2 = new ReaLTaiizor.Controls.SpaceBorderLabel();
            label2 = new Label();
            textBoxUpdate = new TextBox();
            buttonUpdate = new Button();
            updateCancelBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)ProductsTable).BeginInit();
            AddPanel.SuspendLayout();
            RemovePanel.SuspendLayout();
            UpdatePanel.SuspendLayout();
            SuspendLayout();
            // 
            // bigLabel1
            // 
            bigLabel1.AutoSize = true;
            bigLabel1.BackColor = Color.Transparent;
            bigLabel1.Font = new Font("Broadway", 25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            bigLabel1.ForeColor = Color.Black;
            bigLabel1.Location = new Point(246, 9);
            bigLabel1.Name = "bigLabel1";
            bigLabel1.Size = new Size(449, 57);
            bigLabel1.TabIndex = 0;
            bigLabel1.Text = "👋Hey Admin👋";
            // 
            // adminbtn4
            // 
            adminbtn4.Alpha = 20;
            adminbtn4.BackColor = Color.Black;
            adminbtn4.Background = true;
            adminbtn4.Background_WidthPen = 4F;
            adminbtn4.BackgroundPen = true;
            adminbtn4.ColorBackground = Color.FromArgb(37, 52, 68);
            adminbtn4.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            adminbtn4.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            adminbtn4.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            adminbtn4.ColorLighting = Color.FromArgb(29, 200, 238);
            adminbtn4.ColorPen_1 = Color.FromArgb(37, 52, 68);
            adminbtn4.ColorPen_2 = Color.FromArgb(41, 63, 86);
            adminbtn4.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            adminbtn4.Effect_1 = true;
            adminbtn4.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            adminbtn4.Effect_1_Transparency = 25;
            adminbtn4.Effect_2 = true;
            adminbtn4.Effect_2_ColorBackground = Color.White;
            adminbtn4.Effect_2_Transparency = 20;
            adminbtn4.Font = new Font("Arial", 11F);
            adminbtn4.ForeColor = Color.FromArgb(245, 245, 245);
            adminbtn4.Lighting = false;
            adminbtn4.LinearGradient_Background = false;
            adminbtn4.LinearGradientPen = false;
            adminbtn4.Location = new Point(767, 93);
            adminbtn4.Name = "adminbtn4";
            adminbtn4.PenWidth = 15;
            adminbtn4.Rounding = true;
            adminbtn4.RoundingInt = 70;
            adminbtn4.Size = new Size(160, 68);
            adminbtn4.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            adminbtn4.TabIndex = 4;
            adminbtn4.Tag = "Cyber";
            adminbtn4.TextButton = "Update Price";
            adminbtn4.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            adminbtn4.Timer_Effect_1 = 5;
            adminbtn4.Timer_RGB = 300;
            adminbtn4.Click += adminbtn4_Click;
            // 
            // adminbtn2
            // 
            adminbtn2.Alpha = 20;
            adminbtn2.BackColor = Color.Black;
            adminbtn2.Background = true;
            adminbtn2.Background_WidthPen = 4F;
            adminbtn2.BackgroundPen = true;
            adminbtn2.ColorBackground = Color.FromArgb(37, 52, 68);
            adminbtn2.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            adminbtn2.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            adminbtn2.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            adminbtn2.ColorLighting = Color.FromArgb(29, 200, 238);
            adminbtn2.ColorPen_1 = Color.FromArgb(37, 52, 68);
            adminbtn2.ColorPen_2 = Color.FromArgb(41, 63, 86);
            adminbtn2.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            adminbtn2.Effect_1 = true;
            adminbtn2.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            adminbtn2.Effect_1_Transparency = 25;
            adminbtn2.Effect_2 = true;
            adminbtn2.Effect_2_ColorBackground = Color.White;
            adminbtn2.Effect_2_Transparency = 20;
            adminbtn2.Font = new Font("Arial", 11F);
            adminbtn2.ForeColor = Color.FromArgb(245, 245, 245);
            adminbtn2.Lighting = false;
            adminbtn2.LinearGradient_Background = false;
            adminbtn2.LinearGradientPen = false;
            adminbtn2.Location = new Point(264, 93);
            adminbtn2.Name = "adminbtn2";
            adminbtn2.PenWidth = 15;
            adminbtn2.Rounding = true;
            adminbtn2.RoundingInt = 70;
            adminbtn2.Size = new Size(160, 68);
            adminbtn2.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            adminbtn2.TabIndex = 5;
            adminbtn2.Tag = "Cyber";
            adminbtn2.TextButton = "Add Data";
            adminbtn2.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            adminbtn2.Timer_Effect_1 = 5;
            adminbtn2.Timer_RGB = 300;
            adminbtn2.Click += adminbtn2_Click;
            // 
            // adminbtn3
            // 
            adminbtn3.Alpha = 20;
            adminbtn3.BackColor = Color.Black;
            adminbtn3.Background = true;
            adminbtn3.Background_WidthPen = 4F;
            adminbtn3.BackgroundPen = true;
            adminbtn3.ColorBackground = Color.FromArgb(37, 52, 68);
            adminbtn3.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            adminbtn3.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            adminbtn3.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            adminbtn3.ColorLighting = Color.FromArgb(29, 200, 238);
            adminbtn3.ColorPen_1 = Color.FromArgb(37, 52, 68);
            adminbtn3.ColorPen_2 = Color.FromArgb(41, 63, 86);
            adminbtn3.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            adminbtn3.Effect_1 = true;
            adminbtn3.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            adminbtn3.Effect_1_Transparency = 25;
            adminbtn3.Effect_2 = true;
            adminbtn3.Effect_2_ColorBackground = Color.White;
            adminbtn3.Effect_2_Transparency = 20;
            adminbtn3.Font = new Font("Arial", 11F);
            adminbtn3.ForeColor = Color.FromArgb(245, 245, 245);
            adminbtn3.Lighting = false;
            adminbtn3.LinearGradient_Background = false;
            adminbtn3.LinearGradientPen = false;
            adminbtn3.Location = new Point(535, 93);
            adminbtn3.Name = "adminbtn3";
            adminbtn3.PenWidth = 15;
            adminbtn3.Rounding = true;
            adminbtn3.RoundingInt = 70;
            adminbtn3.Size = new Size(160, 68);
            adminbtn3.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            adminbtn3.TabIndex = 6;
            adminbtn3.Tag = "Cyber";
            adminbtn3.TextButton = "Remove Data";
            adminbtn3.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            adminbtn3.Timer_Effect_1 = 5;
            adminbtn3.Timer_RGB = 300;
            adminbtn3.Click += adminbtn3_Click;
            // 
            // adminbtn1
            // 
            adminbtn1.Alpha = 20;
            adminbtn1.BackColor = Color.Black;
            adminbtn1.Background = true;
            adminbtn1.Background_WidthPen = 4F;
            adminbtn1.BackgroundPen = true;
            adminbtn1.ColorBackground = Color.FromArgb(37, 52, 68);
            adminbtn1.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            adminbtn1.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            adminbtn1.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            adminbtn1.ColorLighting = Color.FromArgb(29, 200, 238);
            adminbtn1.ColorPen_1 = Color.FromArgb(37, 52, 68);
            adminbtn1.ColorPen_2 = Color.FromArgb(41, 63, 86);
            adminbtn1.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            adminbtn1.Effect_1 = true;
            adminbtn1.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            adminbtn1.Effect_1_Transparency = 25;
            adminbtn1.Effect_2 = true;
            adminbtn1.Effect_2_ColorBackground = Color.White;
            adminbtn1.Effect_2_Transparency = 20;
            adminbtn1.Font = new Font("Arial", 11F);
            adminbtn1.ForeColor = Color.WhiteSmoke;
            adminbtn1.Lighting = false;
            adminbtn1.LinearGradient_Background = false;
            adminbtn1.LinearGradientPen = false;
            adminbtn1.Location = new Point(12, 93);
            adminbtn1.Name = "adminbtn1";
            adminbtn1.PenWidth = 15;
            adminbtn1.Rounding = true;
            adminbtn1.RoundingInt = 70;
            adminbtn1.Size = new Size(160, 68);
            adminbtn1.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            adminbtn1.TabIndex = 7;
            adminbtn1.Tag = "Cyber";
            adminbtn1.TextButton = "Veiw Data";
            adminbtn1.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            adminbtn1.Timer_Effect_1 = 5;
            adminbtn1.Timer_RGB = 300;
            adminbtn1.Click += adminbtn1_Click_1;
            // 
            // ProductsTable
            // 
            ProductsTable.BackgroundColor = SystemColors.ButtonHighlight;
            ProductsTable.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ProductsTable.Columns.AddRange(new DataGridViewColumn[] { name, price, warranty, discount, deliveryCharges });
            ProductsTable.Location = new Point(92, 269);
            ProductsTable.Name = "ProductsTable";
            ProductsTable.ReadOnly = true;
            ProductsTable.RowHeadersVisible = false;
            ProductsTable.RowHeadersWidth = 62;
            ProductsTable.Size = new Size(755, 225);
            ProductsTable.TabIndex = 8;
            // 
            // name
            // 
            name.DataPropertyName = "name";
            name.HeaderText = "Name";
            name.MinimumWidth = 8;
            name.Name = "name";
            name.ReadOnly = true;
            name.Width = 150;
            // 
            // price
            // 
            price.DataPropertyName = "price";
            price.HeaderText = "Price";
            price.MinimumWidth = 8;
            price.Name = "price";
            price.ReadOnly = true;
            price.Width = 150;
            // 
            // warranty
            // 
            warranty.DataPropertyName = "warranty";
            warranty.HeaderText = "Warranty";
            warranty.MinimumWidth = 8;
            warranty.Name = "warranty";
            warranty.ReadOnly = true;
            warranty.Width = 150;
            // 
            // discount
            // 
            discount.DataPropertyName = "discount";
            discount.HeaderText = "Discount";
            discount.MinimumWidth = 8;
            discount.Name = "discount";
            discount.ReadOnly = true;
            discount.Width = 150;
            // 
            // deliveryCharges
            // 
            deliveryCharges.DataPropertyName = "deliveryCharges";
            deliveryCharges.HeaderText = "DeliveryCharges";
            deliveryCharges.MinimumWidth = 8;
            deliveryCharges.Name = "deliveryCharges";
            deliveryCharges.ReadOnly = true;
            deliveryCharges.Width = 150;
            // 
            // headerLabel1
            // 
            headerLabel1.AutoSize = true;
            headerLabel1.BackColor = Color.Transparent;
            headerLabel1.BorderStyle = BorderStyle.FixedSingle;
            headerLabel1.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);
            headerLabel1.ForeColor = Color.Black;
            headerLabel1.Location = new Point(410, 238);
            headerLabel1.Name = "headerLabel1";
            headerLabel1.Size = new Size(108, 28);
            headerLabel1.TabIndex = 9;
            headerLabel1.Text = "Products";
            // 
            // AdminExitBtn
            // 
            AdminExitBtn.Alpha = 20;
            AdminExitBtn.BackColor = Color.Transparent;
            AdminExitBtn.Background = true;
            AdminExitBtn.Background_WidthPen = 4F;
            AdminExitBtn.BackgroundPen = true;
            AdminExitBtn.ColorBackground = Color.FromArgb(37, 52, 68);
            AdminExitBtn.ColorBackground_1 = Color.FromArgb(37, 52, 68);
            AdminExitBtn.ColorBackground_2 = Color.FromArgb(41, 63, 86);
            AdminExitBtn.ColorBackground_Pen = Color.FromArgb(29, 200, 238);
            AdminExitBtn.ColorLighting = Color.FromArgb(29, 200, 238);
            AdminExitBtn.ColorPen_1 = Color.FromArgb(37, 52, 68);
            AdminExitBtn.ColorPen_2 = Color.FromArgb(41, 63, 86);
            AdminExitBtn.CyberButtonStyle = ReaLTaiizor.Enum.Cyber.StateStyle.Custom;
            AdminExitBtn.Effect_1 = true;
            AdminExitBtn.Effect_1_ColorBackground = Color.FromArgb(29, 200, 238);
            AdminExitBtn.Effect_1_Transparency = 25;
            AdminExitBtn.Effect_2 = true;
            AdminExitBtn.Effect_2_ColorBackground = Color.White;
            AdminExitBtn.Effect_2_Transparency = 20;
            AdminExitBtn.Font = new Font("Arial", 11F);
            AdminExitBtn.ForeColor = Color.FromArgb(245, 245, 245);
            AdminExitBtn.Lighting = false;
            AdminExitBtn.LinearGradient_Background = false;
            AdminExitBtn.LinearGradientPen = false;
            AdminExitBtn.Location = new Point(445, 518);
            AdminExitBtn.Name = "AdminExitBtn";
            AdminExitBtn.PenWidth = 15;
            AdminExitBtn.Rounding = true;
            AdminExitBtn.RoundingInt = 70;
            AdminExitBtn.Size = new Size(73, 53);
            AdminExitBtn.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            AdminExitBtn.TabIndex = 10;
            AdminExitBtn.Tag = "Cyber";
            AdminExitBtn.TextButton = "Exit";
            AdminExitBtn.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            AdminExitBtn.Timer_Effect_1 = 5;
            AdminExitBtn.Timer_RGB = 300;
            AdminExitBtn.Click += AdminExitBtn_Click;
            // 
            // AddPanel
            // 
            AddPanel.BackColor = Color.FromArgb(60, 63, 65);
            AddPanel.Controls.Add(saveBtn);
            AddPanel.Controls.Add(TextBoxPrice);
            AddPanel.Controls.Add(TextBoxCharges);
            AddPanel.Controls.Add(dungeonLabel1);
            AddPanel.Controls.Add(TextBoxDiscount);
            AddPanel.Controls.Add(TextBoxWarranty);
            AddPanel.Controls.Add(TextBoxName);
            AddPanel.Controls.Add(metroLabel5);
            AddPanel.Controls.Add(metroLabel4);
            AddPanel.Controls.Add(metroLabel3);
            AddPanel.Controls.Add(metroLabel2);
            AddPanel.Controls.Add(metroLabel1);
            AddPanel.Location = new Point(3, 219);
            AddPanel.Name = "AddPanel";
            AddPanel.Size = new Size(935, 293);
            AddPanel.TabIndex = 11;
            AddPanel.Visible = false;
            // 
            // saveBtn
            // 
            saveBtn.BackColor = Color.Transparent;
            saveBtn.BorderColor = Color.FromArgb(32, 34, 37);
            saveBtn.EnteredBorderColor = Color.FromArgb(165, 37, 37);
            saveBtn.EnteredColor = Color.FromArgb(32, 34, 37);
            saveBtn.Font = new Font("Microsoft Sans Serif", 12F);
            saveBtn.Image = null;
            saveBtn.ImageAlign = ContentAlignment.MiddleLeft;
            saveBtn.InactiveColor = Color.FromArgb(32, 34, 37);
            saveBtn.Location = new Point(821, 242);
            saveBtn.Name = "saveBtn";
            saveBtn.PressedBorderColor = Color.FromArgb(165, 37, 37);
            saveBtn.PressedColor = Color.FromArgb(165, 37, 37);
            saveBtn.Size = new Size(85, 44);
            saveBtn.TabIndex = 24;
            saveBtn.Text = "Save";
            saveBtn.TextAlignment = StringAlignment.Center;
            saveBtn.Click += saveBtn_Click;
            // 
            // TextBoxPrice
            // 
            TextBoxPrice.BackColor = Color.FromArgb(41, 41, 41);
            TextBoxPrice.BorderStyle = BorderStyle.FixedSingle;
            TextBoxPrice.ColorA = Color.FromArgb(31, 31, 31);
            TextBoxPrice.ColorB = Color.FromArgb(41, 41, 41);
            TextBoxPrice.ColorC = Color.FromArgb(51, 51, 51);
            TextBoxPrice.ColorD = Color.FromArgb(0, 0, 0, 0);
            TextBoxPrice.ColorE = Color.FromArgb(25, 255, 255, 255);
            TextBoxPrice.ColorF = Color.Black;
            TextBoxPrice.ForeColor = Color.FromArgb(40, 218, 255);
            TextBoxPrice.Location = new Point(261, 78);
            TextBoxPrice.Name = "TextBoxPrice";
            TextBoxPrice.Size = new Size(655, 31);
            TextBoxPrice.TabIndex = 22;
            // 
            // TextBoxCharges
            // 
            TextBoxCharges.BackColor = Color.FromArgb(41, 41, 41);
            TextBoxCharges.BorderStyle = BorderStyle.FixedSingle;
            TextBoxCharges.ColorA = Color.FromArgb(31, 31, 31);
            TextBoxCharges.ColorB = Color.FromArgb(41, 41, 41);
            TextBoxCharges.ColorC = Color.FromArgb(51, 51, 51);
            TextBoxCharges.ColorD = Color.FromArgb(0, 0, 0, 0);
            TextBoxCharges.ColorE = Color.FromArgb(25, 255, 255, 255);
            TextBoxCharges.ColorF = Color.Black;
            TextBoxCharges.ForeColor = Color.FromArgb(40, 218, 255);
            TextBoxCharges.Location = new Point(261, 192);
            TextBoxCharges.Name = "TextBoxCharges";
            TextBoxCharges.Size = new Size(655, 31);
            TextBoxCharges.TabIndex = 21;
            // 
            // dungeonLabel1
            // 
            dungeonLabel1.AutoSize = true;
            dungeonLabel1.BackColor = Color.Transparent;
            dungeonLabel1.BorderStyle = BorderStyle.Fixed3D;
            dungeonLabel1.Font = new Font("Showcard Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dungeonLabel1.ForeColor = Color.Black;
            dungeonLabel1.Location = new Point(331, 4);
            dungeonLabel1.Name = "dungeonLabel1";
            dungeonLabel1.Size = new Size(255, 32);
            dungeonLabel1.TabIndex = 12;
            dungeonLabel1.Text = "Add New Product";
            // 
            // TextBoxDiscount
            // 
            TextBoxDiscount.BackColor = Color.FromArgb(41, 41, 41);
            TextBoxDiscount.BorderStyle = BorderStyle.FixedSingle;
            TextBoxDiscount.ColorA = Color.FromArgb(31, 31, 31);
            TextBoxDiscount.ColorB = Color.FromArgb(41, 41, 41);
            TextBoxDiscount.ColorC = Color.FromArgb(51, 51, 51);
            TextBoxDiscount.ColorD = Color.FromArgb(0, 0, 0, 0);
            TextBoxDiscount.ColorE = Color.FromArgb(25, 255, 255, 255);
            TextBoxDiscount.ColorF = Color.Black;
            TextBoxDiscount.ForeColor = Color.FromArgb(40, 218, 255);
            TextBoxDiscount.Location = new Point(261, 154);
            TextBoxDiscount.Name = "TextBoxDiscount";
            TextBoxDiscount.Size = new Size(655, 31);
            TextBoxDiscount.TabIndex = 20;
            // 
            // TextBoxWarranty
            // 
            TextBoxWarranty.BackColor = Color.FromArgb(41, 41, 41);
            TextBoxWarranty.BorderStyle = BorderStyle.FixedSingle;
            TextBoxWarranty.ColorA = Color.FromArgb(31, 31, 31);
            TextBoxWarranty.ColorB = Color.FromArgb(41, 41, 41);
            TextBoxWarranty.ColorC = Color.FromArgb(51, 51, 51);
            TextBoxWarranty.ColorD = Color.FromArgb(0, 0, 0, 0);
            TextBoxWarranty.ColorE = Color.FromArgb(25, 255, 255, 255);
            TextBoxWarranty.ColorF = Color.Black;
            TextBoxWarranty.ForeColor = Color.FromArgb(40, 218, 255);
            TextBoxWarranty.Location = new Point(261, 116);
            TextBoxWarranty.Name = "TextBoxWarranty";
            TextBoxWarranty.Size = new Size(655, 31);
            TextBoxWarranty.TabIndex = 19;
            // 
            // TextBoxName
            // 
            TextBoxName.BackColor = Color.FromArgb(41, 41, 41);
            TextBoxName.BorderStyle = BorderStyle.FixedSingle;
            TextBoxName.ColorA = Color.FromArgb(31, 31, 31);
            TextBoxName.ColorB = Color.FromArgb(41, 41, 41);
            TextBoxName.ColorC = Color.FromArgb(51, 51, 51);
            TextBoxName.ColorD = Color.FromArgb(0, 0, 0, 0);
            TextBoxName.ColorE = Color.FromArgb(25, 255, 255, 255);
            TextBoxName.ColorF = Color.Black;
            TextBoxName.ForeColor = Color.FromArgb(40, 218, 255);
            TextBoxName.Location = new Point(261, 40);
            TextBoxName.Name = "TextBoxName";
            TextBoxName.Size = new Size(655, 31);
            TextBoxName.TabIndex = 18;
            // 
            // metroLabel5
            // 
            metroLabel5.Font = new Font("Microsoft Sans Serif", 10F);
            metroLabel5.IsDerivedStyle = true;
            metroLabel5.Location = new Point(32, 194);
            metroLabel5.Name = "metroLabel5";
            metroLabel5.Size = new Size(150, 27);
            metroLabel5.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            metroLabel5.StyleManager = null;
            metroLabel5.TabIndex = 17;
            metroLabel5.Text = "5 . D Charges";
            metroLabel5.ThemeAuthor = "Taiizor";
            metroLabel5.ThemeName = "MetroLight";
            // 
            // metroLabel4
            // 
            metroLabel4.Font = new Font("Microsoft Sans Serif", 10F);
            metroLabel4.IsDerivedStyle = true;
            metroLabel4.Location = new Point(32, 156);
            metroLabel4.Name = "metroLabel4";
            metroLabel4.Size = new Size(150, 27);
            metroLabel4.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            metroLabel4.StyleManager = null;
            metroLabel4.TabIndex = 16;
            metroLabel4.Text = "4 . Discount ";
            metroLabel4.ThemeAuthor = "Taiizor";
            metroLabel4.ThemeName = "MetroLight";
            // 
            // metroLabel3
            // 
            metroLabel3.Font = new Font("Microsoft Sans Serif", 10F);
            metroLabel3.IsDerivedStyle = true;
            metroLabel3.Location = new Point(32, 118);
            metroLabel3.Name = "metroLabel3";
            metroLabel3.Size = new Size(150, 27);
            metroLabel3.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            metroLabel3.StyleManager = null;
            metroLabel3.TabIndex = 15;
            metroLabel3.Text = "3 . Warranty (%)";
            metroLabel3.ThemeAuthor = "Taiizor";
            metroLabel3.ThemeName = "MetroLight";
            // 
            // metroLabel2
            // 
            metroLabel2.Font = new Font("Microsoft Sans Serif", 10F);
            metroLabel2.IsDerivedStyle = true;
            metroLabel2.Location = new Point(32, 80);
            metroLabel2.Name = "metroLabel2";
            metroLabel2.Size = new Size(150, 27);
            metroLabel2.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            metroLabel2.StyleManager = null;
            metroLabel2.TabIndex = 14;
            metroLabel2.Text = "2 . Price";
            metroLabel2.ThemeAuthor = "Taiizor";
            metroLabel2.ThemeName = "MetroLight";
            // 
            // metroLabel1
            // 
            metroLabel1.Font = new Font("Microsoft Sans Serif", 10F);
            metroLabel1.IsDerivedStyle = true;
            metroLabel1.Location = new Point(32, 42);
            metroLabel1.Name = "metroLabel1";
            metroLabel1.Size = new Size(150, 27);
            metroLabel1.Style = ReaLTaiizor.Enum.Metro.Style.Light;
            metroLabel1.StyleManager = null;
            metroLabel1.TabIndex = 13;
            metroLabel1.Text = "1 . Name";
            metroLabel1.ThemeAuthor = "Taiizor";
            metroLabel1.ThemeName = "MetroLight";
            // 
            // RemovePanel
            // 
            RemovePanel.BackColor = Color.LavenderBlush;
            RemovePanel.Controls.Add(spaceBorderLabel1);
            RemovePanel.Controls.Add(label1);
            RemovePanel.Controls.Add(TextBoxRemove);
            RemovePanel.Controls.Add(button2);
            RemovePanel.Controls.Add(button1);
            RemovePanel.Location = new Point(3, 196);
            RemovePanel.Name = "RemovePanel";
            RemovePanel.Size = new Size(935, 316);
            RemovePanel.TabIndex = 25;
            RemovePanel.Visible = false;
            // 
            // spaceBorderLabel1
            // 
            spaceBorderLabel1.BackColor = Color.DodgerBlue;
            spaceBorderLabel1.Customization = "Kioq/yoqKv/+/v7/IyMj/yoqKv8=";
            spaceBorderLabel1.Font = new Font("Verdana", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            spaceBorderLabel1.Image = null;
            spaceBorderLabel1.Location = new Point(331, 0);
            spaceBorderLabel1.Name = "spaceBorderLabel1";
            spaceBorderLabel1.NoRounding = false;
            spaceBorderLabel1.Size = new Size(249, 60);
            spaceBorderLabel1.TabIndex = 4;
            spaceBorderLabel1.Text = "DELETE PRODUCT";
            spaceBorderLabel1.TextAlignment = HorizontalAlignment.Center;
            spaceBorderLabel1.Transparent = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.LavenderBlush;
            label1.Location = new Point(60, 131);
            label1.Name = "label1";
            label1.Size = new Size(217, 25);
            label1.TabIndex = 3;
            label1.Text = "ENTER PRODUCT NAME  :";
            // 
            // TextBoxRemove
            // 
            TextBoxRemove.BackColor = SystemColors.Menu;
            TextBoxRemove.Location = new Point(344, 125);
            TextBoxRemove.Name = "TextBoxRemove";
            TextBoxRemove.Size = new Size(487, 31);
            TextBoxRemove.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(780, 227);
            button2.Name = "button2";
            button2.Size = new Size(110, 48);
            button2.TabIndex = 1;
            button2.Text = "DELETE";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(602, 227);
            button1.Name = "button1";
            button1.Size = new Size(114, 48);
            button1.TabIndex = 0;
            button1.Text = "BACK";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // UpdatePanel
            // 
            UpdatePanel.BackColor = Color.Crimson;
            UpdatePanel.Controls.Add(textBoxUpdatePrice);
            UpdatePanel.Controls.Add(label3);
            UpdatePanel.Controls.Add(spaceBorderLabel2);
            UpdatePanel.Controls.Add(label2);
            UpdatePanel.Controls.Add(textBoxUpdate);
            UpdatePanel.Controls.Add(buttonUpdate);
            UpdatePanel.Controls.Add(updateCancelBtn);
            UpdatePanel.Location = new Point(3, 176);
            UpdatePanel.Name = "UpdatePanel";
            UpdatePanel.Size = new Size(935, 336);
            UpdatePanel.TabIndex = 26;
            UpdatePanel.Visible = false;
            // 
            // textBoxUpdatePrice
            // 
            textBoxUpdatePrice.BackColor = SystemColors.Menu;
            textBoxUpdatePrice.Location = new Point(344, 156);
            textBoxUpdatePrice.Name = "textBoxUpdatePrice";
            textBoxUpdatePrice.Size = new Size(487, 31);
            textBoxUpdatePrice.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.LavenderBlush;
            label3.Location = new Point(60, 159);
            label3.Name = "label3";
            label3.Size = new Size(177, 25);
            label3.TabIndex = 5;
            label3.Text = "ENTER  NEW PRICE  :";
            // 
            // spaceBorderLabel2
            // 
            spaceBorderLabel2.BackColor = Color.DodgerBlue;
            spaceBorderLabel2.Customization = "Kioq/yoqKv/+/v7/IyMj/yoqKv8=";
            spaceBorderLabel2.Font = new Font("Verdana", 8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            spaceBorderLabel2.Image = null;
            spaceBorderLabel2.Location = new Point(331, 0);
            spaceBorderLabel2.Name = "spaceBorderLabel2";
            spaceBorderLabel2.NoRounding = false;
            spaceBorderLabel2.Size = new Size(249, 60);
            spaceBorderLabel2.TabIndex = 4;
            spaceBorderLabel2.Text = "UPDATE PRICE";
            spaceBorderLabel2.TextAlignment = HorizontalAlignment.Center;
            spaceBorderLabel2.Transparent = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.LavenderBlush;
            label2.Location = new Point(60, 110);
            label2.Name = "label2";
            label2.Size = new Size(217, 25);
            label2.TabIndex = 3;
            label2.Text = "ENTER PRODUCT NAME  :";
            // 
            // textBoxUpdate
            // 
            textBoxUpdate.BackColor = SystemColors.Menu;
            textBoxUpdate.Location = new Point(344, 110);
            textBoxUpdate.Name = "textBoxUpdate";
            textBoxUpdate.Size = new Size(487, 31);
            textBoxUpdate.TabIndex = 2;
            // 
            // buttonUpdate
            // 
            buttonUpdate.Location = new Point(780, 227);
            buttonUpdate.Name = "buttonUpdate";
            buttonUpdate.Size = new Size(110, 48);
            buttonUpdate.TabIndex = 1;
            buttonUpdate.Text = "UPDATE";
            buttonUpdate.UseVisualStyleBackColor = true;
            buttonUpdate.Click += buttonUpdate_Click;
            // 
            // updateCancelBtn
            // 
            updateCancelBtn.Location = new Point(602, 227);
            updateCancelBtn.Name = "updateCancelBtn";
            updateCancelBtn.Size = new Size(114, 48);
            updateCancelBtn.TabIndex = 0;
            updateCancelBtn.Text = "BACK";
            updateCancelBtn.UseVisualStyleBackColor = true;
            updateCancelBtn.Click += updateCancelBtn_Click;
            // 
            // AdminForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(939, 574);
            Controls.Add(UpdatePanel);
            Controls.Add(RemovePanel);
            Controls.Add(AddPanel);
            Controls.Add(AdminExitBtn);
            Controls.Add(headerLabel1);
            Controls.Add(ProductsTable);
            Controls.Add(adminbtn1);
            Controls.Add(adminbtn3);
            Controls.Add(adminbtn2);
            Controls.Add(adminbtn4);
            Controls.Add(bigLabel1);
            Name = "AdminForm";
            Text = "AdminForm";
            ((System.ComponentModel.ISupportInitialize)ProductsTable).EndInit();
            AddPanel.ResumeLayout(false);
            AddPanel.PerformLayout();
            RemovePanel.ResumeLayout(false);
            RemovePanel.PerformLayout();
            UpdatePanel.ResumeLayout(false);
            UpdatePanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ReaLTaiizor.Controls.BigLabel bigLabel1;
        private ReaLTaiizor.Controls.CyberButton adminbtn4;
        private ReaLTaiizor.Controls.CyberButton adminbtn2;
        private ReaLTaiizor.Controls.CyberButton adminbtn3;
        private ReaLTaiizor.Controls.CyberButton adminbtn1;
        private DataGridView ProductsTable;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn price;
        private DataGridViewTextBoxColumn warranty;
        private DataGridViewTextBoxColumn discount;
        private DataGridViewTextBoxColumn deliveryCharges;
        private ReaLTaiizor.Controls.HeaderLabel headerLabel1;
        private ReaLTaiizor.Controls.CyberButton AdminExitBtn;
        private System.Windows.Forms.Panel AddPanel;
        private ReaLTaiizor.Controls.DungeonLabel dungeonLabel1;
        private ReaLTaiizor.Controls.MetroLabel metroLabel2;
        private ReaLTaiizor.Controls.MetroLabel metroLabel3;
        private ReaLTaiizor.Controls.MetroLabel metroLabel4;
        private ReaLTaiizor.Controls.MetroLabel metroLabel5;
        private ReaLTaiizor.Controls.DreamTextBox TextBoxName;
        private ReaLTaiizor.Controls.DreamTextBox TextBoxWarranty;
        private ReaLTaiizor.Controls.DreamTextBox TextBoxDiscount;
        private ReaLTaiizor.Controls.DreamTextBox TextBoxCharges;
        private ReaLTaiizor.Controls.DreamTextBox TextBoxPrice;
        private ReaLTaiizor.Controls.Button saveBtn;
        private ReaLTaiizor.Controls.MetroLabel metroLabel1;
        private Panel RemovePanel;
        private TextBox TextBoxRemove;
        private Button button2;
        private Button button1;
        private Label label1;
        private ReaLTaiizor.Controls.SpaceBorderLabel spaceBorderLabel1;
        private Panel UpdatePanel;
        private TextBox textBoxUpdatePrice;
        private Label label3;
        private ReaLTaiizor.Controls.SpaceBorderLabel spaceBorderLabel2;
        private Label label2;
        private TextBox textBoxUpdate;
        private Button buttonUpdate;
        private Button updateCancelBtn;
    }
}