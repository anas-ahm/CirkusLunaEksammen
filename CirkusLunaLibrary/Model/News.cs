namespace CirkusLunaLibrary.Model
{
    public class News
    {
        // Constructor
        public News(int NewsId, string Title, string Text, DateTime Date)
        {
            _NewsId = NewsId;
            _Title = Title;
            _Text = Text;
            _Date = Date;
        }


        // Properties
        public int _NewsId { get; set; }
        public string _Title { get; set; }
        public string _Text { get; set; }
        public DateTime _Date { get; set; }
    
    
        // Constructor for Json
        public News() { }
    }
}
