using System.Collections.Generic;
using System.Threading.Tasks;
using AppsFlyerSDK;

namespace JiyeonVui.Analytics.AppsFlyer
{
    public class AppsFlyerBridge : IAnalyticsBridge
    {
        private readonly string _devKey;
        private readonly string _appId;
        private readonly bool _isDebug;

        public string Name => "AppsFlyer";

        public AppsFlyerBridge(string devKey, string appId = null, bool isDebug = false)
        {
            _devKey = devKey;
            _appId = appId;
            _isDebug = isDebug;
        }

        public Task<bool> InitializeAsync()
        {
            AppsFlyer.setIsDebug(_isDebug);
            AppsFlyer.initSDK(_devKey, _appId);
            AppsFlyer.startSDK();
            return Task.FromResult(true);
        }

        public void LogEvent(string eventName, IDictionary<string, object> parameters = null)
        {
            var payload = new Dictionary<string, string>();
            if (parameters != null)
            {
                foreach (var kv in parameters)
                {
                    payload[kv.Key] = kv.Value?.ToString() ?? string.Empty;
                }
            }
            AppsFlyer.sendEvent(eventName, payload);
        }

        public void SetUserProperty(string key, string value) { /* AppsFlyer không có API user-property chung */ }

        public void SetUserId(string userId) => AppsFlyer.setCustomerUserId(userId);
    }
}
