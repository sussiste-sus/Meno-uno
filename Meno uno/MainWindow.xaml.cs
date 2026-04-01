using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

namespace Meno_uno
{
    public partial class MainWindow : Window
    {
        private List<Mossa> maniG1 = new List<Mossa>();
        private List<Mossa> maniG2 = new List<Mossa>();
        private List<Ellipse> fetteGrafiche = new List<Ellipse>();
        private RuotaDellaSorte ruota = new RuotaDellaSorte();
        private int fase = 1;
        private int streakG1 = 0, streakG2 = 0;
        private int turniSenzaPenitenza = 0;
        private Random rnd = new Random();

        public MainWindow()
        {
            InitializeComponent();
            fetteGrafiche.Clear();
            fetteGrafiche.AddRange(new[] { Fetta0, Fetta1, Fetta2, Fetta3, Fetta4, Fetta5 });
            AggiornaGraficaRuota();
        }

        private void AggiornaGraficaRuota()
        {
            var logica = ruota.fette;
            for (int i = 0; i < fetteGrafiche.Count; i++)
            {
                fetteGrafiche[i].Fill = logica[i] ? Brushes.Red : Brushes.Cyan;
            }
            txtModo.Text = ruota.IsSuddenDeath ? "MODALITÀ: SUDDEN DEATH 💀" : "MODALITÀ: STANDARD";
            txtModo.Foreground = ruota.IsSuddenDeath ? Brushes.Red : Brushes.Cyan;
            txtSafety.Text = $"TURNI SICURI: {turniSenzaPenitenza}/5";
        }

        private void BtnMossa_Click(object sender, RoutedEventArgs e)
        {
            if (fase > 2) return;
            var btn = sender as System.Windows.Controls.Button;
            string t = btn.Tag.ToString();
            Mossa m = t == "Sasso" ? (Mossa)new Sasso() : t == "Carta" ? new Carta() : new Forbice();

            if (fase == 1)
            {
                maniG1.Add(m);
                txtManiG1.Text = maniG1.Count == 1 ? "✅ ✋" : "✅ ✅";
                if (maniG1.Count == 2) { fase = 2; txtStato.Text = "G2: TOCCA A TE"; }
            }
            else
            {
                maniG2.Add(m);
                txtManiG2.Text = maniG2.Count == 1 ? "✅ ✋" : "✅ ✅";
                if (maniG2.Count == 2) { fase = 3; txtStato.Text = "PROTOCOLLO ATTIVO"; btnMenoUno.Visibility = Visibility.Visible; }
            }
        }

        private async void BtnMenoUno_Click(object sender, RoutedEventArgs e)
        {
            btnMenoUno.Visibility = Visibility.Hidden;

            // Il sistema estrae una delle due mosse salvate per ogni giocatore
            Mossa mossaG1 = maniG1[rnd.Next(2)];
            Mossa mossaG2 = maniG2[rnd.Next(2)];

            int res = mossaG1.Confronta(mossaG2);

            if (res == 0)
            {
                txtStato.Text = "PAREGGIO!";
                txtRuotaLog.Text = $"{mossaG1.Nome} VS {mossaG2.Nome}";
                txtRuotaLog.Foreground = Brushes.White;
                await Task.Delay(2000);
                ResetTurno();
            }
            else
            {
                int vincitore = res == 1 ? 1 : 2;
                int perdente = res == 1 ? 2 : 1;
                string mossaVincente = res == 1 ? mossaG1.Nome : mossaG2.Nome;
                string mossaPerdente = res == 1 ? mossaG2.Nome : mossaG1.Nome;

                // ANNUNCIO VINCITORE DEL DUELLO
                txtStato.Text = $"G{vincitore} VINCE CON {mossaVincente}!";
                txtRuotaLog.Text = $"G{perdente} ALLA RUOTA...";
                txtRuotaLog.Foreground = Brushes.Orange;

                await Task.Delay(2000); // Pausa per godersi la vittoria/sconfitta prima della rotazione

                // INIZIO ESTRAZIONE RUOTA
                txtStato.Text = "ESTRAZIONE IN CORSO...";
                int scatti = rnd.Next(6, 12);
                await AnimazioneRuota(scatti);
                ruota.RuotaLogicamente(scatti % 6);

                if (ruota.VerificaEsito())
                {
                    // ESITO NEGATIVO: IL PERDENTE SUBISCE LA PENITENZA
                    txtRuotaLog.Text = "!!! PENITENZA !!!";
                    txtRuotaLog.Foreground = Brushes.Red;
                    await Task.Delay(1000);

                    MessageBox.Show($"TERMINATO!\n\nIl Giocatore {vincitore} ha vinto il duello,\nma il Giocatore {perdente} ha fallito l'estrazione.\n\nPENITENZA:\n{ruota.GetPenitenzaCasuale()}", "SISTEMA COLLASSATO");

                    turniSenzaPenitenza = 0;
                    ruota.Reset(false);
                }
                else
                {
                    // ESITO POSITIVO: IL PERDENTE SI SALVA
                    txtRuotaLog.Text = ">>> SEI SALVO <<<";
                    txtRuotaLog.Foreground = Brushes.Cyan;
                    await Task.Delay(1000);

                    // Chi vince il duello e vede l'altro salvarsi guadagna un punto record
                    if (vincitore == 1) streakG1++; else streakG2++;

                    turniSenzaPenitenza++;
                    if (turniSenzaPenitenza >= 5 && !ruota.IsSuddenDeath)
                    {
                        ruota.Reset(true);
                        MessageBox.Show("SISTEMA INSTABILE: NESSUN DANNO DA 5 TURNI.\nMODALITÀ SUDDEN DEATH ATTIVATA.", "SUDDEN DEATH");
                    }
                }
                ResetTurno();
            }
        }

        private async Task AnimazioneRuota(int scatti)
        {
            DoubleAnimation da = new DoubleAnimation(RuotaRotazione.Angle + (scatti * 60) + 1440, TimeSpan.FromSeconds(2.5));
            da.EasingFunction = new QuinticEase() { EasingMode = EasingMode.EaseOut };
            RuotaRotazione.BeginAnimation(RotateTransform.AngleProperty, da);
            await Task.Delay(2600);
        }

        private void ResetTurno()
        {
            maniG1.Clear(); maniG2.Clear(); fase = 1;
            txtManiG1.Text = "✋ ✋"; txtManiG2.Text = "✋ ✋";
            txtRecordG1.Text = $"VITTORIE: {streakG1}";
            txtRecordG2.Text = $"VITTORIE: {streakG2}";
            txtStato.Text = "G1: SCEGLI";
            txtRuotaLog.Text = "SISTEMA PRONTO";
            txtRuotaLog.Foreground = Brushes.Lime;
            AggiornaGraficaRuota();
        }
    }
}