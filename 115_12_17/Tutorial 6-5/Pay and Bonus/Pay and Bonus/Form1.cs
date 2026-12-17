using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pay_and_Bonus
{
    public partial class Form1 : Form
    {
        // 設定退休金提撥比例為 5%。
        private const decimal CONTRIB_RATE = 0.05m;

        public Form1()
        {
            // 建立表單上的所有控制項。
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            decimal grossPay = 0m, bonus = 0m; // 總薪資
            // 計算按鈕的處理程式目前保留為空白。
            if (InputIsValid(ref grossPay, ref bonus))
            {
                decimal contribution = CalculatContribution(grossPay, bonus);
                contributionLabel.Text = contribution.ToString("C");


            }
        }

        private bool InputIsValid(ref decimal grossPay, ref decimal bonus)
        {
            bool isValid = true;
            // 驗證總薪資輸入框的內容是否為有效的數字。
            if (decimal.TryParse(grossPayTextBox.Text, out grossPay))
            {
                if (decimal.TryParse(bonusTextBox.Text, out bonus))
                {
                    isValid = true;
                }
                else
                {
                    MessageBox.Show("請輸入有效的獎金數字。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    isValid = false;
                }
            }
            else
            {
                MessageBox.Show("請輸入有效的總薪資數字。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                isValid = false;
            }
            return isValid;
        }


        private decimal CalculatContribution(decimal grossPay, decimal bonus)
        {
            return (grossPay + bonus) * CONTRIB_RATE;
        }


        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }
    }

}





