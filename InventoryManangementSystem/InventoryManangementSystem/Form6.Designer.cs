namespace InventoryManangementSystem
{
    partial class Form6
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
            this.cmCategory = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.Reportdatetime = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSupplierReports = new System.Windows.Forms.Button();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnProductMovementReports = new System.Windows.Forms.Button();
            this.btnInventoryReports = new System.Windows.Forms.Button();
            this.label10 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // cmCategory
            // 
            this.cmCategory.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmCategory.FormattingEnabled = true;
            this.cmCategory.Items.AddRange(new object[] {
            "Fruits",
            "Vegetables",
            "Dairy",
            "Snacks"});
            this.cmCategory.Location = new System.Drawing.Point(115, 84);
            this.cmCategory.Name = "cmCategory";
            this.cmCategory.Size = new System.Drawing.Size(200, 24);
            this.cmCategory.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(30, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 17);
            this.label1.TabIndex = 1;
            this.label1.Text = "Category";
            // 
            // Reportdatetime
            // 
            this.Reportdatetime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Reportdatetime.Location = new System.Drawing.Point(115, 135);
            this.Reportdatetime.Name = "Reportdatetime";
            this.Reportdatetime.Size = new System.Drawing.Size(200, 23);
            this.Reportdatetime.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(30, 141);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 17);
            this.label2.TabIndex = 3;
            this.label2.Text = "Date";
            // 
            // btnSupplierReports
            // 
            this.btnSupplierReports.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSupplierReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSupplierReports.Location = new System.Drawing.Point(205, 220);
            this.btnSupplierReports.Name = "btnSupplierReports";
            this.btnSupplierReports.Size = new System.Drawing.Size(146, 40);
            this.btnSupplierReports.TabIndex = 5;
            this.btnSupplierReports.Text = "Supplier Reports";
            this.btnSupplierReports.UseVisualStyleBackColor = false;
            this.btnSupplierReports.Click += new System.EventHandler(this.btnSupplierReports_Click_1);
            // 
            // dataGridView1
            // 
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.ButtonHighlight;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(390, 74);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.Size = new System.Drawing.Size(384, 268);
            this.dataGridView1.TabIndex = 6;
            // 
            // btnProductMovementReports
            // 
            this.btnProductMovementReports.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.btnProductMovementReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnProductMovementReports.Location = new System.Drawing.Point(71, 282);
            this.btnProductMovementReports.Name = "btnProductMovementReports";
            this.btnProductMovementReports.Size = new System.Drawing.Size(220, 43);
            this.btnProductMovementReports.TabIndex = 7;
            this.btnProductMovementReports.Text = "Product Movement Reports";
            this.btnProductMovementReports.UseVisualStyleBackColor = false;
            this.btnProductMovementReports.Click += new System.EventHandler(this.btnProductMovementReports_Click);
            // 
            // btnInventoryReports
            // 
            this.btnInventoryReports.BackColor = System.Drawing.Color.DarkGreen;
            this.btnInventoryReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInventoryReports.Location = new System.Drawing.Point(33, 220);
            this.btnInventoryReports.Name = "btnInventoryReports";
            this.btnInventoryReports.Size = new System.Drawing.Size(153, 40);
            this.btnInventoryReports.TabIndex = 45;
            this.btnInventoryReports.Text = "Inventory Reports";
            this.btnInventoryReports.UseVisualStyleBackColor = false;
            this.btnInventoryReports.Click += new System.EventHandler(this.btnInventoryReports_Click_1);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(256, 26);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(95, 26);
            this.label10.TabIndex = 46;
            this.label10.Text = "Reports";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(647, 428);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(127, 13);
            this.label4.TabIndex = 47;
            this.label4.Text = "© 2026 Inventory System";
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.Red;
            this.btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(699, 389);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(75, 36);
            this.btnExit.TabIndex = 48;
            this.btnExit.Text = "Exit";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnBack
            // 
            this.btnBack.BackColor = System.Drawing.Color.Transparent;
            this.btnBack.Location = new System.Drawing.Point(33, 396);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(75, 23);
            this.btnBack.TabIndex = 49;
            this.btnBack.Text = "Back";
            this.btnBack.UseVisualStyleBackColor = false;
            this.btnBack.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveBorder;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnBack);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.btnInventoryReports);
            this.Controls.Add(this.btnProductMovementReports);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.btnSupplierReports);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Reportdatetime);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmCategory);
            this.Name = "Form6";
            this.Text = "Reports Screen";
            this.Load += new System.EventHandler(this.Form6_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmCategory;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker Reportdatetime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSupplierReports;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnProductMovementReports;
        private System.Windows.Forms.Button btnInventoryReports;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnBack;
    }
}