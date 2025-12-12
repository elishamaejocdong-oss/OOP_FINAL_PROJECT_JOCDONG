using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VET_INVENTORY
{
    public class Owner
    {
        private string ownerName;
        private string contactNumber;
        private List<Animal> pets = new List<Animal>();

        public string NameOwner { get { return ownerName; } }
        public string ContactNumber { get { return contactNumber; } set { contactNumber = value; } }
        public List<Animal> Pets { get { return pets; } }
        public Owner(string name, string contact)
        {
            ownerName = name;
            contactNumber = contact;
        }
        public void AddPet(Animal pet)
        {
            pets.Add(pet);
            Console.WriteLine($"Added pet '{pet.AnimalName}' to owner '{ownerName}'");
        }

        public void DisplayOwnerInfo()
        {
            Console.WriteLine($"Owner:{ownerName} | Contact #: {contactNumber}");
            if (pets.Count == 0)
            {
                Console.WriteLine("No pets registered. ");
            }
            else
            {
                Console.WriteLine("Pets: ");
                for (int i = 0; i < pets.Count; i++)
                {
                    Console.WriteLine($"    - {pets[i].AnimalName} ({pets[i].Species})");
                }
            }
        }
    }

}
