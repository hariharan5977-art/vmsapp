#r "nuget: MongoDB.Driver, 2.19.0"
using MongoDB.Driver;
using MongoDB.Bson;

var client = new MongoClient("mongodb+srv://vmsDatabase:vmsDatabase123@cluster2.b87woxi.mongodb.net/test");
var database = client.GetDatabase("test"); 
var collection = database.GetCollection<BsonDocument>("users");

var users = collection.Find(new BsonDocument()).ToList();
Console.WriteLine($"Found {users.Count} users in 'TvtBridge' DB:");
foreach (var u in users) {
    Console.WriteLine($"- ID: {u["_id"]}, Name: {(u.Contains("name") ? u["name"] : "N/A")}");
}

if (users.Count == 0) {
    Console.WriteLine("Trying 'test' database...");
    database = client.GetDatabase("test");
    collection = database.GetCollection<BsonDocument>("users");
    users = collection.Find(new BsonDocument()).ToList();
    Console.WriteLine($"Found {users.Count} users in 'test' DB:");
    foreach (var u in users) {
        Console.WriteLine($"- ID: {u["_id"]}, Name: {(u.Contains("name") ? u["name"] : "N/A")}");
    }
}
