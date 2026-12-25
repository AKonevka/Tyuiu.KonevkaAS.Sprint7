namespace Tyuiu.KonevkaAS.Sprint7.Project.V4
{
    partial class FormAbout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormAbout));
            picture_KAS = new PictureBox();
            panel = new Panel();
            OK_KAS = new Button();
            labelInfo_KAS = new Label();
            ((System.ComponentModel.ISupportInitialize)picture_KAS).BeginInit();
            panel.SuspendLayout();
            SuspendLayout();
            // 
            // picture_KAS
            // 
            picture_KAS.Image = (Image)resources.GetObject("picture_KAS.Image");
            picture_KAS.Location = new Point(12, 39);
            picture_KAS.Name = "picture_KAS";
            picture_KAS.Size = new Size(147, 140);
            picture_KAS.SizeMode = PictureBoxSizeMode.StretchImage;
            picture_KAS.TabIndex = 0;
            picture_KAS.TabStop = false;
            // 
            // panel
            // 
            panel.Controls.Add(OK_KAS);
            panel.Controls.Add(labelInfo_KAS);
            panel.Dock = DockStyle.Right;
            panel.Location = new Point(190, 0);
            panel.Name = "panel";
            panel.Size = new Size(306, 267);
            panel.TabIndex = 1;
            // 
            // OK_KAS
            // 
            OK_KAS.Cursor = Cursors.Hand;
            OK_KAS.FlatStyle = FlatStyle.Flat;
            OK_KAS.Location = new Point(219, 226);
            OK_KAS.Name = "OK_KAS";
            OK_KAS.Size = new Size(75, 29);
            OK_KAS.TabIndex = 0;
            OK_KAS.Text = "OK";
            OK_KAS.Click += OK_KAS_Click;
            // 
            // labelInfo_KAS
            // 
            labelInfo_KAS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelInfo_KAS.AutoSize = true;
            labelInfo_KAS.Location = new Point(19, 39);
            labelInfo_KAS.Name = "labelInfo_KAS";
            labelInfo_KAS.Size = new Size(192, 160);
            labelInfo_KAS.TabIndex = 0;
            labelInfo_KAS.Text = "Разработчик Коневка А. С.\r\n\r\nГруппа ПИНб-26-1\r\n\r\nСпринт 7 вариант 4\r\n\r\nТИУ 2026\r\n\r\n";
            labelInfo_KAS.Click += label1_Click;
            // 
            // FormAbout
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(496, 267);
            Controls.Add(panel);
            Controls.Add(picture_KAS);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormAbout";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)picture_KAS).EndInit();
            panel.ResumeLayout(false);
            panel.PerformLayout();
            ResumeLayout(false);
        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }


        #endregion

        private PictureBox picture_KAS;
        private Panel panel;
        private Label labelInfo_KAS;
        private Button OK_KAS;
    }
}