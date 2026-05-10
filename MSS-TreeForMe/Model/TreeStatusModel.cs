using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class TreeStatusModel : ObservableObject
    {
        private string _statusID = string.Empty;
        private string _treeID = string.Empty;
        private DateTime _dateChecked;
        private string _healthStatus = string.Empty;

        public string StatusID
        {
            get => _statusID;
            set { if (_statusID != value) { _statusID = value; OnPropertyChanged(nameof(StatusID)); } }
        }

        public string TreeID
        {
            get => _treeID;
            set { if (_treeID != value) { _treeID = value; OnPropertyChanged(nameof(TreeID)); } }
        }

        public DateTime DateChecked
        {
            get => _dateChecked;
            set { if (_dateChecked != value) { _dateChecked = value; OnPropertyChanged(nameof(DateChecked)); } }
        }

        public string HealthStatus
        {
            get => _healthStatus;
            set { if (_healthStatus != value) { _healthStatus = value; OnPropertyChanged(nameof(HealthStatus)); } }
        }
    }
}