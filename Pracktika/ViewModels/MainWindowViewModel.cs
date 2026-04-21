using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Pracktika.Models;

namespace Pracktika.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    private readonly string _jsonFilePath = "my_new_trips.json";

    
    [ObservableProperty] private bool _isHomeVisible = true;
    [ObservableProperty] private bool _isOtherPageVisible = false;
    [ObservableProperty] private string _otherPageTitle = "";

    


    public ObservableCollection<Trip> RecentTrips { get; } = new();
    public MainWindowViewModel()
    {
        
        CarsVM = new CarsViewModel(() => GoToPage("Машина"));
    
       
    }

    [RelayCommand]
    private void GoToHome()
    {
        IsHomeVisible = true;
        IsOtherPageVisible = false;
    }

    [RelayCommand]
  
    private void GoToPage(string pageName)
    {
       
        IsHomeVisible = false;
        IsAddCarVisible = false;
        IsMyCarVisible = false;
        IsOtherPageVisible = false;

        switch (pageName)
        {
            case "Головна":
                IsHomeVisible = true;
                break;
            case "Додати машину":
                IsAddCarVisible = true;
                break;
            case "Машина":
                IsMyCarVisible = true;
                break;
            default:
                IsOtherPageVisible = true;
                OtherPageTitle = pageName;
                break;
        }
    }

  
    [ObservableProperty] private string _newDate;
    [ObservableProperty] private string _newDeparture;
    [ObservableProperty] private string _newDestination;
    [ObservableProperty] private string _newDistance;
    [ObservableProperty] private string _newTripType;
    [ObservableProperty] private string _newCar; 
    
    [ObservableProperty] private string _errorMessage; 

   

    [RelayCommand]
    private void AddTrip()
    {
        
        if (string.IsNullOrWhiteSpace(NewDate) || 
            string.IsNullOrWhiteSpace(NewDeparture) || 
            string.IsNullOrWhiteSpace(NewDestination) || 
            string.IsNullOrWhiteSpace(NewDistance))
        {
            ErrorMessage = "Заповніть всі основні поля!";
            return;
        }

        if (!int.TryParse(NewDistance, out _))
        {
            ErrorMessage = "Відстань має бути числом!";
            return;
        }

        ErrorMessage = string.Empty; 

        int newId = RecentTrips.Any() ? RecentTrips.Max(t => t.Id) + 1 : 1;

        var trip = new Trip
        {
            Id = newId,
            Date = NewDate,
            Departure = NewDeparture,
            Destination = NewDestination,
            Distance = NewDistance,
            TripType = NewTripType ?? "Стандарт",
            Car = NewCar ?? "Не вказано"
        };

        RecentTrips.Insert(0, trip);
        SaveTripsToFile();

     
        NewDate = string.Empty;
        NewDeparture = string.Empty;
        NewDestination = string.Empty;
        NewDistance = string.Empty;
        NewTripType = string.Empty;
        NewCar = string.Empty;
    }

    private void LoadTrips()
    {
        if (File.Exists(_jsonFilePath))
        {
            string json = File.ReadAllText(_jsonFilePath);
            var trips = JsonSerializer.Deserialize<Trip[]>(json);
            if (trips != null)
            {
                foreach (var t in trips.Reverse()) 
                {
                    RecentTrips.Add(t);
                }
            }
        }
      
    }


    [ObservableProperty] private bool _isAddCarVisible = false;
    [ObservableProperty] private bool _isMyCarVisible = false;

    public CarsViewModel CarsVM { get; }
    private void SaveTripsToFile()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(RecentTrips, options);
        File.WriteAllText(_jsonFilePath, json);
    }
}