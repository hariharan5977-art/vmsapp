using MongoDB.Driver;
using MongoDB.Bson;
using System;
using System.Linq;

var client = new MongoClient("mongodb://localhost:27017");
var db = client.GetDatabase("test");
var collection = db.GetCollection<BsonDocument>("users");

var filter = Builders<BsonDocument>.Filter.Empty;
var users = collection.Find(filter).ToList();

Console.WriteLine($"Found {users.Count} users.");

foreach (var user in users)
{
    if (user.Contains("nvrs"))
    {
        var nvrs = user["nvrs"].AsBsonArray;
        foreach (var nvr in nvrs)
        {
            var nvrDoc = nvr.AsBsonDocument;
            var name = nvrDoc.GetValue("name", "Unknown").ToString();
            var ip = nvrDoc.GetValue("ipAddress", "Unknown").ToString();
            var sn = nvrDoc.GetValue("cloudId", "").ToString();
            var pwd = nvrDoc.GetValue("password", "MISSING").ToString();
            
            if (name == "Device Name" || sn == "N172A0A657OF")
            {
                Console.WriteLine($"[DEVICE] Name: {name}, SN: {sn}, IP: {ip}, Password: {pwd}");
            }
        }
    }
}
