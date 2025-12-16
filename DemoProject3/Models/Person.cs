using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.Input;

namespace DemoProject3.Models
{
    public class Person
    {
        public string Name { get; private set; }
        public string Email {  get; private set; }
        public int Age { get; private set; }
        public string Job { get; private set; }

        public RelayCommand RemoveCommand { get; set; }
        public RelayCommand DescriptionCommand { get; set; }
        public RelayCommand BackCommand { get; set; }

        public Person(string name, string email, int age, string job)
        {
            Name = name;
            Email = email;
            Age = age;
            Job = job;
        }

        public override string ToString()
        {
            return Name + ";" + Email + ";" + Age + ";" + Job;
        }

    }
}
