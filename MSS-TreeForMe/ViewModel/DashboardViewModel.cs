using MSS_TreeForMe.Model;
using MSS_TreeForMe.View;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace MSS_TreeForMe.ViewModel
{
    public class DashboardViewModel : ObservableObject
    {
        // ==========================================
        // 1. FIELDS & CONSTANTS
        // ==========================================
        private readonly Window _currentWindow;
        private readonly string _connectionString = @"Server=General_Laptop;Database=TreeForMe;Trusted_Connection=True;TrustServerCertificate=True;";

        private object _currentLeaderboardView;
        private int _volunteerCount;
        private int _facilityCount;
        private int _activeDeploymentsCount;

        // ==========================================
        // 2. PROPERTIES
        // ==========================================
        public UserModel CurrentUser { get; set; }
        public string WelcomeMessage { get; set; }

        public object CurrentLeaderboardView
        {
            get => _currentLeaderboardView;
            set { _currentLeaderboardView = value; OnPropertyChanged(nameof(CurrentLeaderboardView)); }
        }

        public int VolunteerCount
        {
            get => _volunteerCount;
            set { _volunteerCount = value; OnPropertyChanged(nameof(VolunteerCount)); }
        }

        public int FacilityCount
        {
            get => _facilityCount;
            set { _facilityCount = value; OnPropertyChanged(nameof(FacilityCount)); }
        }

        public int ActiveDeploymentsCount
        {
            get => _activeDeploymentsCount;
            set { _activeDeploymentsCount = value; OnPropertyChanged(nameof(ActiveDeploymentsCount)); }
        }

        // ==========================================
        // 3. COLLECTIONS
        // ==========================================
        public ObservableCollection<AdminStat> AllAdminStats { get; set; }
        public ObservableCollection<VolunteerStat> TopVolunteers { get; set; }
        public ObservableCollection<ActivityModel> RecentActivities { get; set; }

        // ==========================================
        // 4. COMMANDS
        // ==========================================
        public ICommand ShowVolunteersCommand { get; }
        public ICommand ShowHandlersCommand { get; }
        public ICommand NavigateDeploymentCommand { get; }
        public ICommand NavigateVolunteerCommand { get; }
        public ICommand LogoutCommand { get; }

        // ==========================================
        // 5. CONSTRUCTOR
        // ==========================================
        public DashboardViewModel(UserModel user, Window currentWindow)
        {
            _currentWindow = currentWindow;
            CurrentUser = user;
            WelcomeMessage = $"Welcome back, {CurrentUser.Username}!";

            // Initialize Collections
            AllAdminStats = new ObservableCollection<AdminStat>();
            TopVolunteers = new ObservableCollection<VolunteerStat>();
            RecentActivities = new ObservableCollection<ActivityModel>();

            // Initialize View Swapping Commands
            CurrentLeaderboardView = new VolunteerLeaderboardView();
            ShowVolunteersCommand = new RelayCommand(ExecuteShowVolunteers);
            ShowHandlersCommand = new RelayCommand(ExecuteShowHandlers);

            // Initialize Navigation Commands
            NavigateDeploymentCommand = new RelayCommand(ExecuteNavigateDeployment);
            NavigateVolunteerCommand = new RelayCommand(ExecuteNavigateVolunteer);
            LogoutCommand = new RelayCommand(ExecuteLogout);

            // Fire off the data loading asynchronously so the UI doesn't freeze
            _ = InitializeDashboardAsync();
        }

        // ==========================================
        // 6. INITIALIZATION & DATA LOADING
        // ==========================================
        private async Task InitializeDashboardAsync()
        {
            LoadDashboardCounts();
            await LoadAllAdminStatsAsync();
            await LoadTopVolunteersAsync();
            await LoadRecentActivitiesAsync();

            // Fill placeholders if data is empty
            while (RecentActivities.Count < 4)
            {
                RecentActivities.Add(new ActivityModel { Description = "• No recent activity recorded.", ActivityColor = "#999999" });
            }

            while (AllAdminStats.Count < 2)
            {
                AllAdminStats.Add(new AdminStat { AdminName = "Waiting for data...", ProcessedCount = 0 });
            }
        }

        private void LoadDashboardCounts()
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();

                    using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM VOLUNTEER", connection))
                    {
                        VolunteerCount = (int)command.ExecuteScalar();
                    }

                    using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM LOCATION", connection))
                    {
                        FacilityCount = (int)command.ExecuteScalar();
                    }

                    using (SqlCommand command = new SqlCommand("SELECT COUNT(*) FROM EVENT", connection))
                    {
                        ActiveDeploymentsCount = (int)command.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading counts: " + ex.Message);
            }
        }

        private async Task LoadAllAdminStatsAsync()
        {
            // This query is completely safe with the new schema
            string query = @"SELECT h.Username, COUNT(v.VolunteerID) as Total 
                             FROM HANDLER h 
                             LEFT JOIN VOLUNTEER v ON h.HandlerID = v.HandlerID 
                             GROUP BY h.Username ORDER BY Total DESC";

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            AllAdminStats.Clear();
                            while (await reader.ReadAsync())
                            {
                                AllAdminStats.Add(new AdminStat
                                {
                                    AdminName = reader["Username"].ToString(),
                                    ProcessedCount = Convert.ToInt32(reader["Total"])
                                });
                            }
                        }
                    }
                }
            }
            catch { }
        }

        private async Task LoadTopVolunteersAsync()
        {
            // SCHEMA UPDATE: TotalHours moved to PARTICIPATION table. We must SUM the HoursContributed.
            string query = @"SELECT TOP 10 v.VolunteerName, ISNULL(SUM(p.HoursContributed), 0) as TotalHours 
                             FROM VOLUNTEER v 
                             LEFT JOIN PARTICIPATION p ON v.VolunteerID = p.VolunteerID 
                             GROUP BY v.VolunteerName 
                             ORDER BY TotalHours DESC";

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            TopVolunteers.Clear();

                            // 1. Create the counter right here!
                            int currentRank = 1;

                            while (await reader.ReadAsync())
                            {
                                TopVolunteers.Add(new VolunteerStat
                                {
                                    // 2. Assign the rank and increase it by 1 for the next person
                                    Rank = currentRank++,
                                    VolunteerName = reader["VolunteerName"].ToString(),
                                    TotalHours = Convert.ToInt32(reader["TotalHours"])
                                });
                            }
                        }
                    }
                }
            }
            catch { }
        }
        private async Task LoadRecentActivitiesAsync()
        {
            // SCHEMA UPDATE: OrganizationID removed from Volunteer. Changing to show recent signups instead.
            string query = @"SELECT TOP 7 v.VolunteerName, h.Username 
                             FROM VOLUNTEER v 
                             JOIN HANDLER h ON v.HandlerID = h.HandlerID 
                             ORDER BY v.DateApplied DESC";

            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    await connection.OpenAsync();
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        using (SqlDataReader reader = await command.ExecuteReaderAsync())
                        {
                            RecentActivities.Clear();
                            while (await reader.ReadAsync())
                            {
                                RecentActivities.Add(new ActivityModel
                                {
                                    Description = $"• {reader["VolunteerName"]} joined the system (Handler: {reader["Username"]}).",
                                    ActivityColor = "#5C9E42"
                                });
                            }
                        }
                    }
                }
            }
            catch { }
        }

        // ==========================================
        // 7. COMMAND EXECUTION METHODS
        // ==========================================
        private void ExecuteShowVolunteers(object parameter)
        {
            CurrentLeaderboardView = new VolunteerLeaderboardView();
        }

        private void ExecuteShowHandlers(object parameter)
        {
            CurrentLeaderboardView = new HandlerLeaderboardView();
        }

        private void ExecuteNavigateDeployment(object parameter)
        {
            var deployment = new DeploymentView(CurrentUser);
            deployment.Show();
            _currentWindow.Close();
        }

        private void ExecuteNavigateVolunteer(object parameter)
        {
            var volunteer = new VolunteerView(CurrentUser);
            volunteer.Show();
            _currentWindow.Close();
        }

        private void ExecuteLogout(object parameter)
        {
            var login = new LoginView();
            login.Show();
            _currentWindow.Close();
        }
    }
}