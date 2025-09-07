using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ServiceModel;
using Server;

namespace Host
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ServiceHost h = new ServiceHost(typeof(Service1));
            h.Open();
            Console.WriteLine("MICHAL");
            Console.ReadLine();
        }
    }
   
}
