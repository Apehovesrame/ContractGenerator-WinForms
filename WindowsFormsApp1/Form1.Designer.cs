namespace WindowsFormsApp1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblCity = new System.Windows.Forms.Label();
            this.txtCity = new System.Windows.Forms.TextBox();
            this.lblDateStr = new System.Windows.Forms.Label();
            this.txtDateStr = new System.Windows.Forms.TextBox();
            this.grpSeller = new System.Windows.Forms.GroupBox();
            this.lblSellerPassport = new System.Windows.Forms.Label();
            this.txtSellerPassport = new System.Windows.Forms.TextBox();
            this.lblSellerAddress = new System.Windows.Forms.Label();
            this.txtSellerAddress = new System.Windows.Forms.TextBox();
            this.lblSellerName = new System.Windows.Forms.Label();
            this.txtSellerName = new System.Windows.Forms.TextBox();
            this.grpBuyer = new System.Windows.Forms.GroupBox();
            this.lblBuyerPassport = new System.Windows.Forms.Label();
            this.txtBuyerPassport = new System.Windows.Forms.TextBox();
            this.lblBuyerAddress = new System.Windows.Forms.Label();
            this.txtBuyerAddress = new System.Windows.Forms.TextBox();
            this.lblBuyerName = new System.Windows.Forms.Label();
            this.txtBuyerName = new System.Windows.Forms.TextBox();
            this.grpFlat = new System.Windows.Forms.GroupBox();
            this.lblPrice = new System.Windows.Forms.Label();
            this.txtPrice = new System.Windows.Forms.TextBox();
            this.lblFlatAddress = new System.Windows.Forms.Label();
            this.txtFlatAddress = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.grpSeller.SuspendLayout();
            this.grpBuyer.SuspendLayout();
            this.grpFlat.SuspendLayout();
            this.SuspendLayout();

            // 
            // lblCity
            // 
            this.lblCity.AutoSize = true;
            this.lblCity.Location = new System.Drawing.Point(13, 13);
            this.lblCity.Name = "lblCity";
            this.lblCity.Size = new System.Drawing.Size(40, 13);
            this.lblCity.TabIndex = 0;
            this.lblCity.Text = "Город:";

            // 
            // txtCity
            // 
            this.txtCity.Location = new System.Drawing.Point(16, 29);
            this.txtCity.Name = "txtCity";
            this.txtCity.Size = new System.Drawing.Size(150, 20);
            this.txtCity.TabIndex = 1;

            // 
            // lblDateStr
            // 
            this.lblDateStr.AutoSize = true;
            this.lblDateStr.Location = new System.Drawing.Point(180, 13);
            this.lblDateStr.Name = "lblDateStr";
            this.lblDateStr.Size = new System.Drawing.Size(93, 13);
            this.lblDateStr.TabIndex = 2;
            this.lblDateStr.Text = "Дата (прописью):";

            // 
            // txtDateStr
            // 
            this.txtDateStr.Location = new System.Drawing.Point(183, 29);
            this.txtDateStr.Name = "txtDateStr";
            this.txtDateStr.Size = new System.Drawing.Size(200, 20);
            this.txtDateStr.TabIndex = 3;

            // 
            // grpSeller
            // 
            this.grpSeller.Controls.Add(this.lblSellerPassport);
            this.grpSeller.Controls.Add(this.txtSellerPassport);
            this.grpSeller.Controls.Add(this.lblSellerAddress);
            this.grpSeller.Controls.Add(this.txtSellerAddress);
            this.grpSeller.Controls.Add(this.lblSellerName);
            this.grpSeller.Controls.Add(this.txtSellerName);
            this.grpSeller.Location = new System.Drawing.Point(16, 70);
            this.grpSeller.Name = "grpSeller";
            this.grpSeller.Size = new System.Drawing.Size(367, 150);
            this.grpSeller.TabIndex = 4;
            this.grpSeller.TabStop = false;
            this.grpSeller.Text = "Продавец";

            // 
            // lblSellerName
            // 
            this.lblSellerName.AutoSize = true;
            this.lblSellerName.Location = new System.Drawing.Point(7, 20);
            this.lblSellerName.Name = "lblSellerName";
            this.lblSellerName.Size = new System.Drawing.Size(37, 13);
            this.lblSellerName.TabIndex = 0;
            this.lblSellerName.Text = "ФИО:";

            // 
            // txtSellerName
            // 
            this.txtSellerName.Location = new System.Drawing.Point(10, 36);
            this.txtSellerName.Name = "txtSellerName";
            this.txtSellerName.Size = new System.Drawing.Size(340, 20);
            this.txtSellerName.TabIndex = 1;

            // 
            // lblSellerAddress
            // 
            this.lblSellerAddress.AutoSize = true;
            this.lblSellerAddress.Location = new System.Drawing.Point(7, 60);
            this.lblSellerAddress.Name = "lblSellerAddress";
            this.lblSellerAddress.Size = new System.Drawing.Size(41, 13);
            this.lblSellerAddress.TabIndex = 2;
            this.lblSellerAddress.Text = "Адрес:";

            // 
            // txtSellerAddress
            // 
            this.txtSellerAddress.Location = new System.Drawing.Point(10, 76);
            this.txtSellerAddress.Name = "txtSellerAddress";
            this.txtSellerAddress.Size = new System.Drawing.Size(340, 20);
            this.txtSellerAddress.TabIndex = 3;

            // 
            // lblSellerPassport
            // 
            this.lblSellerPassport.AutoSize = true;
            this.lblSellerPassport.Location = new System.Drawing.Point(7, 100);
            this.lblSellerPassport.Name = "lblSellerPassport";
            this.lblSellerPassport.Size = new System.Drawing.Size(53, 13);
            this.lblSellerPassport.TabIndex = 4;
            this.lblSellerPassport.Text = "Паспорт:";

            // 
            // txtSellerPassport
            // 
            this.txtSellerPassport.Location = new System.Drawing.Point(10, 116);
            this.txtSellerPassport.Name = "txtSellerPassport";
            this.txtSellerPassport.Size = new System.Drawing.Size(340, 20);
            this.txtSellerPassport.TabIndex = 5;

            // 
            // grpBuyer
            // 
            this.grpBuyer.Controls.Add(this.lblBuyerPassport);
            this.grpBuyer.Controls.Add(this.txtBuyerPassport);
            this.grpBuyer.Controls.Add(this.lblBuyerAddress);
            this.grpBuyer.Controls.Add(this.txtBuyerAddress);
            this.grpBuyer.Controls.Add(this.lblBuyerName);
            this.grpBuyer.Controls.Add(this.txtBuyerName);
            this.grpBuyer.Location = new System.Drawing.Point(400, 70);
            this.grpBuyer.Name = "grpBuyer";
            this.grpBuyer.Size = new System.Drawing.Size(367, 150);
            this.grpBuyer.TabIndex = 5;
            this.grpBuyer.TabStop = false;
            this.grpBuyer.Text = "Покупатель";

            // 
            // lblBuyerName
            // 
            this.lblBuyerName.AutoSize = true;
            this.lblBuyerName.Location = new System.Drawing.Point(7, 20);
            this.lblBuyerName.Name = "lblBuyerName";
            this.lblBuyerName.Size = new System.Drawing.Size(37, 13);
            this.lblBuyerName.TabIndex = 0;
            this.lblBuyerName.Text = "ФИО:";

            // 
            // txtBuyerName
            // 
            this.txtBuyerName.Location = new System.Drawing.Point(10, 36);
            this.txtBuyerName.Name = "txtBuyerName";
            this.txtBuyerName.Size = new System.Drawing.Size(340, 20);
            this.txtBuyerName.TabIndex = 1;

            // 
            // lblBuyerAddress
            // 
            this.lblBuyerAddress.AutoSize = true;
            this.lblBuyerAddress.Location = new System.Drawing.Point(7, 60);
            this.lblBuyerAddress.Name = "lblBuyerAddress";
            this.lblBuyerAddress.Size = new System.Drawing.Size(41, 13);
            this.lblBuyerAddress.TabIndex = 2;
            this.lblBuyerAddress.Text = "Адрес:";

            // 
            // txtBuyerAddress
            // 
            this.txtBuyerAddress.Location = new System.Drawing.Point(10, 76);
            this.txtBuyerAddress.Name = "txtBuyerAddress";
            this.txtBuyerAddress.Size = new System.Drawing.Size(340, 20);
            this.txtBuyerAddress.TabIndex = 3;

            // 
            // lblBuyerPassport
            // 
            this.lblBuyerPassport.AutoSize = true;
            this.lblBuyerPassport.Location = new System.Drawing.Point(7, 100);
            this.lblBuyerPassport.Name = "lblBuyerPassport";
            this.lblBuyerPassport.Size = new System.Drawing.Size(53, 13);
            this.lblBuyerPassport.TabIndex = 4;
            this.lblBuyerPassport.Text = "Паспорт:";

            // 
            // txtBuyerPassport
            // 
            this.txtBuyerPassport.Location = new System.Drawing.Point(10, 116);
            this.txtBuyerPassport.Name = "txtBuyerPassport";
            this.txtBuyerPassport.Size = new System.Drawing.Size(340, 20);
            this.txtBuyerPassport.TabIndex = 5;

            // 
            // grpFlat
            // 
            this.grpFlat.Controls.Add(this.lblPrice);
            this.grpFlat.Controls.Add(this.txtPrice);
            this.grpFlat.Controls.Add(this.lblFlatAddress);
            this.grpFlat.Controls.Add(this.txtFlatAddress);
            this.grpFlat.Location = new System.Drawing.Point(16, 230);
            this.grpFlat.Name = "grpFlat";
            this.grpFlat.Size = new System.Drawing.Size(751, 100);
            this.grpFlat.TabIndex = 6;
            this.grpFlat.TabStop = false;
            this.grpFlat.Text = "Квартира и цена";

            // 
            // lblFlatAddress
            // 
            this.lblFlatAddress.AutoSize = true;
            this.lblFlatAddress.Location = new System.Drawing.Point(7, 20);
            this.lblFlatAddress.Name = "lblFlatAddress";
            this.lblFlatAddress.Size = new System.Drawing.Size(91, 13);
            this.lblFlatAddress.TabIndex = 0;
            this.lblFlatAddress.Text = "Адрес квартиры:";

            // 
            // txtFlatAddress
            // 
            this.txtFlatAddress.Location = new System.Drawing.Point(10, 36);
            this.txtFlatAddress.Name = "txtFlatAddress";
            this.txtFlatAddress.Size = new System.Drawing.Size(724, 20);
            this.txtFlatAddress.TabIndex = 1;

            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(7, 65);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(36, 13);
            this.lblPrice.TabIndex = 2;
            this.lblPrice.Text = "Цена:";

            // 
            // txtPrice
            // 
            this.txtPrice.Location = new System.Drawing.Point(10, 81);
            this.txtPrice.Name = "txtPrice";
            this.txtPrice.Size = new System.Drawing.Size(200, 20);
            this.txtPrice.TabIndex = 3;

            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(300, 350);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(200, 40);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "Сформировать договор";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grpFlat);
            this.Controls.Add(this.grpBuyer);
            this.Controls.Add(this.grpSeller);
            this.Controls.Add(this.txtDateStr);
            this.Controls.Add(this.lblDateStr);
            this.Controls.Add(this.txtCity);
            this.Controls.Add(this.lblCity);
            this.Name = "Form1";
            this.Text = "Генератор договоров";
            this.grpSeller.ResumeLayout(false);
            this.grpSeller.PerformLayout();
            this.grpBuyer.ResumeLayout(false);
            this.grpBuyer.PerformLayout();
            this.grpFlat.ResumeLayout(false);
            this.grpFlat.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblCity;
        private System.Windows.Forms.TextBox txtCity;
        private System.Windows.Forms.Label lblDateStr;
        private System.Windows.Forms.TextBox txtDateStr;
        private System.Windows.Forms.GroupBox grpSeller;
        private System.Windows.Forms.Label lblSellerName;
        private System.Windows.Forms.TextBox txtSellerName;
        private System.Windows.Forms.Label lblSellerAddress;
        private System.Windows.Forms.TextBox txtSellerAddress;
        private System.Windows.Forms.Label lblSellerPassport;
        private System.Windows.Forms.TextBox txtSellerPassport;
        private System.Windows.Forms.GroupBox grpBuyer;
        private System.Windows.Forms.Label lblBuyerName;
        private System.Windows.Forms.TextBox txtBuyerName;
        private System.Windows.Forms.Label lblBuyerAddress;
        private System.Windows.Forms.TextBox txtBuyerAddress;
        private System.Windows.Forms.Label lblBuyerPassport;
        private System.Windows.Forms.TextBox txtBuyerPassport;
        private System.Windows.Forms.GroupBox grpFlat;
        private System.Windows.Forms.Label lblFlatAddress;
        private System.Windows.Forms.TextBox txtFlatAddress;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.Button btnSave;
    }
}