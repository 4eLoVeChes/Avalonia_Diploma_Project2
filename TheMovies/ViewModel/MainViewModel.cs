using Avalonia.Controls;
using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using TheMovies.Model;
using TheMovies.ViewModel;

namespace TheMovies.MainViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private const string ConnectionString = "Data Source=app.db";

        public event PropertyChangedEventHandler? PropertyChanged;
        public ObservableCollection<Movies> Movies { get; } = new();
        public ObservableCollection<Generes> Generes { get; } = new();
        public ICommand AddClickMoviesCommand { get; }
        public ICommand LoadClickMoviesCommand { get;}
        
        public MainViewModel() 
        {
            AddClickMoviesCommand = new AsyncRelayCommand(AddClickMoviesAsync);
            LoadClickMoviesCommand = new AsyncRelayCommand(LoadClickMoviesAsync);
        }
        private async Task LoadClickMoviesAsync()
        {
            IsLoading = true;
            Info = "Загрузка фильмов и жанров...";
            Movies.Clear(); 

            await Task.Delay(2000);

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            
            command.CommandText = @"
        SELECT 
            Movies.Id, Movies.Name, Movies.Rating, 
            Generes.Name AS GenreName, Generes.Description AS GenreDescription
        FROM Movies m
        INNER JOIN Generes g ON m.Generes_Id = Generes.Id";

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                
                var movie = new Movies
                {
                    Id = reader.GetInt32(0),
                    Name = reader.GetString(1),
                    Rating = reader.GetDouble(2),
                    
                    GenreName = reader.GetString(3),
                    GenreDescription = reader.GetString(4)
                };

                Movies.Add(movie);
            }

            Info = $"Загружено фильмов: {Movies.Count}";
            _isLoading = false;
        }
        private async Task AddClickMoviesAsync()
        {
            IsLoading = true;
            Info = "Добавление...";
            string connectionString = "Data Source=app.db";
            string sql = "INSERT INTO Movies (Name, Rating, Generes_id) VALUES (@Name, @Rating, @Generes_Id)";

            using var connection = new SqliteConnection(ConnectionString);
            connection.Open();
            
           
            using var command = connection.CreateCommand();
            command.CommandText = sql;
            command.Parameters.AddWithValue("@Name", Name);
            command.Parameters.AddWithValue("@Rating", Rating);
            command.Parameters.AddWithValue("@Generes_Id",Generes_Id);
            command.ExecuteNonQuery();

            Info = "Добавлено!";
            IsLoading = false;
        }
        private string _info = "Нажмите кнопку загрузки";
        public string Info
        {
            get => _info;
            set
            {
                _info = value;
                OnPropertyChanged();
            }
        }

        private bool _isLoading;
        public bool IsLoading
        {
            get => _isLoading;
            set
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        }
        private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
