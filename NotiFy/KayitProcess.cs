using System;
using System.IO;

using System.Windows.Forms;

namespace Opera
{
    public partial class NotiUİ
    {


        string[] Kayits;

        private void SaveSettings()
        {
            Kayits[0] = "ks$" + txtAlarmMobControl.Text;
            Kayits[1] = "dcordeath$" + txtKontrolSure.Text;
            Kayits[2] = "onmetin$" + txtMesageBasi.Text;
            Kayits[3] = "ksCalisma$" + txtKSCalismaAraligi.Text;
            Kayits[4] = "delay$" + txtDelay.Text;
            Kayits[5] = "oran$" + txtOran.Text;
            Kayits[6] = "chkAlarm$" + chkALARM.Checked;
            Kayits[7] = "chkDC$" + chk_DC.Checked;
            Kayits[8] = "chkKS$" + chk_Ks.Checked;
            Kayits[9] = "chkDcActive$" + chk_DiscordActive.Checked;
            Kayits[10] = "exp$" + txtExp.Text;
            Kayits[11] = "pencereadi$" + txt_PencereAdi.Text;
            Kayits[12] = "failskil$" + txtFailSkill.Text;
            Kayits[13] = "chkFailSkil$" + chkFailSkill.Checked;
            Kayits[14] = "webhookURL$" + txt_webhookUrl.Text;
            Kayits[15] = "telegramAPI$" + txt_TelegramAPI.Text;
            Kayits[16] = "telegramCode$" + Code;
            Kayits[17] = "telegramActive$" + chk_TelegramAktif.Checked;
            Kayits[18] = "telegramKomut$" + chk_TelegramKomut.Checked;
            Kayits[19] = "telegramKontrolAPI$" + txt_KontrolSistem.Text;
            Kayits[20] = "tKontrolChatCode$" + kontrolChatCode.ToString();




            File.WriteAllLines(dosyaYolu2, Kayits);

        }
        private void btn_SaveSettings_Click(object sender, EventArgs e)
        {

            SaveSettings();
            MessageBox.Show("Kaydedildi!");

        }

        private void LoadSettings()
        {
            if (File.Exists(dosyaYolu2))
            {
                Kayits = File.ReadAllLines(dosyaYolu2);


                foreach (var kayit in Kayits)
                {
                    string[] bilgiler = kayit.Split('$');

                    if (bilgiler.Length >= 2)
                    {

                        string anahtar = bilgiler[0];
                        string deger = bilgiler[1];


                        if (anahtar == "ks") txtAlarmMobControl.Text = deger;

                        else if (anahtar == "dcordeath") txtKontrolSure.Text = deger;

                        else if (anahtar == "onmetin") { txtMesageBasi.Text = deger; txt_TelegramMbasi.Text = txtMesageBasi.Text; }

                        else if (anahtar == "exp") txtExp.Text = deger;

                        else if (anahtar == "ksCalisma") txtKSCalismaAraligi.Text = deger;

                        else if (anahtar == "delay") txtDelay.Text = deger;

                        else if (anahtar == "oran") txtOran.Text = deger;

                        else if (anahtar == "chkAlarm") chkALARM.Checked = (deger == "True");

                        else if (anahtar == "chkDC") chk_DC.Checked = (deger == "True");

                        else if (anahtar == "chkKS") chk_Ks.Checked = (deger == "True");

                        else if (anahtar == "chkDcActive")
                        {
                            chk_DiscordActive.Checked = (deger == "True");
                            if (chk_DiscordActive.Checked)
                            {
                                chk_DiscordActive.Enabled = true;
                                btn_WebhookKayit.Enabled = false;
                                btn_WebhookDegis.Enabled = true;
                                txtMesageBasi.Enabled = false;
                                txt_webhookUrl.Enabled = false;
                                if (!txtMesageBasi.Enabled)
                                {
                                    btn_pcbilgisidegis.Text = "PC BİLGİSİ DEGİS";
                                }

                            }

                        }
                        else if (anahtar == "pencereadi") txt_PencereAdi.Text = deger;


                        else if (anahtar == "failskil") txtFailSkill.Text = deger;

                        else if (anahtar == "chkFailSkil") chkFailSkill.Checked = (deger == "True");

                        else if (anahtar == "webhookURL") txt_webhookUrl.Text = deger;

                        else if (anahtar == "telegramAPI") txt_TelegramAPI.Text = deger;

                        else if (anahtar == "telegramCode")
                        {
                            if (!string.IsNullOrEmpty(deger))
                            {
                                Code = long.Parse(deger);
                            }

                        }

                        else if (anahtar == "telegramActive")
                        {
                            chk_TelegramAktif.Checked = (deger == "True");
                            if (chk_TelegramAktif.Checked)
                            {
                                chk_TelegramAktif.Enabled = true;
                                btn_TeAPIkayit.Enabled = false;
                                btn_TeAPIdegis.Enabled = true;
                                txt_TelegramAPI.Enabled = false;
                                txt_TelegramMbasi.Enabled = false;
                            }
                        }
                        else if (anahtar == "telegramKomut")
                        {
                            chk_TelegramKomut.Checked = (deger == "True");
                            if (chk_TelegramKomut.Checked)
                            {
                                btn_KontrolSistemAPIKayit.Enabled = false;
                                btn_KontrolSistemAPIDegis.Enabled = true;
                                txt_KontrolSistem.Enabled = false;
                            }
                        }
                        else if (anahtar == "telegramKontrolAPI") txt_KontrolSistem.Text = deger;

                        else if (anahtar == "tKontrolChatCode")
                        {

                            if (!string.IsNullOrEmpty(deger))
                            {
                                kontrolChatCode = long.Parse(deger);
                            }
                        }




                    }
                }
            }
        }

    }
}
