using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL_Celebrity_MSSQL
{
    public class Repository : IRepository
    {
        Context context;

        public Repository()
        {
            this.context = new Context();
        }
        public Repository(string connectionString)
        {
            this.context = new Context(connectionString);
        }
        public static IRepository Create()
        {
            return new Repository();
        }
        public static IRepository Create(string connectionString)
        {
            return new Repository(connectionString);
        }
        public bool AddCelebrity(Celebrity celebrity)
        {
            if (celebrity == null) return false;

            context.Celebrities.Add(celebrity);
            return context.SaveChanges() > 0;
        }

        public bool AddLifeevent(Lifeevent lifeevent)
        {
            if (lifeevent == null) return false;

            context.Lifeevents.Add(lifeevent);
            return context.SaveChanges() > 0;
        }

        public bool DelCelebrity(int id)
        {
            Celebrity celebrity = context.Celebrities.Find(id);
            if (celebrity == null) return false;

            context.Celebrities.Remove(celebrity);
            return context.SaveChanges() > 0;
        }

        public bool DelLifeevent(int id)
        {
            Lifeevent lifeevent = context.Lifeevents.Find(id);
            if (lifeevent == null) return false;

            context.Lifeevents.Remove(lifeevent);
            return context.SaveChanges() > 0;
        }

        public List<Celebrity> GetAllCelebrities()
        {
            return context.Celebrities.ToList();
        }

        public List<Lifeevent> GetAllLifeevents()
        {
            return context.Lifeevents.ToList();
        }

        public Celebrity? GetCelebrityById(int Id)
        {
            return context.Celebrities.Find(Id);
        }

        public Celebrity? GetCelebrityByLifeeventId(int lifeeventId)
        {
            Lifeevent lifeevent = context.Lifeevents.Find(lifeeventId);

            if (lifeevent == null) return null;

            return context.Celebrities.Find(lifeevent.CelebrityId);
        }

        public int GetCelebrityIdByName(string name)
        {
            Celebrity celebrity = context.Celebrities
                .FirstOrDefault(c => c.FullName.ToLower().Contains(name.ToLower()));


            return celebrity?.Id ?? - 1;
        }

        public List<Lifeevent> GetLifeeventsByCelebrityId(int celebrityId)
        {
            return context.Lifeevents
                 .Where(lifeevent => lifeevent.CelebrityId == celebrityId)
                 .ToList();
        }

        public Lifeevent? GetLifeevetById(int Id)
        {
            return context.Lifeevents.Find(Id);
        }

        public bool UpdCelebrity(int id, Celebrity celebrity)
        {
            Celebrity existing = context.Celebrities.Find(id);
            if (existing == null) return false;

            existing.Update(celebrity);
            return context.SaveChanges() > 0;
        }

        public bool UpdLifeevent(int id, Lifeevent lifeevent)
        {
            var existing = context.Lifeevents.Find(id);
            if (existing == null) return false;

            existing.Update(lifeevent);
            return context.SaveChanges() > 0;
        }
        public void Dispose()
        {
            context.Dispose();
        }
    }
}
