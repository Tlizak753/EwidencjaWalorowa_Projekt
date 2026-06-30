using System;
using System.Windows;
using Projekt_APP.Data;
using Projekt_APP.Services;
using AutoMapper;
using Projekt_APP.Mappings;
using System.Linq;

namespace Projekt_APP
{
    public partial class MainWindow : Window
    {
        private readonly CurrencyApiService _apiService;
        private readonly AppDbContext _context;

        public MainWindow()
        {
            InitializeComponent();

            // Konfiguracja i utworzenie AutoMappera
            var config = new MapperConfiguration(cfg => cfg.AddProfile<AutoMapperProfile>());
            var mapper = config.CreateMapper();

            _apiService = new CurrencyApiService(mapper);
            _context = new AppDbContext();

            // Odświeżenie tabeli zaraz po uruchomieniu okna
            OdswiezWidok();
        }

        private async void BtnAktualizuj_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Blokujemy przycisk na czas pobierania, żeby nie klikać dwa razy
                BtnAktualizuj.IsEnabled = false;

                // 1. Pobranie danych z NBP (API)
                var noweNotowanie = await _apiService.PobierzAktualnyKursAsync("USD");

                // 2. Uzupełnienie wymaganych danych dla bazy SQL
                noweNotowanie.ID_Waloru = 1;
                noweNotowanie.ID_Pracownika = 1; // Twarde przypisanie do pracownika nr 1
                noweNotowanie.Godzina = DateTime.Now.TimeOfDay;
                noweNotowanie.Wolumen = 0;

                // 3. Dodanie i zapisanie w bazie
                _context.Notowania.Add(noweNotowanie);
                _context.SaveChanges();

                // 4. Odświeżenie widoku na ekranie
                OdswiezWidok();
                MessageBox.Show("Pomyślnie zaktualizowano kursy!", "Sukces", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                // Wyciąganie konkretnego błędu z bazy, jeśli zapis zostanie zablokowany
                var konkretnyBlad = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                if (ex.InnerException?.InnerException != null)
                    konkretnyBlad = ex.InnerException.InnerException.Message;

                MessageBox.Show($"Błąd zapisu do bazy: {konkretnyBlad}", "Błąd", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                // Odblokowanie przycisku
                BtnAktualizuj.IsEnabled = true;
            }
        }

        private void OdswiezWidok()
        {
            try
            {
                // Pobiera wszystkie rekordy z tabeli Notowania i wrzuca do siatki
                dgNotowania.ItemsSource = _context.Notowania.ToList();
            }
            catch
            {
                // Ciche łapanie błędu (np. brak połączenia przy starcie)
            }
        }
    }
}