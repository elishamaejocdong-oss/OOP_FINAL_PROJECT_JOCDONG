using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VET_INVENTORY
{
    public class Animal
    {
        public string AnimalName { get; set; }
        public string Species { get; set; }
        public int Age { get; set; }

        public Animal(string name, string species, int age)
        {
            AnimalName = name;
            Species = species;
            Age = age;
        }
        public void DisplayInfo()
        {
            Console.WriteLine($"Pet: {AnimalName} | Species: {Species} | Age: {Age}");
        }
    }

}
