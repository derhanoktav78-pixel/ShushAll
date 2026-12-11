using System.Collections.Generic;
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace ShushAll
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    public class Plugin : BaseUnityPlugin
    {
        public const string PluginGuid = "com.yourname.gorillatag.shushall";
        public const string PluginName = "ShushAll";
        public const string PluginVersion = "1.0.0";

        private ConfigEntry<bool> _enabled;
        private ConfigEntry<float> _checkInterval;

        private readonly HashSet<RigContainer> _mutedByUs = new HashSet<RigContainer>();
        private float _timer;

        private void Awake()
        {
            _enabled = Config.Bind("General", "Enabled", true,
                "Mute everyone in the lobby (only for you).");
            _checkInterval = Config.Bind("General", "CheckInterval", 0.25f,
                "Seconds between checks for newly joined players.");

            Logger.LogInfo($"{PluginName} {PluginVersion} loaded :3");
        }

        private void Update()
        {
            _timer += Time.deltaTime;
            if (_timer < _checkInterval.Value) return;
            _timer = 0f;

            if (!VRRigCache.isInitialized) return;

            if (_enabled.Value) MuteEveryone();
            else UnmuteOurs();
        }

        private void MuteEveryone()
        {
            foreach (RigContainer rc in VRRigCache.ActiveRigContainers)
            {
                if (rc == null) continue;

                NetPlayer player = rc.Creator;
                if (player == null || player.IsLocal) continue;

                if (rc.IsMuted) continue; 

                rc.SetMuted(RigContainer.MuteReason.Manual, true);
                _mutedByUs.Add(rc);
            }

            _mutedByUs.RemoveWhere(rc => rc == null || rc.Creator == null);
        }

        private void UnmuteOurs()
        {
            if (_mutedByUs.Count == 0) return;
            foreach (RigContainer rc in _mutedByUs)
            {
                if (rc != null) rc.SetMuted(RigContainer.MuteReason.Manual, false);
            }
            _mutedByUs.Clear();
        }

        private void OnDestroy()
        {
            UnmuteOurs();
        }
    }
}
