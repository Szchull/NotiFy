using System;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Opera
{
    public partial class NotiUİ
    {

        private string kontrolReceived;
        private bool Islendi = false;
        public async void ReceivedMessageProcessing()
        {
            

            if (telegramSettings.ReceivedText() != null)
            {
                string gelenText = telegramSettings.ReceivedText();
                   
                if (kontrolReceived == gelenText)
                {
                    if (Islendi)
                    {
                        return;
                    }
                     
                                      
                }
                else
                {
                    Islendi = false;
                }

                kontrolReceived = gelenText;

                if (gelenText.StartsWith("*"))
                {
                    Islendi = true;

                    rchtxt_GelenMSG.Text += "\n" + gelenText.Trim('*');
                }
                


                if (gelenText.StartsWith("/"))
                {
                    


                    if (gelenText.ToLower().Contains("komutlar"))
                    {
                        Islendi = true;   

                             await telegramSettings.SendMessage(kontrolChatCode,
                            "Online Hile - DarkLooN  " + DateTime.Now.ToString() + "\n\n" +
                            "<DİKKAT>\n KOMUTLAR BÜYÜK KÜÇÜK HARF DUYARLIDIR!\nAYNI KOMUT ÜST ÜSTE GÖNDERİLEMEZ.\n\n" +

                            $"ALARM SUSTUR  => /AlarmSustur\n" +
                            $"T.XP SIFIRLA  =>   /TutarsizXpSifirla\n\n" +

                            $"ALARM KAPAT   =>   /AlarmBildirimPasif\n" +
                            $"ALARM  AÇ     =>   /AlarmBildirimAktif\n\n" +

                            $"KS AYAR MENU    =>  /ksayarmenuac\n" +
                            $"KS KONTROL AÇ   =>  /KsKontrolAktif\n" +
                            $"KS KONTROL KAPA =>  /KsKontrolPasif\n" +
                            $"DC KONTROL AÇ => /DcOlumKontrolAktif\n" +
                            $"DC KONTROL KAPA => /DcOlumKontrolPasif\n\n" +

                            $"NotiFy DURDUR => /NotiFyDurdur\n" +
                            $"NotiFy BAŞLAT => /NotiFyBaslat\n\n" +
                            $"KAPATMA MENUSU => /kapatmenu\n\n"

                           , txt_KontrolSistem.Text
                            );
                    }
                    if (gelenText.ToLower().Contains("ksayarmenuac"))
                    {
                        Islendi = true;
                        await telegramSettings.SendMessage(kontrolChatCode,
                            $"BU MENUDE KAÇ TUTARSIZ XP GELDİĞİNDE BİLDİRİM ALACAĞINIZI AYARLIYORSUNUZ\n\n" +
                            $"BİR ÖNCEKİ MENU  => /KOMUTLAR\n" +
                            $"Tutarsız XP 10 AYARLA=> /TutarsuzXP10\n" +
                            $"Tutarsız XP 60 AYARLA=> /TutarsuzXP60\n" +
                            $"Tutarsız XP 100 AYARLA=> /TutarsuzXP100\n" 
                            , txt_KontrolSistem.Text
                             );
                    }
                    if (gelenText.Contains("TutarsuzXP10"))
                    {
                        Islendi = true;
                        txtAlarmMobControl.Text = "10";
                        await telegramSettings.SendMessage(kontrolChatCode, "Tutarsız XP 10 Olunca Bildirim Gelecek\n  ANA MENU => /KOMUTLAR", txt_KontrolSistem.Text);
                        
                    }
                    if (gelenText.Contains("TutarsuzXP60"))
                    {
                        Islendi = true;
                        txtAlarmMobControl.Text = "60";
                        await telegramSettings.SendMessage(kontrolChatCode, "Tutarsız XP 60 Olunca Bildirim Gelecek\n  ANA MENU => /KOMUTLAR", txt_KontrolSistem.Text);
                        
                    }
                    if (gelenText.Contains("TutarsuzXP100"))
                    {
                        Islendi = true;
                        txtAlarmMobControl.Text = "100";
                        await telegramSettings.SendMessage(kontrolChatCode, "Tutarsız XP 100 OluncaBildirim Gelecek \n  ANA MENU => /KOMUTLAR", txt_KontrolSistem.Text);
                        
                    }
                    if (gelenText.ToLower().Contains("kapatmenu"))
                    {
                        Islendi = true;
                        await telegramSettings.SendMessage(kontrolChatCode,
                            $"ÖNCEKİ MENU  => /KOMUTLAR\n" +
                            $"OYUNU KAPAT  => /OyunKapat\n" +
                            $"BİLGİSAYARI KAPAT => /PcKapat\n" +
                            $"NotiFy UYGULAMA KAPAT  => /AppKapat"
                            , txt_KontrolSistem.Text
                             );
                    }


                    if (gelenText.Contains("TutarsizXpSifirla"))
                    {
                        Islendi = true;
                        await telegramSettings.SendMessage(kontrolChatCode, "Tutarsız XP sıfırlandı.", txt_KontrolSistem.Text);
                        alarm.Sustur();
                        for (int i = 0; i < 100; i++) { lbl_Ks.Text = "0"; tutarsizXP = true; await Task.Delay(30); }

                    }
                    if (gelenText.Contains("AlarmSustur"))
                    {
                        Islendi = true;
                        alarm.Sustur();
                        await telegramSettings.SendMessage(kontrolChatCode, "Susturuldu.", txt_KontrolSistem.Text);
                    }

                    if (gelenText.Contains("OyunKapat"))
                    {
                        Islendi = true;
                        foreach (Process process in processes)
                        {
                            try
                            {
                                process.Kill();
                                await telegramSettings.SendMessage(kontrolChatCode, "Oyun Kapatıldı.", txt_KontrolSistem.Text);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Hata: {ex.Message}");
                            }
                        }
                    }
                    if (gelenText.Contains("KsKontrolPasif"))
                    {
                        Islendi = true;
                        chk_Ks.Checked = false;
                        await telegramSettings.SendMessage(kontrolChatCode, "Ks kontrol özelliği kapatıldı.", txt_KontrolSistem.Text);

                    }
                    if (gelenText.Contains("KsKontrolAktif"))
                    {
                        Islendi = true;
                        chk_Ks.Checked = true;
                       await telegramSettings.SendMessage(kontrolChatCode, "Ks kontrolü aktif edildi.", txt_KontrolSistem.Text);
                    }
                    if (gelenText.Contains("DcOlumKontrolPasif"))
                    {
                        Islendi = true;
                        chk_DC.Checked = false;
                        await telegramSettings.SendMessage(kontrolChatCode, "Disconnect, Ölüm ve Oyun kapanma kontrolü kapatıldı.", txt_KontrolSistem.Text);
                    }
                   
                    if (gelenText.Contains("DcOlumKontrolAktif"))
                    {
                        Islendi = true;
                        chk_DC.Checked = true;
                        await telegramSettings.SendMessage(kontrolChatCode, "Disconnect, Ölüm ve Oyun kapanma kontrolü aktif edildi.", txt_KontrolSistem.Text);
                    }
                    if (gelenText.Contains("AppKapat"))
                    {
                        Islendi = true;
                        btnStop();
                        await telegramSettings.SendMessage(kontrolChatCode, "NotiFy Bildirim Sistemi Uygulaması Kapatıldı.\n\n Görüşmek Üzere!...", txt_KontrolSistem.Text);

                        Environment.Exit(0);

                    }

                    if (gelenText.Contains("NotiFyDurdur"))
                    {
                        Islendi = true;
                        telegramStop = true;

                        btnStop();

                        await telegramSettings.SendMessage(kontrolChatCode, "NotiFy durduruldu.", txt_KontrolSistem.Text);


                    }


                    if (gelenText.Contains("NotiFyBaslat"))
                    {
                        Islendi = true;
                        if (chk_Ks.Checked || chk_DC.Checked)
                        {
                            telegramStop = false;
                            gelenText = "b";
                            StartTikla();
                            await telegramSettings.SendMessage(kontrolChatCode, "NotiFy Başlatıldı.", txt_KontrolSistem.Text);
                        }
                        else
                        {
                            
                            await telegramSettings.SendMessage(Code, "Lütfen başlatmadan önce herhangi bir özelliğ aktif ediniz. Daha sonra tekrar baslatma komutunu gönderiniz..", txt_KontrolSistem.Text);
                        }


                    }
                    if (gelenText.Contains("AlarmBildirimAktif"))
                    {
                        Islendi = true;
                        chkALARM.Checked = true;
                        await telegramSettings.SendMessage(kontrolChatCode, "Alarm aktif edildi.", txt_KontrolSistem.Text);
                    }
                    if (gelenText.Contains("AlarmBildirimPasif"))
                    {
                        Islendi = true;
                        chkALARM.Checked = false;
                        await telegramSettings.SendMessage(kontrolChatCode, "Alarm kapatıldı. Artık bildirimlerde bilgisayarda sesli alarm çalmayacak.", txt_KontrolSistem.Text);
                    }
                    if (gelenText.Contains("PcKapat"))
                    {
                        Islendi = true;
                        await telegramSettings.SendMessage(kontrolChatCode, "Bilgisayarınız kapatılıyor.. \n\n Tekrar görüşünceyedek hoşçakalın..", txt_KontrolSistem.Text);
                        ExitWindowsEx(4 | 0x10, 0);
                    }



                }
            }

        }


        public long Code;
        private async void btnTEAPIKayit()
        {


            string telegramAPI = txt_TelegramAPI.Text;
            string code = $"https://api.telegram.org/bot{telegramAPI}/getUpdates";
            string result = await ChatiDGetir(code);

            if (!string.IsNullOrEmpty(result))
            {
                btn_TeAPIkayit.Enabled = false;
                btn_TeAPIdegis.Enabled = true;
                txt_TelegramAPI.Enabled = false;
                txt_TelegramMbasi.Enabled = false;
                chk_TelegramAktif.Enabled = true;
                Code = long.Parse(result);
                SaveSettings();
            }
            else
            {
                MessageBox.Show("Lütfen Telegram botunuza '/start' komutunu verip Tekrar deneyin\n\n                                                       VEYA\n\n               Geçerli API Token girdiğinizden emin olunuz.");

                btn_TeAPIkayit.Enabled = true;
                btn_TeAPIdegis.Enabled = false;
                txt_TelegramAPI.Enabled = true;
                txt_TelegramMbasi.Enabled = true;
                chk_TelegramAktif.Enabled = false;
            }


            txtMesageBasi.Text = txt_TelegramMbasi.Text;
        }
        public long kontrolChatCode;
        private async void btnKontrolTeAPIKayit()
        {
            string telegramAPI = txt_KontrolSistem.Text;
            string code = $"https://api.telegram.org/bot{telegramAPI}/getUpdates";
            string result = await ChatiDGetir(code);
            

            if (!string.IsNullOrEmpty(result))
            {   btn_KontrolSistemAPIDegis.Enabled = true;
                btn_KontrolSistemAPIKayit.Enabled = false;
                chk_TelegramKomut.Enabled = true;
                txt_KontrolSistem.Enabled = false;
                kontrolChatCode = long.Parse(result);
                SaveSettings();
            }
            else
            {
                MessageBox.Show("Lütfen Telegram botunuza '/start' komutunu verip Tekrar deneyin\n\n                                                       VEYA\n\n               Geçerli API Token girdiğinizden emin olunuz.");

                btn_KontrolSistemAPIDegis.Enabled = false;
                btn_KontrolSistemAPIKayit.Enabled = true;
                            }
        }
        private async Task<string> ChatiDGetir(string apiUrl)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    HttpResponseMessage response = await client.GetAsync(apiUrl);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseContent = await response.Content.ReadAsStringAsync();
                        string limitedContent = responseContent.Substring(0, Math.Min(200, responseContent.Length));

                        //txt_TEST.Text = "API Yanıtı (Sınırlı): " + limitedContent;

                        string inputString = limitedContent;
                        string startPattern = "chat\":{\"id\":";
                        string endPattern = ",";

                        int startIndex = inputString.IndexOf(startPattern);

                        if (startIndex == -1)
                        {
                            //  txt_Code.Text = ("Başlangıç deseni bulunamadı.");
                            return string.Empty;
                        }

                        string substringAfterStart = inputString.Substring(startIndex + startPattern.Length);
                        int endIndex = substringAfterStart.IndexOf(endPattern);

                        if (endIndex == -1)
                        {
                            //  txt_Code.Text = ("Son desen bulunamadı.");
                            return string.Empty;
                        }

                        string result = substringAfterStart.Substring(0, endIndex);


                        return result;
                    }
                    else
                    {

                    }
                }
                catch
                {

                }


                return string.Empty;

            }
        }

        
        private void chkTelegramKomut()
        {

            if (chk_TelegramAktif.Checked && !btn_Start.Visible)
            {
                telegramSettings = new TelegramSettings();

                if (chk_TelegramKomut.Checked)
                {
                   
                    telegramSettings.StartListening(txt_KontrolSistem.Text,kontrolChatCode,txtMesageBasi.Text);
                    
                }
                
                else
                {
                    kontrolListening = true;
                    telegramSettings.StopListening();
                }
            }
        }
       

      


       
       

       
    }
}
