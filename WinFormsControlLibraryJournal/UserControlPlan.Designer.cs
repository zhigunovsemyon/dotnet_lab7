namespace WinFormsControlLibraryJournal
{
	partial class UserControlPlan
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose (bool disposing)
		{
			if (disposing && (components != null)) {
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Component Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify 
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent ()
		{
			this.textBoxStudent = new TextBox();
			this.labelClass = new Label();
			this.textBoxClass = new TextBox();
			this.textBoxMark = new TextBox();
			this.labelMark = new Label();
			this.buttonDelete = new Button();
			this.labelStudent = new Label();
			this.tableLayoutPanel1 = new TableLayoutPanel();
			this.tableLayoutPanel2 = new TableLayoutPanel();
			this.tableLayoutPanel3 = new TableLayoutPanel();
			this.tableLayoutPanel1.SuspendLayout();
			this.tableLayoutPanel2.SuspendLayout();
			this.tableLayoutPanel3.SuspendLayout();
			this.SuspendLayout();
			// 
			// textBoxStudent
			// 
			this.textBoxStudent.Dock = DockStyle.Fill;
			this.textBoxStudent.Location = new Point(66, 3);
			this.textBoxStudent.Name = "textBoxStudent";
			this.textBoxStudent.ReadOnly = true;
			this.textBoxStudent.Size = new Size(525, 23);
			this.textBoxStudent.TabIndex = 1;
			// 
			// labelClass
			// 
			this.labelClass.AutoSize = true;
			this.labelClass.Location = new Point(3, 0);
			this.labelClass.Name = "labelClass";
			this.labelClass.Size = new Size(55, 15);
			this.labelClass.TabIndex = 2;
			this.labelClass.Text = "Предмет";
			// 
			// textBoxClass
			// 
			this.textBoxClass.Dock = DockStyle.Fill;
			this.textBoxClass.Location = new Point(64, 3);
			this.textBoxClass.Name = "textBoxClass";
			this.textBoxClass.ReadOnly = true;
			this.textBoxClass.Size = new Size(336, 23);
			this.textBoxClass.TabIndex = 0;
			// 
			// textBoxMark
			// 
			this.textBoxMark.Dock = DockStyle.Fill;
			this.textBoxMark.Location = new Point(461, 3);
			this.textBoxMark.Name = "textBoxMark";
			this.textBoxMark.ReadOnly = true;
			this.textBoxMark.Size = new Size(60, 23);
			this.textBoxMark.TabIndex = 2;
			// 
			// labelMark
			// 
			this.labelMark.AutoSize = true;
			this.labelMark.Location = new Point(406, 0);
			this.labelMark.Name = "labelMark";
			this.labelMark.Size = new Size(48, 15);
			this.labelMark.TabIndex = 1;
			this.labelMark.Text = "Оценка";
			// 
			// buttonDelete
			// 
			this.buttonDelete.Location = new Point(527, 3);
			this.buttonDelete.Name = "buttonDelete";
			this.buttonDelete.Size = new Size(64, 22);
			this.buttonDelete.TabIndex = 0;
			this.buttonDelete.Text = "Удалить";
			this.buttonDelete.UseVisualStyleBackColor = true;
			this.buttonDelete.Click += this.buttonDelete_Click;
			// 
			// labelStudent
			// 
			this.labelStudent.AutoSize = true;
			this.labelStudent.Dock = DockStyle.Fill;
			this.labelStudent.Location = new Point(3, 0);
			this.labelStudent.Name = "labelStudent";
			this.labelStudent.Size = new Size(57, 29);
			this.labelStudent.TabIndex = 0;
			this.labelStudent.Text = "Студент";
			// 
			// tableLayoutPanel1
			// 
			this.tableLayoutPanel1.ColumnCount = 1;
			this.tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel2, 0, 0);
			this.tableLayoutPanel1.Controls.Add(this.tableLayoutPanel3, 0, 1);
			this.tableLayoutPanel1.Dock = DockStyle.Fill;
			this.tableLayoutPanel1.Location = new Point(0, 0);
			this.tableLayoutPanel1.Name = "tableLayoutPanel1";
			this.tableLayoutPanel1.RowCount = 2;
			this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50.9803925F));
			this.tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 49.0196075F));
			this.tableLayoutPanel1.Size = new Size(600, 69);
			this.tableLayoutPanel1.TabIndex = 3;
			// 
			// tableLayoutPanel2
			// 
			this.tableLayoutPanel2.ColumnCount = 2;
			this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10.606061F));
			this.tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 89.3939362F));
			this.tableLayoutPanel2.Controls.Add(this.labelStudent, 0, 0);
			this.tableLayoutPanel2.Controls.Add(this.textBoxStudent, 1, 0);
			this.tableLayoutPanel2.Dock = DockStyle.Fill;
			this.tableLayoutPanel2.Location = new Point(3, 3);
			this.tableLayoutPanel2.Name = "tableLayoutPanel2";
			this.tableLayoutPanel2.RowCount = 1;
			this.tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			this.tableLayoutPanel2.Size = new Size(594, 29);
			this.tableLayoutPanel2.TabIndex = 0;
			// 
			// tableLayoutPanel3
			// 
			this.tableLayoutPanel3.ColumnCount = 5;
			this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15.1364765F));
			this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 84.8635254F));
			this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 55F));
			this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 66F));
			this.tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 69F));
			this.tableLayoutPanel3.Controls.Add(this.buttonDelete, 4, 0);
			this.tableLayoutPanel3.Controls.Add(this.textBoxMark, 3, 0);
			this.tableLayoutPanel3.Controls.Add(this.textBoxClass, 1, 0);
			this.tableLayoutPanel3.Controls.Add(this.labelMark, 2, 0);
			this.tableLayoutPanel3.Controls.Add(this.labelClass, 0, 0);
			this.tableLayoutPanel3.Dock = DockStyle.Fill;
			this.tableLayoutPanel3.Location = new Point(3, 38);
			this.tableLayoutPanel3.Name = "tableLayoutPanel3";
			this.tableLayoutPanel3.RowCount = 1;
			this.tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
			this.tableLayoutPanel3.Size = new Size(594, 28);
			this.tableLayoutPanel3.TabIndex = 1;
			// 
			// UserControlPlan
			// 
			this.AutoScaleDimensions = new SizeF(7F, 15F);
			this.AutoScaleMode = AutoScaleMode.Font;
			this.Controls.Add(this.tableLayoutPanel1);
			this.Name = "UserControlPlan";
			this.Size = new Size(600, 69);
			this.Load += this.UserControlPlan_Load;
			this.Click += this.UserControlPlan_Click;
			this.tableLayoutPanel1.ResumeLayout(false);
			this.tableLayoutPanel2.ResumeLayout(false);
			this.tableLayoutPanel2.PerformLayout();
			this.tableLayoutPanel3.ResumeLayout(false);
			this.tableLayoutPanel3.PerformLayout();
			this.ResumeLayout(false);
		}

		#endregion
		private TextBox textBoxStudent;
		private TextBox textBoxMark;
		private Label labelMark;
		private Button buttonDelete;
		private Label labelClass;
		private TextBox textBoxClass;
		private Label labelStudent;
		private TableLayoutPanel tableLayoutPanel1;
		private TableLayoutPanel tableLayoutPanel2;
		private TableLayoutPanel tableLayoutPanel3;
	}
}
