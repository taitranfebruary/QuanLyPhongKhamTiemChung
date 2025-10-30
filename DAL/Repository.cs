using MongoDB.Driver;
using System.Linq.Expressions;

namespace QuanLyPhongKhamTiemChung.DAL
{
    /// <summary>
    /// Interface định nghĩa các phương thức CRUD chung
    /// </summary>
    public interface IRepository<T> where T : class
    {
        Task<List<T>> GetAllAsync();
        Task<T?> GetByIdAsync(string id);
        Task<List<T>> FindAsync(Expression<Func<T, bool>> filter);
        Task InsertAsync(T entity);
        Task UpdateAsync(string id, T entity);
        Task DeleteAsync(string id);
    }

    /// <summary>
    /// Lớp Repository generic triển khai CRUD cho MongoDB
    /// </summary>
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly IMongoCollection<T> _collection;

        public Repository(string collectionName)
        {
            _collection = MongoDBContext.Instance.GetCollection<T>(collectionName);
        }

        /// <summary>
        /// Lấy tất cả bản ghi
        /// </summary>
        public async Task<List<T>> GetAllAsync()
        {
            return await _collection.Find(_ => true).ToListAsync();
        }

        /// <summary>
        /// Lấy bản ghi theo ID
        /// </summary>
        public async Task<T?> GetByIdAsync(string id)
        {
            var filter = Builders<T>.Filter.Eq("_id", MongoDB.Bson.ObjectId.Parse(id));
            return await _collection.Find(filter).FirstOrDefaultAsync();
        }

        /// <summary>
        /// Tìm kiếm bản ghi theo điều kiện
        /// </summary>
        public async Task<List<T>> FindAsync(Expression<Func<T, bool>> filter)
        {
            return await _collection.Find(filter).ToListAsync();
        }

        /// <summary>
        /// Thêm mới bản ghi
        /// </summary>
        public async Task InsertAsync(T entity)
        {
            await _collection.InsertOneAsync(entity);
        }

        /// <summary>
        /// Cập nhật bản ghi
        /// </summary>
        public async Task UpdateAsync(string id, T entity)
        {
            var filter = Builders<T>.Filter.Eq("_id", MongoDB.Bson.ObjectId.Parse(id));
            await _collection.ReplaceOneAsync(filter, entity);
        }

        /// <summary>
        /// Xóa bản ghi
        /// </summary>
        public async Task DeleteAsync(string id)
        {
            var filter = Builders<T>.Filter.Eq("_id", MongoDB.Bson.ObjectId.Parse(id));
            await _collection.DeleteOneAsync(filter);
        }
    }
}
