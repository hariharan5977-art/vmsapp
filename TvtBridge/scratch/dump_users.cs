using System;
using MongoDB.Driver;
using MongoDB.Bson;
using System.Collections.Generic;

class Program {
    static void Main() {
        var client = new MongoClient("mongodb://localhost:27017");
        var database = client.GetDatabase("test"); // Change if different
        var collection = database.GetCollection<BsonDocument>("users");
        
        var users = collection.Find(new BsonDocument()).ToList();
        Console.WriteLine($"Found {users.Count} users:");
        foreach (var u in users) {
            Console.WriteLine($"- ID: {u["_id"]}, Name: {(u.Contains("name") ? u["name"] : "N/A")}");
        }
    }
}
