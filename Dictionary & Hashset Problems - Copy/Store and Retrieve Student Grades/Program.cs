using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Store_and_Retrieve_Student_Grades
{
    internal class Program
    {  
        static void Main()
        {

          Dictionary<string,Double> map = new Dictionary<string,Double>
          {
                { "Alice", 85.5 },
                { "Bob", 90.0 },
                { "Charlie", 78.5 }
          };
            foreach (var item in map)
            {
                Console.WriteLine(item.Key +": "+item.Value);
            }


           
        }
    }
}
