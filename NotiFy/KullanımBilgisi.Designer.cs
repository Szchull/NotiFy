namespace Opera
{
    partial class KullanımBilgisi
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(KullanımBilgisi));
            this.lbl_Dc_kullanim = new System.Windows.Forms.Label();
            this.lbl_Ks_Kullanim = new System.Windows.Forms.Label();
            this.lbl_TelegramKullanim = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbl_Dc_kullanim
            // 
            this.lbl_Dc_kullanim.AutoSize = true;
            this.lbl_Dc_kullanim.Location = new System.Drawing.Point(11, 9);
            this.lbl_Dc_kullanim.Name = "lbl_Dc_kullanim";
            this.lbl_Dc_kullanim.Size = new System.Drawing.Size(330, 286);
            this.lbl_Dc_kullanim.TabIndex = 0;
            this.lbl_Dc_kullanim.Text = resources.GetString("lbl_Dc_kullanim.Text");
            this.lbl_Dc_kullanim.Visible = false;
            // 
            // lbl_Ks_Kullanim
            // 
            this.lbl_Ks_Kullanim.AutoSize = true;
            this.lbl_Ks_Kullanim.Location = new System.Drawing.Point(12, 9);
            this.lbl_Ks_Kullanim.Name = "lbl_Ks_Kullanim";
            this.lbl_Ks_Kullanim.Size = new System.Drawing.Size(416, 234);
            this.lbl_Ks_Kullanim.TabIndex = 1;
            this.lbl_Ks_Kullanim.Text = resources.GetString("lbl_Ks_Kullanim.Text");
            this.lbl_Ks_Kullanim.Visible = false;
            // 
            // lbl_TelegramKullanim
            // 
            this.lbl_TelegramKullanim.AutoSize = true;
            this.lbl_TelegramKullanim.Location = new System.Drawing.Point(12, 9);
            this.lbl_TelegramKullanim.Name = "lbl_TelegramKullanim";
            this.lbl_TelegramKullanim.Size = new System.Drawing.Size(438, 325);
            this.lbl_TelegramKullanim.TabIndex = 2;
            this.lbl_TelegramKullanim.Text = resources.GetString("lbl_TelegramKullanim.Text");
            this.lbl_TelegramKullanim.Visible = false;
            // 
            // KullanımBilgisi
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(453, 341);
            this.Controls.Add(this.lbl_TelegramKullanim);
            this.Controls.Add(this.lbl_Ks_Kullanim);
            this.Controls.Add(this.lbl_Dc_kullanim);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "KullanımBilgisi";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "KullanımBilgisi";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.KullanımBilgisi_FormClosing);
            this.Load += new System.EventHandler(this.KullanımBilgisi_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbl_Dc_kullanim;
        private System.Windows.Forms.Label lbl_Ks_Kullanim;
        private System.Windows.Forms.Label lbl_TelegramKullanim;
    }
}