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
			this.splitContainerTopBottom = new SplitContainer();
			this.textBoxStudent = new TextBox();
			this.labelStudent = new Label();
			this.splitContainerLeftRight = new SplitContainer();
			this.labelClass = new Label();
			this.textBoxClass = new TextBox();
			this.textBoxMark = new TextBox();
			this.labelMark = new Label();
			this.buttonDelete = new Button();
			((System.ComponentModel.ISupportInitialize)this.splitContainerTopBottom).BeginInit();
			this.splitContainerTopBottom.Panel1.SuspendLayout();
			this.splitContainerTopBottom.Panel2.SuspendLayout();
			this.splitContainerTopBottom.SuspendLayout();
			((System.ComponentModel.ISupportInitialize)this.splitContainerLeftRight).BeginInit();
			this.splitContainerLeftRight.Panel1.SuspendLayout();
			this.splitContainerLeftRight.Panel2.SuspendLayout();
			this.splitContainerLeftRight.SuspendLayout();
			this.SuspendLayout();
			// 
			// splitContainerTopBottom
			// 
			this.splitContainerTopBottom.Dock = DockStyle.Fill;
			this.splitContainerTopBottom.Location = new Point(0, 0);
			this.splitContainerTopBottom.Name = "splitContainerTopBottom";
			this.splitContainerTopBottom.Orientation = Orientation.Horizontal;
			// 
			// splitContainerTopBottom.Panel1
			// 
			this.splitContainerTopBottom.Panel1.Controls.Add(this.textBoxStudent);
			this.splitContainerTopBottom.Panel1.Controls.Add(this.labelStudent);
			// 
			// splitContainerTopBottom.Panel2
			// 
			this.splitContainerTopBottom.Panel2.Controls.Add(this.splitContainerLeftRight);
			this.splitContainerTopBottom.Size = new Size(786, 68);
			this.splitContainerTopBottom.SplitterDistance = 30;
			this.splitContainerTopBottom.TabIndex = 0;
			// 
			// textBoxStudent
			// 
			this.textBoxStudent.Anchor = AnchorStyles.Right;
			this.textBoxStudent.Location = new Point(59, 3);
			this.textBoxStudent.Name = "textBoxStudent";
			this.textBoxStudent.ReadOnly = true;
			this.textBoxStudent.Size = new Size(724, 23);
			this.textBoxStudent.TabIndex = 1;
			// 
			// labelStudent
			// 
			this.labelStudent.AutoSize = true;
			this.labelStudent.Location = new Point(8, 3);
			this.labelStudent.Name = "labelStudent";
			this.labelStudent.Size = new Size(50, 15);
			this.labelStudent.TabIndex = 0;
			this.labelStudent.Text = "Студент";
			// 
			// splitContainerLeftRight
			// 
			this.splitContainerLeftRight.Dock = DockStyle.Fill;
			this.splitContainerLeftRight.Location = new Point(0, 0);
			this.splitContainerLeftRight.Name = "splitContainerLeftRight";
			// 
			// splitContainerLeftRight.Panel1
			// 
			this.splitContainerLeftRight.Panel1.Controls.Add(this.labelClass);
			this.splitContainerLeftRight.Panel1.Controls.Add(this.textBoxClass);
			// 
			// splitContainerLeftRight.Panel2
			// 
			this.splitContainerLeftRight.Panel2.Controls.Add(this.textBoxMark);
			this.splitContainerLeftRight.Panel2.Controls.Add(this.labelMark);
			this.splitContainerLeftRight.Panel2.Controls.Add(this.buttonDelete);
			this.splitContainerLeftRight.Size = new Size(786, 34);
			this.splitContainerLeftRight.SplitterDistance = 543;
			this.splitContainerLeftRight.TabIndex = 0;
			// 
			// labelClass
			// 
			this.labelClass.AutoSize = true;
			this.labelClass.Location = new Point(3, 4);
			this.labelClass.Name = "labelClass";
			this.labelClass.Size = new Size(55, 15);
			this.labelClass.TabIndex = 2;
			this.labelClass.Text = "Предмет";
			// 
			// textBoxClass
			// 
			this.textBoxClass.Location = new Point(59, 4);
			this.textBoxClass.Name = "textBoxClass";
			this.textBoxClass.ReadOnly = true;
			this.textBoxClass.Size = new Size(481, 23);
			this.textBoxClass.TabIndex = 0;
			// 
			// textBoxMark
			// 
			this.textBoxMark.Location = new Point(59, 3);
			this.textBoxMark.Name = "textBoxMark";
			this.textBoxMark.ReadOnly = true;
			this.textBoxMark.Size = new Size(98, 23);
			this.textBoxMark.TabIndex = 2;
			// 
			// labelMark
			// 
			this.labelMark.AutoSize = true;
			this.labelMark.Location = new Point(5, 3);
			this.labelMark.Name = "labelMark";
			this.labelMark.Size = new Size(48, 15);
			this.labelMark.TabIndex = 1;
			this.labelMark.Text = "Оценка";
			// 
			// buttonDelete
			// 
			this.buttonDelete.Location = new Point(161, 4);
			this.buttonDelete.Name = "buttonDelete";
			this.buttonDelete.Size = new Size(75, 23);
			this.buttonDelete.TabIndex = 0;
			this.buttonDelete.Text = "Удалить";
			this.buttonDelete.UseVisualStyleBackColor = true;
			this.buttonDelete.Click += this.buttonDelete_Click;
			// 
			// UserControlPlan
			// 
			this.AutoScaleDimensions = new SizeF(7F, 15F);
			this.AutoScaleMode = AutoScaleMode.Font;
			this.Controls.Add(this.splitContainerTopBottom);
			this.Name = "UserControlPlan";
			this.Size = new Size(786, 68);
			this.Load += this.UserControlPlan_Load;
			this.MouseClick += this.UserControlPlan_MouseClick;
			this.splitContainerTopBottom.Panel1.ResumeLayout(false);
			this.splitContainerTopBottom.Panel1.PerformLayout();
			this.splitContainerTopBottom.Panel2.ResumeLayout(false);
			((System.ComponentModel.ISupportInitialize)this.splitContainerTopBottom).EndInit();
			this.splitContainerTopBottom.ResumeLayout(false);
			this.splitContainerLeftRight.Panel1.ResumeLayout(false);
			this.splitContainerLeftRight.Panel1.PerformLayout();
			this.splitContainerLeftRight.Panel2.ResumeLayout(false);
			this.splitContainerLeftRight.Panel2.PerformLayout();
			((System.ComponentModel.ISupportInitialize)this.splitContainerLeftRight).EndInit();
			this.splitContainerLeftRight.ResumeLayout(false);
			this.ResumeLayout(false);
		}

		#endregion

		private SplitContainer splitContainerTopBottom;
		private TextBox textBoxStudent;
		private Label labelStudent;
		private SplitContainer splitContainerLeftRight;
		private TextBox textBoxMark;
		private Label labelMark;
		private Button buttonDelete;
		private Label labelClass;
		private TextBox textBoxClass;
	}
}
