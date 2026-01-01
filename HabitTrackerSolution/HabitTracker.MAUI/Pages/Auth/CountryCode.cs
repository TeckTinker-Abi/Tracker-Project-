using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HabitTracker.MAUI.Pages.Auth
{

   

    public class CountryCode
    {
        public string Code { get; set; }
        public string Name { get; set; }

        public string Display => $"{Code} {Name}";

        // ✅ ADD THIS CONSTRUCTOR
        public CountryCode(string code, string name)
        {
            Code = code;
            Name = name;
        }
    }


}
