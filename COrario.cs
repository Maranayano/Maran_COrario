using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Classe_orario
{
    public class COrario
    {
        private int _ore;
        private int _minuti;
        private int _secondi;

        public COrario()
        {
            _ore = 0;
            _minuti = 0;
            _secondi = 0;
        }
        public COrario(int sectotali)
        {
            _ore = sectotali / 3600;
            sectotali = sectotali - _ore * 3600;
            _minuti = sectotali / 60;
            sectotali = sectotali - _minuti * 60;
            _secondi = sectotali;
        }
        public COrario(int secondi, int minuti, int ore)
        {

            _minuti += secondi / 60;
            _secondi = secondi % 60;
            _ore += minuti / 60;
            _minuti = minuti % 60;
            _ore = ore % 24;
        }
        public int secondi
        {
            get { return _secondi; }
            set { _secondi = value % 60; ; }
        }
        public int minuti
        {
            get { return _minuti; }
            set { _minuti = (value + secondi / 60) % 60; }
        }
        public int ore
        {
            get { return _ore; }
            set { _ore = (value + minuti / 60) % 24; }
        }
        public static COrario operator +(COrario orario1, COrario orario2)
        {
            COrario ris = new COrario();
            ris.secondi = orario1.secondi + orario2.secondi;
            ris.minuti = orario1.minuti + orario2.minuti;
            ris.ore = orario1.ore + orario2.ore;
            return ris;
        }
        public static COrario operator -(COrario orario1, COrario orario2)
        {
            COrario ris = new COrario();
            ris.secondi = orario1.secondi - orario2.secondi;
            if (ris.secondi < 0)
            {
                ris.secondi += 60;
                ris.minuti--;
            }
            ris.minuti = orario1.minuti - orario2.minuti;
            if (ris.minuti < 0)
            {
                ris.minuti += 60;
                ris.ore--;
            }
            ris.ore = orario1.ore - orario2.ore;
            return ris;
        }
        public static bool operator >>(COrario orario1, COrario orario2)
        {
            if (orario1.ore > orario2.ore)
                return true;
            else if (orario1.ore < orario2.ore)
            {
                return false;                                //orario1.minuti == orario2.minuti && orario1.secondi == orario2.secondi
            }
            else
            {
                if (orario1.minuti > orario2.minuti)
                {
                    return true;
                }
                else if (orario1.minuti < orario2.minuti)
                {
                    return false;
                }
                else
                {
                    if (orario1.secondi > orario2.secondi)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
        public static bool operator <<(COrario orario1, COrario orario2)
        {
            if (orario1.ore < orario2.ore)
                return true;
            else if (orario1.ore > orario2.ore)
            {
                return false;                                //orario1.minuti == orario2.minuti && orario1.secondi == orario2.secondi
            }
            else
            {
                if (orario1.minuti < orario2.minuti)
                {
                    return true;
                }
                else if (orario1.minuti > orario2.minuti)
                {
                    return false;
                }
                else
                {
                    if (orario1.secondi < orario2.secondi)
                    {
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                }
            }
        }
        public static COrario operator *(COrario orario1, int n)
        {
            COrario ris = new COrario();
            ris.secondi = (orario1.secondi * n) % 60;
            ris.minuti = (orario1.minuti * n + ris.secondi / 60) % 60;
            ris.ore = (orario1.ore * n + ris.minuti % 60) % 24;
            return ris;
        }
        public static bool operator ==(COrario orario1, COrario orario2)
        {
            if (orario1.ore == orario2.ore && orario1.minuti == orario2.minuti && orario1.secondi == orario2.secondi)
                return true;
            else
            {
                return false;
            }
        }
        public static bool operator !=(COrario orario1, COrario orario2)
        {
            if (orario1.ore != orario2.ore || orario1.minuti != orario2.minuti || orario1.secondi != orario2.secondi)
                return true;
            else
            {
                return false;
            }
        }

        public void Normalizza()
        {
            this.secondi = _secondi % 60;
            this.minuti = (_minuti + _secondi / 60) % 60;
            this.ore = (_ore + _minuti / 60) % 24;
        }
        public override string ToString()
        {
            string ris = "";
            ris += this.ore.ToString() + ": " + this.minuti.ToString() + ": " + this.secondi.ToString();
            return ris;
        }
        public int ToSecondi()
        {
            this.secondi += this.minuti * 60 + this.ore * 3600;
            return this.secondi;
        }
        public COrario Aggiungi(int sec)
        {
            this.secondi += sec; // Deve esserci il +=
            this.Normalizza();    // Deve chiamare la normalizzazione
            return this;
        }

        public COrario Aggiungi(int o, int min, int sec)
        {
            this.secondi += sec;
            this.minuti += min;
            this.ore += o;
            this.Normalizza();
            return this;
        }
        static COrario Confronta(COrario orario1, COrario orario2)
        {
            if (orario1.ore > orario2.ore)
                return orario1;
            else if (orario1.ore < orario2.ore)
            {
                return orario2;                                //orario1.minuti == orario2.minuti && orario1.secondi == orario2.secondi
            }
            else
            {
                if (orario1.minuti > orario2.minuti)
                {
                    return orario1;
                }
                else if (orario1.minuti < orario2.minuti)
                {
                    return orario2;
                }
                else
                {
                    if (orario1.secondi > orario2.secondi)
                    {
                        return orario1;
                    }
                    else
                    {
                        return orario2;
                    }
                }
            }
        }

    }


}
