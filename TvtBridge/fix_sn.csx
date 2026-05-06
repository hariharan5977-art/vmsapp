using MongoDB.Driver;
using MongoDB.Bson;
using System;

var client = new MongoClient("mongodb://localhost:27017");
var db = client.GetDatabase("tvtvms");
var coll = db.GetCollection<BsonDocument>("devices");

var filter = Builders<BsonDocument>.Filter.Eq("cloudId", "N172A0A6570F");
var update = Builders<BsonDocument>.Update.Set("cloudId", "N172A0A657OF");
var result = coll.UpdateMany(filter, update);

var filter2 = Builders<BsonDocument>.Filter.Eq("cloudId", "n172a0a6570f");
var update2 = Builders<BsonDocument>.Update.Set("cloudId", "N172A0A657OF");
var result2 = coll.UpdateMany(filter2, update2);

var filter3 = Builders<BsonDocument>.Filter.Eq("name", "Gj-nvr");
var update3 = Builders<BsonDocument>.Update.Set("cloudId", "N172A0A657OF");
var result3 = coll.UpdateMany(filter3, update3);

Console.WriteLine($"Updated {result.ModifiedCount + result2.ModifiedCount + result3.ModifiedCount} devices.");
