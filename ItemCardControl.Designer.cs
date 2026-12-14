namespace Reclaim_MiniCapstone
{
    partial class ItemCardControl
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblItemType = new System.Windows.Forms.Label();
            this.lblItemDate = new System.Windows.Forms.Label();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblItemCategory = new System.Windows.Forms.Label();
            this.lblItemLocation = new System.Windows.Forms.Label();
            this.lblItemStatus = new System.Windows.Forms.Label();
            this.lblItemID = new System.Windows.Forms.Label();
            this.btnMarkResolved = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblItemType
            // 
            this.lblItemType.AutoSize = true;
            this.lblItemType.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemType.Location = new System.Drawing.Point(3, 5);
            this.lblItemType.Name = "lblItemType";
            this.lblItemType.Size = new System.Drawing.Size(94, 25);
            this.lblItemType.TabIndex = 0;
            this.lblItemType.Text = "Item Type";
            // 
            // lblItemDate
            // 
            this.lblItemDate.AutoSize = true;
            this.lblItemDate.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemDate.Location = new System.Drawing.Point(188, 5);
            this.lblItemDate.Name = "lblItemDate";
            this.lblItemDate.Size = new System.Drawing.Size(106, 25);
            this.lblItemDate.TabIndex = 1;
            this.lblItemDate.Text = "00-00-0000";
            // 
            // lblItemName
            // 
            this.lblItemName.AutoSize = true;
            this.lblItemName.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemName.Location = new System.Drawing.Point(4, 56);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(159, 38);
            this.lblItemName.TabIndex = 2;
            this.lblItemName.Text = "Item Name";
            // 
            // lblItemCategory
            // 
            this.lblItemCategory.AutoSize = true;
            this.lblItemCategory.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemCategory.Location = new System.Drawing.Point(6, 97);
            this.lblItemCategory.Name = "lblItemCategory";
            this.lblItemCategory.Size = new System.Drawing.Size(125, 25);
            this.lblItemCategory.TabIndex = 3;
            this.lblItemCategory.Text = "Item Category";
            // 
            // lblItemLocation
            // 
            this.lblItemLocation.AutoSize = true;
            this.lblItemLocation.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemLocation.Location = new System.Drawing.Point(6, 127);
            this.lblItemLocation.Name = "lblItemLocation";
            this.lblItemLocation.Size = new System.Drawing.Size(79, 25);
            this.lblItemLocation.TabIndex = 4;
            this.lblItemLocation.Text = "Location";
            // 
            // lblItemStatus
            // 
            this.lblItemStatus.AutoSize = true;
            this.lblItemStatus.Font = new System.Drawing.Font("Segoe UI Semibold", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemStatus.Location = new System.Drawing.Point(186, 156);
            this.lblItemStatus.Name = "lblItemStatus";
            this.lblItemStatus.Size = new System.Drawing.Size(106, 25);
            this.lblItemStatus.TabIndex = 5;
            this.lblItemStatus.Text = "Item Status";
            // 
            // lblItemID
            // 
            this.lblItemID.AutoSize = true;
            this.lblItemID.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblItemID.Location = new System.Drawing.Point(6, 156);
            this.lblItemID.Name = "lblItemID";
            this.lblItemID.Size = new System.Drawing.Size(71, 25);
            this.lblItemID.TabIndex = 6;
            this.lblItemID.Text = "Item ID";
            // 
            // btnMarkResolved
            // 
            this.btnMarkResolved.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.btnMarkResolved.FlatAppearance.BorderSize = 0;
            this.btnMarkResolved.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMarkResolved.Font = new System.Drawing.Font("Segoe UI Semibold", 7.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMarkResolved.ForeColor = System.Drawing.Color.White;
            this.btnMarkResolved.Location = new System.Drawing.Point(142, 127);
            this.btnMarkResolved.Name = "btnMarkResolved";
            this.btnMarkResolved.Size = new System.Drawing.Size(150, 30);
            this.btnMarkResolved.TabIndex = 8;
            this.btnMarkResolved.Text = "Mark as Resolved";
            this.btnMarkResolved.UseVisualStyleBackColor = false;
            this.btnMarkResolved.Click += new System.EventHandler(this.button1_Click);
            // 
            // ItemCardControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gainsboro;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.btnMarkResolved);
            this.Controls.Add(this.lblItemID);
            this.Controls.Add(this.lblItemStatus);
            this.Controls.Add(this.lblItemLocation);
            this.Controls.Add(this.lblItemCategory);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.lblItemDate);
            this.Controls.Add(this.lblItemType);
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "ItemCardControl";
            this.Size = new System.Drawing.Size(300, 192);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblItemType;
        private System.Windows.Forms.Label lblItemDate;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblItemCategory;
        private System.Windows.Forms.Label lblItemLocation;
        private System.Windows.Forms.Label lblItemStatus;
        private System.Windows.Forms.Label lblItemID;
        private System.Windows.Forms.Button btnMarkResolved;
    }
}
