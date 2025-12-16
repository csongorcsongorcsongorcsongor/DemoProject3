using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;
using DemoProject3.Persistence;

namespace DemoProject3.Models
{
    public class MainModel
    {
        private IDataAccess _dataAccess;

        public event EventHandler<PersonEventArgs> PersonCreated;

        public List<Person> people;
        public List<Person> removedPeople;
        public MainModel(IDataAccess access) 
        {
            people = new List<Person>();
            removedPeople = new List<Person>();
            _dataAccess = access;
        }

        public void removePerson(Person p)
        {
            Person removedPerson = null;
            foreach (Person person in people)
            {
                if (p.Email == person.Email) {
                    removedPerson = p;
                }
            }
            people.Remove(removedPerson);
            removedPeople.Add(p);
            
        }

        public async Task Load(string path)
        {
            List<Person> newPeople = await _dataAccess.Load(path);
            foreach (Person p in newPeople) 
            {
                people.Add(p);
                PersonCreated.Invoke(this, new PersonEventArgs(p));
            }
        }

        public void Save(string path)
        {
            _dataAccess.Save(path, people);
        }

        public void GeneratePerson(int num)
        {
            for (int i = 0; i < num; i++)
            {
                string name = "jani" + i;
                string emailEnd = i % 2 == 0 ? "hu" : "com";
                string email = "jani" + i + "@jani." + emailEnd;
                int age = 20 + i;
                string job = "Unemployed";
                Person person = new Person(name, email, age, job);
                people.Add(person);
                PersonCreated.Invoke(this, new PersonEventArgs(person));
            }
        }
    }
}
