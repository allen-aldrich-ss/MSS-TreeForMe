using MSS_TreeForMe.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using Microsoft.Data.SqlClient;
using MSS_TreeForMe.View;


namespace MSS_TreeForMe.ViewModel
{
    public class LoginViewModel : ObservableObject
    {
        private readonly Window _currentWindow;

        public UserModel CurrentUser { get; set; }
        public ICommand LoginCommand { get; set; }

        string query = $"SELECT HandlerID FROM HANDLER WHERE Username = @username AND Password = @password";

        public LoginViewModel(Window currentWindow)
        {
            _currentWindow = currentWindow;
            CurrentUser = new UserModel();
            LoginCommand = new RelayCommand(ExecuteLogin);
        }

        private void ExecuteLogin(object? parameter)
        {
            var password = parameter as PasswordBox;
            if (password != null)
            {
                CurrentUser.Password = password.Password;
            }

            string connectionString = @"Server=General_Laptop;
                                    Database=TreeForMe;
                                    Trusted_Connection=True;
                                    TrustServerCertificate=True;";

            bool isLoginValid = false;

            try
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        connection.Open();
                        command.Parameters.AddWithValue("@username", CurrentUser.Username);
                        command.Parameters.AddWithValue("@password", CurrentUser.Password);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                CurrentUser.HandlerID = reader["HandlerID"].ToString() ?? string.Empty;
                                isLoginValid = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Connection Error: " + ex.Message, "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (isLoginValid)
            {
                MessageBox.Show("Login Successful", "Success", MessageBoxButton.OK, MessageBoxImage.Information);

                UserModel user = CurrentUser;
                var dashboard = new DashboardView(user);
                dashboard.Show();
                _currentWindow.Close();
            }
            else
            {
                MessageBox.Show("Invalid username or password", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}