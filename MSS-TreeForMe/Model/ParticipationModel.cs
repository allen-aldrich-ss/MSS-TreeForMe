using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class ParticipationModel : ObservableObject
    {
        private string _participationID = string.Empty;
        private string _volunteerID = string.Empty;
        private string _eventID = string.Empty;
        private int _hoursContributed;
        private string _role = string.Empty;
        private string _participationStatus = string.Empty;
        private string _authorizedBy = string.Empty;
        private string _workDescription = string.Empty;

        public string ParticipationID
        {
            get => _participationID;
            set { if (_participationID != value) { _participationID = value; OnPropertyChanged(nameof(ParticipationID)); } }
        }

        public string VolunteerID
        {
            get => _volunteerID;
            set { if (_volunteerID != value) { _volunteerID = value; OnPropertyChanged(nameof(VolunteerID)); } }
        }

        public string EventID
        {
            get => _eventID;
            set { if (_eventID != value) { _eventID = value; OnPropertyChanged(nameof(EventID)); } }
        }

        public int HoursContributed
        {
            get => _hoursContributed;
            set { if (_hoursContributed != value) { _hoursContributed = value; OnPropertyChanged(nameof(HoursContributed)); } }
        }

        public string Role
        {
            get => _role;
            set { if (_role != value) { _role = value; OnPropertyChanged(nameof(Role)); } }
        }

        public string ParticipationStatus
        {
            get => _participationStatus;
            set { if (_participationStatus != value) { _participationStatus = value; OnPropertyChanged(nameof(ParticipationStatus)); } }
        }

        public string AuthorizedBy
        {
            get => _authorizedBy;
            set { if (_authorizedBy != value) { _authorizedBy = value; OnPropertyChanged(nameof(AuthorizedBy)); } }
        }

        public string WorkDescription
        {
            get => _workDescription;
            set { if (_workDescription != value) { _workDescription = value; OnPropertyChanged(nameof(WorkDescription)); } }
        }
    }
}