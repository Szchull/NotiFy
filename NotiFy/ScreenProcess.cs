using System;
using System.Drawing;
using System.Windows.Forms;
using OpenCvSharp;
using System.Runtime.InteropServices;
using System.IO;
using Tesseract;
using System.Threading.Tasks;
using System.Threading;
using Opera.Properties;
using OpenCvSharp.LineDescriptor;
using System.Diagnostics;
using Telegram.Bot.Types;
using System.Drawing.Imaging;
using System.Security.Cryptography.X509Certificates;
using InputInterceptorNS;


namespace Opera
{
    public class ScreenProcess
    {

        

        DiscordSettings dcsettings = new DiscordSettings();
        TelegramSettings tsettings;
        bool k = InputInterceptor.Initialize();
        Alarm caLGi = new Alarm();
        NotiUİ ui;

        public ScreenProcess(NotiUİ frm)
        {
          

            ui = frm;
           
        }


        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }





        private double CompareImages(Mat image1, Mat image2)
        {

            Mat difference = new Mat();
            Cv2.Absdiff(image1, image2, difference);

            Scalar scalar = Cv2.Sum(difference);

            double totalDifference = scalar.Val0 + scalar.Val1 + scalar.Val2;
            double meanDifference = totalDifference / (image1.Cols * image1.Rows * image1.Channels());
            return 100 - meanDifference;

        }




