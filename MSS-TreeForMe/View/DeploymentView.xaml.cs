using MSS_TreeForMe.Model;
using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace MSS_TreeForMe.View
{
    /// <summary>
    /// Interaction logic for DeploymentView.xaml
    /// </summary>
    public partial class DeploymentView : Window
    {
        public UserModel _CurrentUser { get; set; }
        public DeploymentView(UserModel CurrentUser)
        {
            _CurrentUser = CurrentUser;
            InitializeComponent();
            this.DataContext = new DeploymentViewModel(CurrentUser, this);

        }
    }
}
