using FCG.Shared.EventLog.Contracts;
using MongoDB.Driver;

namespace FCG.Shared.EventLog.Publisher.MongoDB
{
    public class MongoDBEventLogPublisher : IEventLogPublisher
    {
        private readonly IMongoCollection<IEventLogMessage> _collection;

        public MongoDBEventLogPublisher(MongoClient client, string databaseName, string collectionName)
        {
            var database = client.GetDatabase(databaseName);
            _collection = database.GetCollection<IEventLogMessage>(collectionName);
        }

        public async Task PublishAsync(IEventLogMessage evt)
        {
            await _collection.InsertOneAsync(evt);
        }
    }
}
