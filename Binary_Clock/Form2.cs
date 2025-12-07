using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Binary_Clock
{
    public partial class Form2 : Form
    {

        private PictureBox[] ledOre, ledMinute, ledSecunde;
        public Form2()
        {
            InitializeComponent();
            InitializeazaLEDuri();
        }
        private void InitializeazaLEDuri()
        {
            ledOre = new PictureBox[] { pbOre1, pbOre2, pbOre3, pbOre4, pbOre5 };
            ledMinute = new PictureBox[] { pbMinute1, pbMinute2, pbMinute3, pbMinute4, pbMinute5, pbMinute6 };
            ledSecunde = new PictureBox[] { pbSecunde1, pbSecunde2, pbSecunde3, pbSecunde4, pbSecunde5, pbSecunde6 };
        }
        private void timerCeas_Tick(object sender, EventArgs e)
        {
            DateTime acum = DateTime.Now;

            int ore = acum.Hour;      // 0-23 (necesită 5 biți)
            int minute = acum.Minute; // 0-59 (necesită 6 biți)  
            int secunde = acum.Second; // 0-59 (necesită 6 biți)

            lblOraCurenta.Text = $"{ore:D2}:{minute:D2}:{secunde:D2}";

            ActualizeazaComponentaBinar(ore, ledOre, 5, "Ore");
            ActualizeazaComponentaBinar(minute, ledMinute, 6, "Minute");
            ActualizeazaComponentaBinar(secunde, ledSecunde, 6, "Secunde");
        }

        private void ActualizeazaComponentaBinar(int valoareZecimala, PictureBox[] leduri, int numarBiti, string numeComponenta)
        {
            string reprezentareBinara = ConvertesteInBinar(valoareZecimala, numarBiti);

            AfiseazaLEDuri(reprezentareBinara, leduri, numeComponenta);

            ActualizeazaValoareZecimala(valoareZecimala, reprezentareBinara, numeComponenta);
        }
        private string ConvertesteInBinar(int valoare, int numarBiti)
        {
            string binar = Convert.ToString(valoare, 2);

            // completează cu zerouri în față pentru a avea lungimea necesara
            binar = binar.PadLeft(numarBiti, '0');

            return binar;
        }
        private void AfiseazaLEDuri(string binar, PictureBox[] leduri, string numeComponenta)
        {
            for (int i = 0; i < binar.Length; i++)
            {
                char bitCurent = binar[i];

                // in functie de valoarea bitului, aprinde sau stinge LED-ul corespunzator
                if (bitCurent == '1')
                {
                    AprindeLED(leduri[i], numeComponenta);
                }
                else
                {
                    StingeLED(leduri[i]);
                }
            }
        }
        private void AprindeLED(PictureBox led, string componenta)
        {
            switch (componenta)
            {
                case "Ore":
                    led.BackColor = Color.Red;
                    break;
                case "Minute":
                    led.BackColor = Color.Green;
                    break;
                case "Secunde":
                    led.BackColor = Color.Blue;
                    break;
                default:
                    led.BackColor = Color.White;
                    break;
            }
        }

        private void StingeLED(PictureBox led)
        {
            led.BackColor = Color.Black;
        }
        private void ActualizeazaValoareZecimala(int valoare, string binar, string componenta)
        {
            switch (componenta)
            {
                case "Ore":
                    lblOra.Text = $"Ore: {valoare} = {binar}";
                    break;
                case "Minute":
                    lblMinute.Text = $"Minute: {valoare} = {binar}";
                    break;
                case "Secunde":
                    lblSecunde.Text = $"Secunde: {valoare} = {binar}";
                    break;
            }
        }


        private void Form2_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                Application.Exit();
            }
        }
    }
}
