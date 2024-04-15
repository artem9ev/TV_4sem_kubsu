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
        private string _name;
        private string _text;

        public MainWindow()
        {
            InitializeComponent();
            _creator = new FileCreator();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        } 

        private void button1_Click(object sender, EventArgs e)
        {
            _name = textBox1.Text;
            _text = richTextBox1.Text;
            if (_creator != null && _name.Length > 0 && _text.Length > 0) {
                _creator.CreateNewWord(_text, _name);
            }
        }
    }
}
