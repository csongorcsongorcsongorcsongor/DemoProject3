using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DemoProject3.Models;

namespace DemoProject3.Persistence
{
    public class TextDataAccess : IDataAccess
    {
        /**/
        public async Task<List<Person>> Load(string path)
        {
            List<Person> people = new List<Person>();
            using(StreamReader reader = new StreamReader(path)){
                try
                {
                    string numberOfPeople = await reader.ReadLineAsync();

                    for (int i = 0; i < int.Parse(numberOfPeople); i++)
                    {
                        string line = await reader.ReadLineAsync();
                        string[] data = line.Split(";");
                        Person person = new Person(data[0], data[1], int.Parse(data[2]), data[3]);
                        people.Add(person);
                    }
                }
                catch (Exception ex) 
                {
                
                }

            }
            return people;
        }

        public async Task Save(string path, List<Person> people)
        {
            using (StreamWriter writer = new StreamWriter(path)) 
            {
                try
                {
                    string num = people.Count.ToString();
                    await writer.WriteLineAsync(num);
                    for (int i = 0; i < people.Count; i++)
                    {
                        string line = people[i].ToString();
                        await writer.WriteLineAsync(line);
                    }
                }
                catch (Exception ex) 
                {
                
                }
            }
        }
    }
}
