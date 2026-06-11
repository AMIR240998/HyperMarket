namespace HyperMarket
{
    partial class FrmEnter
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.BtnCustomer = new System.Windows.Forms.Button();
            this.BtnSaller = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("B Titr", 28.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label1.Location = new System.Drawing.Point(246, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 83);
            this.label1.TabIndex = 0;
            this.label1.Text = "خوش آمدید";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.label2.Font = new System.Drawing.Font("B Titr", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.label2.Location = new System.Drawing.Point(156, 136);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(408, 53);
            this.label2.TabIndex = 0;
            this.label2.Text = "لطفا نوع کاربری خود را انتخاب کنید";
            // 
            // BtnCustomer
            // 
            this.BtnCustomer.BackColor = System.Drawing.Color.Red;
            this.BtnCustomer.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.BtnCustomer.Location = new System.Drawing.Point(165, 274);
            this.BtnCustomer.Name = "BtnCustomer";
            this.BtnCustomer.Size = new System.Drawing.Size(196, 63);
            this.BtnCustomer.TabIndex = 1;
            this.BtnCustomer.Text = "خریدار";
            this.BtnCustomer.UseVisualStyleBackColor = false;
            this.BtnCustomer.Click += new System.EventHandler(this.BtnCustomer_Click);
            // 
            // BtnSaller
            // 
            this.BtnSaller.BackColor = System.Drawing.Color.Lime;
            this.BtnSaller.Font = new System.Drawing.Font("B Nazanin", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(178)));
            this.BtnSaller.Location = new System.Drawing.Point(380, 274);
            this.BtnSaller.Name = "BtnSaller";
            this.BtnSaller.Size = new System.Drawing.Size(184, 63);
            this.BtnSaller.TabIndex = 1;
            this.BtnSaller.Text = "فروشنده";
            this.BtnSaller.UseVisualStyleBackColor = false;
            this.BtnSaller.Click += new System.EventHandler(this.BtnSaller_Click);
            // 
            // FrmEnter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(729, 422);
            this.Controls.Add(this.BtnSaller);
            this.Controls.Add(this.BtnCustomer);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FrmEnter";
            this.Text = "FrmEnter";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button BtnCustomer;
        private System.Windows.Forms.Button BtnSaller;
    }
}