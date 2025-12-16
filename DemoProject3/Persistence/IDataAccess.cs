using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoProject3.Models;

namespace DemoProject3.Persistence
{
    public interface IDataAccess
    {
        // void 
        Task Save(string path, List<Person> people);

        //returns List<Person>
        Task<List<Person>> Load(string path);
    }
}
