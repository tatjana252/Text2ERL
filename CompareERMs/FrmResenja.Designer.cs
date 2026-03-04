namespace CompareERMs
{
    partial class FrmResenja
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
            lbRequirements = new ListBox();
            txtVerbalDescription = new TextBox();
            dgvEntitiesNoH = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            pnlRelNoH = new TableLayoutPanel();
            label4 = new Label();
            label5 = new Label();
            dgvSpecializationNoH = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvEntitiesNoH).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSpecializationNoH).BeginInit();
            SuspendLayout();
            // 
            // lbRequirements
            // 
            lbRequirements.FormattingEnabled = true;
            lbRequirements.Location = new Point(12, 12);
            lbRequirements.Name = "lbRequirements";
            lbRequirements.Size = new Size(150, 664);
            lbRequirements.TabIndex = 0;
            lbRequirements.SelectedIndexChanged += lbRequirements_SelectedIndexChanged;
            // 
            // txtVerbalDescription
            // 
            txtVerbalDescription.Location = new Point(168, 12);
            txtVerbalDescription.Multiline = true;
            txtVerbalDescription.Name = "txtVerbalDescription";
            txtVerbalDescription.Size = new Size(820, 301);
            txtVerbalDescription.TabIndex = 1;
            // 
            // dgvEntitiesNoH
            // 
            dgvEntitiesNoH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEntitiesNoH.Location = new Point(168, 378);
            dgvEntitiesNoH.Name = "dgvEntitiesNoH";
            dgvEntitiesNoH.RowHeadersWidth = 51;
            dgvEntitiesNoH.Size = new Size(247, 260);
            dgvEntitiesNoH.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(168, 349);
            label1.Name = "label1";
            label1.Size = new Size(60, 20);
            label1.TabIndex = 3;
            label1.Text = "Entities:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(449, 347);
            label2.Name = "label2";
            label2.Size = new Size(100, 20);
            label2.TabIndex = 4;
            label2.Text = "Relationships:";
            // 
            // pnlRelNoH
            // 
            pnlRelNoH.ColumnCount = 1;
            pnlRelNoH.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlRelNoH.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            pnlRelNoH.Location = new Point(448, 378);
            pnlRelNoH.Name = "pnlRelNoH";
            pnlRelNoH.RowCount = 2;
            pnlRelNoH.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRelNoH.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRelNoH.Size = new Size(610, 420);
            pnlRelNoH.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(878, 349);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 8;
            label4.Text = "Entities:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(168, 316);
            label5.Name = "label5";
            label5.Size = new Size(97, 20);
            label5.TabIndex = 11;
            label5.Text = "No heuristics:";
            // 
            // dgvSpecializationNoH
            // 
            dgvSpecializationNoH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSpecializationNoH.Location = new Point(168, 651);
            dgvSpecializationNoH.Name = "dgvSpecializationNoH";
            dgvSpecializationNoH.RowHeadersWidth = 51;
            dgvSpecializationNoH.Size = new Size(247, 118);
            dgvSpecializationNoH.TabIndex = 13;
            // 
            // FrmResenja
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1096, 840);
            Controls.Add(dgvSpecializationNoH);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(pnlRelNoH);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvEntitiesNoH);
            Controls.Add(txtVerbalDescription);
            Controls.Add(lbRequirements);
            Name = "FrmResenja";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEntitiesNoH).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSpecializationNoH).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lbRequirements;
        private TextBox txtVerbalDescription;
        private DataGridView dgvEntitiesNoH;
        private Label label1;
        private Label label2;
        private TableLayoutPanel pnlRelNoH;
        private Label label4;
        private Label label5;
        private DataGridView dgvSpecializationNoH;
    }
}
