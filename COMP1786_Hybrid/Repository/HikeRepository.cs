using SQLite;
using COMP1786_Hybrid.Models;

namespace COMP1786_Hybrid.Data
{
    public class HikeRepository
    {
        SQLiteAsyncConnection _database;

        public HikeRepository()
        {
            // Fix: Define path INTERNALLY so you don't need to pass arguments
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "hikes.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            _database.CreateTableAsync<Hike>().Wait();
        }

        // Fix: Added this missing method
        public Task<int> SaveHikeAsync(Hike hike)
        {
            if (hike.Id != 0)
                return _database.UpdateAsync(hike);
            else
                return _database.InsertAsync(hike);
        }

        public Task<List<Hike>> GetHikesAsync()
        {
            return _database.Table<Hike>().ToListAsync();
        }

        public Task<int> DeleteAllHikesAsync()
        {
            return _database.DeleteAllAsync<Hike>();
        }

        public Task<int> DeleteHikeAsync(Hike hike)
        {
            return _database.DeleteAsync(hike);
        }
    }
}