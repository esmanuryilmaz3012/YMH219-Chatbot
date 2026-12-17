namespace Chatbot
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtMesaj = new TextBox();
            rtbSohbet = new RichTextBox();
            btnGonder = new Button();
            SuspendLayout();
            // 
            // txtMesaj
            // 
            txtMesaj.Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtMesaj.Location = new Point(12, 376);
            txtMesaj.Multiline = true;
            txtMesaj.Name = "txtMesaj";
            txtMesaj.Size = new Size(658, 62);
            txtMesaj.TabIndex = 0;
            // 
            // rtbSohbet
            // 
            rtbSohbet.Location = new Point(12, 12);
            rtbSohbet.Name = "rtbSohbet";
            rtbSohbet.ReadOnly = true;
            rtbSohbet.Size = new Size(750, 342);
            rtbSohbet.TabIndex = 1;
            rtbSohbet.Text = "";
            // 
            // btnGonder
            // 
            btnGonder.Location = new Point(687, 388);
            btnGonder.Name = "btnGonder";
            btnGonder.Size = new Size(75, 36);
            btnGonder.TabIndex = 2;
            btnGonder.Text = "Gönder";
            btnGonder.UseVisualStyleBackColor = true;
            btnGonder.Click += btnGonder_Click;
            // 
            // Form1
            // 
            AcceptButton = btnGonder;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FloralWhite;
            ClientSize = new Size(800, 450);
            Controls.Add(btnGonder);
            Controls.Add(rtbSohbet);
            Controls.Add(txtMesaj);
            Font = new Font("Times New Roman", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            ForeColor = SystemColors.ActiveCaptionText;
            Name = "Form1";
            Text = "Chatbot";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMesaj;
        private RichTextBox rtbSohbet;
        private Button btnGonder;
    }
}
