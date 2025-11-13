namespace dotnet_lab8a
{
    partial class FormMain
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
		private void InitializeComponent ()
		{
			this.tableLayoutPanel1 = new TableLayoutPanel();
			this.textBoxFile = new TextBox();
			this.tableLayoutPanel2 = new TableLayoutPanel();
			this.labelPath = new Label();
			this.textBoxPath = new TextBox();
			this.buttonSelectFile = new Button();
			this.buttonSave = new Button();
			this.openFileDialog = new OpenFileDialog();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			this.SuspendLayout();
			// 
			// tableLayoutPanel1
			// 
			this.tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Inset;
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			this.tableLayoutPanel1.Controls.Add(this.textBoxFile, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 1);
			this.tableLayoutPanel1.Dock = DockStyle.Fill;
			this.tableLayoutPanel1.Location = new Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
			this.tableLayoutPanel1.Size = new Size(496, 345);
			this.tableLayoutPanel1.TabIndex = 0;
			// 
			// textBoxFile
			// 
			this.textBoxFile.AcceptsTab = true;
			this.textBoxFile.Dock = DockStyle.Fill;
			this.textBoxFile.Font = new Font("Consolas", 11F);
			this.textBoxFile.Location = new Point(5, 5);
			this.textBoxFile.Multiline = true;
			this.textBoxFile.Name = "textBoxFile";
			this.textBoxFile.ScrollBars = ScrollBars.Both;
			this.textBoxFile.Size = new Size(486, 297);
			this.textBoxFile.TabIndex = 0;
			this.textBoxFile.WordWrap = false;
			// 
			// tableLayoutPanel2
			// 
			this.tableLayoutPanel2.ColumnCount = 4;
			this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 45F));
			this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
			this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 72F));
			this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 85F));
			this.tableLayoutPanel2.Controls.Add(this.labelPath, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.textBoxPath, 1, 0);
			this.tableLayoutPanel2.Controls.Add(this.buttonSelectFile, 2, 0);
			this.tableLayoutPanel2.Controls.Add(this.buttonSave, 3, 0);
			this.tableLayoutPanel2.Dock = DockStyle.Fill;
			this.tableLayoutPanel2.Location = new Point(5, 310);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 1;
			this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
			this.tableLayoutPanel2.Size = new Size(486, 30);
			this.tableLayoutPanel2.TabIndex = 1;
			// 
			// labelPath
			// 
			this.labelPath.AutoSize = true;
			this.labelPath.Location = new Point(3, 0);
			this.labelPath.Name = "labelPath";
			this.labelPath.Size = new Size(36, 15);
			this.labelPath.TabIndex = 0;
			this.labelPath.Text = "Путь:";
			// 
			// textBoxPath
			// 
			this.textBoxPath.Dock = DockStyle.Fill;
			this.textBoxPath.Location = new Point(48, 3);
			this.textBoxPath.Name = "textBoxPath";
			this.textBoxPath.ReadOnly = true;
			this.textBoxPath.Size = new Size(278, 23);
			this.textBoxPath.TabIndex = 1;
			// 
			// buttonSelectFile
			// 
			this.buttonSelectFile.Dock = DockStyle.Fill;
			this.buttonSelectFile.Location = new Point(332, 3);
			this.buttonSelectFile.Name = "buttonSelectFile";
			this.buttonSelectFile.Size = new Size(66, 24);
			this.buttonSelectFile.TabIndex = 2;
			this.buttonSelectFile.Text = "Открыть";
			this.buttonSelectFile.UseVisualStyleBackColor = true;
			this.buttonSelectFile.Click += this.buttonSelectFile_Click;
			// 
			// buttonSave
			// 
			this.buttonSave.Dock = DockStyle.Fill;
			this.buttonSave.Location = new Point(404, 3);
			this.buttonSave.Name = "buttonSave";
			this.buttonSave.Size = new Size(79, 24);
			this.buttonSave.TabIndex = 3;
			this.buttonSave.Text = "Сохранить";
			this.buttonSave.UseVisualStyleBackColor = true;
			this.buttonSave.Click += this.buttonSave_Click;
			// 
			// openFileDialog
			// 
			this.openFileDialog.Filter = "Текстовый файл (*.txt)|*.txt|Все файлы (*.*)|*.*";
			this.openFileDialog.RestoreDirectory = true;
			this.openFileDialog.SelectReadOnly = false;
			// 
			// FormMain
			// 
			this.AutoScaleDimensions = new SizeF(7F, 15F);
			this.AutoScaleMode = AutoScaleMode.Font;
			this.ClientSize = new Size(496, 345);
			this.Controls.Add(this.tableLayoutPanel1);
			this.MinimumSize = new Size(320, 144);
			this.Name = "FormMain";
			this.Text = "Текстовый редактор";
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel1.PerformLayout();
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel2.PerformLayout();
			this.ResumeLayout(false);
		}

		#endregion

		private TableLayoutPanel tableLayoutPanel1;
		private TextBox textBoxFile;
		private TableLayoutPanel tableLayoutPanel2;
		private Label labelPath;
		private TextBox textBoxPath;
		private OpenFileDialog openFileDialog;
		private Button buttonSelectFile;
		private Button buttonSave;
	}
}
