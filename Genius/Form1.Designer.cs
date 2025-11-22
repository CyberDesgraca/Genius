namespace Genius
{
    partial class Genius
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
            components = new System.ComponentModel.Container();
            BtnVerde = new Button();
            BtnAmarelo = new Button();
            BtnVermelho = new Button();
            BtnAzul = new Button();
            BtnIniciar = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            // 
            // BtnVerde
            // 
            BtnVerde.FlatStyle = FlatStyle.Flat;
            BtnVerde.Location = new Point(32, 73);
            BtnVerde.Name = "BtnVerde";
            BtnVerde.Size = new Size(136, 131);
            BtnVerde.TabIndex = 0;
            BtnVerde.UseVisualStyleBackColor = true;
            // 
            // BtnAmarelo
            // 
            BtnAmarelo.FlatStyle = FlatStyle.Flat;
            BtnAmarelo.Location = new Point(174, 73);
            BtnAmarelo.Name = "BtnAmarelo";
            BtnAmarelo.Size = new Size(136, 131);
            BtnAmarelo.TabIndex = 1;
            BtnAmarelo.UseVisualStyleBackColor = true;
            // 
            // BtnVermelho
            // 
            BtnVermelho.FlatStyle = FlatStyle.Flat;
            BtnVermelho.Location = new Point(32, 210);
            BtnVermelho.Name = "BtnVermelho";
            BtnVermelho.Size = new Size(136, 131);
            BtnVermelho.TabIndex = 2;
            BtnVermelho.UseVisualStyleBackColor = true;
            // 
            // BtnAzul
            // 
            BtnAzul.FlatStyle = FlatStyle.Flat;
            BtnAzul.Location = new Point(174, 210);
            BtnAzul.Name = "BtnAzul";
            BtnAzul.Size = new Size(136, 131);
            BtnAzul.TabIndex = 3;
            BtnAzul.UseVisualStyleBackColor = true;
            // 
            // BtnIniciar
            // 
            BtnIniciar.Location = new Point(122, 457);
            BtnIniciar.Name = "BtnIniciar";
            BtnIniciar.Size = new Size(98, 32);
            BtnIniciar.TabIndex = 4;
            BtnIniciar.Text = "INICIAR";
            BtnIniciar.UseVisualStyleBackColor = true;
            BtnIniciar.Click += BtnIniciar_Click;
            // 
            // timer1
            // 
            timer1.Interval = 250;
            timer1.Tick += timer1_Tick;
            // 
            // Genius
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(351, 533);
            Controls.Add(BtnIniciar);
            Controls.Add(BtnAzul);
            Controls.Add(BtnVermelho);
            Controls.Add(BtnAmarelo);
            Controls.Add(BtnVerde);
            Name = "Genius";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Genius";
            ResumeLayout(false);
        }

        #endregion

        private Button BtnVerde;
        private Button BtnAmarelo;
        private Button BtnVermelho;
        private Button BtnAzul;
        private Button BtnIniciar;
        private System.Windows.Forms.Timer timer1;
    }
}
