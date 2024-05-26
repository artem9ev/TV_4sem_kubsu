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
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.openSaveFileDialog_button = new System.Windows.Forms.Button();
            this.checkedExercises = new System.Windows.Forms.CheckedListBox();
            this.numOfVar = new System.Windows.Forms.NumericUpDown();
            this.checkAll = new System.Windows.Forms.Button();
            this.uncheckAll = new System.Windows.Forms.Button();
            label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numOfVar)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(121, 317);
            label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(34, 13);
            label1.TabIndex = 2;
            label1.Text = "Путь:";
            label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // saveFile_button
            // 
            this.saveFile_button.Enabled = false;
            this.saveFile_button.Location = new System.Drawing.Point(33, 360);
            this.saveFile_button.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.saveFile_button.Name = "saveFile_button";
            this.saveFile_button.Size = new System.Drawing.Size(112, 20);
            this.saveFile_button.TabIndex = 0;
            this.saveFile_button.Text = "Сохранить";
            this.saveFile_button.UseVisualStyleBackColor = true;
            this.saveFile_button.Click += new System.EventHandler(this.saveFile_button_Click);
            // 
            // savePath_textBox
            // 
            this.savePath_textBox.Location = new System.Drawing.Point(124, 333);
            this.savePath_textBox.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.savePath_textBox.Name = "savePath_textBox";
            this.savePath_textBox.ReadOnly = true;
            this.savePath_textBox.Size = new System.Drawing.Size(477, 20);
            this.savePath_textBox.TabIndex = 1;
            this.savePath_textBox.TextChanged += new System.EventHandler(this.savePath_textBox_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(30, 41);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(100, 13);
            this.label2.TabIndex = 3;
            this.label2.Text = "Кол-во вариантов:";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Filter = "(*.docx)|*.docx";
            this.saveFileDialog.FileOk += new System.ComponentModel.CancelEventHandler(this.saveFileDialog_FileOk);
            // 
            // openSaveFileDialog_button
            // 
            this.openSaveFileDialog_button.Location = new System.Drawing.Point(33, 331);
            this.openSaveFileDialog_button.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.openSaveFileDialog_button.Name = "openSaveFileDialog_button";
            this.openSaveFileDialog_button.Size = new System.Drawing.Size(88, 20);
            this.openSaveFileDialog_button.TabIndex = 5;
            this.openSaveFileDialog_button.Text = "Указать путь:";
            this.openSaveFileDialog_button.UseVisualStyleBackColor = true;
            this.openSaveFileDialog_button.Click += new System.EventHandler(this.openSaveFileDialog_button_Click);
            // 
            // checkedExercises
            // 
            this.checkedExercises.FormattingEnabled = true;
            this.checkedExercises.Items.AddRange(new object[] {
            "Задание 1",
            "Задание 2",
            "Задание 3",
            "Задание 4",
            "Задание 5",
            "Задание 6",
            "Задание 7",
            "Задание 8",
            "Задание 9",
            "Задание 10",
            "Задание 11",
            "Задание 12",
            "Задание 13",
            "Задание 14",
            "Задание 15",
            "Задание 16",
            "Задание 17",
            "Задание 18",
            "Задание 19",
            "Задание 20",
            "Задание 21"});
            this.checkedExercises.Location = new System.Drawing.Point(33, 99);
            this.checkedExercises.Name = "checkedExercises";
            this.checkedExercises.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.checkedExercises.Size = new System.Drawing.Size(396, 214);
            this.checkedExercises.TabIndex = 6;
            this.checkedExercises.SelectedIndexChanged += new System.EventHandler(this.checkedExercises_SelectedIndexChanged);
            // 
            // numOfVar
            // 
            this.numOfVar.Location = new System.Drawing.Point(135, 39);
            this.numOfVar.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numOfVar.Name = "numOfVar";
            this.numOfVar.Size = new System.Drawing.Size(63, 20);
            this.numOfVar.TabIndex = 7;
            this.numOfVar.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numOfVar.ValueChanged += new System.EventHandler(this.numOfVar_ValueChanged);
            // 
            // checkAll
            // 
            this.checkAll.Location = new System.Drawing.Point(33, 70);
            this.checkAll.Name = "checkAll";
            this.checkAll.Size = new System.Drawing.Size(88, 23);
            this.checkAll.TabIndex = 8;
            this.checkAll.Text = "Выбрать все";
            this.checkAll.UseVisualStyleBackColor = true;
            this.checkAll.Click += new System.EventHandler(this.checkAll_Click);
            // 
            // uncheckAll
            // 
            this.uncheckAll.Location = new System.Drawing.Point(127, 70);
            this.uncheckAll.Name = "uncheckAll";
            this.uncheckAll.Size = new System.Drawing.Size(102, 23);
            this.uncheckAll.TabIndex = 9;
            this.uncheckAll.Text = "Сбросить выбор";
            this.uncheckAll.UseVisualStyleBackColor = true;
            this.uncheckAll.Click += new System.EventHandler(this.uncheckAll_Click);
            // 
            // MainWindow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 421);
            this.Controls.Add(this.uncheckAll);
            this.Controls.Add(this.checkAll);
            this.Controls.Add(this.numOfVar);
            this.Controls.Add(this.checkedExercises);
            this.Controls.Add(this.openSaveFileDialog_button);
            this.Controls.Add(this.label2);
            this.Controls.Add(label1);
            this.Controls.Add(this.savePath_textBox);
            this.Controls.Add(this.saveFile_button);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximumSize = new System.Drawing.Size(680, 460);
            this.MinimumSize = new System.Drawing.Size(680, 460);
            this.Name = "MainWindow";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numOfVar)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button saveFile_button;
        private System.Windows.Forms.TextBox savePath_textBox;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.SaveFileDialog saveFileDialog;
        private System.Windows.Forms.Button openSaveFileDialog_button;
        private System.Windows.Forms.CheckedListBox checkedExercises;
        private System.Windows.Forms.NumericUpDown numOfVar;
        private System.Windows.Forms.Button checkAll;
        private System.Windows.Forms.Button uncheckAll;
    }
}

