using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class OrganizationModel : ObservableObject
    {
        private string _organizationID = string.Empty;
        private string _organizationName = string.Empty;
        private string _email = string.Empty;

        public string OrganizationID
        {
            get => _organizationID;
            set { if (_organizationID != value) { _organizationID = value; OnPropertyChanged(nameof(OrganizationID)); } }
        }

        public string OrganizationName
        {
            get => _organizationName;
            set { if (_organizationName != value) { _organizationName = value; OnPropertyChanged(nameof(OrganizationName)); } }
        }

        public string Email
        {
            get => _email;
            set { if (_email != value) { _email = value; OnPropertyChanged(nameof(Email)); } }
        }
    }
}