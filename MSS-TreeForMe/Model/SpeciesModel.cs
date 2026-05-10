using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class SpeciesModel : ObservableObject
    {
        private string _speciesID = string.Empty;
        private string _speciesName = string.Empty;
        private string _speciesDesc = string.Empty;

        public string SpeciesID
        {
            get => _speciesID;
            set { if (_speciesID != value) { _speciesID = value; OnPropertyChanged(nameof(SpeciesID)); } }
        }

        public string SpeciesName
        {
            get => _speciesName;
            set { if (_speciesName != value) { _speciesName = value; OnPropertyChanged(nameof(SpeciesName)); } }
        }

        public string SpeciesDesc
        {
            get => _speciesDesc;
            set { if (_speciesDesc != value) { _speciesDesc = value; OnPropertyChanged(nameof(SpeciesDesc)); } }
        }
    }
}