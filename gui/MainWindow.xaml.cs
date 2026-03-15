using System.Collections.Generic;
using System.Linq;
using System.Windows;
using core;   // fontos: a core projekt namespace-e

namespace gui
{
    public partial class MainWindow : Window
    {
        private List<Operett> lista;
        private List<Operett> egyediMuvek;

        public MainWindow()
        {
            InitializeComponent();
            Betoltes();
        }

        private void Betoltes()
        {
            // Teljes lista beolvasása
            lista = Services.GetAll();

            // Egyedi művek kigyűjtése (különben duplikált címek lennének)
            egyediMuvek = lista
                .GroupBy(x => x.Muid)
                .Select(g => g.First())
                .ToList();

            cbOperettek.ItemsSource = egyediMuvek;
        }

        private void cbOperettek_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cbOperettek.SelectedItem is Operett kivalasztott)
            {
                // Adatok kiírása
                tbCim.Text = kivalasztott.Cim;
                tbEv.Text = kivalasztott.Ev.ToString();
                tbSzinhaz.Text = kivalasztott.Szinhaz;
                tbFelvonas.Text = kivalasztott.Felvonas.ToString();

                // Alkotók kigyűjtése a teljes listából
                var alkotok = lista
                    .Where(x => x.Muid == kivalasztott.Muid)
                    .Select(x => new Alkoto
                    {
                        Nev = x.Nev,
                        Tipus = x.Tipus
                    })
                    .ToList();

                dgAlkotok.ItemsSource = alkotok;
            }
        }

        private void Befejezes_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
