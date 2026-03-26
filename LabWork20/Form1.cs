using System;
using System.Windows.Forms;

namespace LabWork20
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                int h1 = Parse(txtH1.Text, "години (початок)");
                int m1 = Parse(txtM1.Text, "хвилини (початок)");
                int s1 = Parse(txtS1.Text, "секунди (початок)");

                int h2 = Parse(txtH2.Text, "години (кінець)");
                int m2 = Parse(txtM2.Text, "хвилини (кінець)");
                int s2 = Parse(txtS2.Text, "секунди (кінець)");

                int start = h1 * 3600 + m1 * 60 + s1;
                int end = h2 * 3600 + m2 * 60 + s2;

                if (end < start)
                    throw new ArgumentException("Час завершення менший за початок");

                int diffSec = end - start;

                // округлення вгору до хвилин
                int minutes = diffSec / 60;
                if (diffSec % 60 != 0)
                    minutes++;

                lblResult.Text = $"Тривалість: {minutes} хв";
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Помилка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int Parse(string text, string name)
        {
            if (string.IsNullOrWhiteSpace(text))
                throw new FormatException($"Поле {name} порожнє");

            if (!int.TryParse(text, out int value))
                throw new FormatException($"Поле {name} повинно бути числом");

            if (value < 0)
                throw new ArgumentException($"Поле {name} не може бути від'ємним");

            return value;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtH1.Clear(); txtM1.Clear(); txtS1.Clear();
            txtH2.Clear(); txtM2.Clear(); txtS2.Clear();
            lblResult.Text = "Результат:";
        }
    }
}