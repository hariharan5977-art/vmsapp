using System.Collections.Generic;
using TvtBridge.Models;

namespace TvtBridge.Services
{
    public interface IUserManager
    {
        List<SavedUser> GetAll();
        SavedUser? GetById(string id);
        SavedUser? GetByUsername(string username);
        void Add(SavedUser user);
        void Update(string id, SavedUser user);
        void Remove(string id);
        SavedUser? Authenticate(string username, string password);
    }
}
