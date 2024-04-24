namespace TV_Artemev_Shadrina_24gr
{
    partial class MainWindow
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.Label label1;
            this.saveFile_button = new System.Windows.Forms.Button();
            this.savePath_textBox = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.fileText_richTextBox = new System.Windows.Forms.RichTextBox();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.openSaveFileDialog_button = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(222, 586);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(63, 25);
            label1.TabIndex = 2;
            label1.Text = "Путь:";
            label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // saveFile_button
            // 
            this.saveFile_button.Location = new System.Drawing.Point(60, 664);
            this.saveFile_button.Name = "saveFile_button";
            this.saveFile_button.Size = new System.Drawing.Size(206, 37);
            this.saveFile_button.TabIndex = 0;
            this.saveFile_button.Text = "Сохранить";
            this.saveFile_button.UseVisualStyleBackColor = true;
            this.saveFile_button.Click += new System.EventHandler(this.saveFile_button_Click);
            // 
            // savePath_textBox
            // 
            this.savePath_textBox.Location = new System.Drawing.Point(227, 614);
            this.savePath_textBox.Name = "savePath_textBox";
            this.savePath_textBox.ReadOnly = true;
            this.savePath_textBox.Size = new System.Drawing.Size(871, 29);
            this.savePath_textBox.TabIndex = 1;
            this.savePath_textBox.TextChanged += new System.EventHandler(this.savePath_textBox_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(71, 139);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "Текст в файле";
            // 
            // fileText_richTextBox
            // 
            this.fileText_richTextBox.Location = new System.Drawing.Point(60, 194);
            this.fileText_richTextBox.Name = "fileText_richTextBox";
            this.fileText_richTextBox.Size = new System.Drawing.Size(295, 96);
            this.fileText_richTextBox.TabIndex = 4;
            this.fileText_richTextBox.Text = "";
            this.fileText_richTextBox.TextChanged += new System.EventHandler(this.fileText_richTextBox_TextChanged);
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Filter = "(*.docx)|*.docx";
            this.saveFileDialog.FileOk += new System.ComponentModel.CancelEventHandler(this.saveFileDialog_FileOk);
            // 
            // openSaveFileDialog_button
            // 
            this.openSaveFileDialog_button.Location = new System.Drawing.Point(60, 611);
            this.openSaveFileDialog_button.Name = "openSaveFileDialog_button";
            this.openSaveFileDialog_button.Size = new System.Drawing.Size(161, 37);
            this.openSaveFileDialog_button.TabIndex = 5;
            this.openSaveFileDialog_button.Text = "Указать путь:";
            this.openSaveFileDialog_button.UseVisualStyleBackColor = true;
            this.openSaveFileDialog_button.Click += new System.EventHandler(this.openSaveFileDialog_button_Click);
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1176, 766);
            this.Controls.Add(this.openSaveFileDialog_button);
            this.Controls.Add(this.fileText_richTextBox);
            this.Controls.Add(this.label2);
            this.Controls.Add(label1);
            this.Controls.Add(this.savePath_textBox);
            this.Controls.Add(this.saveFile_button);
            this.Name = "MainWindow";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button saveFile_button;
        private System.Windows.Forms.TextBox savePath_textBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox fileText_richTextBox;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.Button openSaveFileDialog_button;
    }
}

