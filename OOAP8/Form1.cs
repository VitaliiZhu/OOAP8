using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OOAP8
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cmbFormat.Items.AddRange(new string[] { "MM-DD-YYYY", "DD-MM-YYYY", "YYYY-MM-DD" });
            cmbFormat.SelectedIndex = 0;
        }
        private void btnConvert_Click(object sender, EventArgs e)
        {
            string input = txtInput.Text;
            Context context = new Context(input);
            AbstractExpression expression = null;

            switch (cmbFormat.SelectedItem.ToString())
            {
                case "MM-DD-YYYY":
                    expression = new AmericanDateExpression();
                    break;
                case "DD-MM-YYYY":
                    expression = new EuropeanDateExpression();
                    break;
                case "YYYY-MM-DD":
                    expression = new IsoDateExpression();
                    break;
            }

            try
            {
                expression?.Interpret(context);

                if (context.Output != DateTime.MinValue)
                {
                    lblResult.Text = $"Успішно! Об'єкт DateTime: {context.Output.ToLongDateString()}";
                    lblResult.ForeColor = Color.Green;
                }
                else
                {
                    lblResult.Text = "Помилка: Невірний формат дати.";
                    lblResult.ForeColor = Color.Red;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Сталася помилка: {ex.Message}");
            }
        }
    }
}
