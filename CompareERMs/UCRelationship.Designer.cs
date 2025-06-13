namespace CompareERMs
{
    partial class UCRelationship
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
            txtEntity1 = new TextBox();
            txtEntity2 = new TextBox();
            txtMultiplicity1 = new TextBox();
            txtMultiplicity2 = new TextBox();
            txtRelationshipName = new TextBox();
            SuspendLayout();
            // 
            // txtEntity1
            // 
            txtEntity1.Location = new Point(36, 30);
            txtEntity1.Name = "txtEntity1";
            txtEntity1.ReadOnly = true;
            txtEntity1.Size = new Size(125, 27);
            txtEntity1.TabIndex = 0;
            // 
            // txtEntity2
            // 
            txtEntity2.Location = new Point(450, 30);
            txtEntity2.Name = "txtEntity2";
            txtEntity2.ReadOnly = true;
            txtEntity2.Size = new Size(125, 27);
            txtEntity2.TabIndex = 1;
            // 
            // txtMultiplicity1
            // 
            txtMultiplicity1.Location = new Point(180, 20);
            txtMultiplicity1.Name = "txtMultiplicity1";
            txtMultiplicity1.ReadOnly = true;
            txtMultiplicity1.Size = new Size(44, 27);
            txtMultiplicity1.TabIndex = 2;
            // 
            // txtMultiplicity2
            // 
            txtMultiplicity2.Location = new Point(387, 20);
            txtMultiplicity2.Name = "txtMultiplicity2";
            txtMultiplicity2.ReadOnly = true;
            txtMultiplicity2.Size = new Size(44, 27);
            txtMultiplicity2.TabIndex = 3;
            // 
            // txtRelationshipName
            // 
            txtRelationshipName.Location = new Point(243, 30);
            txtRelationshipName.Name = "txtRelationshipName";
            txtRelationshipName.ReadOnly = true;
            txtRelationshipName.Size = new Size(125, 27);
            txtRelationshipName.TabIndex = 4;
            // 
            // UCRelationship
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(txtRelationshipName);
            Controls.Add(txtMultiplicity2);
            Controls.Add(txtMultiplicity1);
            Controls.Add(txtEntity2);
            Controls.Add(txtEntity1);
            Name = "UCRelationship";
            Size = new Size(622, 75);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtEntity1;
        private TextBox txtEntity2;
        private TextBox txtMultiplicity1;
        private TextBox txtMultiplicity2;
        private TextBox txtRelationshipName;
    }
}
