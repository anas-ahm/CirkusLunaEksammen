namespace CirkusLunaLibrary.Model
{
    public class Artist : Person
    {
        // Properties
        public string _Skill { get; set; }
    
    
        // Constructor
        public Artist(string Skill)
        {
            _Skill = Skill;
        }
    
    
        // Constructor for Json
        public Artist() { }
    }
}
