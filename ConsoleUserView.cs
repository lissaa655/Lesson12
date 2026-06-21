using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    public class ConsoleUserView : IUserView
    {
        public string UserName { get; set; }

        public IUserView IUserView
        {
            get => default;
            set
            {
            }
        }

        public void ShowMessage(string message)
        {
            Console.WriteLine(message);
        }
    }
}
