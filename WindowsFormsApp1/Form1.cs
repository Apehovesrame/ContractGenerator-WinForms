using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Xceed.Words.NET;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string templatePath = @"C:\Users\Apehovesrame\Desktop\krpp\5. Договор купли-продажи с рассрочкой.docx";

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Word Documents|*.docx";
                sfd.FileName = "Готовый_Договор.docx";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        ProcessDocument(templatePath, sfd.FileName);
                        MessageBox.Show("Файл успешно сохранен.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка: " + ex.Message);
                    }
                }
            }
        }

        private void ProcessDocument(string input, string output)
        {
            using (var doc = DocX.Load(input))
            {
                var data = new Dictionary<string, string>
                {
                    { "[наименование населенного пункта]", txtCity.Text },
                    { "[число, месяц, год прописью]", txtDateStr.Text },
                    { "[Ф. И. О. полностью]", txtSellerName.Text },
                    { "[Адрес_Продавца]", txtSellerAddress.Text },
                    { "[Паспорт_Продавца]", txtSellerPassport.Text },
                    { "[Ф. И. О. Покупателя полностью]", txtBuyerName.Text },
                    { "[Адрес_Покупателя]", txtBuyerAddress.Text },
                    { "[Паспорт_Покупателя]", txtBuyerPassport.Text },
                    { "[Адрес_Квартиры]", txtFlatAddress.Text },
                    { "[Цена_Цифрами]", txtPrice.Text }
                };

                foreach (var entry in data)
                {
                    doc.ReplaceText(entry.Key, entry.Value ?? "", false, System.Text.RegularExpressions.RegexOptions.None);
                }

                doc.SaveAs(output);
            }
        }
    }
}