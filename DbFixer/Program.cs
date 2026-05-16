using System;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Driver;

class Program
{
    static async Task Main(string[] args)
    {
        try
        {
            var client = new MongoClient("mongodb+srv://vmsDatabase:vmsDatabase123@cluster2.b87woxi.mongodb.net/test");
            var database = client.GetDatabase("test");
            var usersCol = database.GetCollection<BsonDocument>("users");

            var users = await usersCol.Find(Builders<BsonDocument>.Filter.Empty).ToListAsync();
            int modifiedCount = 0;

            foreach (var user in users)
            {
                bool modified = false;
                if (user.Contains("nvrDvr") && user["nvrDvr"].IsBsonArray)
                {
                    var array = user["nvrDvr"].AsBsonArray;
                    foreach (var item in array)
                    {
                        if (item.IsBsonDocument)
                        {
                            var doc = item.AsBsonDocument;
                            if (doc.Contains("name") && doc["name"].AsString.Equals("Morbi", StringComparison.OrdinalIgnoreCase))
                            {
                                doc["storage"] = BsonNull.Value;
                                modified = true;
                                modifiedCount++;
                            }
                        }
                    }
                }

                if (modified)
                {
                    await usersCol.ReplaceOneAsync(Builders<BsonDocument>.Filter.Eq("_id", user["_id"]), user);
                }
            }

            Console.WriteLine($"SUCCESS: Removed storage for {modifiedCount} 'Morbi' NVRs.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"ERROR: {ex}");
        }
    }
}
