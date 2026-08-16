using System.Collections.Generic;
using System.Threading.Tasks;
using Firebase;
using Firebase.Analytics;

namespace JiyeonVui.Analytics.Firebase
{
    public class FirebaseAnalyticsBridge : IAnalyticsBridge
    {
        public string Name => "Firebase";

        public async Task<bool> InitializeAsync()
        {
            var status = await FirebaseApp.CheckAndFixDependenciesAsync();
            if (status != DependencyStatus.Available) return false;

            FirebaseAnalytics.SetAnalyticsCollectionEnabled(true);
            return true;
        }

        public void LogEvent(string eventName, IDictionary<string, object> parameters = null)
        {
            if (parameters == null || parameters.Count == 0)
            {
                FirebaseAnalytics.LogEvent(eventName);
                return;
            }

            var list = new List<Parameter>();
            foreach (var kv in parameters)
            {
                list.Add(ToParameter(kv.Key, kv.Value));
            }
            FirebaseAnalytics.LogEvent(eventName, list.ToArray());
        }

        public void SetUserProperty(string key, string value) => FirebaseAnalytics.SetUserProperty(key, value);

        public void SetUserId(string userId) => FirebaseAnalytics.SetUserId(userId);

        private static Parameter ToParameter(string key, object value) => value switch
        {
            int i => new Parameter(key, i),
            long l => new Parameter(key, l),
            float f => new Parameter(key, f),
            double d => new Parameter(key, d),
            _ => new Parameter(key, value?.ToString() ?? string.Empty)
        };
    }
}
