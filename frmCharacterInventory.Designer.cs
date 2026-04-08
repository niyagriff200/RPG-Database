namespace RPG_Database
{
    partial class frmCharacterInventory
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
            dvgCharacterInventoryInfo = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dvgCharacterInventoryInfo).BeginInit();
            SuspendLayout();
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(36, 34);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(188, 58);
            btnReturn.TabIndex = 1;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // dvgCharacterInventoryInfo
            // 
            dvgCharacterInventoryInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgCharacterInventoryInfo.Location = new Point(36, 119);
            dvgCharacterInventoryInfo.Name = "dvgCharacterInventoryInfo";
            dvgCharacterInventoryInfo.RowHeadersWidth = 102;
            dvgCharacterInventoryInfo.Size = new Size(1054, 480);
            dvgCharacterInventoryInfo.TabIndex = 2;
            // 
            // frmCharacterInventory
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1145, 643);
            Controls.Add(dvgCharacterInventoryInfo);
            Controls.Add(btnReturn);
            Name = "frmCharacterInventory";
            Text = "Character Inventory Information";
            Load += frmCharacterInventory_Load;
            ((System.ComponentModel.ISupportInitialize)dvgCharacterInventoryInfo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnReturn;
        private DataGridView dvgCharacterInventoryInfo;
    }
}