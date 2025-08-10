namespace YSA
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.btnTrain = new System.Windows.Forms.Button();
            this.lblOutA = new System.Windows.Forms.Label();
            this.lblOutB = new System.Windows.Forms.Label();
            this.lblOutC = new System.Windows.Forms.Label();
            this.lblOutD = new System.Windows.Forms.Label();
            this.lblOutE = new System.Windows.Forms.Label();
            this.lblTahminSonucu = new System.Windows.Forms.Label();
            this.btnPredict = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnTrain
            // 
            resources.ApplyResources(this.btnTrain, "btnTrain");
            this.btnTrain.Name = "btnTrain";
            this.btnTrain.UseVisualStyleBackColor = true;
            this.btnTrain.Click += new System.EventHandler(this.btnTrain_Click);
            // 
            // lblOutA
            // 
            resources.ApplyResources(this.lblOutA, "lblOutA");
            this.lblOutA.Name = "lblOutA";
            // 
            // lblOutB
            // 
            resources.ApplyResources(this.lblOutB, "lblOutB");
            this.lblOutB.Name = "lblOutB";
            // 
            // lblOutC
            // 
            resources.ApplyResources(this.lblOutC, "lblOutC");
            this.lblOutC.Name = "lblOutC";
            // 
            // lblOutD
            // 
            resources.ApplyResources(this.lblOutD, "lblOutD");
            this.lblOutD.Name = "lblOutD";
            // 
            // lblOutE
            // 
            resources.ApplyResources(this.lblOutE, "lblOutE");
            this.lblOutE.Name = "lblOutE";
            // 
            // lblTahminSonucu
            // 
            resources.ApplyResources(this.lblTahminSonucu, "lblTahminSonucu");
            this.lblTahminSonucu.Name = "lblTahminSonucu";
            // 
            // btnPredict
            // 
            resources.ApplyResources(this.btnPredict, "btnPredict");
            this.btnPredict.Name = "btnPredict";
            this.btnPredict.UseVisualStyleBackColor = true;
            this.btnPredict.Click += new System.EventHandler(this.btnPredict_Click);
            // 
            // btnClear
            // 
            resources.ApplyResources(this.btnClear, "btnClear");
            this.btnClear.Name = "btnClear";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // Form1
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnPredict);
            this.Controls.Add(this.lblTahminSonucu);
            this.Controls.Add(this.lblOutE);
            this.Controls.Add(this.lblOutD);
            this.Controls.Add(this.lblOutC);
            this.Controls.Add(this.lblOutB);
            this.Controls.Add(this.lblOutA);
            this.Controls.Add(this.btnTrain);
            this.Name = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnTrain;
        private System.Windows.Forms.Label lblOutA;
        private System.Windows.Forms.Label lblOutB;
        private System.Windows.Forms.Label lblOutC;
        private System.Windows.Forms.Label lblOutD;
        private System.Windows.Forms.Label lblOutE;
        private System.Windows.Forms.Label lblTahminSonucu;
        private System.Windows.Forms.Button btnPredict;
        private System.Windows.Forms.Button btnClear;
    }
}

