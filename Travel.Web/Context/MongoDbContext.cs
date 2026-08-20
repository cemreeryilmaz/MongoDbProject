using MongoDB.Driver;
using Travel.Web.Entities;
using Travel.Web.Settings;

namespace Travel.Web.Context
{
    // Tüm MongoDB koleksiyonlarına tek noktadan erişim sağlar.
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IDatabaseSettings databaseSettings)
        {
            var client = new MongoClient(databaseSettings.ConnectionString);
            _database = client.GetDatabase(databaseSettings.DatabaseName);

            Tours = _database.GetCollection<Tour>(databaseSettings.TourCollectionName);
            Destinations = _database.GetCollection<Destination>(databaseSettings.DestinationCollectionName);
            Categories = _database.GetCollection<Category>(databaseSettings.CategoryCollectionName);
            Reservations = _database.GetCollection<Reservation>(databaseSettings.ReservationCollectionName);
            Users = _database.GetCollection<User>(databaseSettings.UserCollectionName);
            Comments = _database.GetCollection<Comment>(databaseSettings.CommentCollectionName);
            Questions = _database.GetCollection<Question>(databaseSettings.QuestionCollectionName);
            Favorites = _database.GetCollection<Favorite>(databaseSettings.FavoriteCollectionName);
        }

        public IMongoDatabase Database => _database;

        public IMongoCollection<Tour> Tours { get; }
        public IMongoCollection<Destination> Destinations { get; }
        public IMongoCollection<Category> Categories { get; }
        public IMongoCollection<Reservation> Reservations { get; }
        public IMongoCollection<User> Users { get; }
        public IMongoCollection<Comment> Comments { get; }
        public IMongoCollection<Question> Questions { get; }
        public IMongoCollection<Favorite> Favorites { get; }
    }
}
