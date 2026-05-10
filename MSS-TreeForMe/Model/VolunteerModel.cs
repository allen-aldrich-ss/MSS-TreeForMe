using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class VolunteerModel : ObservableObject
    {
        private string _volunteerName = string.Empty;
        private string _email = string.Empty;
        private DateTime _birthday = DateTime.Today;
        private string _cityProvince = string.Empty;

        // DB Columns
        public string VolunteerID { get; set; } = string.Empty;
        public DateTime DateApplied { get; set; }
        public string ActivityStatus { get; set; } = "Active";
        public string HandlerID { get; set; } = string.Empty;

        // Custom UI Mapping Columns (From SQL JOINs)
        public int TotalHours { get; set; }
        public string HandlerName { get; set; } = string.Empty;
        public string BenefitTierName { get; set; } = "Bronze";
        public string BenefitTierDesc { get; set; } = string.Empty;
        public string PreferredFacility => CityProvince;

        public string VolunteerName
        {
            get => _volunteerName;
            set { _volunteerName = value; OnPropertyChanged(nameof(VolunteerName)); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        public DateTime Birthday
        {
            get => _birthday;
            set
            {
                _birthday = value;
                OnPropertyChanged(nameof(Birthday));
                OnPropertyChanged(nameof(CalculatedAge)); // Tells the UI to update the age number too!
            }
        }

        public int CalculatedAge
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - Birthday.Year;
                // Subtract a year if they haven't had their birthday yet this year
                if (Birthday.Date > today.AddYears(-age)) age--;
                return age >= 0 ? age : 0;
            }
        }

        public string CityProvince
        {
            get => _cityProvince;
            set { _cityProvince = value; OnPropertyChanged(nameof(CityProvince)); }
        }


    }
}