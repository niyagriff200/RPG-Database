namespace RPG_Database
{
    partial class frmCharacter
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
            dvgCharacterInfo = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dvgCharacterInfo).BeginInit();
            SuspendLayout();
            // 
            // btnReturn
            // 
            btnReturn.Location = new Point(39, 34);
            btnReturn.Name = "btnReturn";
            btnReturn.Size = new Size(188, 58);
            btnReturn.TabIndex = 0;
            btnReturn.Text = "Return";
            btnReturn.UseVisualStyleBackColor = true;
            btnReturn.Click += btnReturn_Click;
            // 
            // dvgCharacterInfo
            // 
            dvgCharacterInfo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dvgCharacterInfo.Location = new Point(103, 109);
            dvgCharacterInfo.Name = "dvgCharacterInfo";
            dvgCharacterInfo.RowHeadersWidth = 102;
            dvgCharacterInfo.Size = new Size(931, 534);
            dvgCharacterInfo.TabIndex = 1;
            // 
            // frmCharacter
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1166, 685);
            Controls.Add(dvgCharacterInfo);
            Controls.Add(btnReturn);
            Name = "frmCharacter";
            Text = "Character Information";
            Load += frmCharacter_Load;
            ((System.ComponentModel.ISupportInitialize)dvgCharacterInfo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnReturn;
        private DataGridView dvgCharacterInfo;
    }
}