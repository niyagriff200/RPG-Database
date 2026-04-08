namespace RPG_Database
{
    partial class frmItems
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
            btnReturn = new Button();
            dvgItemInfo = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dvgItemInfo).BeginInit();
            SuspendLayout();
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(24, 29);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(188, 58);
            btnReturn.TabIndex = 1;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // dvgItemInfo
            // 
            dvgItemInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgItemInfo.Location = new Point(43, 93);
            dvgItemInfo.Name = "dvgItemInfo";
            dvgItemInfo.RowHeadersWidth = 102;
            dvgItemInfo.Size = new Size(1031, 564);
            dvgItemInfo.TabIndex = 2;
            // 
            // frmItems
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1129, 702);
            Controls.Add(dvgItemInfo);
            Controls.Add(btnReturn);
            Name = "frmItems";
            Text = "Item Information";
            Load += frmItems_Load;
            ((System.ComponentModel.ISupportInitialize)dvgItemInfo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnReturn;
        private DataGridView dvgItemInfo;
    }
}