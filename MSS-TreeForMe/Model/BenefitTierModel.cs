using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class BenefitTierModel : ObservableObject
    {
        private string _benefitTierID = string.Empty;
        private string _benefitTierName = string.Empty;
        private string _benefitTierDesc = string.Empty;

        public string BenefitTierID
        {
            get => _benefitTierID;
            set { if (_benefitTierID != value) { _benefitTierID = value; OnPropertyChanged(nameof(BenefitTierID)); } }
        }

        public string BenefitTierName
        {
            get => _benefitTierName;
            set { if (_benefitTierName != value) { _benefitTierName = value; OnPropertyChanged(nameof(BenefitTierName)); } }
        }

        public string BenefitTierDesc
        {
            get => _benefitTierDesc;
            set { if (_benefitTierDesc != value) { _benefitTierDesc = value; OnPropertyChanged(nameof(BenefitTierDesc)); } }
        }
    }
}