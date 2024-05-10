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
        private string _savePath;
        private string _text;

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _creator = new FileCreator();
            savePath_textBox.Text = _creator.SavingPath;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void savePath_textBox_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void fileText_richTextBox_TextChanged(object sender, EventArgs e)
        {

        } 

        // кнопка "Сохранить файл"
        private void saveFile_button_Click(object sender, EventArgs e)
        {
            _savePath = savePath_textBox.Text;
            _text = fileText_richTextBox.Text;
            if (_creator != null && _savePath.Length > 0 && _text.Length > 0) {
                _creator.SavingPath = _savePath;
                _creator.CreateWordDoc(_savePath, _text);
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

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
