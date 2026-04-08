namespace RPG_Database
{
    partial class frmMainMenu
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
            btnCharacterForm = new Button();
            btnItemForm = new Button();
            btnCharacterInventoryForm = new Button();
            SuspendLayout();
            // 
            // btnCharacterForm
            // 
            btnCharacterForm.Location = new Point(375, 289);
            btnCharacterForm.Name = "btnCharacterForm";
            btnCharacterForm.Size = new Size(294, 58);
            btnCharacterForm.TabIndex = 0;
            btnCharacterForm.Text = "Character Table";
            btnCharacterForm.UseVisualStyleBackColor = true;
            btnCharacterForm.Click += btnCharacterForm_Click;
            // 
            // btnItemForm
            // 
            btnItemForm.Location = new Point(418, 196);
            btnItemForm.Name = "btnItemForm";
            btnItemForm.Size = new Size(214, 58);
            btnItemForm.TabIndex = 1;
            btnItemForm.Text = "Item Table";
            btnItemForm.UseVisualStyleBackColor = true;
            btnItemForm.Click += btnItemForm_Click;
            // 
            // btnCharacterInventoryForm
            // 
            btnCharacterInventoryForm.Location = new Point(327, 395);
            btnCharacterInventoryForm.Name = "btnCharacterInventoryForm";
            btnCharacterInventoryForm.Size = new Size(388, 58);
            btnCharacterInventoryForm.TabIndex = 2;
            btnCharacterInventoryForm.Text = "Character Inventory Table";
            btnCharacterInventoryForm.UseVisualStyleBackColor = true;
            btnCharacterInventoryForm.Click += btnCharacterInventoryForm_Click;
            // 
            // frmMainMenu
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1095, 683);
            Controls.Add(btnCharacterInventoryForm);
            Controls.Add(btnItemForm);
            Controls.Add(btnCharacterForm);
            Name = "frmMainMenu";
            Text = "Main Menu";
            ResumeLayout(false);
        }

        #endregion

        private Button btnCharacterForm;
        private Button btnItemForm;
        private Button btnCharacterInventoryForm;
    }
}
