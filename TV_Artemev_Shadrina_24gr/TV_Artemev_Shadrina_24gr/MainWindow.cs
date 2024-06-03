using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TV_Artemev_Shadrina_24gr
{
    public partial class MainWindow : Form
    {
        private FileCreator _creator;
        private string _saveQuestionsPath;
        private string _saveAnswersPath;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _creator = new FileCreator();
            savePath_textBox.Text = _creator.SavingQuestionsPath;
            saveFileDialog.FileName = _creator.SavingQuestionsPath;
            checkedExercises.DoubleClick += new EventHandler(checkedExercises_Clicked);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void savePath_textBox_TextChanged(object sender, EventArgs e)
        {
            
        }

        // кнопка "Сохранить файл"
        private void saveFile_button_Click(object sender, EventArgs e)
        {
            _saveQuestionsPath = savePath_textBox.Text;
            _saveAnswersPath = _saveQuestionsPath.Substring(0, _saveQuestionsPath.Length - 5) + "_ответы.docx";
            if (_creator != null && _saveQuestionsPath.Length > 0) {
                _creator.SavingQuestionsPath = _saveQuestionsPath;
                _creator.SavingAnswersPath = _saveAnswersPath;
                _creator.CreateWordDoc(ref checkedExercises, (int)numOfVar.Value);
                string message = "Файлы сохранены!";
                string caption = "Успех!";
                MessageBoxButtons buttons = MessageBoxButtons.OK;
                DialogResult result;

                // Displays the MessageBox.
                result = MessageBox.Show(message, caption, buttons);
                if (result == System.Windows.Forms.DialogResult.OK)
                {
                    unchekAllAtEnd();
                }

            }
        }

        // кнопка "Указать путь"
        private void openSaveFileDialog_button_Click(object sender, EventArgs e)
        {
            saveFileDialog.ShowDialog();
        }

        private void saveFileDialog_FileOk(object sender, CancelEventArgs e)
        {
            savePath_textBox.Text = saveFileDialog.FileName;
        }

        private void numOfVar_ValueChanged(object sender, EventArgs e)
        {
        }

        private void checkedExercises_SelectedIndexChanged(object sender, EventArgs e)
        {
            checkedExercises_Clicked(sender, e);
        }
        private void checkedExercises_Clicked(object sender, EventArgs e)
        {
            saveFile_button.Enabled = checkedExercises.CheckedItems.Count > 0;
        }
        // кнопка "Выбрать все"
        private void checkAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < checkedExercises.Items.Count; i++)
            {
                checkedExercises.SetItemChecked(i, true);
            }
            saveFile_button.Enabled = true;
        }
        // кнопка "Очистить выбор"
        private void uncheckAll_Click(object sender, EventArgs e)
        {
            unchekAllAtEnd();
        }
        private void unchekAllAtEnd()
        {
            for (int i = 0; i < checkedExercises.Items.Count; i++)
            {
                checkedExercises.SetItemChecked(i, false);
            }
            saveFile_button.Enabled = false;
        }
    }
}
