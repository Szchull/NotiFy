using OpenCvSharp.XFeatures2D;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using InputInterceptorNS;

using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Opera
{
    public partial class NotiUİ : Form
    {

        #region FORM LOAD NESNE OLUŞTURMA İMPORTLAR

        Thread th1;
        Thread th2;
        bool k = InputInterceptor.Initialize();
        ScreenProcess sP;
        Alarm alarm = new Alarm();
        Process[] processes = Process.GetProcessesByName("KnightOnline");
        TelegramSettings telegramSettings;
        public NotiUİ()
        {
         
            sP = new ScreenProcess(this);
            InitializeComponent();
           
            LoadSettings();
            telegramSettings = new TelegramSettings();
            tabDiscord.Enabled = true;
            this.MaximizeBox = false;
            Kayits = new string[25];
            LoadWebhookUrl();
            this.KeyPreview = true;
            txt_LOG.ScrollBars = ScrollBars.Vertical;
            rchtxt_GelenMSG.MouseUp += rchtxt_GelenMSG_MouseUp;

         

            using (FileStream fs = new FileStream("Resources/RefWeapon.png", FileMode.Open, FileAccess.Read))
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    fs.CopyTo(ms);
                    picture_RefResim.Image = Image.FromStream(ms);
                }
            }




        }

        [DllImport("user32.dll")]
        public static extern int ExitWindowsEx(uint uFlags, uint dwReason);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        #endregion


        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////


        #region BUTON VE CLİCK OLAYLARI

        private void btn_Start_Click(object sender, EventArgs e)
        {
            StartTikla();

        }
        private void StartTikla()
        {
            btn_PencereNameDegis.Enabled = false;
            if (chk_Ks.Checked || chk_DC.Checked)
            {
                txt_LOG.Text = "";
                btn_Start.Visible = false;
                btn_Stop.Visible = true;
                cntrLoopHP = true;
                controlMekanizma = true;

                tmr_StartStop.Start();
                btn_Start.Enabled = false;
            }
            else
            {
                MessageBox.Show("Hiç bir seçim yapmadınız.. \n\n Ks Kontrol veya  Dc/Ölüm kontrol aktif olması gerekmektedir.");
            }

        }
        private void btn_Stop_Click(object sender, EventArgs e)
        {
            kontroLTreceived = true;
            btnStop();
           

        }
        bool kontroLTreceived;
        public void btnStop()
        {
            if (kontroLTreceived)
            {
                telegramSettings.StopListening();        
                tmr_StartStop.Stop();
            }
            
           
            btn_PencereNameDegis.Enabled = true;
            btn_Start.Visible = true;
            btn_Stop.Visible = false;
            chk_Envanter.Checked = false;
            chk_Rpr.Checked = false;
            chk_Genie.Checked = false;

          

            sP.DeleteTemp();
            

            tutarsizXP = true;
            controlMekanizma = false;
            cntrLoopHP = false;

            btn_Start.Enabled = true;
            chk_DC.Checked = false;
            chk_Ks.Checked = false;
            CheckEvents();

            
            if (th2 != null)
            {
                th2.Abort();
            }
            if (th1 != null)
            {
                th1.Abort();
            }
        }

       
        private void btnKullanim_Click(object sender, EventArgs e)
        {
            KullanımBilgisi kb = new KullanımBilgisi();

            kb.VisibleDcKullanim(true);
            kb.Show();
        }

        private void chkDiscordActive_Click(object sender, EventArgs e)
        {
            string webHookText = txt_webhookUrl.Text;
            if (webHookText.ToLower().Contains("https://discord.com/api/webhooks"))
            {

            }
            else
            {
                chk_DiscordActive.Checked = false;
                MessageBox.Show("Lütfen Geçerli Bir Discord Webhook Adresi Girin Ve Kayıt Edin.");
            }

        }
        private void btnSustur_Click(object sender, EventArgs e)
        {
            alarm.Sustur();
        }

        private void btn_WebhookKayit_Click(object sender, EventArgs e)
        {
            
            txt_webhookUrl.Enabled = false;
            btn_WebhookKayit.Enabled = false;
            btn_WebhookDegis.Enabled = true;
            chk_DiscordActive.Enabled = true;

            txt_TelegramMbasi.Text = txtMesageBasi.Text;

            SaveSettings();


         


        }

        private void btn_WebhookDegis_Click(object sender, EventArgs e)
        {
            chk_DiscordActive.Checked = false;
            chk_DiscordActive.Enabled = false;
            btn_WebhookKayit.Enabled = true;
            
            txt_webhookUrl.Enabled = true;

        }

        #endregion


        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////



        #region CHECK BOXLAR

        private void chkFailSkill_CheckedChanged_2(object sender, EventArgs e)
        {
            if (chkFailSkill.Checked)
            {
                txtFailSkill.Enabled = false;
            }
            else
            {
                txtFailSkill.Enabled = true;
            }
        }
    
        private void chk_Ks_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_Ks.Checked)
            {
                tmrKskutuKontrol.Start();
                txtAlarmMobControl.Enabled = false;
                txtDelay.Enabled = false;
                txtExp.Enabled = false;
                txtKSCalismaAraligi.Enabled = false;
                txtOran.Enabled = false;
               
            }
            else
            {
                txtAlarmMobControl.Enabled = true;
                txtDelay.Enabled = true;
                txtExp.Enabled = true;
                txtKSCalismaAraligi.Enabled = true;
                txtOran.Enabled = true;
                tmrKskutuKontrol.Stop();
                if (!chk_DC.Checked)
                {
                    if (!btn_Start.Enabled)
                    {
                        btnStop();
                    }
                }
            }





        }
        private void CheckEvents()
        {
            if (chk_DC.Checked)
            {
                txtKontrolSure.Enabled = false;

            }
            else
            {
                if (!chk_Ks.Checked)
                {
                    if (!btn_Start.Enabled)
                    {
                        btnStop();
                        btn_Start.Visible = true;
                        btn_Stop.Visible = false;
                    }

                }
                txtKontrolSure.Enabled = true;

            }

            if (chk_Ks.Checked)
            {
                tmrKskutuKontrol.Start();
            }
            else
            {
                tmrKskutuKontrol.Stop();
                if (!chk_DC.Checked)
                {
                    if (!btn_Start.Enabled)
                    {
                        btnStop();
                    }
                }
            }
        }
        private void chk_DC_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_DC.Checked)
            {
                txtKontrolSure.Enabled = false;
                tmrChkDC.Start();

            }
            else
            {
                txtKontrolSure.Enabled = true;
                tmrChkDC.Stop();
                if (!chk_Ks.Checked)
                {
                    if (!btn_Start.Enabled)
                    {
                        btnStop();
                        btn_Start.Visible = true;
                        btn_Stop.Visible = false;
                    }

                }


            }
        }


        private void chkUst_CheckedChanged(object sender, EventArgs e)
        {
            if (chkUst.Checked)
            {
                this.TopMost = true;
            }
            else
                this.TopMost = false;
        }
        #endregion


        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////


        #region FİELD LER 

        
        public bool controlMekanizma = true;
       readonly string dosyaYolu = "Resources\\webHook.cs";
       readonly string dosyaYolu2 = "Resources\\registered.cs";
        private bool cntrLoopHP;
        bool tutarsizXP = false;

        #endregion


        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////


        #region TEXT BOX AYARLARI
        private void TextControl(object sender, KeyPressEventArgs e)
        {

            if (!char.IsDigit(e.KeyChar) && e.KeyChar != 8)
            {
                e.Handled = true;
            }
        }
        private void txtAlarmMobControl_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }

        private void txtExp_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }

        private void txtKontrolSure_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }
        private void txtDelay_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }

        private void txtOran_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }

        private void txtKSCalismaAraligi_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);

        }
        private void txtFailSkill_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }
        #endregion


        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////
        /// ////////////////////////////// ///////////////////////////



        private async void NotiUİ_FormClosing(object sender, FormClosingEventArgs e)
        {
            
          btnStop();
          await  Task.Delay(300);
          telegramSettings.StopListening();
            await Task.Delay(300);
            Application.Exit();
            await Task.Delay(400);
            MessageBox.Show("Kapatılıyor. <OH-DarkLooN>");
        }




        private void LoadWebhookUrl()
        {
            if (File.Exists(dosyaYolu))
            {
                string icerik = File.ReadAllText(dosyaYolu);
                if (txt_webhookUrl != null)
                {
                    txt_webhookUrl.Text = icerik;
                }

            }
        }



        private void button1_Click(object sender, EventArgs e)
        {
            KullanımBilgisi kb = new KullanımBilgisi();
            kb.VisibleKsKullanim(true);
            kb.Show();
        }

        private void btn_PencereNameKaydet_Click(object sender, EventArgs e)
        {
            string pencereBasligi = txt_PencereAdi.Text;
            if (string.IsNullOrEmpty(pencereBasligi))
            {
                MessageBox.Show("Lütfen bir pencere başlığı girin.");
                return;
            }

            IntPtr hWnd = FindWindow(null, pencereBasligi);
            if (hWnd != IntPtr.Zero)
            {
                btn_genislet.Enabled = true;
                tabControl1.Enabled = true;
                btn_Start.Enabled = true;
                btn_Stop.Enabled = true;
                txt_PencereAdi.Enabled = false;
                btn_PencereNameKaydet.Enabled = false;
                btn_PencereNameKaydet.Visible = false;
                btn_PencereNameDegis.Enabled = true;
                btn_PencereNameDegis.Visible = true;
                btn_SaveSettings.Enabled = true;

            }
            else
            {
                MessageBox.Show($"'{pencereBasligi}' adlı pencere kapalı veya bulunamadı.");
            }
        }


        private void btn_PencereNameDegis_Click(object sender, EventArgs e)
        {
            btnStop();
            btn_genislet.Text = ">>>>>>>>>>>>>>>>>>>";
            this.Size = new System.Drawing.Size(270, 383);
            btn_genislet.Enabled = false;
            tabControl1.Enabled = false;
            btn_Start.Enabled = false;
            btn_Stop.Enabled = false;
            txt_PencereAdi.Enabled = true;
            btn_PencereNameKaydet.Enabled = true;
            btn_PencereNameKaydet.Visible = true;
            btn_PencereNameDegis.Enabled = false;
            btn_PencereNameDegis.Visible = false;
            btn_SaveSettings.Enabled = false;

        }


        private async void btn_TutarsizXPReset_Click(object sender, EventArgs e)
        {
            
            for (int i = 0; i < 100; i++){lbl_Ks.Text = "0"; tutarsizXP = true; alarm.Sustur(); await Task.Delay(50);}
            
        }

        public void TutarsizXP(bool x)
        { tutarsizXP = x; }

       

       
       



        private void btn_genislet_Click(object sender, EventArgs e)
        {
            if (btn_genislet.Text == ">>>>>>>>>>>>>>>>>>>")
            {
                btn_genislet.Text = "<<<<<<<<<<<<<<<<<<<<";
                this.Size = new System.Drawing.Size(623, 383);
                
            }
            else
            {
                btn_genislet.Text = ">>>>>>>>>>>>>>>>>>>";
                this.Size = new System.Drawing.Size(270, 383);
            }
            
            


        }

        private void btn_TelegramKullanim_Click(object sender, EventArgs e)
        {
            KullanımBilgisi kb = new KullanımBilgisi();
            kb.VisibleTelegramKullanim(true);
            kb.Show();
          
        }

      

        private void linkLabel1_Click(object sender, EventArgs e)
        {
            Process.Start("https://www.onlinehile.com/konular/notify-alarm-bildirim-sistemi.37945/");
        }

        private void linkLabel2_Click(object sender, EventArgs e)
        {
            Process.Start("https://discord.gg/FuKkXkVB8R");
        }

        private void btn_TeAPIkayit_Click(object sender, EventArgs e)
        {
            btnTEAPIKayit();
        }
        private void chk_TelegramKomut_CheckedChanged(object sender, EventArgs e)
        {
         
        }
        private void btn_TeAPIdegis_Click(object sender, EventArgs e)
        {
            MessageBox.Show(" ############ ÖNEMLİ UYARI ############ \n\nTelegram API Token yeni kayıt yapmadan önce Telegrama giderek bota /start komutu verin!!");
            btn_TeAPIkayit.Enabled = true;
            btn_TeAPIdegis.Enabled = false;
            txt_TelegramAPI.Enabled = true;
            txt_TelegramMbasi.Enabled = true;
            chk_TelegramAktif.Enabled = false;
            chk_TelegramKomut.Enabled = false;
            chk_TelegramKomut.Checked = false;
            chk_TelegramAktif.Checked = false;
        }

        private void btn_KontrolSistemAPIKayit_Click(object sender, EventArgs e)
        {
            btnKontrolTeAPIKayit();
        }

        private void btn_KontrolSistemAPIDegis_Click(object sender, EventArgs e)
        {
            MessageBox.Show(" ############ ÖNEMLİ UYARI ############ \n\nTelegram API Token yeni kayıt yapmadan önce Telegrama giderek bota /start komutu verin!!");
            btn_KontrolSistemAPIKayit.Enabled = true;
            btn_KontrolSistemAPIDegis.Enabled = false;
            txt_KontrolSistem.Enabled = true;
            chk_TelegramKomut.Checked = false;
            chk_TelegramKomut.Enabled = false;
        }

        private void btn_pcbilgisidegis_Click(object sender, EventArgs e)
        {
            if (btn_pcbilgisidegis.Text == "KAYDET")
            {
                btn_pcbilgisidegis.Text = "PC BİLGİSİ DEGİS";
                txt_TelegramMbasi.Text = txtMesageBasi.Text;
                txtMesageBasi.Enabled = false;
                if (btn_pcbilgisidegis.Enabled)
                {
                    SaveSettings();
                }
                
              
            }
            else
            {
                btn_pcbilgisidegis.Text = "KAYDET";
                txtMesageBasi.Enabled = true;
            }
           
        }

        private void btn_LOGSAYFA_Click(object sender, EventArgs e)
        {
            btn_GELENMSG.Enabled = true;
            btn_LOGSAYFA.Enabled = false;
            btn_KsAyar.Enabled = true;
            btn_DigerAyar.Enabled = true;

            VisibleFalseMembers();
            rchText_Log.Visible = true;
            txt_LOG.Visible = true;
            linkLabel1.Visible = true;
            linkLabel2.Visible= true;
            DigerAyarVisibleFalse();
            KsAyarMenuVisibleFalse();
        }

        private void btn_GELENMSG_Click(object sender, EventArgs e)
        {
            VisibleFalseMembers();
            btn_GELENMSG.Enabled = false;
            btn_LOGSAYFA.Enabled = true;
            btn_KsAyar.Enabled = true;
            btn_DigerAyar.Enabled = true;

            rchtxt_GelenMSG.Visible = true;                     
            KsAyarMenuVisibleFalse();
            DigerAyarVisibleFalse();

        }

        private void rchtxt_GelenMSG_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(e.LinkText);
        }
         bool x = true;
        private void rchtxt_GelenMSG_MouseUp(object sender, MouseEventArgs e)
        {
            
            // Sağ tıklama ve metin seçme kontrolü
            if (e.Button == MouseButtons.Right && rchtxt_GelenMSG.SelectionLength > 0)
            {
                // Sağ tıklama konumu al
                Point mousePosition = new Point(e.X, e.Y);

                // Sağ tık menüsünü oluştur
                ContextMenu contextMenu = new ContextMenu();

                // "Kopyala" menü öğesini ekle

                if (x)
                {
                    x = false;
                    // Sağ tık menüsünü göster
                    contextMenu.Show(rchtxt_GelenMSG, mousePosition);
                    rchtxt_GelenMSG.Copy();
                    rchtxt_GelenMSG.DeselectAll();
                    MessageBox.Show("Seçili Alan Kopyalandı");
                    x = true;
                }


               
            }
        }
        public int xx;
        public int yy;
        static Point GetMousePosition()
        {
            // Ekranın mevcut fare pozisyonunu al
            return Control.MousePosition;

        }
        private void tmr_BilgKordAl_Tick(object sender, EventArgs e)
        {
            Point currentMousePoint = GetMousePosition();
            xx = currentMousePoint.X;
            yy = currentMousePoint.Y;
            lbl_BilgKord.Text = xx.ToString() + "," + yy.ToString();
        }

        private void btn_BilgPencKordinat_Click(object sender, EventArgs e)
        {
            if (btn_BilgPencKordinat.Enabled)
            {
                MessageBox.Show("Lütfen Kordinat Alırken Tıklama Yapmayınız.\n\n NotiFy'ı üste alarak kordinatını alacağınız bölgeye imlecinizi getirp 'V' tuşuna basınız.");

                this.Cursor = Cursors.Cross;
                btn_BilgPencKordinat.Text = "'V' BAS";

                btn_BilgPencKordinat.Enabled = false;
                tmr_BilgKordAl.Start();
            }
        }

        private void NotiUİ_KeyDown(object sender, KeyEventArgs e)
        {
            Keys pressedKeys = e.KeyCode;
            if (pressedKeys == Keys.V)
            {
                if (btn_BilgPencKordinat.Enabled == false)
                {
                    this.Cursor = Cursors.Default;
                    tmr_BilgKordAl.Stop();                   
                    btn_BilgPencKordinat.Enabled = true;
                    if (btn_BilgPencKordinat.Text == "'V' BAS")
                    {
                        MessageBox.Show("Kordinat Alındı. \n\n Oyun Penceresinin yada bilgi penceresinin konumunu değiştirdiğinizde tekrar kordinat almalısınız.");

                    }
                    btn_BilgPencKordinat.Text = "EXP Kordinat AL";
                }
                if (btn_KordinatAL_Genie.Enabled == false)
                {
                    this.Cursor = Cursors.Default;
                    tmr_Genie.Stop();                    
                    btn_KordinatAL_Genie.Enabled = true;
                    if (btn_KordinatAL_Genie.Text == "'V' BAS")
                    {
                        MessageBox.Show("Kordinat Alındı.\n\n Genie yerini değiştirirseniz tekrar kordinat alınız.");
                    }
                    btn_KordinatAL_Genie.Text = "Genie 'STOP' Simgesi Kordinatı AL";
                }
                if (btn_Envanter_KordianatAL.Enabled == false)
                {
                    this.Cursor = Cursors.Default;
                    tmr_Envanter.Stop();
                    btn_Envanter_KordianatAL.Enabled = true;
                    if (btn_Envanter_KordianatAL.Text == "'V' BAS")
                    {
                        MessageBox.Show("Kordinat Alındı. \n\n Oyun Penceresinin konumunu değiştirdiğinizde tekrar kordinat almalısınız.");
                       
                    }
                    btn_Envanter_KordianatAL.Text = "Env Slot Kordinat AL";
                }
                if (btn_KurtariciKordinatAl.Enabled == false)
                {
                    this.Cursor = Cursors.Default;
                    tmr_Kurtarici.Stop();
                    btn_KurtariciKordinatAl.Enabled = true;
                    if (btn_KurtariciKordinatAl.Text == "'V' BAS")
                    {
                        MessageBox.Show("Kordinat Alındı. \n\n Oyun Penceresinin konumunu değiştirdiğinizde tekrar kordinat almalısınız.");
                        
                    }
                    btn_KurtariciKordinatAl.Text = "Kordinat AL";
                }
                if (btn_PotControl.Enabled == false)
                {
                    this.Cursor = Cursors.Default;
                    tmr_PotControl.Stop();
                    btn_PotControl.Enabled = true;
                    if (btn_PotControl.Text == "'V' BAS")
                    {
                        MessageBox.Show("Kordinat Alındı. \n\n Oyun Penceresinin konumunu değiştirdiğinizde tekrar kordinat almalısınız.");
                    }
                    btn_PotControl.Text = "Pot Kordinat al";
                }
            }
        }

        private void KsAyarMenuVisibleFalse()
        {
            txtExp.Visible = false;
            txtAlarmMobControl.Visible = false;
            txtOran.Visible = false;
            txtDelay.Visible = false;
            txtKSCalismaAraligi.Visible = false;
            lbl_1.Visible = false;
            lbl_2.Visible = false;
            lbl_3.Visible = false;
            lbl_4.Visible = false;
            lbl_5.Visible = false;
            chk_BilgPencKonumDegis.Visible = false;
            btn_BilgPencKordinat.Visible = false;
            lbl_BilgKord.Visible = false;
            btn_kskullbilgisi.Visible = false;

        }
        private void btn_KsAyar_Click(object sender, EventArgs e)
        {
           
            KsAyarAc();
        }

        private void KsAyarAc()
        {
            DigerAyarVisibleFalse();
            VisibleFalseMembers();

            btn_DigerAyar.Enabled = true;
            btn_GELENMSG.Enabled = true;
            btn_LOGSAYFA.Enabled = true;
            btn_KsAyar.Enabled = false;


            rchtxt_GelenMSG.Visible = false;
            rchText_Log.Visible = false;
            txt_LOG.Visible = false;
            linkLabel1.Visible = false;
            linkLabel2.Visible = false;


            btn_kskullbilgisi.Visible = true;
            txtExp.Visible = true;
            txtAlarmMobControl.Visible = true;
            txtOran.Visible = true;
            txtDelay.Visible = true;
            txtKSCalismaAraligi.Visible = true;
            lbl_1.Visible = true;
            lbl_2.Visible = true;
            lbl_3.Visible = true;
            lbl_4.Visible = true;
            lbl_5.Visible = true;
            chk_BilgPencKonumDegis.Visible = true;
            btn_BilgPencKordinat.Visible = true;
            lbl_BilgKord.Visible = true;
            lbl_bilgi.Visible = true;
        }

        private void chk_BilgPencKonumDegis_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_BilgPencKonumDegis.Checked)
            {
                btn_BilgPencKordinat.Enabled = true;
            }
            else
            {
                btn_BilgPencKordinat.Enabled = false;
            }
        }

        private void btn_KsDetay_Click(object sender, EventArgs e)
        {
            btn_genislet.Text = "<<<<<<<<<<<<<<<<<<<<";
            VisibleFalseMembers();
            DigerAyarVisibleFalse();
            this.Size = new System.Drawing.Size(623, 383);
            KsAyarAc();
            lbl_bilgi.Visible = true;
        }

        private void tabGenel_Click(object sender, EventArgs e)
        {

        }

        private void DigerAyarVisibleFalse() 
        {
            btn_GenieSetting.Visible = false;
            btn_EnvanterSetting.Visible = false;
            btn_RprSetting.Visible = false;
        }
        private void btn_DigerAyar_Click(object sender, EventArgs e)
        {
            VisibleFalseMembers();
            btn_GenieSetting.Visible = true;
            btn_EnvanterSetting.Visible = true;
            btn_RprSetting.Visible = true;


            btn_EnvanterSetting.Enabled = true;
            btn_RprSetting.Enabled = false;
            btn_GenieSetting.Enabled = true;


            btn_GELENMSG.Enabled = true;
            btn_LOGSAYFA.Enabled = true;
            btn_KsAyar.Enabled = true;
            btn_DigerAyar.Enabled = false;

            btn_Rpr_RefSS.Visible = true;
            picture_RefResim.Visible = true;
            lbl_rpr_bilgi.Visible=true;
            lbl_bilgi.Visible = true;


           

            KsAyarMenuVisibleFalse();
        }

        private void btn_RprSetting_Click(object sender, EventArgs e)
        {
            VisibleFalseMembers();
            btn_EnvanterSetting.Enabled = true;
            btn_RprSetting.Enabled = false;
            btn_GenieSetting.Enabled = true;

            btn_Rpr_RefSS.Visible = true;
            picture_RefResim.Visible = true;
            lbl_rpr_bilgi.Visible = true;
            lbl_bilgi.Visible = true;
        }

        private void btn_EnvanterSetting_Click(object sender, EventArgs e)
        {
            VisibleFalseMembers();
            btn_EnvanterSetting.Enabled = false;
            btn_RprSetting.Enabled = true;
            btn_GenieSetting.Enabled = true;

            lbl_env_cord.Visible = true;
            lbl_env_bilgi.Visible = true;
            btn_Envanter_KordianatAL.Visible = true;
            lbl_bilgi.Visible = true;

        }

        private void btn_GenieSetting_Click(object sender, EventArgs e)
        {
            VisibleFalseMembers();
            btn_GenieSetting.Enabled = false;
            btn_RprSetting.Enabled = true;
            btn_EnvanterSetting.Enabled = true;

            lbl_genieTest.Visible = true;
            lbl_genieTESTmesage.Visible = true;
            btn_GenieTEST.Visible = true;
            btn_KordinatAL_Genie.Visible = true;
            lbl_Genie.Visible = true;
            txt_GenieBildirimSure.Visible = true;
            lbl_bilgi.Visible = true;
        }

        private void btn_KordinatAL_Genie_Click(object sender, EventArgs e)
        {

            if (btn_KordinatAL_Genie.Enabled)
            {
                MessageBox.Show("Lütfen Kordinat Alırken Tıklama Yapmayınız.\n\n NotiFy'ı üste alarak kordinatını alacağınız bölgeye imlecinizi getirp 'V' tuşuna basınız.");

                this.Cursor = Cursors.Cross;
                btn_KordinatAL_Genie.Text = "'V' BAS";

                btn_KordinatAL_Genie.Enabled = false;
                tmr_Genie.Start();
            }
        }

        private void chk_Genie_CheckedChanged(object sender, EventArgs e)
        {
            if (chk_Genie.Checked)
            {
                btn_KordinatAL_Genie.Enabled = false;
               
            }
            else
            {
                btn_KordinatAL_Genie.Enabled = true;
              
            }
        }
        public int GenieX;
        public int GenieY;
        private void tmr_Genie_Tick(object sender, EventArgs e)
        {
            Point currentMousePoint = GetMousePosition();
            GenieX = currentMousePoint.X;
            GenieY = currentMousePoint.Y;
            lbl_Genie.Text = GenieX.ToString() + "," + GenieY.ToString();
        }


        private void VisibleFalseMembers()
        {
            btn_KordinatAL_Genie.Visible = false;
            lbl_Genie.Visible = false;
            btn_BilgPencKordinat.Visible = false;
            lbl_BilgKord.Visible = false;
            lbl_1.Visible = false;
            lbl_2.Visible = false;
            lbl_3.Visible = false;
            lbl_4.Visible = false;
            lbl_5.Visible = false;
            rchText_Log.Visible = false;
            rchtxt_GelenMSG.Visible = false;
            chk_BilgPencKonumDegis.Visible = false;         
            txtOran.Visible = false;
            txtKSCalismaAraligi.Visible = false;
            txtAlarmMobControl.Visible = false;
            txtDelay.Visible = false;
            txtExp.Visible = false;
            btn_kskullbilgisi.Visible = false;
            linkLabel1.Visible = false;
            linkLabel2.Visible = false;
            txt_LOG.Visible = false;
           lbl_genieTest.Visible = false;
            lbl_genieTESTmesage.Visible = false;
            btn_GenieTEST.Visible = false;
    
            lbl_env_bilgi.Visible = false;
            lbl_env_cord.Visible = false;
            btn_Envanter_KordianatAL.Visible = false;
            btn_Rpr_RefSS.Visible= false;
            picture_RefResim.Visible = false;
            lbl_rpr_bilgi.Visible = false;
            lbl_bilgi.Visible = false;
            txt_GenieBildirimSure.Visible = false;
      
            
        }
        private void GenieTEST_Click(object sender, EventArgs e)
        {

            sP.GenieKontrol(GenieX, GenieY,true,chkALARM.Checked,chk_DiscordActive.Checked,txt_webhookUrl.Text,txtMesageBasi.Text,txt_TelegramAPI.Text,chk_TelegramAktif.Checked,Code);
        }
        private void btn_GenieDetay_Click(object sender, EventArgs e)
        {
            btn_genislet.Text = "<<<<<<<<<<<<<<<<<<<<";
            this.Size = new System.Drawing.Size(623, 383);
            VisibleFalseMembers();
            btn_LOGSAYFA.Enabled = true;
            btn_GELENMSG.Enabled = true;
            btn_KsAyar.Enabled = true;
            btn_DigerAyar.Enabled = false;

            btn_RprSetting.Visible = true;
            btn_EnvanterSetting.Visible = true;
            btn_GenieSetting.Visible = true;
            btn_RprSetting.Enabled = true;
            btn_EnvanterSetting.Enabled = true;
            btn_GenieSetting.Enabled = false;
            btn_KordinatAL_Genie.Visible = true;
            btn_GenieTEST.Visible = true;
            lbl_genieTest.Visible = true;
            lbl_Genie.Visible = true;
            lbl_genieTESTmesage .Visible = true;
            txt_GenieBildirimSure.Visible = true;
          
            lbl_bilgi.Visible = true;

        }

        private void tmr_StartStop_Tick(object sender, EventArgs e)
        {
            StartStopTimer();
        }

        private void txt_GenieKontrolSN_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }

      

        private void btn_Envanter_KordianatAL_Click(object sender, EventArgs e)
        {
            if (btn_Envanter_KordianatAL.Enabled)
            {
                MessageBox.Show("Lütfen Kordinat Alırken Tıklama Yapmayınız.\n\n NotiFy'ı üste alarak kordinatını alacağınız bölgeye imlecinizi getirp 'V' tuşuna basınız.");

                this.Cursor = Cursors.Cross;
                btn_Envanter_KordianatAL.Text = "'V' BAS";

                btn_Envanter_KordianatAL.Enabled = false;
                tmr_Envanter.Start();
            }
        }
         public int envX;
         public int envY;
        private void tmr_Envanter_Tick(object sender, EventArgs e)
        {
            Point currentMousePoint = GetMousePosition();
            envX = currentMousePoint.X;
            envY = currentMousePoint.Y;
            lbl_env_cord.Text = envX.ToString() + "," + envY.ToString();
        }

        private void btn_EnvDetay_Click(object sender, EventArgs e)
        {
            btn_genislet.Text = "<<<<<<<<<<<<<<<<<<<<";
            this.Size = new System.Drawing.Size(623, 383);
            VisibleFalseMembers();
            btn_GenieSetting.Visible = true;
            btn_EnvanterSetting.Visible = true;
            btn_RprSetting.Visible = true;

            btn_GELENMSG.Enabled = true;
            btn_LOGSAYFA.Enabled = true;
            btn_KsAyar.Enabled = true;
            btn_DigerAyar.Enabled = false;

            btn_EnvanterSetting.Enabled = false;
            btn_RprSetting.Enabled = true;
            btn_GenieSetting.Enabled = true;

            lbl_env_cord.Visible = true;
            lbl_env_bilgi.Visible = true;
            btn_Envanter_KordianatAL.Visible = true;
            lbl_bilgi.Visible = true;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            sP.GoruntuTest3();
        }

        private void btn_Rpr_RefSS_Click(object sender, EventArgs e)
        {
            sP.WeaponReferanceSS();
            
        }

        private void btn_RprDetay_Click(object sender, EventArgs e)
        {
            btn_genislet.Text = "<<<<<<<<<<<<<<<<<<<<";
            this.Size = new System.Drawing.Size(623, 383);
            VisibleFalseMembers();
            btn_GenieSetting.Visible = true;
            btn_EnvanterSetting.Visible = true;
            btn_RprSetting.Visible = true;


            btn_EnvanterSetting.Enabled = true;
            btn_RprSetting.Enabled = false;
            btn_GenieSetting.Enabled = true;


            btn_GELENMSG.Enabled = true;
            btn_LOGSAYFA.Enabled = true;
            btn_KsAyar.Enabled = true;
            btn_DigerAyar.Enabled = false;

            btn_Rpr_RefSS.Visible = true;
            picture_RefResim.Visible = true;
            lbl_rpr_bilgi.Visible = true;
            lbl_bilgi.Visible = true;




            KsAyarMenuVisibleFalse();
            lbl_bilgi.Visible = true;
        }

        private void btn_Driveinstall_Click(object sender, EventArgs e)
        {
            // Programın çalıştığı klasörün yolunu al
            string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;

            // Çalıştırılacak dosyanın tam yolunu oluştur
            string exePath = Path.Combine(currentDirectory, "driver\\Install\\install-interception.exe");

            // Yeni bir süreç oluştur
            Process process = new Process();

            // Süreç için başlangıç bilgilerini ayarla
            process.StartInfo.FileName = "cmd.exe";
            // Dosya yolu çift tırnak içinde, /install dışında ve sonunda 'pause' komutu
            process.StartInfo.Arguments = "/c\" " + exePath + "\" /install";
            process.StartInfo.UseShellExecute = true; // ShellExecute kullanılmalı
            process.StartInfo.Verb = "runas"; // Yönetici olarak çalıştır

            // Süreci başlat
            try
            {
                process.Start();
                process.WaitForExit();
                DialogResult dialogResult = MessageBox.Show("Programın aktif olabilmesi için sistemin yeniden başlatılması gerekiyor.\n\nŞimdi yeniden başlatılsın mı?", "Yeniden Başlat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    // Bilgisayarı yeniden başlat
                    MessageBox.Show("Yeniden Başlıyor");
                    //  Process.Start("shutdown", "/r /t 0");
                }
                else if (dialogResult == DialogResult.No)
                {
                    // Uyarı mesajı
                    MessageBox.Show("Bilgisayar yeniden başlatılana kadar program çalışmayacaktır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Application.Exit();
                }
            }
            catch (System.ComponentModel.Win32Exception)
            {
                MessageBox.Show("Yönetici hakları ile çalıştırma işlemi iptal edildi.Programı Yönetici olarak çalıştırın.");
            }
        }

        private void btn_DriveUninstall_Click(object sender, EventArgs e)
        {
            // Programın çalıştığı klasörün yolunu al
            string currentDirectory = AppDomain.CurrentDomain.BaseDirectory;

            // Çalıştırılacak dosyanın tam yolunu oluştur
            string exePath = Path.Combine(currentDirectory, "driver\\Install\\install-interception.exe");

            // Yeni bir süreç oluştur
            Process process = new Process();

            // Süreç için başlangıç bilgilerini ayarla
            process.StartInfo.FileName = "cmd.exe";
            // Dosya yolu çift tırnak içinde, /install dışında ve sonunda 'pause' komutu
            process.StartInfo.Arguments = "/c\" " + exePath + "\" /uninstall";
            process.StartInfo.UseShellExecute = true; // ShellExecute kullanılmalı
            process.StartInfo.Verb = "runas"; // Yönetici olarak çalıştır

            // Süreci başlat
            try
            {
                process.Start();
                process.WaitForExit();

                DialogResult dialogResult = MessageBox.Show("Sürücünün tamamen kaldırılması için sistemin yeniden başlatılması gerekiyor.\n\nŞimdi yeniden başlatılsın mı?", "Yeniden Başlat", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (dialogResult == DialogResult.Yes)
                {
                    // Bilgisayarı yeniden başlat
                    MessageBox.Show("Yeniden Başlıyor");
                    //  Process.Start("shutdown", "/r /t 0");
                }
                else if (dialogResult == DialogResult.No)
                {
                    // Uyarı mesajı
                    MessageBox.Show("Bilgisayar yeniden başlatılana kadar sürücü tamamen kaldırılmayacaktır.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Application.Exit();
                }

            }
            catch (System.ComponentModel.Win32Exception)
            {
                MessageBox.Show("Yönetici hakları ile çalıştırma işlemi iptal edildi.Programı Yönetici olarak çalıştırın.");
            }
        }

        private void btn_KurtariciKordinatAl_Click(object sender, EventArgs e)
        {
            if (btn_KurtariciKordinatAl.Enabled)
            {
                MessageBox.Show("Lütfen Kordinat Alırken Tıklama Yapmayınız.\n\n NotiFy'ı üste alarak kordinatını alacağınız bölgeye imlecinizi getirp 'V' tuşuna basınız.");

                this.Cursor = Cursors.Cross;
                btn_KurtariciKordinatAl.Text = "'V' BAS";

                btn_KurtariciKordinatAl.Enabled = false;
                tmr_Kurtarici.Start();
            }
        }

        public int KurtariciX;
        public int KurtariciY;
        private void tmr_Kurtarici_Tick(object sender, EventArgs e)
        {
            Point currentMousePoint = GetMousePosition();
            KurtariciX = currentMousePoint.X;
            KurtariciY = currentMousePoint.Y;
            lbl_Kurtarici.Text = KurtariciX.ToString() + "," + KurtariciY.ToString();
        }

        private async void button1_Click_1(object sender, EventArgs e)
        {
            //int cX;
            //int cY;
            MouseHook m = new MouseHook();
            // Point currentMousePoint = GetMousePosition();
            //cX = currentMousePoint.X;
            //cY = currentMousePoint.Y;
            m.SetCursorPosition(KurtariciX, KurtariciY);
            m.GetCursorPosition();
            m.SimulateLeftButtonDown();
            await Task.Delay(1500);
            m.SimulateLeftButtonUp();
            //m.SetCursorPosition(cX, cY);
            //m.GetCursorPosition();




        }
        public int PotX;
        public int PotY;
        private void tmr_PotControl_Tick(object sender, EventArgs e)
        {
            Point currentMousePoint = GetMousePosition();
            PotX = currentMousePoint.X;
            PotY = currentMousePoint.Y;
            lbl_PotControl.Text = PotX.ToString() + "," + PotY.ToString();
        }

        private void btn_PotControl_Click(object sender, EventArgs e)
        {
            if (btn_PotControl.Enabled)
            {
                MessageBox.Show("Lütfen Kordinat Alırken Tıklama Yapmayınız.\n\n NotiFy'ı üste alarak kordinatını alacağınız bölgeye imlecinizi getirp 'V' tuşuna basınız.");

                this.Cursor = Cursors.Cross;
                btn_PotControl.Text = "'V' BAS";

                btn_PotControl.Enabled = false;
                tmr_PotControl.Start();
            }
        }

        private async void btn_PotGorselKontrol_Click(object sender, EventArgs e)
        {
            await Task.Run(() =>
            {
                sP.PotGorselKontrol();
                sP.PotKontrol(chkALARM.Checked, chk_DiscordActive.Checked, txt_webhookUrl.Text, txtMesageBasi.Text, txt_TelegramAPI.Text, chk_TelegramAktif.Checked, Code);

            });
            
        }

        private void txt_PotSayiBildir_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }

        private void txt_Uzat_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }

        private void txt_Genislet_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }

        private void txt_PotControlDurum_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }

        private void txt_GenieBildirimSure_KeyPress(object sender, KeyPressEventArgs e)
        {
            TextControl(sender, e);
        }
    }
 

}



       

