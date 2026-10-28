namespace radiobutton
{
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void zamowbtn_Clicked(object sender, EventArgs e)
        {
            string imie = imieEntry.Text;
            if (imie == null || imie.Trim() == "")
            {
                DisplayAlertAsync("Uwaga", "Podaj imie", "OK");
                //Trim to jest usuwanie spacji jak naprzyklad jest haslo abc--- to usuwa te spacje //- to jest spacja 
                //a te display alert to jest wyswietlanie komunikatu w formie okienka

            }




            if (!int.TryParse(iloscEntry.Text, out int ilosc))
            {
                DisplayAlertAsync("uwaga", "Podaj liczbe ", "OK");
            }
            else if (ilosc <= 0)
            {
                DisplayAlertAsync("uwaga", "Podaj liczbe wieksza od 0 ", "OK");
            }

            double cena = 0;
            string napoj = "";
            if (kawaradio.IsChecked == true)
            {
                cena = 10;
                napoj = "kawa";
            }
            else if (herbataradio.IsChecked == true)
            {
                cena = 7;
                napoj = "herbata";

            }
            else if (czekoladaradio.IsChecked == true)
            {
                cena = 12;
                napoj = "czekolada";
            }
            else
            {
                DisplayAlertAsync("uwaga", "wybierz napoj", "OK");
            }



            string wielkosc = "";

            if (maly.IsChecked == true)
            {
                cena = cena + 0;
                wielkosc = "maly";
            }
            else if (sredni.IsChecked == true)
            {
                cena = cena + 3;
                wielkosc = "sredni";
            }
            else if (duzy.IsChecked == true)
            {
                cena = cena + 5;
                wielkosc = "duzy";
            }
            else
            {
                DisplayAlertAsync("uwaga", "wybierz rozmiar", "OK");
            }

//dodatki 
List<string> dodatki = new List<string>();
            if (mlekoCheck.IsChecked == true)
            {
                dodatki.Add("mleko");
                cena = cena + 2;
            }
            if (syropCheck.IsChecked == true)
            {
                dodatki.Add("syrop");
                cena = cena + 2.5 ;
            }
            if (espressoCheck.IsChecked == true)
            {
                dodatki.Add("espresso");
                cena = cena + 3;
            }
            if (smietanaCheck.IsChecked == true)
            {
                dodatki.Add("smietana ");
                cena = cena + 2;
            }



            double koszt = cena * ilosc;

            if (koszt > 50)
            {
                rabatlbl.Text = "Przekroczyłeś kwote 50 zl wiec otrzymasz 10 procent   obnizki ";
                koszt = koszt * 0.90;
            }
            else
            {
                rabatlbl.Text = $"Do obnizki brakuje Ci {50 - koszt} zl";
            }
           

            wynikiLbl.Text = $" Witaj {imie} \n" +
                $"Zamówiłeś {napoj} w rozmiarze {wielkosc} \n" +
              $"dodatki:{string.Join(", ", dodatki)} \n" +  
                $"Cena za wszystko:{koszt:F2}";


            
        }
    }
}