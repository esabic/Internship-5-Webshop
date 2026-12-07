namespace Webshop.Models
{
    internal class Customer
    {
        public Guid Id { get; } = Guid.NewGuid();
        public string Name { get; init; }
        public string Surname { get; init; }

        public Customer(string name, string surname) 
        { 
            Name = name;
            Surname = surname;
        }

        public string FullName => $"{Name} {Surname}";


    }
}
