using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net.Mail;
using System.Net;

namespace OtoMatikMailGönder
{
    public partial class OtomatikMailGöndericiX : Form
    {
        private DateTime scheduledTime;
        private bool isScheduled = false;
        private Timer mailTimer;
        public OtomatikMailGöndericiX()
        {

            InitializeComponent();
            mailTimer = new Timer();
            mailTimer.Interval = 1000; // her saniye kontrol
            mailTimer.Tick += timer1_Tick;

            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "dd.MM.yyyy HH:mm";
            dateTimePicker1.ShowUpDown = true; // Takvim yerine sadece saat/tarih kutusu görünür
        }

        private void btnSend_Click(object sender, EventArgs e)
        {
            string to = txtTo.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string body = txtBody.Text;
            SendMail(to, subject, body);
        }

        
            


        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            scheduledTime = dateTimePicker1.Value;

            if (scheduledTime <= DateTime.Now)
            {
                MessageBox.Show("Lütfen gelecekte bir tarih ve saat seçin.", "Geçersiz Zaman");
                return;
            }

            isScheduled = true;
            mailTimer.Start();
            MessageBox.Show("Mail, " + scheduledTime.ToString("dd.MM.yyyy HH:mm") + " tarihinde gönderilecek.", "Zamanlama Başarılı");
        }

        private void timer1_Tick(object sender, EventArgs e)
        {

            if (isScheduled && DateTime.Now >= scheduledTime)
            {
                mailTimer.Stop();
                isScheduled = false;
                string to = txtTo.Text;
                string subject = txtSubject.Text;
                string body = txtBody.Text;
                SendMail(to, subject, body); // bu fonksiyon maili gönderir
            }

        }
      private void SendMail(string to, string subject, string body)
{
    try
    {
        string from = "your-email@example.com";
        string appPassword = "your-app-password";

        MailMessage mail = new MailMessage(from, to, subject, body);

        SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587)
        {
            Credentials = new NetworkCredential(from, appPassword),
            EnableSsl = true
        };

        smtp.Send(mail);
        MessageBox.Show("Mail başarıyla gönderildi!", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
    catch (Exception ex)
    {
        MessageBox.Show("Mail gönderme sırasında hata oluştu:\n" + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

        private void btnScheduleSend_Click(object sender, EventArgs e)
        {
            scheduledTime = dateTimePicker1.Value;

            if (scheduledTime <= DateTime.Now)
            {
                MessageBox.Show("Lütfen gelecekte bir tarih ve saat seçin.", "Geçersiz Zaman");
                return;
            }

            isScheduled = true;
            mailTimer.Start();
            MessageBox.Show("Mail, " + scheduledTime.ToString("dd.MM.yyyy HH:mm") + " tarihinde gönderilecek.", "Zamanlama Başarılı");
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {

        }
    }
    }



