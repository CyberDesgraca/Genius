namespace Genius
{
    public partial class Genius : Form
    {
        int SequenciaSelect = 0, SequenciaAtd = 0, Aux = 0, Pontuacao = 0;
        List<Button> Sequencia;
        Color Cor;
        Color CorAtivo;
        bool Ativo = false;
        string Verde = "#004700";
        string Amarelo = "#F0B200";
        string Vermelho = "#A80A00";
        string Azul = "#06006B";
        string VerdeAtivo = "#008A00";
        string AmareloAtivo = "#FFD047";
        string VermelhoAtivo = "#F50E00";
        string AzulAtivo = "#0C00D6";

        public Genius()
        {
            InitializeComponent();

            // Garante que os botões de cor chamem o mesmo manipulador (caso o Designer não tenha sido atualizado)
            BtnVerde.Click += BtnCor_Click;
            BtnAmarelo.Click += BtnCor_Click;
            BtnVermelho.Click += BtnCor_Click;
            BtnAzul.Click += BtnCor_Click;

            BtnVerde.Cursor = Cursors.Hand;
            BtnAmarelo.Cursor = Cursors.Hand;
            BtnVermelho.Cursor = Cursors.Hand;
            BtnAzul.Cursor = Cursors.Hand;
            BtnIniciar.Cursor = Cursors.Hand;


            BtnVerde.BackColor = ColorTranslator.FromHtml(Verde);
            BtnAmarelo.BackColor = ColorTranslator.FromHtml(Amarelo);
            BtnVermelho.BackColor = ColorTranslator.FromHtml(Vermelho);
            BtnAzul.BackColor = ColorTranslator.FromHtml(Azul);

            BtnVerde.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml(Verde);
            BtnAmarelo.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml(Amarelo);
            BtnVermelho.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml(Vermelho);
            BtnAzul.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml(Azul);


            BtnVerde.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml(VerdeAtivo);
            BtnAmarelo.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml(AmareloAtivo);
            BtnVermelho.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml(VermelhoAtivo);
            BtnAzul.FlatAppearance.MouseDownBackColor = ColorTranslator.FromHtml(AzulAtivo);

        }

        private void BtnIniciar_Click(object sender, EventArgs e)
        {
            SequenciaSelect = -1;
            Sequencia = new List<Button>();
            BtnIniciar.Enabled = false;

            IniciaSequencia();
            BtnAtivo();
            BtnOnOFF(true);
        }

        private void IniciaSequencia()
        {
            Random rnd = new Random();
            int Cor = rnd.Next(0, 4);

            Button BtnCor = null;

            switch (Cor)
            {
                case 0:
                    BtnCor = BtnVerde;
                    break;
                case 1:
                    BtnCor = BtnAmarelo;
                    break;
                case 2:
                    BtnCor = BtnVermelho;
                    break;
                case 3:
                    BtnCor = BtnAzul;
                    break;
            }
            Sequencia.Add(BtnCor);
        }

        private void BtnAtivo()
        {
            Aux = 0;
            for (int i = 0; i < Sequencia.Count; i++)
            {
                SequenciaAtd = i;
                Cor = Sequencia[i].BackColor;

                if (Sequencia[i] == BtnVerde)
                {
                    CorAtivo = ColorTranslator.FromHtml(VerdeAtivo);
                }
                if (Sequencia[i] == BtnAmarelo)
                {
                    CorAtivo = ColorTranslator.FromHtml(AmareloAtivo);
                }
                if (Sequencia[i] == BtnVermelho)
                {
                    CorAtivo = ColorTranslator.FromHtml(VermelhoAtivo);
                }
                if (Sequencia[i] == BtnAzul)
                {
                    CorAtivo = ColorTranslator.FromHtml(AzulAtivo);
                }

                timer1.Start();

                while (Aux == i)
                {
                    Application.DoEvents();
                }
            }
        }

        private void BtnOnOFF(bool on)
        {
            BtnVerde.Enabled = on;
            BtnAmarelo.Enabled = on;
            BtnVermelho.Enabled = on;
            BtnAzul.Enabled = on;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!Ativo)
            {
                Sequencia[SequenciaAtd].BackColor = CorAtivo;
                Ativo = true;
            }
            else
            {
                Sequencia[SequenciaAtd].BackColor = Cor;
                Ativo = false;
                Aux++;
                timer1.Stop();
            }
        }

        private void BtnCor_Click(object sender, EventArgs e)
        {
            SequenciaSelect++;

            if (Sequencia[SequenciaSelect] == (Button)sender) 
            {
                if (Sequencia.Count - 1 == SequenciaSelect)
                {
                    Pontuacao++;
                    SequenciaSelect = -1;

                    BtnOnOFF(false);
                    IniciaSequencia();
                    Thread.Sleep(500);
                    BtnAtivo();
                    BtnOnOFF(true);
                }
            }
            else
            {
                MessageBox.Show("Game Over! Sua pontuação foi: " + Pontuacao.ToString(), "Genius", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Pontuacao = 0;
                BtnIniciar.Enabled = true;
                BtnOnOFF(false);
            }
        }
    }
}
