using DAL004;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DAL004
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

            string basePath = Path.Combine("C:\\Users\\vlad\\source\\repos\\ASPA3\\DAL004\\", name);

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

        public int? addCelebrity(Celebrity celebrity)
        {
            if (celebrity == null) return null;

            int newId = celebrities.Max(celebrity => celebrity.Id) + 1;

            Celebrity newCelebrity = celebrity with { Id = newId };

            celebrities.Add(newCelebrity);

            return newId;
        }

        public bool delCelebrityById(int id)
        {
            Celebrity celebrity = celebrities.FirstOrDefault(celebrity => celebrity.Id == id);

            if (celebrity == null) return false;

            celebrities.Remove(celebrity);

            return true;
        }

        public int? updCelebrityById(int id, Celebrity celebrity)
        {
            int index = celebrities.FindIndex(celebrity => celebrity.Id == id);

            if (index == -1) return null;

            celebrities[index] = celebrity with { Id = id };

            return id;
        }

        public int SaveChanges()
        {
            string path = Path.Combine(BasePath, JSONFileName);
            string json = JsonSerializer.Serialize(celebrities);
            File.WriteAllText(path, json);

            return celebrities.Count;
        }

        public void Dispose()
        {

        }
    }
}
