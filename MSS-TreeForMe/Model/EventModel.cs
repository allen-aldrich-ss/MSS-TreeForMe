using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class EventModel : ObservableObject
    {
        private string _eventID = string.Empty;
        private string _eventName = string.Empty;
        private DateTime _eventDate;
        private string _eventDesc = string.Empty;
        private string _organizationID = string.Empty;
        private string _locationID = string.Empty;

        // Custom property mapped via SQL JOIN for UI display
        public string LocationCity { get; set; } = string.Empty;

        public string EventID
        {
            get => _eventID;
            set { if (_eventID != value) { _eventID = value; OnPropertyChanged(nameof(EventID)); } }
        }

        public string EventName
        {
            get => _eventName;
            set { if (_eventName != value) { _eventName = value; OnPropertyChanged(nameof(EventName)); } }
        }

        public DateTime EventDate
        {
            get => _eventDate;
            set { if (_eventDate != value) { _eventDate = value; OnPropertyChanged(nameof(EventDate)); } }
        }

        public string EventDesc
        {
            get => _eventDesc;
            set { if (_eventDesc != value) { _eventDesc = value; OnPropertyChanged(nameof(EventDesc)); } }
        }

        public string OrganizationID
        {
            get => _organizationID;
            set { if (_organizationID != value) { _organizationID = value; OnPropertyChanged(nameof(OrganizationID)); } }
        }

        public string LocationID
        {
            get => _locationID;
            set { if (_locationID != value) { _locationID = value; OnPropertyChanged(nameof(LocationID)); } }
        }
    }
}