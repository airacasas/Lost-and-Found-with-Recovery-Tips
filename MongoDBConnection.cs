using MongoDB.Driver;

namespace Reclaim_MiniCapstone
{
    public class MongoDBConnection
    {
        private static MongoClient client =
            new MongoClient("mongodb://127.0.0.1:27017");

        public static IMongoDatabase database =
            client.GetDatabase("recovery_tips_db");

        public static IMongoCollection<RecoveryTip> Tips =
            database.GetCollection<RecoveryTip>("Recovery_Tips");
    }
}