        private Bitmap CaptureRectangle2(Rectangle rectangle)
        {
            Bitmap bmp = new Bitmap(rectangle.Width, rectangle.Height, System.Drawing.Imaging.PixelFormat.Format32bppArgb);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(new System.Drawing.Point(rectangle.Left, rectangle.Top), new System.Drawing.Point(0, 0), rectangle.Size);
            }
            return bmp;
        }



        public bool esles = true;

        public async void HpTarama(string ks, bool alarM, bool dcActive, string bilgiTexti, string webhookUrl, int oran, int delay, bool xpSifirla, string targetWindowTitle, string tAPI, bool tActive, long tCode)
        {
            try
            {
                if (esles)
                {

                    IntPtr targetWindowHandle = FindWindow(null, targetWindowTitle);

                    RECT targetWindowRect;
                    GetWindowRect(targetWindowHandle, out targetWindowRect);

                    int targetLeft = targetWindowRect.Left - 18;
                    int targetTop = targetWindowRect.Top + 75;
                    int targetWidth = 199;
                    int targetHeight = 3;

                    Rectangle targetRectangle = new Rectangle(targetLeft + (targetWindowRect.Right - targetLeft - targetWidth) / 2, targetTop, targetWidth, targetHeight);



                    // Belirtilen bölgeyi yakala ve geçici olarak kaydet
                    using (Bitmap bitmap = CaptureRectangle2(targetRectangle))
                    {
                        if (bitmap == null)
                        {
                            //  MessageBox.Show("Hata: Belirtilen bölgeyi yakalarken bir hata oluştu.");
                            return;
                        }

                        try
                        {
                            bitmap.Save(temporaryImagePath, System.Drawing.Imaging.ImageFormat.Bmp);
                        }
                        catch
                        {
                            //  MessageBox.Show($"Hata: Görüntüyü kaydederken bir hata oluştu. Hata detayı: {ex.Message}");
                            return;
                        }
                    }





                    // Kayıtlı olan görüntüyü okuma
                    string referenceImagePath = "Resources\\control.cs";
                    string referenceImagePath2 = "Resources\\controlX.cs";
                    string referenceImagePath3 = "Resources\\controlY.cs";

                    Mat referenceImage = Cv2.ImRead(referenceImagePath, ImreadModes.Unchanged);
                    Mat referenceImage2 = Cv2.ImRead(referenceImagePath2, ImreadModes.Unchanged);
                    Mat referenceImage3 = Cv2.ImRead(referenceImagePath3, ImreadModes.Unchanged);
                    if (referenceImage.Empty())
                    {
                        MessageBox.Show("Hata: Referans görüntü okuma başarısız.");
                        return;
                    }
                    if (referenceImage2.Empty())
                    {
                        MessageBox.Show("Hata: Referans 2 görüntü okuma başarısız.");
                        return;
                    }
                    if (referenceImage3.Empty())
                    {
                        MessageBox.Show("Hata: Referans 2 görüntü okuma başarısız.");
                        return;
                    }

                    // Geçici olarak kaydedilen görüntüyü okuma
                    Mat temporaryImage = Cv2.ImRead(temporaryImagePath, ImreadModes.Unchanged);
                    if (temporaryImage.Empty())
                    {

                        return;
                    }


                    // Görüntüleri karşılaştır
                    double ScreenControl = CompareImages(referenceImage, temporaryImage);

                    double ScreenControl2 = CompareImages(referenceImage2, temporaryImage);
                    double ScreenControl3 = CompareImages(referenceImage3, temporaryImage);

                    // Benzeşme oranını kontrol et ve mesaj gönder
                    if (ScreenControl >= oran || ScreenControl2 >= oran || ScreenControl3 >= oran)
                    {

                        esles = false;
                        bool x = true;
                        System.IO.File.Delete(temporaryImagePath);
                        await Task.Delay(delay);

                        await Task.Run(() => ExpControl(ks, alarM, dcActive, bilgiTexti, webhookUrl, x, xpSifirla, targetWindowTitle, tAPI, tActive, tCode));


                    }
                    else
                    {

                        esles = true;

                        return;

                    }
                }
            }
            catch
            {


            }


        }
        string temporaryImagePath = "Resources\\temporary.cs";
        string capturePath = "Resources\\xpcontrol.png";
        string failcontrol = "Resources\\failcontrol.cs";
        string takilma1 = "Resources\\takilma1.png";
        string takilma2 = "Resources\\takilma2.png";

        string cp2 = "Resources\\dcordeath.png";
        public void DeleteTemp()
        {
            System.IO.File.Delete(takilma2);
            System.IO.File.Delete(takilma1);
            System.IO.File.Delete(failcontrol);
            System.IO.File.Delete(temporaryImagePath);
            System.IO.File.Delete(capturePath);
            System.IO.File.Delete(cp2);
            System.IO.File.Delete(cCC);

        }

        private async void ExpControl(string ks, bool alarM, bool dcActive, string bilgiTexti, string webhookUrl, bool x, bool xpSifirla, string targetWindowTitle, string tAPI, bool tActive, long tCode)
        {
            try
            {
                if (xpSifirla)
                {
                    sayac2 = 0;
                    ui.TutarsizXP(false);
                }
                if (!esles)
                {

                    if (ui.chk_BilgPencKonumDegis.Checked)
                    {
                        KordinatXP(ui.xx, ui.yy);
                    }
                    else
                    {
                        // KO HEDEFLEME

                        IntPtr targetWindowHandle = FindWindow(null, targetWindowTitle);

                        // KO PENCERE BOYUTU VE KONUMU ALMA
                        RECT targetWindowRect;
                        GetWindowRect(targetWindowHandle, out targetWindowRect);
                        int targetRight = targetWindowRect.Right - 160;
                        int targetBottom = targetWindowRect.Bottom - 80;
                        int targetWidth = 130;
                        int targetHeight = 505;
                       
                        // SAĞ ALT KÖŞE KARE OLUŞTURMA
                        Rectangle targetRectangle = new Rectangle(targetRight - targetWidth, targetBottom - targetHeight, targetWidth, targetHeight);
                        Bitmap bitmap = CaptureRectangle(targetRectangle);

                        bitmap.Save(capturePath, System.Drawing.Imaging.ImageFormat.Png);
                    }
                    string readText;


                    using (var engine = new TesseractEngine(@"tessdata", "eng", EngineMode.Default))
                    {
                        using (var img = Pix.LoadFromFile(capturePath))
                        {
                            using (var page = engine.Process(img))
                            {
                                readText = page.GetText();


                            }
                        }

                    }
                    if (xpSifirla)
                    {
                        sayac2 = 0;
                        ui.TutarsizXP(false);
                    }

                    if (readText.ToLower().Contains(ks) && x)
                    {
                        x = false;
                        sayac++;
                        sayac2 = 0;
                        caLGi.Sustur();
                        await Task.Run(() =>
                        {
                            ui.Invoke(new MethodInvoker(delegate
                            {
                                ui.lbl_Ks.Text = sayac2.ToString();
                                ui.lbl_mobSayar.Text = sayac.ToString();

                            }));

                        });


                    }
                    else
                    {
                        if (x)
                        {
                            x = false;
                            sayac++;
                            sayac2++;
                            await Task.Run(() =>
                            {
                                ui.Invoke(new MethodInvoker(delegate
                                {
                                    ui.lbl_Ks.Text = sayac2.ToString();
                                    ui.lbl_mobSayar.Text = sayac.ToString();

                                }));

                            });




                            int say = int.Parse(ui.txtAlarmMobControl.Text);
                            if (sayac2 >= say)
                            {
                                ui.Invoke(new MethodInvoker(delegate
                                {

                                    ui.txt_LOG.Text += "KS VAR  |   " + DateTime.Now.ToString();
                                    ui.txt_LOG.AppendText(Environment.NewLine);
                                }));

                                if (alarM)
                                {
                                    caLGi.PlayAlarm();
                                }
                                if (dcActive)
                                {
                                    string message = bilgiTexti + ": SLOTTA KS VAR!";
                                    await dcsettings.MesageGonder(webhookUrl, message);

                                }
                                if (tActive)
                                {
                                    tsettings = new TelegramSettings();
                                    string message = bilgiTexti + ": SLOTTA KS VAR!";

                                    await tsettings.SendMessage(tCode, message, tAPI);

                                }
                            }




                        }


                    }
                    System.IO.File.Delete(capturePath);

                    esles = true;

                }

            }
            catch
            {


            }

        }




        static Bitmap CaptureRectangle(Rectangle rect)
        {
            Bitmap bmp = new Bitmap(rect.Width, rect.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(rect.Location, System.Drawing.Point.Empty, rect.Size);
            }
            return bmp;
        }


        int sayac;
        int sayac2;


        public async void DcorDeathControl(bool aLarm, bool dcActive, string bilgiTexti, string webhookUrl, string targetWindowTitle, string tAPI, bool tActive, long tCode)
        {
            try
            {

                IntPtr targetWindowHandle = FindWindow(null, targetWindowTitle);


                RECT targetWindowRect;
                GetWindowRect(targetWindowHandle, out targetWindowRect);
                int targetLeft = targetWindowRect.Left;
                int targetTop = targetWindowRect.Top;
                int targetWidth = targetWindowRect.Right - targetLeft - 30;
                int targetHeight = targetWindowRect.Bottom - targetTop - 80;


                int centerX = targetLeft + targetWidth / 2;
                int centerY = targetTop + targetHeight / 2;


                int halfWidth = 150;
                int halfHeight = 30;

                string readText2;

                Rectangle targetRectangle = new Rectangle(centerX - halfWidth, centerY - halfHeight, 2 * halfWidth, 2 * halfHeight);


                Bitmap bitmap = CaptureRectangle(targetRectangle);


                bitmap.Save(cp2, System.Drawing.Imaging.ImageFormat.Png);
                await Task.Delay(250);

                using (var engine = new TesseractEngine(@"tessdata", "eng", EngineMode.Default))
                {
                    using (var img = Pix.LoadFromFile(cp2))
                    {
                        using (var page = engine.Process(img))
                        {
                            readText2 = page.GetText();

                        }
                    }
                }


                string dc = "disconnected";
                string death = "press ok";

                if (readText2.ToLower().Contains(dc) || readText2.ToLower().Contains(death))
                {
                    if (readText2.ToLower().Contains(dc))
                    {
                        ui.Invoke(new MethodInvoker(delegate
                        {
                            ui.txt_LOG.Text += "Karakter DC yedi   |    " + DateTime.Now.ToString();
                            ui.txt_LOG.AppendText(Environment.NewLine);
                        }));
                    }
                    else
                    {
                        ui.Invoke(new MethodInvoker(delegate
                        {
                            ui.txt_LOG.Text += "Karakter Öldü   |    " + DateTime.Now.ToString();
                            ui.txt_LOG.AppendText(Environment.NewLine);
                        }));
                    }

                    if (aLarm)
                    {
                        caLGi.PlayAlarm();

                    }
                    if (dcActive)
                    {
                        if (readText2.ToLower().Contains(death))
                        {
                            string message = bilgiTexti + ": Karakter Öldü.";
                            await dcsettings.MesageGonder(webhookUrl, message);

                        }
                        else
                        {
                            string message = bilgiTexti + ": Karakter Dc yedi";
                            await dcsettings.MesageGonder(webhookUrl, message);


                        }
                    }
                    if (tActive)
                    {
                        tsettings = new TelegramSettings();
                        if (readText2.ToLower().Contains(death))
                        {
                            string message = bilgiTexti + ": Karakter Öldü.";
                            await tsettings.SendMessage(tCode, message, tAPI);

                        }
                        else
                        {
                            string message = bilgiTexti + ": Karakter Dc yedi";

                            await tsettings.SendMessage(tCode, message, tAPI);

                        }

                    }

                }

                IntPtr hWnd = FindWindow(null, targetWindowTitle);


                if (hWnd != IntPtr.Zero) { }

                else
                {
                    ui.Invoke(new MethodInvoker(delegate
                    {
                        ui.txt_LOG.Text += "Oyun Kapandı   |    " + DateTime.Now.ToString();
                        ui.txt_LOG.AppendText(Environment.NewLine);
                    }));
                    if (aLarm)
                    {
                        caLGi.PlayAlarm();
                    }
                    string gameMsg = bilgiTexti + ": Oyun Kapandı..";
                    if (dcActive)
                    {
                        await dcsettings.MesageGonder(webhookUrl, gameMsg);
                    }
                    if (tActive)
                    {
                        tsettings = new TelegramSettings();
                        await tsettings.SendMessage(tCode, gameMsg, tAPI);
                    }

                }


                System.IO.File.Delete(cp2);
            }
            catch
            {
            }
        }

       private  bool fSkll = true;
        private int FailSkillSay = 0;
        public async void FailedSkill(string targetWindowTitle, bool alarm, bool discord, string webHookUrl, string MesageBasi, string tAPI, bool tActive, long tCode)
        {
            if (fSkll)
            {
                fSkll = false;

                IntPtr targetWindowHandle = FindWindow(null, targetWindowTitle);

                // KO PENCERE BOYUTU VE KONUMU ALMA
                RECT targetWindowRect;
                GetWindowRect(targetWindowHandle, out targetWindowRect);
                int targetRight = targetWindowRect.Right - 135;
                int targetBottom = targetWindowRect.Bottom - 90;



                string readText;
                int targetWidth = 165;
                int targetHeight = 65;

                // SAĞ ALT KÖŞE KARE OLUŞTURMA
                Rectangle targetRectangle = new Rectangle(targetRight - targetWidth, targetBottom - targetHeight, targetWidth, targetHeight);
                Bitmap bitmap = CaptureRectangle(targetRectangle);


                bitmap.Save(failcontrol, System.Drawing.Imaging.ImageFormat.Png);
                await Task.Delay(250);
                using (var engine = new TesseractEngine(@"tessdata", "eng", EngineMode.Default))
                {
                    using (var img = Pix.LoadFromFile(failcontrol))
                    {
                        using (var page = engine.Process(img))
                        {
                            readText = page.GetText();


                        }
                    }

                }
                string cf = "blocked";
                if (readText.ToLower().Contains(cf))
                {
                    FailSkillSay++;

                    if (ui.chk_Takilma.Checked)
                    {

                        MouseHook m = new MouseHook();

                        m.SetCursorPosition(ui.KurtariciX, ui.KurtariciY);
                        m.GetCursorPosition();
                        m.SimulateLeftButtonDown();
                        await Task.Delay(1500);
                        m.SimulateLeftButtonUp();


                    }
                    else
                    {
                        FailSkillSay = 10;
                    }
                    if (FailSkillSay >= 2)
                    {
                        FailSkillSay = 0;
                        ui.Invoke(new MethodInvoker(delegate
                        {
                            ui.txt_LOG.Text += "Karakter bir nesneye takılmış   |    " + DateTime.Now.ToString();
                            ui.txt_LOG.AppendText(Environment.NewLine);
                        }));
                        if (alarm)
                        {
                            caLGi.PlayAlarm();
                        }
                        if (discord)
                        {
                            string message = MesageBasi + ":Karakter bir nesneye takılmış";
                            await dcsettings.MesageGonder(webHookUrl, message);
                        }
                        if (tActive)
                        {
                            tsettings = new TelegramSettings();
                            string message = MesageBasi + ":Karakter bir nesneye takılmış";
                            await tsettings.SendMessage(tCode, message, tAPI);
                        }
                    }

                }
                else
                {
                    FailSkillSay = 0;
                }
                fSkll = true;
            }



        }



       

        public async Task KordinatXP(int centerX, int centerY, int width = 80, int height = 450)
        {

            int topLeftX = centerX - width / 2;
            int topLeftY = centerY - height;
            Rectangle targetRectangle = new Rectangle(topLeftX, topLeftY, width, height);
            Bitmap bitmap = CaptureRectangle(targetRectangle);

            // Kaydet
            bitmap.Save(capturePath, System.Drawing.Imaging.ImageFormat.Png);
        }


        bool GenieSystemWork = true;
        int GenieControlSay;
        int GenieBildirimSureSay;
        public async void GenieKontrol(int centerX, int centerY, bool test, bool alarm, bool discord, string webHookUrl, string MesageBasi, string tAPI, bool tActive, long tCode, int width = 4, int height = 4)
        {
            if (centerX == 0 & centerY == 0)
            {
                ui.Invoke(new MethodInvoker(delegate
                {
                    ui.chk_Genie.Checked = false;
                }));
                MessageBox.Show("Lütfen Genie Kordinat ayarını yapınız.");
              
                return;
            }
           
            string xF = "Resources\\iu.cs";
            string targetWindowTitle = "Knight Online Client";
            string temp = "Resources\\ie.cs";
            IntPtr targetWindowHandle = FindWindow(null, targetWindowTitle);

            // KO PENCERE BOYUTU VE KONUMU ALMA (Varsa bu kısımın kodunu muhafaza edin)

            // KULLANICININ BELİRLEDİĞİ MERKEZ NOKTASINDAN YUKARI DOĞRU DİKDÖRTGEN OLUŞTURMA
            int topLeftX = centerX - width / 2;
            int topLeftY = centerY - height;
            Rectangle targetRectangle = new Rectangle(topLeftX + 2, topLeftY + 6, width, height);
            Bitmap bitmap = CaptureRectangle(targetRectangle);

            // Kaydet
            bitmap.Save(xF, System.Drawing.Imaging.ImageFormat.Png);

            Mat referenceImage = Cv2.ImRead(xF, ImreadModes.Unchanged);
            if (referenceImage.Empty())
            {

                return;
            }
            Mat temporaryImage = Cv2.ImRead(temp, ImreadModes.Unchanged);
            if (temporaryImage.Empty())
            {

                return;
            }


            // Görüntüleri karşılaştır
            double ScreenControl = CompareImages(referenceImage, temporaryImage);


            bool control = true;
            // Benzeşme oranını kontrol et ve mesaj gönder
            if (ScreenControl >= 95 && test)
            {
                control = false;
                test = false;
                ui.Invoke(new MethodInvoker(delegate
                {                 
                    ui.lbl_genieTest.Text = " BAŞARILI";
                }));
            }
            else
            {
                ui.Invoke(new MethodInvoker(delegate
                {
                    ui.lbl_genieTest.Text = "Stop Buton koordinatini tekrar alın \n ardından tekrar deneyin.";
                }));

            }
            if (ScreenControl >= 95 && control)
            {
                GenieBildirimSureSay++;
                if (GenieBildirimSureSay >= int.Parse(ui.txt_GenieBildirimSure.Text))
                {
                    if (!GenieSystemWork)
                    {
                        GenieControlSay++;
                    }
                    if (GenieControlSay > 10)
                    {
                        GenieSystemWork = true;
                        GenieControlSay = 0;
                    }

                    if (GenieSystemWork)
                    {
                        GenieSystemWork = false;
                        GenieControlSay = 0;
                        ui.Invoke(new MethodInvoker(delegate
                        {
                            ui.txt_LOG.Text += "Genie Kapanmış   |    " + DateTime.Now.ToString();
                            ui.txt_LOG.AppendText(Environment.NewLine);
                        }));
                        if (alarm)
                        {
                            caLGi.PlayAlarm();
                        }
                        if (discord)
                        {
                            string message = MesageBasi + ":Genie Kapanmış";
                            await dcsettings.MesageGonder(webHookUrl, message);
                        }
                        if (tActive)
                        {
                            tsettings = new TelegramSettings();
                            string message = MesageBasi + ":Genie Kapanmış";
                            await tsettings.SendMessage(tCode, message, tAPI);
                        }
                    }
                }
               
                

            }
            else
            {
                GenieBildirimSureSay = 0;
            }
        }
       
    
       
        bool envControlSystemWork = true;
        bool rprControlSystemWork = true;
        int envControlSay;
        int rprControlSay;
        string cCC = "Resources\\envRead.cs";
        public async void EnvanterControl(int centerX, int centerY, bool alarm, bool discord, string webHookUrl, string MesageBasi, string tAPI, bool tActive, long tCode,bool EnvControl,bool RprControl, int width = 20, int height = 20)
        {
            //// ENVANTER PENCERESİ AÇIKMI KONTROLÜ
            //IntPtr targetWindowHandle = FindWindow(null, "Knight Online Client");
            //// KO PENCERE BOYUTU VE KONUMU ALMA
            //RECT targetWindowRect;
            //GetWindowRect(targetWindowHandle, out targetWindowRect);
            //int targetRight = targetWindowRect.Right - 120; // sağa sola
            //int targetTop = targetWindowRect.Top + 120; // Yukarı aşağı konum ayarı
            //int targetWidth = 150; // geniş -dar
            //int targetHeight = 40;   // uzun kısa

            //// SAĞ ÜST KÖŞE KARE OLUŞTURMA
            //Rectangle targetRectangle = new Rectangle(targetRight - targetWidth, targetTop, targetWidth, targetHeight);
            //Bitmap bitmap = CaptureRectangle(targetRectangle);

            //// Resmi siyah-beyaz yapma (performanslı)
            //Bitmap blackAndWhiteBitmap = ConvertToBlackAndWhite(bitmap);

            //blackAndWhiteBitmap.Save(cCC, System.Drawing.Imaging.ImageFormat.Png);
            //string readText;

            //using (var engine = new TesseractEngine(@"tessdata", "eng", EngineMode.Default))
            //{
            //    using (var img = Pix.LoadFromFile(cCC))
            //    {
            //        using (var page = engine.Process(img))
            //        {
            //            readText = page.GetText();
            //        }
            //    }
            //}
            
            //string env = "ventory";
            //if (readText.ToLower().Contains(env))
            //{
                if (EnvControl)
                {
                    EnvControl = false;
               
                    string refimg = "Resources\\envRef.cs";
                    string temp = "Resources\\envTemp.cs";
                    // KORDİNATI ALINAN BÖLGEYİ İŞLEME
                    if (centerX == 0  && centerY ==0)
                    {
                        ui.Invoke(new MethodInvoker(delegate
                        {
                            ui.chk_Envanter.Checked = false;
                        }));
                        MessageBox.Show("Lütfen Envanter Kordinat ayarını yapınız.");
                        return;
                    }
                    int topLeftX = centerX - width / 2;
                    int topLeftY = centerY - height;
                    Rectangle envBoxRectangle = new Rectangle(topLeftX + 2, topLeftY + 6, width, height);
                    Bitmap envBoxbitmap = CaptureRectangle(envBoxRectangle);

                    // Kaydet
                    envBoxbitmap.Save(refimg, System.Drawing.Imaging.ImageFormat.Png);

                    Mat referenceImage = Cv2.ImRead(refimg, ImreadModes.Unchanged);
                    if (referenceImage.Empty())
                    {

                        return;
                    }
                    Mat temporaryImage = Cv2.ImRead(temp, ImreadModes.Unchanged);
                    if (temporaryImage.Empty())
                    {

                        return;
                    }


                    // Görüntüleri karşılaştır
                    double ScreenControl = CompareImages(referenceImage, temporaryImage);
                    if (ScreenControl >= 95)
                    {
                        envControlSystemWork = true;
                    }
                    else
                    {
                        if (!envControlSystemWork)
                        {
                            envControlSay++;
                        }

                        if (envControlSay > 10)
                        {
                            envControlSystemWork = true;
                            envControlSay = 0;
                        }

                        if (envControlSystemWork)
                        {
                            envControlSay = 0;
                            envControlSystemWork = false;

                            ui.Invoke(new MethodInvoker(delegate
                            {
                                ui.txt_LOG.Text += "Envanter Doldu   |    " + DateTime.Now.ToString();
                                ui.txt_LOG.AppendText(Environment.NewLine);
                            }));
                            if (alarm)
                            {
                                caLGi.PlayAlarm();
                            }
                            if (discord)
                            {
                                string message = MesageBasi + ":Envanter Doldu";
                                await dcsettings.MesageGonder(webHookUrl, message);
                            }
                            if (tActive)
                            {
                                tsettings = new TelegramSettings();
                                string message = MesageBasi + ":Envanter Doldu";
                                await tsettings.SendMessage(tCode, message, tAPI);
                            }
                        }

                    }
                }
                if (RprControl)
                {
                        rprControlSystemWork = false;
                        RprControl = false;
                        // SİLAH RPR KONTROLLERİ BURAYA GİRECEĞİM
                        IntPtr RprtargetWindowHandle = FindWindow(null, "Knight Online Client");
                        string rprTemp = "Resources\\TempWeapon.cs";
                        // KO PENCERE BOYUTU VE KONUMU ALMA
                        RECT RprtargetWindowRect;
                        GetWindowRect(RprtargetWindowHandle, out RprtargetWindowRect);
                        int RprtargetRight = RprtargetWindowRect.Right - 140; // sağa sola 140
                        int RprtargetTop = RprtargetWindowRect.Top + 280; // Yukarı aşağı konum ayarı 280
                        int RprtargetWidth = 45; // geniş -dar 45
                        int RprtargetHeight = 45;   // uzun kısa 45

                        // SAĞ ÜST KÖŞE KARE OLUŞTURMA
                        Rectangle RprtargetRectangle = new Rectangle(RprtargetRight - RprtargetWidth, RprtargetTop, RprtargetWidth, RprtargetHeight);
                        Bitmap Rprbitmap = CaptureRectangle(RprtargetRectangle);
                        Rprbitmap.Save(rprTemp, System.Drawing.Imaging.ImageFormat.Png);

                        Mat RprreferenceImage = Cv2.ImRead(rprRef, ImreadModes.Unchanged);
                        if (RprreferenceImage.Empty())
                        {

                            return;
                        }
                        Mat RprtemporaryImage = Cv2.ImRead(rprTemp, ImreadModes.Unchanged);
                        if (RprtemporaryImage.Empty())
                        {

                            return;
                        }

                        double ScreenControl = CompareImages(RprreferenceImage, RprtemporaryImage);

                        if (ScreenControl >= 95)
                        {
                          if (!rprControlSystemWork)
                          {
                            rprControlSay++;
                          }

                          if (rprControlSay > 10)
                          {
                            rprControlSystemWork = true;
                            rprControlSay = 0;
                          }
                          if (rprControlSystemWork)
                          {
                            rprControlSystemWork = false;
                            rprControlSay = 0;
                            ui.Invoke(new MethodInvoker(delegate
                            {
                                ui.txt_LOG.Text += "Silah Patladı   |    " + DateTime.Now.ToString();
                                ui.txt_LOG.AppendText(Environment.NewLine);
                            }));
                            if (alarm)
                            {
                                caLGi.PlayAlarm();
                            }
                            if (discord)
                            {
                                string message = MesageBasi + ":Silah Patladı Rpr gerekiyor";
                                await dcsettings.MesageGonder(webHookUrl, message);
                            }
                            if (tActive)
                            {
                                tsettings = new TelegramSettings();
                                string message = MesageBasi + ":Silah Patladı Rpr gerekiyor";
                                await tsettings.SendMessage(tCode, message, tAPI);
                            }
                          }

                            
                        }                       
                }
                                  
            //}
            //else
            //{
            //    if (!envControlSystemWork)
            //    {
            //        envControlSay++;
            //    }

            //    if (envControlSay > 10)
            //    {
            //        envControlSystemWork = true;
            //    }
            //    if (envControlSystemWork)
            //    {
            //        envControlSay = 0;
            //        envControlSystemWork = false;
            //        envControlSystemWork = false;

            //    ui.Invoke(new MethodInvoker(delegate
            //    {
            //        ui.txt_LOG.Text += "Envanter Kapalı   |    " + DateTime.Now.ToString();
            //        ui.txt_LOG.AppendText(Environment.NewLine);
            //    }));
            //    if (alarm)
            //    {
            //        caLGi.PlayAlarm();
            //    }
            //    if (discord)
            //    {
            //        string message = MesageBasi + ":Envanter Kapalı";
            //        await dcsettings.MesageGonder(webHookUrl, message);
            //    }
            //    if (tActive)
            //    {
            //        tsettings = new TelegramSettings();
            //        string message = MesageBasi + ":Envanter Kapalı";
            //        await tsettings.SendMessage(tCode, message, tAPI);
            //    }
            //    }
            //}



        
           

        }

        private Bitmap ConvertToBlackAndWhite(Bitmap original)
        {
            Bitmap blackAndWhite = new Bitmap(original.Width, original.Height);
            for (int y = 0; y < blackAndWhite.Height; y++)
            {
                for (int x = 0; x < blackAndWhite.Width; x++)
                {
                    System.Drawing.Color originalColor = original.GetPixel(x, y);
                    int grayScale = (int)((originalColor.R * 0.3) + (originalColor.G * 0.59) + (originalColor.B * 0.11));
                    System.Drawing.Color newColor = (grayScale > 128) ? System.Drawing.Color.White : System.Drawing.Color.Black;
                    blackAndWhite.SetPixel(x, y, newColor);
                }
            }
            return blackAndWhite;
        }


        string rprRef = "Resources\\RefWeapon.png";
        public void WeaponReferanceSS()
        {
            IntPtr targetWindowHandle2 = FindWindow(null, "Knight Online Client");
            // KO PENCERE BOYUTU VE KONUMU ALMA
            RECT targetWindowRect2;
            GetWindowRect(targetWindowHandle2, out targetWindowRect2);
            int targetRight2 = targetWindowRect2.Right - 120; // sağa sola
            int targetTop2 = targetWindowRect2.Top + 120; // Yukarı aşağı konum ayarı
            int targetWidth2 = 150; // geniş -dar
            int targetHeight2 = 40;   // uzun kısa

            // SAĞ ÜST KÖŞE KARE OLUŞTURMA
            Rectangle targetRectangle2 = new Rectangle(targetRight2 - targetWidth2, targetTop2, targetWidth2, targetHeight2);
            Bitmap bitmap2 = CaptureRectangle(targetRectangle2);

            // Resmi siyah-beyaz yapma (performanslı)
            Bitmap blackAndWhiteBitmap = ConvertToBlackAndWhite(bitmap2);

            blackAndWhiteBitmap.Save(cCC, System.Drawing.Imaging.ImageFormat.Png);
            string readText;

            using (var engine = new TesseractEngine(@"tessdata", "eng", EngineMode.Default))
            {
                using (var img = Pix.LoadFromFile(cCC))
                {
                    using (var page = engine.Process(img))
                    {
                        readText = page.GetText();
                    }
                }
            }

            string env = "ventory";
            if (readText.ToLower().Contains(env))
            {
                IntPtr targetWindowHandle = FindWindow(null, "Knight Online Client");
               
                // KO PENCERE BOYUTU VE KONUMU ALMA
                RECT targetWindowRect;
                GetWindowRect(targetWindowHandle, out targetWindowRect);
                int targetRight = targetWindowRect.Right - 140; // sağa sola 140
                int targetTop = targetWindowRect.Top + 280; // Yukarı aşağı konum ayarı 280
                int targetWidth = 45; // geniş -dar 45
                int targetHeight = 45;   // uzun kısa 45

                // SAĞ ÜST KÖŞE KARE OLUŞTURMA
                Rectangle targetRectangle = new Rectangle(targetRight - targetWidth, targetTop, targetWidth, targetHeight);
                Bitmap bitmap = CaptureRectangle(targetRectangle);
                ui.picture_RefResim.Image = bitmap;
                bitmap.Save(rprRef, System.Drawing.Imaging.ImageFormat.Png);

            }
            else
            {
                MessageBox.Show("          Envanter Kapalı \n Envanteri Açıp Tekrar Deneyin...");
            }



        }

        public void PotGorselKontrol()
        {
            int width = int.Parse(ui.txt_Genislet.Text);//38;
            int height = int.Parse(ui.txt_Uzat.Text);//28;
            int topLeftX = ui.PotX - width / 2;
            int topLeftY = ui.PotY - height / 2;
            Rectangle targetRectangle = new Rectangle(topLeftX, topLeftY, width, height);
            Bitmap bitmap = CaptureRectangle(targetRectangle);
            ui.imgBox_potcontrol.Image = bitmap;
        }

        private Bitmap PreprocessImage(Bitmap original)
        {
            // Görüntüyü önce belirli bir filtre ile yumuşatın (blur)
            using (Bitmap blurredImage = ApplyGaussianBlur(original, 5)) // 5, bulanıklık seviyesini belirler
            {
                // Eşikleme işlemi
                Bitmap blackAndWhiteBitmap = ApplyThresholding(blurredImage);

                return blackAndWhiteBitmap;
            }
        }

        private Bitmap ApplyGaussianBlur(Bitmap image, int radius)
        {
            Bitmap blurredImage = new Bitmap(image);

            for (int i = 0; i < radius; i++)
            {
                blurredImage = ApplyBlur(blurredImage);
            }

            return blurredImage;
        }

        private Bitmap ApplyBlur(Bitmap image)
        {
            Bitmap blurredImage = new Bitmap(image.Width, image.Height);

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    int pixelCount = 0;
                    int redTotal = 0;
                    int greenTotal = 0;
                    int blueTotal = 0;

                    for (int offsetY = -1; offsetY <= 1; offsetY++)
                    {
                        for (int offsetX = -1; offsetX <= 1; offsetX++)
                        {
                            int newX = x + offsetX;
                            int newY = y + offsetY;

                            if (newX >= 0 && newX < image.Width && newY >= 0 && newY < image.Height)
                            {
                                System.Drawing.Color pixel = image.GetPixel(newX, newY);
                                redTotal += pixel.R;
                                greenTotal += pixel.G;
                                blueTotal += pixel.B;
                                pixelCount++;
                            }
                        }
                    }

                    int redAverage = redTotal / pixelCount;
                    int greenAverage = greenTotal / pixelCount;
                    int blueAverage = blueTotal / pixelCount;

                    blurredImage.SetPixel(x, y, System.Drawing.Color.FromArgb(redAverage, greenAverage, blueAverage));
                }
            }

            return blurredImage;
        }

        private Bitmap ApplyThresholding(Bitmap image)
        {
            Bitmap blackAndWhite = new Bitmap(image.Width, image.Height);

            for (int y = 0; y < blackAndWhite.Height; y++)
            {
                for (int x = 0; x < blackAndWhite.Width; x++)
                {
                    System.Drawing.Color originalColor = image.GetPixel(x, y);
                    int luminance = (int)(originalColor.R * 0.3 + originalColor.G * 0.59 + originalColor.B * 0.11);

                    // Eşik değerini belirleyin (örneğin, 128)
                    int threshold = 128;

                    // Karanlık pikselleri siyah yap, diğerlerini beyaz yap
                    System.Drawing.Color newColor = (luminance < threshold) ? System.Drawing.Color.Black : System.Drawing.Color.White;
                    blackAndWhite.SetPixel(x, y, newColor);
                }
            }

            return blackAndWhite;
        }
        bool PotControl= true;
        public async void PotKontrol( bool alarm, bool discord, string webHookUrl, string MesageBasi, string tAPI, bool tActive, long tCode)
        {
            if (PotControl)
            {
                //string xF = "Resources\\PotControl.png";
                int width = int.Parse(ui.txt_Genislet.Text); // 38;
                int height = int.Parse(ui.txt_Uzat.Text); // 28;
                int topLeftX = ui.PotX - width / 2;
                int topLeftY = ui.PotY - height / 2;
                Rectangle targetRectangle = new Rectangle(topLeftX, topLeftY, width, height);
                Bitmap originalBitmap = CaptureRectangle(targetRectangle);

                // Görüntüyü 3 kat büyüterek yeni bir bitmap oluşturun
                int newWidth = originalBitmap.Width * 22;
                int newHeight = originalBitmap.Height * 22;
                Bitmap enlargedBitmap = new Bitmap(newWidth, newHeight);
                using (Graphics g = Graphics.FromImage(enlargedBitmap))
                {
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.DrawImage(originalBitmap, 0, 0, newWidth, newHeight);
                }

                Bitmap blackAndWhiteBitmap = PreprocessImage(enlargedBitmap);

              //  blackAndWhiteBitmap.Save(xF, System.Drawing.Imaging.ImageFormat.Png);
                string readText;

                using (var engine = new TesseractEngine(@"tessdata", "eng", EngineMode.Default))
                {
                    // Sadece sayıları tanıması için beyaz liste ayarı ve sadece sayıları tanımasını iste
                    using (var img = blackAndWhiteBitmap)
                    {
                        using (var page = engine.Process(img))
                        {
                            readText = page.GetText();
                        }
                    }
                }
                ui.Invoke(new MethodInvoker(delegate
                {
                    ui.txt_POTTT.Text = readText;
                }));

                if (int.TryParse(readText, out int sayi))
                {
                    if (sayi <= int.Parse(ui.txt_PotSayiBildir.Text))
                    {
                        PotControl = false;
                        ui.Invoke(new MethodInvoker(delegate
                        {
                            ui.txt_LOG.Text += "POT BİTMİŞ  |    " + DateTime.Now.ToString();
                            ui.txt_LOG.AppendText(Environment.NewLine);
                        }));
                        if (alarm)
                        {
                            caLGi.PlayAlarm();
                        }
                        if (discord)
                        {
                            string message = MesageBasi + ":DEPODA POT BİTMİŞ";
                            await dcsettings.MesageGonder(webHookUrl, message);
                        }
                        if (tActive)
                        {
                            tsettings = new TelegramSettings();
                            string message = MesageBasi + ":DEPODA POT BİTMİŞ";
                            await tsettings.SendMessage(tCode, message, tAPI);
                        }
                    }
                }
            }
            else
            {
                say++;
                if (say >=int.Parse(ui.txt_PotControlDurum.Text))
                {
                    say = 0;
                    PotControl = true;
                }
            }
            
        }
        int say;


        public void GoruntuTest3()
        {       int SagSol = int.Parse(ui.txt_SagSol.Text);
                int YukariAsagi =int.Parse(ui.txt_YukarıAsagi.Text); 
                int GenisDar = int.Parse(ui.txt_GenisletDaralt.Text);
                int UzunKisa = int.Parse(ui.txt_UzaltKisalt.Text);
            string xF = "Resources\\Gorntu.png";
            IntPtr targetWindowHandle = FindWindow(null, "Knight Online Client");
            // KO PENCERE BOYUTU VE KONUMU ALMA
            RECT targetWindowRect;
            GetWindowRect(targetWindowHandle, out targetWindowRect);
            int targetRight = targetWindowRect.Left+SagSol; // sağa sola 140
            int targetTop = targetWindowRect.Top+YukariAsagi; // Yukarı aşağı konum ayarı 280
            int targetWidth = GenisDar; // geniş -dar 45
            int targetHeight = UzunKisa;   // uzun kısa 45

            // SAĞ ÜST KÖŞE KARE OLUŞTURMA
            Rectangle targetRectangle = new Rectangle(targetRight - targetWidth , targetTop, targetWidth, targetHeight);
            Bitmap bitmap = CaptureRectangle(targetRectangle);

          

            bitmap.Save(xF, System.Drawing.Imaging.ImageFormat.Png);
           

          
        }

      


        void x1024x768Envanter()
        {
            string xF = "Resources\\Gorntu.bmp";
            string targetWindowTitle = "Knight Online Client";
            IntPtr targetWindowHandle = FindWindow(null, targetWindowTitle);
            RECT targetWindowRect;
            GetWindowRect(targetWindowHandle, out targetWindowRect);
            int targetRight = targetWindowRect.Right - 35;   //sağa sola
            int targetBottom = targetWindowRect.Bottom - 263;  // Aşa yukarı
            int targetWidth = 44;
            int targetHeight = 44;
            Rectangle targetRectangle = new Rectangle(targetRight - targetWidth, targetBottom - targetHeight, targetWidth, targetHeight);
            Bitmap bitmap = CaptureRectangle(targetRectangle);

            bitmap.Save(xF, System.Drawing.Imaging.ImageFormat.Png);
        }

    }
}
