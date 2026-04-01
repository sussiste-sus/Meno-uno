using System;
using System.Collections.Generic;
using System.Linq;

namespace Meno_uno
{
    public abstract class Mossa
    {
        public string Nome { get; protected set; }
        public abstract int Confronta(Mossa altra);
    }
    public class Sasso : Mossa { public Sasso() => Nome = "Sasso"; public override int Confronta(Mossa altra) => altra is Forbice ? 1 : (altra is Carta ? -1 : 0); }
    public class Carta : Mossa { public Carta() => Nome = "Carta"; public override int Confronta(Mossa altra) => altra is Sasso ? 1 : (altra is Forbice ? -1 : 0); }
    public class Forbice : Mossa { public Forbice() => Nome = "Forbice"; public override int Confronta(Mossa altra) => altra is Carta ? 1 : (altra is Sasso ? -1 : 0); }

    public class RuotaDellaSorte
    {
        public List<bool> fette = new List<bool>();
        private Random rnd = new Random();

        private string[] penitenze = {
            "ELIMINAZIONE DEFINITIVA PROFILO INSTAGRAM/TIKTOK",
            "BONIFICO IMMEDIATO DI 100€ ALL'AVVERSARIO",
            "RASATURA COMPLETA DI UN SOPRACCIGLIO O CIUFFO",
            "MANDA UN MESSAGGIO DI ROTTURA AL TUO PARTNER/EX",
            "CONSEGNA LE CHIAVI DI CASA ALL'AVVERSARIO PER UN GIORNO"
        };

        public bool IsSuddenDeath { get; private set; } = false;

        public RuotaDellaSorte() { Reset(false); }

        public void Reset(bool suddenDeath)
        {
            IsSuddenDeath = suddenDeath;
            fette.Clear();
            if (!suddenDeath)
            {
                fette = Enumerable.Repeat(false, 5).ToList();
                fette.Add(true);
            }
            else
            {
                fette = Enumerable.Repeat(true, 5).ToList();
                fette.Add(false);
            }
            fette = fette.OrderBy(x => rnd.Next()).ToList();
        }

        public string GetPenitenzaCasuale() => penitenze[rnd.Next(penitenze.Length)];

        public bool VerificaEsito()
        {
            return fette[0];
        }

        public void RuotaLogicamente(int scatti)
        {
            for (int i = 0; i < scatti; i++)
            {
                bool ultimo = fette[fette.Count - 1];
                fette.RemoveAt(fette.Count - 1);
                fette.Insert(0, ultimo);
            }
        }
    }
}