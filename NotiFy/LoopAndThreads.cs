using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Opera
{
    public partial class NotiUİ
    {

        private void HpControlThreadStart()
        {
            if (th2 == null || !th2.IsAlive)
            {

                th2 = new Thread(HpControlLoop);
                th2.Start();



            }
        }

        private void DcOrDeathThreadStart()
        {
            if (th1 == null || !th1.IsAlive)
            {
                th1 = new Thread(DcOrDeathControlLoop);
                th1.Start();

            }

        }


        int sayac;
        bool telegramStop;
        public bool gameActiveCheck;
        int dcsayac;
        bool kontrolListening = true;


        private void StartStopTimer()
        {
            dcsayac++;
            sayac++;
            
            CheckEvents();
            try
            {
                if (chk_TelegramKomut.Checked)
                {
                    if (kontrolListening)
                    {
                        kontrolListening = false;
                        chkTelegramKomut();
                    }
                    
                    ReceivedMessageProcessing();
                }
                else
                {
                    kontrolListening = true;
                    telegramSettings.StopListening();
                }
               

                if (!telegramStop)
                {
                    if (chkFailSkill.Checked && sayac >= int.Parse(txtFailSkill.Text))
                    {
                        sayac = 0;

                        Task.Run(() =>
                        {
                            sP.FailedSkill(txt_PencereAdi.Text, chkALARM.Checked, chk_DiscordActive.Checked, txt_webhookUrl.Text, txtMesageBasi.Text, txt_TelegramAPI.Text, chk_TelegramAktif.Checked, Code);
                        });

                    }


                    if (chk_DC.Checked && btn_Stop.Visible)
                    {
                        controlMekanizma = true;

                        DcOrDeathThreadStart();
                    }
                    else
                    {
                        controlMekanizma = false;
                        if (th1 != null)
                        {
                            if (!th1.IsAlive)
                            {
                                return;
                            }
                            else
                            {
                                th1.Abort();
                            }
                        }
                    }
                    if (chk_Ks.Checked && btn_Stop.Visible)
                    {
                        cntrLoopHP = true;

                        HpControlThreadStart();

                    }
                    else
                    {
                        cntrLoopHP = false;
                        if (th2 != null)
                        {
                            if (!th2.IsAlive)
                            {
                                return;
                            }
                            else
                            {
                                th2.Abort();
                            }
                        }
                    }
                }
                if (chk_Genie.Checked)
                {      
                        Task.Run(() =>
                        {
                            sP.GenieKontrol(GenieX, GenieY, false, chkALARM.Checked, chk_DiscordActive.Checked, txt_webhookUrl.Text, txtMesageBasi.Text, txt_TelegramAPI.Text, chk_TelegramAktif.Checked, Code);

                        });           
                }

                if (chk_Envanter.Checked)
                {

                    Task.Run(() =>
                    {
                        sP.EnvanterControl(envX, envY, chkALARM.Checked, chk_DiscordActive.Checked, txt_webhookUrl.Text, txtMesageBasi.Text, txt_TelegramAPI.Text, chk_TelegramAktif.Checked, Code,chk_Envanter.Checked,false);
                    });

                }
                if (chk_Rpr.Checked)
                {
                    Task.Run(() =>
                    {
                        sP.EnvanterControl(envX, envY, chkALARM.Checked, chk_DiscordActive.Checked, txt_webhookUrl.Text, txtMesageBasi.Text, txt_TelegramAPI.Text, chk_TelegramAktif.Checked, Code, false, chk_Rpr.Checked);
                    });
                }

                if (chk_PotControl.Checked) 
                {
                    Task.Run(() => {

                        sP.PotKontrol( chkALARM.Checked, chk_DiscordActive.Checked, txt_webhookUrl.Text, txtMesageBasi.Text, txt_TelegramAPI.Text, chk_TelegramAktif.Checked, Code);
                    });
                
                }




            }
            catch (Exception ex)
            {

                MessageBox.Show("Program başlatılırken bir hata oluştu..\n\nLütfen SS alarak yapımcıya hata mesaını iletin.", ex.Message);
            }
        }
       


        private void DcOrDeathControlLoop()
        {

            try
            {
                while (controlMekanizma && dcsayac >= int.Parse(txtKontrolSure.Text))
                {
                    //cntrlSure = int.Parse(txtKontrolSure.Text);
                    //int sec = cntrlSure * 1000;
                    //Thread.Sleep(sec - 1000);

                    if (!btn_Start.Enabled && chk_DC.Checked && dcsayac >= int.Parse(txtKontrolSure.Text))
                    {

                        if (!controlMekanizma)
                        {

                            chk_DC.Checked = false;
                            if (!chk_Ks.Checked)
                            {
                                btnStop();
                            }
                            chk_DC.Checked = false;
                            Thread.Sleep(2000);
                            if (th1.IsAlive)
                            {
                                th1.Abort();
                            }

                        }



                        Task.Run(() =>
                        {

                            sP.DcorDeathControl(chkALARM.Checked, chk_DiscordActive.Checked, txtMesageBasi.Text, txt_webhookUrl.Text, txt_PencereAdi.Text, txt_TelegramAPI.Text, chk_TelegramAktif.Checked, Code);

                        });

                        dcsayac = 0;

                    }
                    else
                    {
                        chk_DC.Checked = false;
                        break;
                    }


                }
            }
            catch
            {


            }

        }




        private void HpControlLoop()
        {
            while (chk_Ks.Checked && cntrLoopHP)
            {
                Thread.Sleep(int.Parse(txtKSCalismaAraligi.Text));
                if (chk_Ks.Checked)
                {
                    Task.Run(() =>
                    {
                        sP.HpTarama(txtExp.Text, chkALARM.Checked, chk_DiscordActive.Checked, txtMesageBasi.Text,
                            txt_webhookUrl.Text, int.Parse(txtOran.Text), int.Parse(txtDelay.Text), tutarsizXP, txt_PencereAdi.Text, txt_TelegramAPI.Text, chk_TelegramAktif.Checked, Code);
                    });
                }
                else
                {
                    cntrLoopHP = !cntrLoopHP;
                }
                if (!cntrLoopHP)
                {

                    Invoke(new MethodInvoker(delegate
                    {
                        chk_Ks.Checked = false;

                    }));

                    if (!chk_DC.Checked)
                    {
                        Invoke(new MethodInvoker(delegate
                        {
                            btnStop();
                        }));
                    }
                    Thread.Sleep(3000);
                    if (th1.IsAlive)
                    {
                        th2.Abort();
                    }
                }
            }
        }



        private void tmrKskutuKontrol_Tick(object sender, EventArgs e)
        {

            if (chk_Ks.Checked)
            {
                if (String.IsNullOrEmpty(txtOran.Text) || String.IsNullOrEmpty(txtKSCalismaAraligi.Text) || String.IsNullOrEmpty(txtExp.Text) || String.IsNullOrEmpty(txtAlarmMobControl.Text) || String.IsNullOrEmpty(txtDelay.Text))
                {
                    btnStop();
                    MessageBox.Show("Lütfen Tüm Alanları Doldurun");

                }
            }
            if (int.TryParse(txtKSCalismaAraligi.Text, out int xpValue9) && xpValue9 < 200)
            {
                txtKSCalismaAraligi.Text = "500";
                MessageBox.Show("Kutu NO ' 5 '  Burada ekran okuma  işlevi çalışma hız ayarı yapılmaktadır. Hız arttırmak için sayı düşürülür Ancak pc performansı düşer. Hız Azaltmak için sayı Arttırılır. Minimum giriş değeri 200 ms dir. ");

                chk_Ks.Checked = false;

            }
            if (int.TryParse(txtKSCalismaAraligi.Text, out int xpValue11) && xpValue11 > 5000)
            {
                txtKSCalismaAraligi.Text = "4000";
                MessageBox.Show("Kutu NO ' 5 '  Burada ekran okuma  işlevi çalışma hız ayarı yapılmaktadır. Hız arttırmak için sayı düşürülür Ancak pc performansı düşer. Hız Azaltmak için sayı Arttırılır. Maximum giriş değeri 5000 ms dir. ");
                chk_Ks.Checked = false;
            }

            if (int.TryParse(txtExp.Text, out int xpValue) && xpValue < 1)
            {
                txtExp.Text = "1";
                MessageBox.Show("Kutu NO ' 1 '  Bu kutuya gelen XP girmelisiniz. Minimum giriş değeri 1 dir");
                chk_Ks.Checked = false;
            }
            if (int.TryParse(txtExp.Text, out int xpValue2) && xpValue2 > 1950000)
            {
                txtExp.Text = "950000";
                MessageBox.Show("Kutu NO ' 1 '  Bu kutuya gelen XP girmelisiniz. Maximum giriş değeri 1950000 dir");
                chk_Ks.Checked = false;
            }



            if (int.TryParse(txtAlarmMobControl.Text, out int xpValue3) && xpValue3 < 2)
            {
                txtAlarmMobControl.Text = "2";
                MessageBox.Show("Kutu NO ' 2 '  Bu kutuya kaçtane Tutarsız XP elde edildiğinde bildirim alacağınızı girmelisiniz. Minimum giriş değeri 2 dir");
                chk_Ks.Checked = false;
            }
            if (int.TryParse(txtAlarmMobControl.Text, out int xpValue4) && xpValue4 > 1250)
            {
                txtAlarmMobControl.Text = "250";
                MessageBox.Show("Kutu NO ' 2 '  Bu kutuya kaçtane Tutarsız XP elde edildiğinde bildirim alacağınızı girmelisiniz. Maximum giriş değeri 1250 dir");
                chk_Ks.Checked = false;
            }



            if (int.TryParse(txtDelay.Text, out int xpValue5) && xpValue5 < 1000)
            {
                txtDelay.Text = "4000";
                MessageBox.Show("Kutu NO ' 3 '  Mob ölüşü yakalama yüzdesi düştükce Bunu arttırmalı yükseldikçe de azaltmalısınız. Mob ölüşü yakalandıktan kaç sn sonra gelen XP kontrolü yapılacağı belirlenir. Minimum giriş değeri 1000 dir  (mili saniye olarak)");
                chk_Ks.Checked = false;
            }
            if (int.TryParse(txtDelay.Text, out int xpValue6) && xpValue6 > 6000)
            {
                txtDelay.Text = "6000";
                MessageBox.Show("Kutu NO ' 3 '  Mob ölüşü yakalama yüzdesi düştükce Bunu arttırmalı yükseldikçe de azaltmalısınız. Mob ölüşü yakalandıktan kaç sn sonra gelen XP kontrolü yapılacağı belirlenir. Maximum giriş değeri 6000 dir  (mili saniye olarak)");
                chk_Ks.Checked = false;
            }




            if (int.TryParse(txtOran.Text, out int xpValue7) && xpValue7 < 10)
            {
                txtOran.Text = "65";
                MessageBox.Show("Kutu NO ' 4 '  Bu kutuya mob ölüşünü yakalama oranını girmelisiniz. Mob ölüşünün yakalandığını 3. kutuya girdiğiniz süreden sonra renkli rakamlarda oynama olduğunda anlarsınız. Minimum giriş değeri 10 dir. ");
                Thread.Sleep(2000);
            }
            if (int.TryParse(txtOran.Text, out int xpValue8) && xpValue8 > 95)
            {
                txtOran.Text = "95";
                MessageBox.Show("Kutu NO ' 4 '  Bu kutuya mob ölüşünü yakalama oranını girmelisiniz. Mob ölüşünün yakalandığını 3. kutuya girdiğiniz süreden sonra renkli rakamlarda oynama olduğunda anlarsınız. Maximum giriş değeri 95 dir. ");
                chk_Ks.Checked = false;
            }
        }

        private void tmrChkDC_Tick(object sender, EventArgs e)
        {
            if (int.TryParse(txtKontrolSure.Text, out int xpValue8) && xpValue8 < 5)
            {
                txtKontrolSure.Text = "7";
                MessageBox.Show("Minimum 7 giriniz");
                chk_DC.Checked = false;
            }

        }


    }
}
