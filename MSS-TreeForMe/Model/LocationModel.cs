using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class LocationModel : ObservableObject
    {
        private string _locationID = string.Empty;
        private string _locationName = string.Empty;
        private string _locationArea = string.Empty;

        public string LocationID
        {
            get => _locationID;
            set { if (_locationID != value) { _locationID = value; OnPropertyChanged(nameof(LocationID)); } }
        }

        public string LocationName
        {
            get => _locationName;
            set { if (_locationName != value) { _locationName = value; OnPropertyChanged(nameof(LocationName)); } }
        }

        public string LocationArea
        {
            get => _locationArea;
            set { if (_locationArea != value) { _locationArea = value; OnPropertyChanged(nameof(LocationArea)); } }
        }
    }
}