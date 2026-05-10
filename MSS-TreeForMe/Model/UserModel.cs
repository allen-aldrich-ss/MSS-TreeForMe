using MSS_TreeForMe.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;

namespace MSS_TreeForMe.Model
{
    public class UserModel : ObservableObject
    {
        private string _handlerID = string.Empty;
        private string _username = string.Empty;
        private string _password = string.Empty;

        // Hidden from the UI, but crucial for the Database!
        public string HandlerID
        {
            get { return _handlerID; }
            set
            {
                if (_handlerID != value)
                {
                    _handlerID = value;
                    OnPropertyChanged(nameof(HandlerID));
                }
            }
        }

        public string Username
        {
            get { return _username; }
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged(nameof(Username));
                }
            }
        }

        public string Password
        {
            get { return _password; }
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged(nameof(Password));
                }
            }
        }
    }
}