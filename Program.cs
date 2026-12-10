using System;
using System.Drawing;
using System.Windows.Forms;

namespace ErrorControl
{
    public class MainForm : Form
    {
        // Початкові дані
        private readonly string[] values = { "12", "помилка", "30", "7" };

        private readonly ListBox listBoxValues;
        private readonly Button buttonCalculate;
        private readonly Label labelResult;

        public MainForm()
        {
            Text = "Контроль помилок";
            ClientSize = new Size(340, 270);
            StartPosition = FormStartPosition.CenterScreen;

            // ListBox з початковими рядками
            listBoxValues = new ListBox
            {
                Location = new Point(20, 20),
                Size = new Size(300, 120)
            };
            listBoxValues.Items.AddRange(values);

            // Кнопка «Підрахувати»
            buttonCalculate = new Button
            {
                Text = "Підрахувати",
                Location = new Point(20, 150),
                Size = new Size(120, 32)
            };
            buttonCalculate.Click += ButtonCalculate_Click;

            // Label для результату
            labelResult = new Label
            {
                Location = new Point(20, 195),
                Size = new Size(300, 50),
                Text = "Натисніть «Підрахувати»"
            };

            Controls.Add(listBoxValues);
            Controls.Add(buttonCalculate);
            Controls.Add(labelResult);
        }

        private void ButtonCalculate_Click(object? sender, EventArgs e)
        {
            int sum = 0;
            int skipped = 0;

            foreach (string value in values)
            {
                // Безпечне перетворення через int.TryParse
                if (int.TryParse(value, out int number))
                    sum += number;
                else
                    skipped++;
            }

            labelResult.Text = $"Сума: {sum}\nПропущено нечислових записів: {skipped}";
        }
    }

    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}