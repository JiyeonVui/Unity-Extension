using System.Collections.Generic;
using System.Threading.Tasks;

namespace JiyeonVui.Analytics
{
    /// <summary>
    /// Fans out analytics calls to every registered backend at once, so
    /// gameplay code only ever calls one API regardless of how many
    /// analytics SDKs are active under the hood.
    /// </summary>
    public class MultiAnalyticsManager
    {
        private readonly List<BaseAnalyticsManager> _managers = new();

        public void AddAnalytics(params IAnalyticsBridge[] bridges)
        {
            foreach (var bridge in bridges)
            {
                _managers.Add(new BaseAnalyticsManager(bridge));
            }
        }

        public async Task InitializeAllAsync()
        {
            var tasks = new List<Task>();
            foreach (var manager in _managers)
            {
                tasks.Add(manager.InitializeAsync());
            }
            await Task.WhenAll(tasks);
        }

        public void LogEvent(string eventName, IDictionary<string, object> parameters = null)
        {
            foreach (var manager in _managers)
            {
                manager.LogEvent(eventName, parameters);
            }
        }
    }
}
