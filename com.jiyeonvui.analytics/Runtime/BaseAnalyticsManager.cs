using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace JiyeonVui.Analytics
{
    /// <summary>
    /// Wraps a single IAnalyticsBridge, tracking init state and swallowing
    /// backend errors so one broken SDK can't crash the game.
    /// </summary>
    public class BaseAnalyticsManager
    {
        private readonly IAnalyticsBridge _bridge;
        private bool _isReady;

        public BaseAnalyticsManager(IAnalyticsBridge bridge)
        {
            _bridge = bridge ?? throw new ArgumentNullException(nameof(bridge));
        }

        public async Task InitializeAsync()
        {
            try
            {
                _isReady = await _bridge.InitializeAsync();
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Analytics] {_bridge.Name} failed to initialize: {e.Message}");
                _isReady = false;
            }
        }

        public void LogEvent(string eventName, IDictionary<string, object> parameters = null)
        {
            if (!_isReady) return;
            try
            {
                _bridge.LogEvent(eventName, parameters);
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[Analytics] {_bridge.Name} failed to log '{eventName}': {e.Message}");
            }
        }
    }
}
