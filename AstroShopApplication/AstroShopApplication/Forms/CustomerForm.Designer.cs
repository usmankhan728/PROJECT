namespace AstroShopApplication.Forms
{
    partial class CustomerForm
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
            table = new DataGridView();
            name = new DataGridViewTextBoxColumn();
            discount = new DataGridViewTextBoxColumn();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label7 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBoxPrice = new TextBox();
            textBoxCharges = new TextBox();
            textBoxWarranty = new TextBox();
            textBoxQuanatity = new TextBox();
            label6 = new Label();
            textBoxTotal = new TextBox();
            buttonBuy = new Button();
            buttonCancal = new Button();
            panelBill = new Panel();
            textBoxbillTotal = new TextBox();
            textBoxBillQty = new TextBox();
            textBoxBillProduct = new TextBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            buttonExit = new Button();
            ((System.ComponentModel.ISupportInitialize)table).BeginInit();
            panelBill.SuspendLayout();
            SuspendLayout();
            // 
            // table
            // 
            table.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            table.Columns.AddRange(new DataGridViewColumn[] { name, discount });
            table.Location = new Point(12, 134);
            table.MultiSelect = false;
            table.Name = "table";
            table.ReadOnly = true;
            table.RowHeadersVisible = false;
            table.RowHeadersWidth = 62;
            table.Size = new Size(299, 447);
            table.TabIndex = 0;
            table.CellClick += table_CellClick;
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
            // discount
            // 
            discount.DataPropertyName = "discount";
            discount.HeaderText = "Discount";
            discount.MinimumWidth = 8;
            discount.Name = "discount";
            discount.ReadOnly = true;
            discount.Width = 150;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ActiveCaption;
            label1.Font = new Font("Showcard Gothic", 20F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(231, 19);
            label1.Name = "label1";
            label1.Size = new Size(749, 50);
            label1.TabIndex = 1;
            label1.Text = "👋WELLCOME TO THE ASTROSHOP👋";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BorderStyle = BorderStyle.FixedSingle;
            label2.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(120, 101);
            label2.Name = "label2";
            label2.Size = new Size(115, 30);
            label2.TabIndex = 2;
            label2.Text = "PRODUCTS";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ActiveCaption;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(396, 137);
            label3.Name = "label3";
            label3.Size = new Size(70, 28);
            label3.TabIndex = 3;
            label3.Text = "Price :";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.BackColor = SystemColors.ActiveCaption;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(396, 207);
            label7.Name = "label7";
            label7.Size = new Size(119, 28);
            label7.TabIndex = 7;
            label7.Text = "Warrranty :";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = SystemColors.ActiveCaption;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(777, 204);
            label4.Name = "label4";
            label4.Size = new Size(106, 28);
            label4.TabIndex = 8;
            label4.Text = "Quantity :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = SystemColors.ActiveCaption;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(777, 134);
            label5.Name = "label5";
            label5.Size = new Size(117, 28);
            label5.TabIndex = 9;
            label5.Text = "D charges :";
            // 
            // textBoxPrice
            // 
            textBoxPrice.BackColor = SystemColors.HotTrack;
            textBoxPrice.BorderStyle = BorderStyle.None;
            textBoxPrice.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxPrice.Location = new Point(532, 134);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.ReadOnly = true;
            textBoxPrice.Size = new Size(196, 27);
            textBoxPrice.TabIndex = 10;
            // 
            // textBoxCharges
            // 
            textBoxCharges.BackColor = SystemColors.HotTrack;
            textBoxCharges.BorderStyle = BorderStyle.None;
            textBoxCharges.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxCharges.Location = new Point(913, 134);
            textBoxCharges.Name = "textBoxCharges";
            textBoxCharges.ReadOnly = true;
            textBoxCharges.Size = new Size(196, 27);
            textBoxCharges.TabIndex = 11;
            // 
            // textBoxWarranty
            // 
            textBoxWarranty.BackColor = SystemColors.HotTrack;
            textBoxWarranty.BorderStyle = BorderStyle.None;
            textBoxWarranty.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxWarranty.Location = new Point(532, 210);
            textBoxWarranty.Name = "textBoxWarranty";
            textBoxWarranty.ReadOnly = true;
            textBoxWarranty.Size = new Size(196, 27);
            textBoxWarranty.TabIndex = 12;
            // 
            // textBoxQuanatity
            // 
            textBoxQuanatity.BackColor = SystemColors.HotTrack;
            textBoxQuanatity.BorderStyle = BorderStyle.None;
            textBoxQuanatity.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            textBoxQuanatity.Location = new Point(898, 207);
            textBoxQuanatity.Name = "textBoxQuanatity";
            textBoxQuanatity.Size = new Size(196, 24);
            textBoxQuanatity.TabIndex = 13;
            textBoxQuanatity.TextChanged += textBoxQuanatity_TextChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ActiveCaption;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(573, 285);
            label6.Name = "label6";
            label6.Size = new Size(95, 28);
            label6.TabIndex = 14;
            label6.Text = "TOTAL  : ";
            // 
            // textBoxTotal
            // 
            textBoxTotal.BackColor = SystemColors.HotTrack;
            textBoxTotal.BorderStyle = BorderStyle.None;
            textBoxTotal.Font = new Font("Showcard Gothic", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            textBoxTotal.Location = new Point(714, 285);
            textBoxTotal.Name = "textBoxTotal";
            textBoxTotal.ReadOnly = true;
            textBoxTotal.Size = new Size(196, 25);
            textBoxTotal.TabIndex = 15;
            // 
            // buttonBuy
            // 
            buttonBuy.BackColor = SystemColors.ActiveBorder;
            buttonBuy.Font = new Font("Showcard Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonBuy.Location = new Point(364, 285);
            buttonBuy.Name = "buttonBuy";
            buttonBuy.Size = new Size(180, 74);
            buttonBuy.TabIndex = 16;
            buttonBuy.Text = "BUY";
            buttonBuy.UseVisualStyleBackColor = false;
            buttonBuy.Click += buttonBuy_Click;
            // 
            // buttonCancal
            // 
            buttonCancal.BackColor = SystemColors.ActiveBorder;
            buttonCancal.Font = new Font("Showcard Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            buttonCancal.Location = new Point(930, 285);
            buttonCancal.Name = "buttonCancal";
            buttonCancal.Size = new Size(179, 74);
            buttonCancal.TabIndex = 17;
            buttonCancal.Text = "CANCEL";
            buttonCancal.UseVisualStyleBackColor = false;
            buttonCancal.Click += buttonCancal_Click;
            // 
            // panelBill
            // 
            panelBill.BackColor = SystemColors.GradientInactiveCaption;
            panelBill.Controls.Add(textBoxbillTotal);
            panelBill.Controls.Add(textBoxBillQty);
            panelBill.Controls.Add(textBoxBillProduct);
            panelBill.Controls.Add(label11);
            panelBill.Controls.Add(label10);
            panelBill.Controls.Add(label9);
            panelBill.Controls.Add(label8);
            panelBill.Location = new Point(468, 365);
            panelBill.Name = "panelBill";
            panelBill.Size = new Size(546, 225);
            panelBill.TabIndex = 18;
            panelBill.Visible = false;
            // 
            // textBoxbillTotal
            // 
            textBoxbillTotal.Location = new Point(136, 171);
            textBoxbillTotal.Name = "textBoxbillTotal";
            textBoxbillTotal.Size = new Size(291, 31);
            textBoxbillTotal.TabIndex = 10;
            // 
            // textBoxBillQty
            // 
            textBoxBillQty.Location = new Point(301, 89);
            textBoxBillQty.Name = "textBoxBillQty";
            textBoxBillQty.Size = new Size(225, 31);
            textBoxBillQty.TabIndex = 9;
            // 
            // textBoxBillProduct
            // 
            textBoxBillProduct.Location = new Point(12, 89);
            textBoxBillProduct.Name = "textBoxBillProduct";
            textBoxBillProduct.Size = new Size(217, 31);
            textBoxBillProduct.TabIndex = 8;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.BorderStyle = BorderStyle.Fixed3D;
            label11.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label11.ForeColor = SystemColors.ActiveCaptionText;
            label11.Location = new Point(301, 56);
            label11.Name = "label11";
            label11.Size = new Size(225, 30);
            label11.TabIndex = 7;
            label11.Text = "PRODUCT QUANTITY :";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.BorderStyle = BorderStyle.Fixed3D;
            label10.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ActiveCaptionText;
            label10.Location = new Point(136, 134);
            label10.Name = "label10";
            label10.Size = new Size(291, 30);
            label10.TabIndex = 6;
            label10.Text = "TOTAL BILL AFTER ALL TAXES";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.BorderStyle = BorderStyle.Fixed3D;
            label9.Font = new Font("Segoe UI", 10F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ActiveCaptionText;
            label9.Location = new Point(12, 56);
            label9.Name = "label9";
            label9.Size = new Size(217, 30);
            label9.TabIndex = 5;
            label9.Text = "SELECTED PRODUCT :";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.BackColor = SystemColors.ActiveCaption;
            label8.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(191, 12);
            label8.Name = "label8";
            label8.Size = new Size(147, 28);
            label8.TabIndex = 4;
            label8.Text = "Customer BILL";
            // 
            // buttonExit
            // 
            buttonExit.Location = new Point(1020, 556);
            buttonExit.Name = "buttonExit";
            buttonExit.Size = new Size(112, 34);
            buttonExit.TabIndex = 19;
            buttonExit.Text = "EXIT";
            buttonExit.UseVisualStyleBackColor = true;
            buttonExit.Click += buttonExit_Click;
            // 
            // CustomerForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(1144, 593);
            Controls.Add(buttonExit);
            Controls.Add(panelBill);
            Controls.Add(buttonCancal);
            Controls.Add(buttonBuy);
            Controls.Add(textBoxTotal);
            Controls.Add(label6);
            Controls.Add(textBoxQuanatity);
            Controls.Add(textBoxWarranty);
            Controls.Add(textBoxCharges);
            Controls.Add(textBoxPrice);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label7);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(table);
            Name = "CustomerForm";
            Text = "CustomerForm";
            ((System.ComponentModel.ISupportInitialize)table).EndInit();
            panelBill.ResumeLayout(false);
            panelBill.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView table;
        private DataGridViewTextBoxColumn name;
        private DataGridViewTextBoxColumn discount;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label7;
        private Label label4;
        private Label label5;
        private TextBox textBoxPrice;
        private TextBox textBoxCharges;
        private TextBox textBoxWarranty;
        private TextBox textBoxQuanatity;
        private Label label6;
        private TextBox textBoxTotal;
        private Button buttonBuy;
        private Button buttonCancal;
        private Panel panelBill;
        private Label label8;
        private Label label11;
        private Label label10;
        private Label label9;
        private TextBox textBoxbillTotal;
        private TextBox textBoxBillQty;
        private TextBox textBoxBillProduct;
        private Button buttonExit;
    }
}