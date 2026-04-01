using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IDisposable_POC
{
    internal class DatabaseClass:IDisposable
    {
        public DatabaseClass() { 
            Console.WriteLine("Database connection opened");
        }

        public void ExecuteQuery(string query)
        {
            Console.WriteLine($"Executing query: {query}");
        }
        public void Dispose()
        {
            Console.WriteLine("Database connection closed");
        }
    }
}
