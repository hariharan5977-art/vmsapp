using System;
using System.Threading.Tasks;
using DevSdkByCS;

namespace TvtBridge.Services
{
    public interface ITvtConfigService
    {
        Task<T> GetConfigAsync<T>(int userId, int channel, DD_CONFIG_ITEM_ID command) where T : struct;
        Task SetConfigAsync<T>(int userId, int channel, DD_CONFIG_ITEM_ID command, T config) where T : struct;
    }
}
