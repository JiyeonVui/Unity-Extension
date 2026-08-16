using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiyeonVui.Analytics
{
    /// <summary>
    /// Contract that every analytics backend adapter must implement.
    /// Lets game code log events without knowing which concrete SDK sits behind it.
    /// </summary>
    public interface IAnalyticsBridge
    {
        string Name { get; }

        Task<bool> InitializeAsync();

        void LogEvent(string eventName, IDictionary<string, object> parameters = null);

        void SetUserProperty(string key, string value);

        void SetUserId(string userId);
    }
}
