using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace workshop_3
{
    public class NullOperations
    {
        public void PerformNullChecks()
        {
            string username = null;
            string result = (username == null) ? "Username is not available" : username;
            Console.WriteLine(result);
        }

        public void CheckWithNullCoalescing()
        {
            string username = null;
            string checkUsername = username ?? "Username is not available";
            Console.WriteLine(checkUsername);
        }
    }
}

