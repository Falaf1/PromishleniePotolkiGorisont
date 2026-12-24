using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QRCoder;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        private List<string> qrItems = new List<string>();
        private int qrIndex = 0;

        public Form1()
        {
            InitializeComponent();
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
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
                lblResult.Text = "Ввод не принят";
                return;
            }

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

        // ---------- Передача на телефон ----------

        private void btnSend_Click(object sender, EventArgs e)
        {
            qrItems = new List<string>();

            foreach (string h in Calculation.LoadHistory())
                if (!string.IsNullOrWhiteSpace(h))
                    qrItems.Add("H:" + h);

            foreach (string j in Calculation.LoadJournal())
                if (!string.IsNullOrWhiteSpace(j))
                    qrItems.Add("J:" + j);

            qrIndex = 0;
            ShowQr();
            timerQr.Start();
        }

        private void timerQr_Tick(object sender, EventArgs e)
        {
            int total = qrItems.Count;
            qrIndex++;
            if (qrIndex > total + 1)
                qrIndex = 0;
            ShowQr();
        }

        private void ShowQr()
        {
            int total = qrItems.Count;

            if (qrIndex == 0)
            {
                DrawQr("START;" + total);
                lblQrCaption.Text = "Начало";
            }
            else if (qrIndex <= total)
            {
                DrawQr("PIECE;" + qrIndex + ";" + total + ";" + qrItems[qrIndex - 1]);
                lblQrCaption.Text = "Кусок " + qrIndex + " из " + total;
            }
            else
            {
                DrawQr("END;" + total);
                lblQrCaption.Text = "Конец";
            }
        }

        private void DrawQr(string text)
        {
            using (var gen = new QRCodeGenerator())
            using (var data = gen.CreateQrCode(text, QRCodeGenerator.ECCLevel.L))
            using (var qr = new QRCode(data))
            {
                if (picQr.Image != null) picQr.Image.Dispose();
                picQr.Image = qr.GetGraphic(8);
            }
        }
    }
}
