namespace InventoryManangementSystem
{
    partial class Form4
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtStockIN = new System.Windows.Forms.TextBox();
            this.txtStockOut = new System.Windows.Forms.TextBox();
            this.txtStockQuantity = new System.Windows.Forms.TextBox();
            this.btnRecordStockIN = new System.Windows.Forms.Button();
            this.btnRecordStockOut = new System.Windows.Forms.Button();
            this.btnViewProductList = new System.Windows.Forms.Button();
            this.btnUpdateStockQuantity = new System.Windows.Forms.Button();
            this.cmbStockStatus = new System.Windows.Forms.ComboBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txtProductID = new System.Windows.Forms.TextBox();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(67, 151);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(21, 17);
            this.label1.TabIndex = 23;
            this.label1.Text = "IN";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(67, 212);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(31, 17);
            this.label2.TabIndex = 24;
            this.label2.Text = "Out";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(67, 326);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 17);
            this.label3.TabIndex = 25;
            this.label3.Text = "Status";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(67, 267);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 17);
            this.label4.TabIndex = 26;
            this.label4.Text = "Update Quantity";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(200, 26);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(216, 26);
            this.label10.TabIndex = 27;
            this.label10.Text = "Stock Management";
            // 
            // txtStockIN
            // 
            this.txtStockIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStockIN.Location = new System.Drawing.Point(205, 148);
            this.txtStockIN.Name = "txtStockIN";
            this.txtStockIN.Size = new System.Drawing.Size(100, 23);
            this.txtStockIN.TabIndex = 28;
            // 
            // txtStockOut
            // 
            this.txtStockOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStockOut.Location = new System.Drawing.Point(205, 206);
            this.txtStockOut.Name = "txtStockOut";
            this.txtStockOut.Size = new System.Drawing.Size(100, 23);
            this.txtStockOut.TabIndex = 29;
            // 
            // txtStockQuantity
            // 
            this.txtStockQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtStockQuantity.Location = new System.Drawing.Point(205, 261);
            this.txtStockQuantity.Name = "txtStockQuantity";
            this.txtStockQuantity.Size = new System.Drawing.Size(100, 23);
            this.txtStockQuantity.TabIndex = 30;
            // 
            // btnRecordStockIN
            // 
            this.btnRecordStockIN.BackColor = System.Drawing.Color.DarkGreen;
            this.btnRecordStockIN.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecordStockIN.Location = new System.Drawing.Point(356, 267);
            this.btnRecordStockIN.Name = "btnRecordStockIN";
            this.btnRecordStockIN.Size = new System.Drawing.Size(153, 40);
            this.btnRecordStockIN.TabIndex = 37;
            this.btnRecordStockIN.Text = "Record Stock IN";
            this.btnRecordStockIN.UseVisualStyleBackColor = false;
            this.btnRecordStockIN.Click += new System.EventHandler(this.btnRecordStockIN_Click);
            // 
            // btnRecordStockOut
            // 
            this.btnRecordStockOut.BackColor = System.Drawing.Color.Red;
            this.btnRecordStockOut.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecordStockOut.Location = new System.Drawing.Point(356, 326);
            this.btnRecordStockOut.Name = "btnRecordStockOut";
            this.btnRecordStockOut.Size = new System.Drawing.Size(162, 40);
            this.btnRecordStockOut.TabIndex = 38;
            this.btnRecordStockOut.Text = "Record Stock Out";
            this.btnRecordStockOut.UseVisualStyleBackColor = false;
            this.btnRecordStockOut.Click += new System.EventHandler(this.btnRecordStockOut_Click);
            // 
            // btnViewProductList
            // 
            this.btnViewProductList.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnViewProductList.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViewProductList.Location = new System.Drawing.Point(567, 267);
            this.btnViewProductList.Name = "btnViewProductList";
            this.btnViewProductList.Size = new System.Drawing.Size(153, 40);
            this.btnViewProductList.TabIndex = 39;
            this.btnViewProductList.Text = "View Stock Status";
            this.btnViewProductList.UseVisualStyleBackColor = false;
            this.btnViewProductList.Click += new System.EventHandler(this.btnViewProductList_Click);
            // 
            // btnUpdateStockQuantity
            // 
            this.btnUpdateStockQuantity.BackColor = System.Drawing.Color.Yellow;
            this.btnUpdateStockQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateStockQuantity.Location = new System.Drawing.Point(567, 327);
            this.btnUpdateStockQuantity.Name = "btnUpdateStockQuantity";
            this.btnUpdateStockQuantity.Size = new System.Drawing.Size(191, 38);
            this.btnUpdateStockQuantity.TabIndex = 40;
            this.btnUpdateStockQuantity.Text = "Updated Stock Quantity";
            this.btnUpdateStockQuantity.UseVisualStyleBackColor = false;
            this.btnUpdateStockQuantity.Click += new System.EventHandler(this.btnUpdateStockQuantity_Click);
            // 
            // cmbStockStatus
            // 
            this.cmbStockStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbStockStatus.FormattingEnabled = true;
            this.cmbStockStatus.Location = new System.Drawing.Point(205, 319);
            this.cmbStockStatus.Name = "cmbStockStatus";
            this.cmbStockStatus.Size = new System.Drawing.Size(100, 24);
            this.cmbStockStatus.TabIndex = 41;
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(371, 60);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(393, 187);
            this.dataGridView1.TabIndex = 42;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(637, 428);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 13);
            this.label5.TabIndex = 43;
            this.label5.Text = "© 2026 Inventory System";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(67, 98);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(65, 17);
            this.label6.TabIndex = 44;
            this.label6.Text = "PoductID";
            // 
            // txtProductID
            // 
            this.txtProductID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductID.Location = new System.Drawing.Point(205, 92);
            this.txtProductID.Name = "txtProductID";
            this.txtProductID.Size = new System.Drawing.Size(100, 23);
            this.txtProductID.TabIndex = 45;
            // 
            // btnNext
            // 
            this.btnNext.BackColor = System.Drawing.Color.Transparent;
            this.btnNext.Location = new System.Drawing.Point(689, 392);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(75, 23);
            this.btnNext.TabIndex = 47;
            this.btnNext.Text = "Next";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.Location = new System.Drawing.Point(13, 392);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 50;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnBack_Click);
            // 
            // Form4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.txtProductID);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.cmbStockStatus);
            this.Controls.Add(this.btnUpdateStockQuantity);
            this.Controls.Add(this.btnViewProductList);
            this.Controls.Add(this.btnRecordStockOut);
            this.Controls.Add(this.btnRecordStockIN);
            this.Controls.Add(this.txtStockQuantity);
            this.Controls.Add(this.txtStockOut);
            this.Controls.Add(this.txtStockIN);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form4";
            this.Text = "Stock Management Screen";
            this.Load += new System.EventHandler(this.Form4_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtStockIN;
        private System.Windows.Forms.TextBox txtStockOut;
        private System.Windows.Forms.TextBox txtStockQuantity;
        private System.Windows.Forms.Button btnRecordStockIN;
        private System.Windows.Forms.Button btnRecordStockOut;
        private System.Windows.Forms.Button btnViewProductList;
        private System.Windows.Forms.Button btnUpdateStockQuantity;
        private System.Windows.Forms.ComboBox cmbStockStatus;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtProductID;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnBack;
    }
}