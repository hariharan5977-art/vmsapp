using System;
using MongoDB.Driver;
using MongoDB.Bson;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Linq;

public class Program 
{
    public static async Task Main(string[] args) 
    {
        try {
            var client = new MongoClient("mongodb+srv://vmsDatabase:vmsDatabase123@cluster2.b87woxi.mongodb.net/test");
            var database = client.GetDatabase("test");

            if (args.Length > 0 && args[0] == "list-users")
            {
                var users = database.GetCollection<BsonDocument>("users");
                var list = await users.Find(new BsonDocument()).Limit(10).ToListAsync();
                Console.WriteLine("Recent Users:");
                foreach (var u in list)
                {
                    Console.WriteLine($"ID: {u["_id"]}, Username: {u.GetValue("username", "N/A")}, Role: {u.GetValue("role", "N/A")}");
                }
            }
            else if (args.Length > 1 && args[0] == "find-user")
            {
                var users = database.GetCollection<BsonDocument>("users");
                var user = await users.Find(Builders<BsonDocument>.Filter.Eq("username", args[1])).FirstOrDefaultAsync();
                if (user != null)
                    Console.WriteLine($"Found User: {user.ToJson()}");
                else
                    Console.WriteLine("User not found.");
            }
            else if (args.Length > 1 && args[0] == "list-devices")
            {
                string userId = args[1];
                Console.WriteLine($"Searching devices for user: {userId}");
                
                string[] collections = { "users", "cameras", "nvr_dvr", "tvtnvrs", "devices", "nvrs", "tvtcameras" };
                foreach (var colName in collections)
                {
                    var col = database.GetCollection<BsonDocument>(colName);
                    List<BsonDocument> docs;
                    if (colName == "users")
                    {
                        var u = await col.Find(Builders<BsonDocument>.Filter.Eq("_id", ObjectId.Parse(userId))).FirstOrDefaultAsync();
                        if (u != null)
                        {
                            Console.WriteLine($"[users] Found user document. Cameras: {(u.Contains("cameras") ? u["cameras"].AsBsonArray.Count : 0)}, NVRs: {(u.Contains("nvrDvr") ? u["nvrDvr"].AsBsonArray.Count : 0)}");
                        }
                        continue;
                    }

                    var filter = Builders<BsonDocument>.Filter.Or(
                        Builders<BsonDocument>.Filter.Eq("userId", userId),
                        Builders<BsonDocument>.Filter.Eq("ownerId", userId),
                        Builders<BsonDocument>.Filter.Eq("OwnerId", userId)
                    );
                    
                    docs = await col.Find(filter).ToListAsync();
                    if (docs.Count > 0)
                    {
                        Console.WriteLine($"[{colName}] Found {docs.Count} devices.");
                        foreach (var d in docs)
                        {
                            string name = d.Contains("name") ? d["name"].ToString() : (d.Contains("szName") ? d["szName"].ToString() : "Unnamed");
                            string ip = d.Contains("ipAddress") ? d["ipAddress"].ToString() : (d.Contains("szIP") ? d["szIP"].ToString() : "No IP");
                            Console.WriteLine($"  - {name} ({ip}) ID: {d["_id"]}");
                        }
                    }
                }
            }
            else 
            {
                var collections = await database.ListCollectionNames().ToListAsync();
                Console.WriteLine("Available collections:");
                foreach (var col in collections) Console.WriteLine($" - {col}");
                Console.WriteLine("\nUsage:");
                Console.WriteLine("  list-users");
                Console.WriteLine("  find-user <username>");
                Console.WriteLine("  list-devices <userId>");
            }
        } catch (Exception ex) {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
