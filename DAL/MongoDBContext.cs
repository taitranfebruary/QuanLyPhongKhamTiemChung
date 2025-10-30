using MongoDB.Driver;
using System.Configuration;

namespace QuanLyPhongKhamTiemChung.DAL
{
    /// <summary>
    /// Lớp quản lý kết nối đến MongoDB
    /// </summary>
    public class MongoDBContext
    {
        private readonly IMongoDatabase _database;
        private static MongoDBContext? _instance;
        private static readonly object _lock = new object();

        private MongoDBContext()
        {
            // Lấy chuỗi kết nối từ App.config
            string connectionString = ConfigurationManager.AppSettings["MongoDBConnectionString"] 
                ?? "mongodb://localhost:27017";
            string databaseName = ConfigurationManager.AppSettings["MongoDBDatabaseName"] 
                ?? "QuanLyPhongKhamTiemChung";

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        /// <summary>
        /// Singleton instance của MongoDBContext
        /// </summary>
        public static MongoDBContext Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_lock)
                    {
                        if (_instance == null)
                        {
                            _instance = new MongoDBContext();
                        }
                    }
                }
                return _instance;
            }
        }

        /// <summary>
        /// Lấy collection theo tên
        /// </summary>
        public IMongoCollection<T> GetCollection<T>(string collectionName)
        {
            return _database.GetCollection<T>(collectionName);
        }
    }
}
