namespace CompareERMs
{
    partial class Form1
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
            pnlRelH = new TableLayoutPanel();
            label3 = new Label();
            label4 = new Label();
            dgvEntitiesH = new DataGridView();
            label5 = new Label();
            label6 = new Label();
            dgvSpecializationNoH = new DataGridView();
            dgvSpecializationH = new DataGridView();
            button1 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvEntitiesNoH).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvEntitiesH).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSpecializationNoH).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvSpecializationH).BeginInit();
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
            // pnlRelH
            // 
            pnlRelH.ColumnCount = 1;
            pnlRelH.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlRelH.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 20F));
            pnlRelH.Location = new Point(1330, 378);
            pnlRelH.Name = "pnlRelH";
            pnlRelH.RowCount = 2;
            pnlRelH.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRelH.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            pnlRelH.Size = new Size(610, 420);
            pnlRelH.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(1141, 354);
            label3.Name = "label3";
            label3.Size = new Size(100, 20);
            label3.TabIndex = 9;
            label3.Text = "Relationships:";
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
            // dgvEntitiesH
            // 
            dgvEntitiesH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvEntitiesH.Location = new Point(1070, 378);
            dgvEntitiesH.Name = "dgvEntitiesH";
            dgvEntitiesH.RowHeadersWidth = 51;
            dgvEntitiesH.Size = new Size(247, 260);
            dgvEntitiesH.TabIndex = 7;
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
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(878, 316);
            label6.Name = "label6";
            label6.Size = new Size(108, 20);
            label6.TabIndex = 12;
            label6.Text = "With heuristics:";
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
            // dgvSpecializationH
            // 
            dgvSpecializationH.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSpecializationH.Location = new Point(1071, 651);
            dgvSpecializationH.Name = "dgvSpecializationH";
            dgvSpecializationH.RowHeadersWidth = 51;
            dgvSpecializationH.Size = new Size(247, 118);
            dgvSpecializationH.TabIndex = 14;
            // 
            // button1
            // 
            button1.Location = new Point(1021, 12);
            button1.Name = "button1";
            button1.Size = new Size(267, 29);
            button1.TabIndex = 15;
            button1.Text = "Prikazi resenja";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1539, 840);
            Controls.Add(button1);
            Controls.Add(dgvSpecializationH);
            Controls.Add(dgvSpecializationNoH);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(pnlRelH);
            Controls.Add(label3);
            Controls.Add(label4);
            Controls.Add(dgvEntitiesH);
            Controls.Add(pnlRelNoH);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(dgvEntitiesNoH);
            Controls.Add(txtVerbalDescription);
            Controls.Add(lbRequirements);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvEntitiesNoH).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvEntitiesH).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSpecializationNoH).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSpecializationH).EndInit();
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
        private TableLayoutPanel pnlRelH;
        private Label label3;
        private Label label4;
        private DataGridView dgvEntitiesH;
        private Label label5;
        private Label label6;
        private DataGridView dgvSpecializationNoH;
        private DataGridView dgvSpecializationH;
        private Button button1;
    }
}
