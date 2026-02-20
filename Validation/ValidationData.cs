using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pract12True.Validation
{
    public static class ValidationData
    {
        public static List<string> AllLogins { get; set; } = new List<string>();
        public static List<string> AllEmails { get; set; } = new List<string>();

        public static string CurrentUserLogin { get; set; }
        public static string CurrentUserEmail { get; set; }
    }
}
