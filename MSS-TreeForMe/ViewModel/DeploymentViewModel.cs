using Microsoft.Data.SqlClient;
using MSS_TreeForMe.Model;
using MSS_TreeForMe.View;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MSS_TreeForMe.ViewModel
{
    public class DeploymentViewModel : ObservableObject
    {
        // ==========================================
        // 1. FIELDS & CONSTANTS
        // ==========================================
        private readonly Window _currentWindow;
        private readonly string _connectionString = @"Server=General_Laptop;Database=TreeForMe;Trusted_Connection=True;TrustServerCertificate=True;";

        private EventModel _selectedEvent;
        private VolunteerModel _selectedVolunteer;

        // ==========================================
        // 2. PROPERTIES
        // ==========================================
        public UserModel CurrentUser { get; set; }

        public EventModel SelectedEvent
        {
            get => _selectedEvent;
            set
            {
                _selectedEvent = value;
                OnPropertyChanged(nameof(SelectedEvent));

                if (_selectedEvent != null)
                {
                    _ = LoadLocalVolunteersAsync(_selectedEvent.LocationCity);
                }
                else
                {
                    LocalVolunteers?.Clear();
                }
            }
        }

        public VolunteerModel SelectedVolunteer
        {
            get => _selectedVolunteer;
            set
            {
                _selectedVolunteer = value;
                OnPropertyChanged(nameof(SelectedVolunteer));
            }
        }

        // ==========================================
        // 3. COLLECTIONS
        // ==========================================
        public ObservableCollection<EventModel> ActiveEvents { get; set; }
        public ObservableCollection<VolunteerModel> LocalVolunteers { get; set; }

        // ==========================================
        // 4. COMMANDS
        // ==========================================
        public ICommand DeployVolunteerCommand { get; set; }
        public ICommand NavigateDashboardCommand { get; set; }
        public ICommand NavigateVolunteerCommand { get; set; }
        public ICommand LogoutCommand { get; set; }

        // ==========================================
        // 5. CONSTRUCTOR
        // ==========================================
        public DeploymentViewModel(UserModel user, Window currentWindow)
        {
            _currentWindow = currentWindow;
            CurrentUser = user;

            ActiveEvents = new ObservableCollection<EventModel>();
            LocalVolunteers = new ObservableCollection<VolunteerModel>();

            NavigateDashboardCommand = new RelayCommand(ExecuteNavigateDashboard);
            NavigateVolunteerCommand = new RelayCommand(ExecuteNavigateVolunteer);
            LogoutCommand = new RelayCommand(ExecuteLogout);

            DeployVolunteerCommand = new AsyncRelayCommand(ExecuteDeployVolunteerAsync);

            _ = LoadActiveEventsAsync();
        }

        // ==========================================
        // 6. INITIALIZATION & DATA LOADING
        // ==========================================
        private async Task LoadActiveEventsAsync()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // SCHEMA UPDATE: We JOIN the LOCATION table to grab the LocationArea (City)
                    string query = @"SELECT e.EventID, e.EventName, e.EventDate, l.LocationArea AS LocationCity 
                                     FROM EVENT e 
                                     JOIN LOCATION l ON e.LocationID = l.LocationID 
                                     WHERE e.EventDate >= GETDATE() 
                                     ORDER BY e.EventDate ASC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            ActiveEvents.Clear();
                            while (await reader.ReadAsync())
                            {
                                ActiveEvents.Add(new EventModel
                                {
                                    // SCHEMA UPDATE: EventID is now a string
                                    EventID = reader["EventID"]?.ToString() ?? string.Empty,
                                    EventName = reader["EventName"]?.ToString() ?? string.Empty,
                                    LocationCity = reader["LocationCity"]?.ToString() ?? string.Empty,
                                    EventDate = Convert.ToDateTime(reader["EventDate"])
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading events: " + ex.Message); }
        }

        private async Task LoadLocalVolunteersAsync(string targetCity)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = "SELECT * FROM VOLUNTEER WHERE CityProvince = @City AND ActivityStatus = 'Active'";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@City", targetCity);

                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            LocalVolunteers.Clear();
                            while (await reader.ReadAsync())
                            {
                                LocalVolunteers.Add(new VolunteerModel
                                {
                                    // SCHEMA UPDATE: VolunteerID is now a string
                                    VolunteerID = reader["VolunteerID"]?.ToString() ?? string.Empty,
                                    VolunteerName = reader["VolunteerName"]?.ToString() ?? string.Empty,
                                    VolunteerAge = reader["VolunteerAge"] != DBNull.Value ? Convert.ToInt32(reader["VolunteerAge"]) : 0,
                                    ActivityStatus = reader["ActivityStatus"]?.ToString() ?? string.Empty,
                                    CityProvince = reader["CityProvince"]?.ToString() ?? string.Empty
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error loading local volunteers: " + ex.Message); }
        }

        // ==========================================
        // 7. COMMAND EXECUTION METHODS
        // ==========================================
        private async Task ExecuteDeployVolunteerAsync(object parameter)
        {
            if (SelectedEvent == null)
            {
                MessageBox.Show("Please select an Event first.", "Selection Missing", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (SelectedVolunteer == null)
            {
                MessageBox.Show("Please select a Local Volunteer to deploy.", "Selection Missing", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();

                    // NOTE: This updates the volunteer status so they can't be deployed to two places at once.
                    string query = "UPDATE VOLUNTEER SET ActivityStatus = 'Deployed' WHERE VolunteerID = @VolID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@VolID", SelectedVolunteer.VolunteerID);

                        if (await command.ExecuteNonQueryAsync() != 0)
                        {
                            MessageBox.Show($"{SelectedVolunteer.VolunteerName} has been successfully deployed to {SelectedEvent.EventName}!",
                                            "Deployment Successful", MessageBoxButton.OK, MessageBoxImage.Information);

                            // Refresh the right panel so the deployed volunteer disappears from the active pool
                            await LoadLocalVolunteersAsync(SelectedEvent.LocationCity);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Error during deployment: " + ex.Message); }
        }

        private void ExecuteNavigateDashboard(object p)
        {
            new DashboardView(CurrentUser).Show();
            _currentWindow.Close();
        }

        private void ExecuteNavigateVolunteer(object p)
        {
            new VolunteerView(CurrentUser).Show();
            _currentWindow.Close();
        }

        private void ExecuteLogout(object p)
        {
            new LoginView().Show();
            _currentWindow.Close();
        }
    }

    //// ==========================================
    //// 8. TEMPORARY MODELS 
    //// ==========================================

    //public class EventModel : ObservableObject
    //{
    //    private string _eventID = string.Empty;
    //    private string _eventName = string.Empty;
    //    private string _locationCity = string.Empty;
    //    private DateTime _eventDate;

    //    // SCHEMA UPDATE: Changed to string
    //    public string EventID
    //    {
    //        get { return _eventID; }
    //        set { if (_eventID != value) { _eventID = value; OnPropertyChanged(nameof(EventID)); } }
    //    }

    //    public string EventName
    //    {
    //        get { return _eventName; }
    //        set { if (_eventName != value) { _eventName = value; OnPropertyChanged(nameof(EventName)); } }
    //    }

    //    public string LocationCity
    //    {
    //        get { return _locationCity; }
    //        set { if (_locationCity != value) { _locationCity = value; OnPropertyChanged(nameof(LocationCity)); } }
    //    }

    //    public DateTime EventDate
    //    {
    //        get { return _eventDate; }
    //        set { if (_eventDate != value) { _eventDate = value; OnPropertyChanged(nameof(EventDate)); } }
    //    }
    //}
}