using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class UserPresenter
    {
        private readonly IUserView view;
        private readonly UserModel model;

        public UserPresenter(IUserView view, UserModel model)
        {
            this.view = view;
            this.model = model;
        }

        public UserModel UserModel
        {
            get => default;
            set
            {
            }
        }

        public void SaveUser()
        {
            model.Name = view.UserName;
            view.ShowMessage("User saved");
        }
    }
}
