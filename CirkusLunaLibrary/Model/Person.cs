namespace CirkusLunaLibrary.Model
{
    public class Person
    {
    
        // Constructor
        public Person(int Id, string Name, int Age, string Email, string PhoneNumber)
        {
            _Id = Id;
            _Name = Name;
            _Age = Age;
            _Email = Email;
            _PhoneNumber = PhoneNumber;
        }

        // Properties
        public int _Id { get; set; }
        public string _Name { get; set; }
        public int _Age { get; set; }
        public string _Email { get; set; }
        public string _PhoneNumber { get; set; }

    
        // Constructor needed for JSON. it doesnt got or need any paremters
        public Person () { }
        
    }
}