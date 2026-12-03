namespace LibraryApp
{
    partial class AddEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtTitle = new TextBox();
            txtAuthor = new TextBox();
            txtYear = new TextBox();
            txtGenre = new TextBox();
            SuspendLayout();
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.BackColor = Color.FromArgb(33, 37, 41);
            btnSave.Cursor = Cursors.Hand;
            btnSave.FlatAppearance.BorderColor = Color.FromArgb(33, 37, 41);
            btnSave.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 58, 64);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(321, 250);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(116, 36);
            btnSave.TabIndex = 8;
            btnSave.Text = "Сохранить";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.BackColor = Color.White;
            btnCancel.Cursor = Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(206, 212, 218);
            btnCancel.FlatAppearance.MouseOverBackColor = Color.FromArgb(248, 249, 250);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 9.5F);
            btnCancel.ForeColor = Color.FromArgb(33, 37, 41);
            btnCancel.Location = new Point(447, 250);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(106, 36);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Отмена";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = Color.FromArgb(73, 80, 87);
            label1.Location = new Point(24, 28);
            label1.Name = "label1";
            label1.Size = new Size(65, 17);
            label1.TabIndex = 0;
            label1.Text = "Название";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(73, 80, 87);
            label2.Location = new Point(24, 68);
            label2.Name = "label2";
            label2.Size = new Size(44, 17);
            label2.TabIndex = 2;
            label2.Text = "Автор";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(73, 80, 87);
            label3.Location = new Point(24, 108);
            label3.Name = "label3";
            label3.Size = new Size(81, 17);
            label3.TabIndex = 4;
            label3.Text = "Год издания";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = Color.FromArgb(73, 80, 87);
            label4.Location = new Point(24, 148);
            label4.Name = "label4";
            label4.Size = new Size(41, 17);
            label4.TabIndex = 6;
            label4.Text = "Жанр";
            // 
            // txtTitle
            // 
            txtTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Location = new Point(120, 25);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(433, 24);
            txtTitle.TabIndex = 1;
            // 
            // txtAuthor
            // 
            txtAuthor.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtAuthor.BorderStyle = BorderStyle.FixedSingle;
            txtAuthor.Location = new Point(120, 65);
            txtAuthor.Name = "txtAuthor";
            txtAuthor.Size = new Size(433, 24);
            txtAuthor.TabIndex = 3;
            // 
            // txtYear
            // 
            txtYear.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtYear.BorderStyle = BorderStyle.FixedSingle;
            txtYear.Location = new Point(120, 105);
            txtYear.Name = "txtYear";
            txtYear.Size = new Size(433, 24);
            txtYear.TabIndex = 5;
            // 
            // txtGenre
            // 
            txtGenre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtGenre.BorderStyle = BorderStyle.FixedSingle;
            txtGenre.Location = new Point(120, 145);
            txtGenre.Name = "txtGenre";
            txtGenre.Size = new Size(433, 24);
            txtGenre.TabIndex = 7;
            // 
            // AddEditForm
            // 
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnCancel;
            ClientSize = new Size(577, 310);
            Controls.Add(txtGenre);
            Controls.Add(txtYear);
            Controls.Add(txtAuthor);
            Controls.Add(txtTitle);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Font = new Font("Segoe UI", 9.5F);
            MaximizeBox = false;
            MinimizeBox = false;
            MinimumSize = new Size(380, 295);
            Name = "AddEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Книга";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button btnSave;
        private Button btnCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtTitle;
        private TextBox txtAuthor;
        private TextBox txtYear;
        private TextBox txtGenre;
    }
}
