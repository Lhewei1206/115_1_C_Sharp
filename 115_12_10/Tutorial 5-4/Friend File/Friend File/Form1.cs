using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Friend_File
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void writeNameButton_Click(object sender, EventArgs e)
        {
            try
            {
                StreamWriter outputFile;

                saveFile.InitialDirectory = "C:\\Users\\m303\\Documents";

                if (saveFile.ShowDialog()== DialogResult.OK)
                {
                    outputFile = File.CreateText(saveFile.FileName);

                    outputFile.WriteLine(nameTextBox.Text);

                    outputFile.Close();

                    MessageBox.Show("朋友的名字已寫入檔案。");
                } 
                else
                {
                    MessageBox.Show("未選擇檔案。");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("發生錯誤: " + ex.Message, "錯誤");
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }
}
