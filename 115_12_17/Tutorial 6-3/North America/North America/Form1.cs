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

namespace North_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 初始化表單上的所有元件。
            InitializeComponent();
        }

        // GetFileName 方法讓使用者選取檔案，並將檔名傳回指定的變數。

        // GetCountries 方法開啟指定檔案，並將檔案內容顯示在國家清單中。
        

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            // 用來儲存使用者選取的檔名。
            string filename;

            // 取得使用者選取的檔案名稱。
            GetFileName(out filename);

            // 如果使用者選取了檔案，則開啟檔案並將內容顯示在國家清單中。
            GetCountries(filename);
        }


        private void GetFileName(out string filename)
        {
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                filename = openFileDialog1.FileName;// 取得使用者選取的檔案名稱。
            }
            else
            {
                filename = string.Empty;// 如果使用者取消選取檔案，則將檔名設為空字串。
            }
        }


        private void GetCountries(string filename)
        {
            try
            {
                string countryName;
                StreamReader inputFile=File.OpenText(filename);// 開啟指定的檔案。

                countriesListBox.Items.Clear();// 清除國家清單中的所有項目。

                while (!inputFile.EndOfStream)// 讀取檔案中的每一行，直到檔案結尾。
                {
                    countryName = inputFile.ReadLine();// 讀取檔案中的一行。
                    countriesListBox.Items.Add(countryName);// 將讀取到的國家名稱加入國家清單中。
                }

                inputFile.Close();// 關閉檔案。


            }
        
            catch (Exception ex)
            {
                MessageBox.Show("發生錯誤: " + ex.Message);
            }


        }
        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }

    }
}
