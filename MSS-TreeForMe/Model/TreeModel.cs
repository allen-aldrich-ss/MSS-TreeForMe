using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class TreeModel : ObservableObject
    {
        private string _treeID = string.Empty;
        private string _speciesID = string.Empty;
        private string _volunteerID = string.Empty;
        private string _locationID = string.Empty;
        private string _plot = string.Empty;

        public string TreeID
        {
            get => _treeID;
            set { if (_treeID != value) { _treeID = value; OnPropertyChanged(nameof(TreeID)); } }
        }

        public string SpeciesID
        {
            get => _speciesID;
            set { if (_speciesID != value) { _speciesID = value; OnPropertyChanged(nameof(SpeciesID)); } }
        }

        public string VolunteerID
        {
            get => _volunteerID;
            set { if (_volunteerID != value) { _volunteerID = value; OnPropertyChanged(nameof(VolunteerID)); } }
        }

        public string LocationID
        {
            get => _locationID;
            set { if (_locationID != value) { _locationID = value; OnPropertyChanged(nameof(LocationID)); } }
        }

        public string Plot
        {
            get => _plot;
            set { if (_plot != value) { _plot = value; OnPropertyChanged(nameof(Plot)); } }
        }
    }
}