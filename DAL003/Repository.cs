using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DAL003
{
    public class Repository : IRepository
    {
        private List<Celebrity>? celebrities = new List<Celebrity>();
        
        public static string? JSONFileName { get; set; }
        public string BasePath { get; set; }

        private Repository(string basePath)
        {
            BasePath = basePath;

            string path = Path.Combine(BasePath, JSONFileName);

            if (File.Exists(path))
            {
                string json = File.ReadAllText(path);

                celebrities = JsonSerializer.Deserialize<List<Celebrity>>(json) ?? new List<Celebrity>();
            }

        }

        public static IRepository Create(string name)
        {

            if (string.IsNullOrWhiteSpace(JSONFileName))
            {
                throw new Exception("Не задан JSONFileName");
            }
            
            string basePath = Path.Combine("C:\\Users\\vlad\\source\\repos\\ASPA3\\DAL003\\", name);

            return new Repository(basePath);
        }

        public Celebrity[] getAllCelebrities()
        {
            return celebrities.ToArray();
        }

        public Celebrity? getCelebrityById(int id)
        {
            return celebrities.FirstOrDefault(celebrity => celebrity.Id == id);
        }

        public Celebrity[] getCelebritiesBySurname(string Surname)
        {
            return celebrities
                .Where(celebrity => 
                    string.Equals(celebrity.Surname, Surname, StringComparison.OrdinalIgnoreCase) 
                ).ToArray();
        }

        public string? getPhotoPathById(int id)
        {
            return celebrities.FirstOrDefault(celebrity => celebrity.Id == id)?.PhotoPath ?? String.Empty;
        }

        public void Dispose()
        {
        
        }
    }
}
