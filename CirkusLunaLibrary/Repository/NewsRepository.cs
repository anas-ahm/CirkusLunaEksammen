using System.Text.Json; // allows us to use JSON
using CirkusLunaLibrary.RepositoryInterface;
using CirkusLunaLibrary.Model;

namespace CirkusLunaLibrary.Repository
{
    public class NewsRepository : INewsRepository
    {
        // saving the filepath for where the news will be saved
        private string _FilePathNews = "Data/News.json";

        
        
        private int GenerateNewNewsId(List<News> news)
        {
            if (news.Count == 0)
            {
                return 1;
            }

            int maxId = 0;

            foreach (News n in news)
            {
                if (n._NewsId > maxId)
                {
                    maxId = n._NewsId;
                }
            }

            return maxId + 1;
        }
        

        public List<News> LoadAllNews()
        {
            // if the file doesnt exist, return an empty News list
            if (!File.Exists(_FilePathNews))
            {
                return new List<News>();
            }
            
            // reads the json file and returns the data as a string
            string json = File.ReadAllText(_FilePathNews);
            
            // if the json file is empty, return an empty list
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<News>();
            }
            
            // checking if json file contains "null" inside it
            // its possible for a json file to contain the word "null" and therefore wont catch it in previous line
            if (json == "null" || json == "Null")
            {
                return new List<News>();
            }
            
            // Converts all the news from a string back into a list.
            List<News> news = JsonSerializer.Deserialize<List<News>>(json);
            return news;
            
        }


        public void SaveNews(List<News> news)
        {
            // makes the json file easier to read with writeInteded true
            JsonSerializerOptions options = new JsonSerializerOptions { WriteIndented = true };
            
            // Converts news back into a json string
            string json = JsonSerializer.Serialize(news, options);
            
            // Writes the json string into the JSON file.
            // if the json string already exists, it overrides it.
            File.WriteAllText(_FilePathNews, json); 
            
        }


        public bool AddNews(News news)
        {
                // loads all news first from LoadAllNews() method
                List<News> n = LoadAllNews();

                // GenerateNewNewsId(news) loops through "news" to generate a new iD
                news._NewsId = GenerateNewNewsId(n);
            
                // sets the news datetime to when method is called
                news._Date = DateTime.Now;

                // adds the new news to the List<>
                n.Add(news);
            
                // this method saves the new news in the JSON file.
                SaveNews(n);
            
                return true;   
        }


        public News GetNewsById(int id)
        {
            foreach (News news in LoadAllNews())
            {
                if (news._NewsId == id)
                {
                    return news;
                }
            }
            
            // returns exception if it couldnt find news
            throw new Exception("Couldnt find news!");
        }


        public void EditNews(News news)
        {
            // loads all news
            List<News> n = LoadAllNews();
            News newsToDelete = null;

            foreach (News newsToLoop in n)
            {
                if (newsToLoop._NewsId == news._NewsId)
                {
                    newsToDelete = newsToLoop;
                }
            }

            // we're checking if newsToDelete does contain an news or not.
            // if it does, it gets edited normally
            // if it doesnt, we skip and sends out an exception
            if (newsToDelete != null)
            {
                // deletes current news
                n.Remove(newsToDelete);
                
                // adds new news
                n.Add(news);
            
                // saves new news
                SaveNews(n);
            }
            else
            {
                // exception if news wasn't found
                throw new Exception("News not found");
            }
        }


        public void DeleteNews(int id)
        {
            // putting the full news list into "news"
            List<News> news = LoadAllNews();
            News newsToDelete = null;
            
            // loops through all news until the same id matches
            foreach (News n in news)
            {
                if (n._NewsId == id)
                {
                    // once match is found, we put the n to be deleted into "newsToDelete"
                    newsToDelete = n;
                }
            }

            // Deletes the found news
            if (newsToDelete != null)
            {
                news.Remove(newsToDelete); // telling it what to delete
                SaveNews(news); // saves the new updated list post deletion
            }
            else
            {
                // throw exception if news to delete is not found
                throw new Exception("News to delete not found!");
            }
        }
    }
}

