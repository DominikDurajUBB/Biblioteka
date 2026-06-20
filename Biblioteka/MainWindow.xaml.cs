using System;
using System.Windows;
using System.Linq;
using Biblioteka.Data;
using Biblioteka.Models;
using Microsoft.EntityFrameworkCore;

namespace Biblioteka
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            WczytajKsiazki();
        }

        private void WczytajKsiazki()
        {
            try
            {
                using (var context = new BibliotekaContext())
                {
                    var listaKsiazek = context.Ksiazki.ToList();
                    DaneGrid.ItemsSource = listaKsiazek;
                }
            }
            catch
            {
                MessageBox.Show("Nie udało się połączyć z bazą danych w celu pobrania książek.", "Błąd połączenia", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void WczytajCzytelnikow()
        {
            try
            {
                using (var context = new BibliotekaContext())
                {
                    var listaCzytelnikow = context.Czytelnicy.ToList();
                    DaneGrid.ItemsSource = listaCzytelnikow;
                }
            }
            catch
            {
                MessageBox.Show("Nie udało się połączyć z bazą danych w celu pobrania czytelników.", "Błąd połączenia", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void PokazKsiazki_Click(object sender, RoutedEventArgs e)
        {
            WczytajKsiazki();
        }

        private void PokazCzytelnicy_Click(object sender, RoutedEventArgs e)
        {
            WczytajCzytelnikow();
        }

        private void DodajEgzemplarz_Click(object sender, RoutedEventArgs e)
        {
            if (DaneGrid.SelectedItem is Ksiazka zaznaczonaKsiazka)
            {
                try
                {
                    using (var context = new BibliotekaContext())
                    {
                        var ksiazkaZ_Bazy = context.Ksiazki.Find(zaznaczonaKsiazka.IdKsiazki);
                        if (ksiazkaZ_Bazy != null)
                        {
                            ksiazkaZ_Bazy.LiczbaEgzemplarzy++;
                            ksiazkaZ_Bazy.Dostepne++;
                            context.SaveChanges();
                            WczytajKsiazki();
                            MessageBox.Show($"Pomyślnie dodano 1 nowy egzemplarz książki '{ksiazkaZ_Bazy.Tytul}'.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show($"Błąd: {ex.Message}"); }
            }
            else { MessageBox.Show("Najpierw przełącz na widok książek i zaznacz książkę!"); }
        }

        private void UsuńEgzemplarz_Click(object sender, RoutedEventArgs e)
        {
            if (DaneGrid.SelectedItem is Ksiazka zaznaczonaKsiazka)
            {
                try
                {
                    using (var context = new BibliotekaContext())
                    {
                        var ksiazkaZ_Bazy = context.Ksiazki.Find(zaznaczonaKsiazka.IdKsiazki);
                        if (ksiazkaZ_Bazy != null)
                        {
                            if (ksiazkaZ_Bazy.LiczbaEgzemplarzy > 0)
                            {
                                ksiazkaZ_Bazy.LiczbaEgzemplarzy--;
                                if (ksiazkaZ_Bazy.Dostepne > 0) ksiazkaZ_Bazy.Dostepne--;
                                context.SaveChanges();
                                WczytajKsiazki();
                                MessageBox.Show($"Zmniejszono liczbę egzemplarzy.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                    }
                }
                catch (Exception ex) { MessageBox.Show($"Błąd: {ex.Message}"); }
            }
            else { MessageBox.Show("Najpierw przełącz na widok książek i zaznacz książkę!"); }
        }

        private void UsunCalkowicie_Click(object sender, RoutedEventArgs e)
        {
            if (DaneGrid.SelectedItem is Ksiazka zaznaczonaKsiazka)
            {
                var wynik = MessageBox.Show($"Czy na pewno chcesz CAŁKOWICIE usunąć książkę '{zaznaczonaKsiazka.Tytul}'?", "Potwierdzenie", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (wynik == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new BibliotekaContext())
                        {
                            var ksiazkaZ_Bazy = context.Ksiazki.Find(zaznaczonaKsiazka.IdKsiazki);
                            if (ksiazkaZ_Bazy != null)
                            {
                                context.Ksiazki.Remove(ksiazkaZ_Bazy);
                                context.SaveChanges();
                                WczytajKsiazki();
                            }
                        }
                    }
                    catch (Exception ex) { MessageBox.Show($"Błąd integralności: Książka prawdopodobnie jest wypożyczona."); }
                }
            }
            else { MessageBox.Show("Zaznacz książkę do usunięcia!"); }
        }

      
        private void UsunCzytelnika_Click(object sender, RoutedEventArgs e)
        {
            if (DaneGrid.SelectedItem is Czytelnik zaznaczonyCzytelnik)
            {
                var wynik = MessageBox.Show($"Czy na pewno chcesz usunąć czytelnika: {zaznaczonyCzytelnik.Imie} {zaznaczonyCzytelnik.Nazwisko}?",
                                            "Potwierdzenie usunięcia", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (wynik == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new BibliotekaContext())
                        {
                            var czytelnikZ_Bazy = context.Czytelnicy.Find(zaznaczonyCzytelnik.IdCzytelnika);
                            if (czytelnikZ_Bazy != null)
                            {
                                context.Czytelnicy.Remove(czytelnikZ_Bazy);
                                context.SaveChanges();
                                WczytajCzytelnikow(); 
                                MessageBox.Show("Czytelnik został pomyślnie usunięty z bazy.", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Nie można usunąć czytelnika. Prawdopodobnie posiada on aktualnie wypożyczone książki! Szczegóły: {ex.InnerException?.Message ?? ex.Message}",
                                        "Błąd integralności bazy", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Najpierw przełącz na 'Pokaż Czytelników' i zaznacz osobę, którą chcesz usunąć!", "Uwaga", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


       
        private void DodajCzytelnika_Click(object sender, RoutedEventArgs e)
        {
            DodajCzytelnikaWindow oknoCzytelnika = new DodajCzytelnikaWindow();
            oknoCzytelnika.Owner = this;
            if (oknoCzytelnika.ShowDialog() == true)
            {
                WczytajCzytelnikow(); 
            }
        }

        private void DodajKsiazke_Click(object sender, RoutedEventArgs e)
        {
            DodajKsiazkuWindow oknoDodawania = new DodajKsiazkuWindow();
            oknoDodawania.Owner = this;
            if (oknoDodawania.ShowDialog() == true)
            {
                WczytajKsiazki();
            }
        }

        private void WypozyczKsiazke_Click(object sender, RoutedEventArgs e)
        {
          
            WypozyczKsiazkeWindow oknoWypozyczenia = new WypozyczKsiazkeWindow();
            oknoWypozyczenia.Owner = this;

            if (oknoWypozyczenia.ShowDialog() == true)
            {
               
                WczytajKsiazki();
            }
        }
        private void WczytajWypozyczenia()
        {
            try
            {
                using (var context = new BibliotekaContext())
                {
                  
                    var listaWypozycen = context.Wypozyczenia
                        .Include(w => w.Ksiazka)
                        .Include(w => w.Czytelnik)
                        .Select(w => new
                        {
                            Id = w.IdWypozyczenia,
                            Czytelnik = w.Czytelnik.Imie + " " + w.Czytelnik.Nazwisko,
                            Ksiazka = "\"" + w.Ksiazka.Tytul + "\" - " + w.Ksiazka.Autor,
                            DataWypozyczenia = w.DataWypozyczenia,
                            Status = w.DataZwrotu == null ? "Wypożyczona" : "Zwrócona (Dnia: " + w.DataZwrotu + ")"
                        })
                        .ToList();

                    DaneGrid.ItemsSource = listaWypozycen;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Nie udało się pobrać historii wypożyczeń: {ex.Message}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

       
        private void PokazWypozyczenia_Click(object sender, RoutedEventArgs e)
        {
            WczytajWypozyczenia();
        }
        private void ZwrotKsiazki_Click(object sender, RoutedEventArgs e)
        {
           
            ZwrotKsiazkiWindow oknoZwrotu = new ZwrotKsiazkiWindow();
            oknoZwrotu.Owner = this;

            if (oknoZwrotu.ShowDialog() == true)
            {
                WczytajKsiazki();
            }
        }
    }
}