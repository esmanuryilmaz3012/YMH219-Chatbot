using System;
using System.Windows.Forms;

namespace Chatbot
{
    public partial class Form1 : Form
    {
        // Sohbet mantığını bu sınıf yönetiyor. Form sadece ona mesaj iletiyor.
        private readonly ChatServisi _servis = new ChatServisi();

        public Form1()
        {
            InitializeComponent();
        }

        private async void btnGonder_Click(object sender, EventArgs e)
        {
            // Baştaki ve sondaki boşlukları temizle
            string mesaj = txtMesaj.Text.Trim();

            // Boş mesaj gönderme
            if (string.IsNullOrEmpty(mesaj))
                return;

            // Cevap gelene kadar butonu kapat
            btnGonder.Enabled = false;

            // Kullanıcının mesajını ekranda göster ve kutuyu temizle
            rtbSohbet.AppendText("Sen: " + mesaj + Environment.NewLine);
            txtMesaj.Clear();

            try
            {
                // Servise gönder ve cevabı bekle (form donmaz)
                string yanit = await _servis.MesajGonderAsync(mesaj);

                // Botun cevabını ekrana yaz
                rtbSohbet.AppendText("Bot: " + yanit + Environment.NewLine + Environment.NewLine);
            }
            finally
            {
                // Hata olsa da olmasa da butonu tekrar aç
                btnGonder.Enabled = true;
                txtMesaj.Focus();
            }
        }
    }
}