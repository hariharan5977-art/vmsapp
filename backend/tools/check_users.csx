using System;
using System.Linq;
using MongoDB.Driver;
using MongoDB.Bson;

var connectionString = "mongodb+srv://vmsDatabase:vmsDatabase123@cluster2.b87woxi.mongodb.net/test";
var client = new MongoClient(connectionString);
var database = client.GetDatabase("test");
var collection = database.GetCollection<BsonDocument>("users");

var users = collection.Find(new BsonDocument()).Limit(10).ToList();
Console.WriteLine($"Found {users.Count} users:");
foreach (var u in users)
{
    string id = u.Contains("_id") ? u["_id"].ToString() : "N/A";
    string username = u.Contains("username") ? u["username"].ToString() : "N/A";
    Console.WriteLine($"- ID: {id} | Username: {username}");
    
    if (u.Contains("nvrs") && u["nvrs"].IsBsonArray)
    {
        var nvrs = u["nvrs"].AsBsonArray;
        foreach (var nvr in nvrs)
        {
            var doc = nvr.AsBsonDocument;
            string name = doc.Contains("name") ? doc["name"].ToString() : "N/A";
            string cloudId = doc.Contains("cloudId") ? doc["cloudId"].ToString() : "N/A";
            Console.WriteLine($"  -> NVR: {name} | Cloud ID: {cloudId}");
        }
    }
}
