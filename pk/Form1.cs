using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Поле «Сотрудник» оставляем пустым
            LoadHistoryToScreen();
        }

        private void LoadHistoryToScreen()
        {
            txtHistory.Clear();

            string[] lines = Calculation.LoadHistory();
            bool hasAny = false;

            foreach (string line in lines)
            {
                if (!string.IsNullOrWhiteSpace(line))
                {
                    txtHistory.AppendText(line + Environment.NewLine);
                    hasAny = true;
                }
            }

            lblResult.Text = hasAny ? "" : "История пуста";
        }

        private void btnCalc_Click(object sender, EventArgs e)
        {
            string time = DateTime.Now.ToString("HH:mm");
            string employee = txtEmployee.Text.Trim();

            string line = Calculation.Calculate(
                time,
                employee,
                txtObject.Text,
                txtArea.Text,
                cmbSystem.SelectedItem?.ToString(),
                cmbMount.SelectedItem?.ToString());

            if (line == null)
            {
                // Ввод не принят: в историю ничего не добавляем
                lblResult.Text = "Ввод не принят";
                return;
            }

            // Показываем фразу и дописываем строку в историю на экране
            int dash = line.LastIndexOf(" — ", StringComparison.Ordinal);
            lblResult.Text = dash >= 0 ? line.Substring(dash + 3) : line;

            txtHistory.AppendText(line + Environment.NewLine);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtHistory.Clear();
            lblResult.Text = "История пуста";

            string time = DateTime.Now.ToString("HH:mm");
            string employee = txtEmployee.Text.Trim();
            Calculation.ClearHistory(time, employee);
        }
    }
}