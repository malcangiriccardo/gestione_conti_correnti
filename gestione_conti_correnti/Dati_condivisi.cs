using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestione_conti_correnti
{
    public struct nome_cognome
    {
        public string nome;
        public string cognome;
    }
    internal static class Dati_condivisi
    {
        public static nome_cognome[] nomi = new nome_cognome[]
        {
            new nome_cognome {nome = "Mario", cognome = "Rossi"},
            new nome_cognome {nome = "Luigi", cognome = "Bianchi"},
            new nome_cognome {nome = "Giulia", cognome = "Belli"},
            new nome_cognome {nome = "Fabio", cognome = "Dotti"},
            new nome_cognome {nome = "Gianna", cognome = "Merli"},
            new nome_cognome {nome = "Giulio", cognome = "Zeri"},
            new nome_cognome {nome = "Maria", cognome = "Botti"}
        };

        public static string[] numero = new string[7] { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
        public static int[] saldo = new int[7] { 11534, -2345, 3451, 127, 45673, -13, 3452 };
    }
}
