namespace CRUD_Flow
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
            labelNotes = new Label();
            listBoxNotes = new ListBox();
            labelTitle = new Label();
            txtTitle = new TextBox();
            labelContent = new Label();
            richTextBox1 = new RichTextBox();
            btnCreate = new Button();
            btnRead = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            SuspendLayout();
            // 
            // labelNotes
            // 
            labelNotes.AutoSize = true;
            labelNotes.Location = new Point(537, 44);
            labelNotes.Name = "labelNotes";
            labelNotes.Size = new Size(38, 15);
            labelNotes.TabIndex = 0;
            labelNotes.Text = "Notes";
            // 
            // listBoxNotes
            // 
            listBoxNotes.FormattingEnabled = true;
            listBoxNotes.ItemHeight = 15;
            listBoxNotes.Location = new Point(355, 62);
            listBoxNotes.Name = "listBoxNotes";
            listBoxNotes.Size = new Size(381, 319);
            listBoxNotes.TabIndex = 1;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Location = new Point(189, 44);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(30, 15);
            labelTitle.TabIndex = 2;
            labelTitle.Text = "Title";
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(65, 62);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(284, 23);
            txtTitle.TabIndex = 3;
            // 
            // labelContent
            // 
            labelContent.AutoSize = true;
            labelContent.Location = new Point(180, 88);
            labelContent.Name = "labelContent";
            labelContent.Size = new Size(50, 15);
            labelContent.TabIndex = 4;
            labelContent.Text = "Content";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(65, 106);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(284, 165);
            richTextBox1.TabIndex = 5;
            richTextBox1.Text = "";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(86, 287);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(106, 36);
            btnCreate.TabIndex = 6;
            btnCreate.Text = "Create";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnRead
            // 
            btnRead.Location = new Point(220, 287);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(106, 36);
            btnRead.TabIndex = 7;
            btnRead.Text = "Read";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(86, 344);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(106, 36);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(220, 344);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(106, 36);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnRead);
            Controls.Add(btnCreate);
            Controls.Add(richTextBox1);
            Controls.Add(labelContent);
            Controls.Add(txtTitle);
            Controls.Add(labelTitle);
            Controls.Add(listBoxNotes);
            Controls.Add(labelNotes);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelNotes;
        private ListBox listBoxNotes;
        private Label labelTitle;
        private TextBox txtTitle;
        private Label labelContent;
        private RichTextBox richTextBox1;
        private Button btnCreate;
        private Button btnRead;
        private Button btnUpdate;
        private Button btnDelete;
    }
}
