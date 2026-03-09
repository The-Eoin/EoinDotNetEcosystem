using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EoinWindowsFormsApp1
{
    public class JobChangedEventArgs : EventArgs
    {
        public Job Job { get; set; }
    }
}