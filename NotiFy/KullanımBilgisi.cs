using System;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;

namespace Opera
{
    public partial class KullanımBilgisi : Form
    {
        private Microsoft.Web.WebView2.WinForms.WebView2 webView2;
        public KullanımBilgisi()
        {
            
            InitializeComponent();
         
            string urL = $"http://www.youtube.com/embed/HeT35jPTKsU?autoplay=1";

           // InitializeAsync();



        }

        //private async void InitializeAsync()
        //{
        //    await webView2.EnsureCoreWebView2Async(null);

        //    // YouTube video URL'sini belirleyin. Örnek bir video ID kullanıldı.
        //    string videoID = "HeT35jPTKsU"; // Buraya istediğiniz YouTube video ID'sini koyun.
        //    webView2.Source = new Uri($"https://www.youtube.com/embed/{videoID}");
        //}


        public bool TelegramKullanim;
        public void VisibleTelegramKullanim(bool x)
        {
            TelegramKullanim = x;
        }
        public bool DcKullanim;
        public void VisibleDcKullanim(bool x)
        {
            DcKullanim = x;
        }
        public bool KsModKullanim;
        public void VisibleKsKullanim(bool x)
        {
            KsModKullanim = x;
        }

        private void KullanımBilgisi_Load(object sender, EventArgs e)
        {
            if (DcKullanim)
            {
                lbl_Dc_kullanim.Visible = true;
            }
            if (KsModKullanim)
            {
                lbl_Ks_Kullanim.Visible = true;
            }
            if (TelegramKullanim)
            {
                lbl_TelegramKullanim.Visible = true;
            }
            this.MaximizeBox = false;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void KullanımBilgisi_FormClosing(object sender, FormClosingEventArgs e)
        {
            lbl_Dc_kullanim.Visible = false;
            lbl_Ks_Kullanim.Visible = false;
          
        }
    }
}
