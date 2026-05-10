using MSS_TreeForMe.Model;
using MSS_TreeForMe.View;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MSS_TreeForMe.ViewModel
{
    public class VolunteerViewModel : ObservableObject
    {
        // ==========================================
        // 1. FIELDS & CONSTANTS
        // ==========================================
        private readonly Window _currentWindow;
        private readonly string _connectionString = @"Server=General_Laptop;Database=TreeForMe;Trusted_Connection=True;TrustServerCertificate=True;";

        private ObservableCollection<VolunteerModel> _filteredVolunteers;
        private VolunteerModel _selectedVolunteer;
        private string _searchText = string.Empty;

        // ==========================================
        // 2. PROPERTIES
        // ==========================================
        public UserModel CurrentUser { get; set; }
        public VolunteerModel NewVolunteer { get; set; }

        public VolunteerModel SelectedVolunteer
        {
            get => _selectedVolunteer;
            set
            {
                _selectedVolunteer = value;
                OnPropertyChanged(nameof(SelectedVolunteer));

                if (SelectedVolunteer != null)
                {
                    NewVolunteer.VolunteerName = SelectedVolunteer.VolunteerName;
                    NewVolunteer.Email = SelectedVolunteer.Email;
                    NewVolunteer.VolunteerAge = SelectedVolunteer.VolunteerAge;
                    NewVolunteer.CityProvince = SelectedVolunteer.CityProvince;
                }
            }
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged(nameof(SearchText));
                ApplySearchFilter(); // Triggers the live search!
            }
        }

        // ==========================================
        // 3. COLLECTIONS
        // ==========================================
        public ObservableCollection<string> MetroManilaCities { get; }
        public ObservableCollection<VolunteerModel> VolunteerInfo { get; set; } // This is your Master List!

        public ObservableCollection<VolunteerModel> FilteredVolunteers
        {
            get => _filteredVolunteers;
            set { _filteredVolunteers = value; OnPropertyChanged(nameof(FilteredVolunteers)); }
        }

        // ==========================================
        // 4. COMMANDS
        // ==========================================
        public ICommand ClearCommand { get; set; }
        public ICommand SaveCommand { get; set; }
        public ICommand UpdateCommand { get; set; }
        public ICommand DeleteCommand { get; set; }
        public ICommand NavigateDashboardCommand { get; set; }
        public ICommand NavigateDeploymentCommand { get; set; }
        public ICommand LogoutCommand { get; set; }

        // ==========================================
        // 5. CONSTRUCTOR
        // ==========================================
        public VolunteerViewModel(UserModel user, Window currentWindow)
        {
            _currentWindow = currentWindow;
            CurrentUser = user;

            VolunteerInfo = new ObservableCollection<VolunteerModel>();
            FilteredVolunteers = new ObservableCollection<VolunteerModel>();
            NewVolunteer = new VolunteerModel { DateApplied = DateTime.Today };

            MetroManilaCities = new ObservableCollection<string>
            {
                "Caloocan City", "Las Piñas City", "Makati City", "Malabon City", "Mandaluyong City",
                "Manila City", "Marikina City", "Muntinlupa City", "Navotas City", "Parañaque City",
                "Pasay City", "Pasig City", "Pateros City", "Quezon City", "San Juan City",
                "Taguig City", "Valenzuela City"
            };

            NavigateDashboardCommand = new RelayCommand(ExecuteNavigateDashboard);
            NavigateDeploymentCommand = new RelayCommand(ExecuteNavigateDeployment);
            LogoutCommand = new RelayCommand(ExecuteLogout);

            ClearCommand = new RelayCommand(ExecuteClear);
            SaveCommand = new AsyncRelayCommand(ExecuteSaveAsync);
            UpdateCommand = new AsyncRelayCommand(ExecuteUpdateAsync);
            DeleteCommand = new AsyncRelayCommand(ExecuteDeleteAsync);

            _ = LoadVolunteerInfoFromDatabaseAsync();
        }

        // ==========================================
        // 6. INITIALIZATION & DATA LOADING
        // ==========================================
        private async Task LoadVolunteerInfoFromDatabaseAsync()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    string query = @"
                        SELECT v.*, h.Username AS HandlerName, b.BenefitTierName AS TierName, b.BenefitTierDesc AS TierDescription,
                               ISNULL((SELECT SUM(HoursContributed) FROM PARTICIPATION p WHERE p.VolunteerID = v.VolunteerID), 0) AS TotalHours
                        FROM VOLUNTEER v 
                        LEFT JOIN HANDLER h ON v.HandlerID = h.HandlerID
                        LEFT JOIN BENEFITTIER b ON v.BenefitTierID = b.BenefitTierID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            VolunteerInfo.Clear();
                            while (await reader.ReadAsync())
                            {
                                VolunteerModel volunteer = new VolunteerModel
                                {
                                    VolunteerID = reader["VolunteerID"]?.ToString() ?? string.Empty,
                                    VolunteerName = reader["VolunteerName"]?.ToString() ?? string.Empty,
                                    Email = reader["Email"]?.ToString() ?? string.Empty,
                                    VolunteerAge = reader["VolunteerAge"] != DBNull.Value ? Convert.ToInt32(reader["VolunteerAge"]) : 0,
                                    CityProvince = reader["CityProvince"]?.ToString() ?? string.Empty,
                                    DateApplied = reader["DateApplied"] != DBNull.Value ? Convert.ToDateTime(reader["DateApplied"]) : DateTime.Now,
                                    ActivityStatus = reader["ActivityStatus"]?.ToString() ?? string.Empty,
                                    TotalHours = Convert.ToInt32(reader["TotalHours"]),
                                    HandlerID = reader["HandlerID"]?.ToString() ?? string.Empty,
                                    HandlerName = reader["HandlerName"]?.ToString() ?? string.Empty,
                                    BenefitTierName = reader["TierName"]?.ToString() ?? "Bronze",
                                    BenefitTierDesc = reader["TierDescription"]?.ToString() ?? string.Empty
                                };
                                VolunteerInfo.Add(volunteer);
                            }

                            // Reset the search filter so the UI updates
                            SearchText = string.Empty;
                            ApplySearchFilter();
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // ==========================================
        // 7. COMMAND EXECUTION METHODS
        // ==========================================
        public async Task ExecuteSaveAsync(object? parameter)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string query = "INSERT INTO VOLUNTEER (VolunteerName, Email, VolunteerAge, CityProvince, DateApplied, ActivityStatus, HandlerID, BenefitTierID) " +
                                   "VALUES (@Name, @Email, @Age, @City, @Date, 'Active', (SELECT TOP 1 HandlerID FROM HANDLER WHERE Username = @Handler), 'TIER-1')";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@Name", NewVolunteer.VolunteerName);
                        command.Parameters.AddWithValue("@Email", NewVolunteer.Email ?? "");
                        command.Parameters.AddWithValue("@Age", NewVolunteer.VolunteerAge);
                        command.Parameters.AddWithValue("@City", NewVolunteer.CityProvince ?? "");
                        command.Parameters.AddWithValue("@Date", NewVolunteer.DateApplied);
                        command.Parameters.AddWithValue("@Handler", CurrentUser.Username);

                        if (await command.ExecuteNonQueryAsync() != 0)
                        {
                            MessageBox.Show("Volunteer Saved!");
                            await LoadVolunteerInfoFromDatabaseAsync();
                            ExecuteClear(null);
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        public async Task ExecuteUpdateAsync(object? parameter)
        {
            if (SelectedVolunteer == null) return;

            if (SelectedVolunteer.HandlerName != CurrentUser.Username)
            {
                MessageBox.Show($"Access Denied. You are not the assigned handler for {SelectedVolunteer.VolunteerName}.",
                                "Security Restriction", MessageBoxButton.OK, MessageBoxImage.Stop);
                return;
            }

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    string query = "UPDATE VOLUNTEER SET VolunteerName=@Name, Email=@Email, VolunteerAge=@Age, CityProvince=@City WHERE VolunteerID=@ID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@Name", NewVolunteer.VolunteerName);
                        command.Parameters.AddWithValue("@Email", NewVolunteer.Email ?? "");
                        command.Parameters.AddWithValue("@Age", NewVolunteer.VolunteerAge);
                        command.Parameters.AddWithValue("@City", NewVolunteer.CityProvince ?? "");
                        command.Parameters.AddWithValue("@ID", SelectedVolunteer.VolunteerID);

                        if (await command.ExecuteNonQueryAsync() != 0)
                        {
                            MessageBox.Show("Volunteer Updated Successfully!");
                            await LoadVolunteerInfoFromDatabaseAsync();
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        public async Task ExecuteDeleteAsync(object? parameter)
        {
            if (SelectedVolunteer == null) return;

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    using (SqlCommand command = new SqlCommand("DELETE FROM VOLUNTEER WHERE VolunteerID = @ID", connection))
                    {
                        await connection.OpenAsync();
                        command.Parameters.AddWithValue("@ID", SelectedVolunteer.VolunteerID);
                        if (await command.ExecuteNonQueryAsync() != 0)
                        {
                            // Remove from Master List and re-apply the filter
                            VolunteerInfo.Remove(SelectedVolunteer);
                            ApplySearchFilter();

                            ExecuteClear(null);
                            MessageBox.Show("Deleted.");
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        public void ExecuteClear(object? par)
        {
            NewVolunteer.VolunteerName = "";
            NewVolunteer.Email = "";
            NewVolunteer.VolunteerAge = 0;
            NewVolunteer.CityProvince = "";
            NewVolunteer.DateApplied = DateTime.Today;
        }

        private void ApplySearchFilter()
        {
            if (string.IsNullOrWhiteSpace(SearchText))
            {
                FilteredVolunteers = new ObservableCollection<VolunteerModel>(VolunteerInfo);
                return;
            }

            var lowerSearch = SearchText.ToLower();

            // Uses VolunteerInfo as the Master List!
            var filteredList = VolunteerInfo.Where(v =>
                (v.VolunteerName != null && v.VolunteerName.ToLower().Contains(lowerSearch)) ||
                (v.CityProvince != null && v.CityProvince.ToLower().Contains(lowerSearch)) ||
                (v.Email != null && v.Email.ToLower().Contains(lowerSearch)) ||
                (v.HandlerName != null && v.HandlerName.ToLower().Contains(lowerSearch))
            ).ToList();

            FilteredVolunteers = new ObservableCollection<VolunteerModel>(filteredList);
        }

        private void ExecuteNavigateDashboard(object? p)
        {
            new DashboardView(CurrentUser).Show();
            _currentWindow.Close();
        }

        private void ExecuteNavigateDeployment(object? p)
        {
            new DeploymentView(CurrentUser).Show();
            _currentWindow.Close();
        }

        private void ExecuteLogout(object? p)
        {
            new LoginView().Show();
            _currentWindow.Close();
        }
    }
}