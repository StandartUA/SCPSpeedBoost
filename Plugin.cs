using System;
using Exiled.API.Features;
using PlayerEv = Exiled.Events.Handlers.Player;

namespace SCPSpeedBoost
{
    public class Plugin : Plugin<Config>
    {
        public override string Name => "SCP Speed Boost";
        public override string Author => "TtroubleTT";
        public override Version Version => new Version(2, 0, 0);
        public static Plugin plugin;

        public override void OnEnabled()
        {
            plugin = this;
            PlayerEv.ChangingRole += EventHandlers.ChangingRole;


            base.OnEnabled();
        }
        public override void OnDisabled()
        {
            plugin = null;
            PlayerEv.ChangingRole -= EventHandlers.ChangingRole;

            base.OnDisabled();
        }
    }
}
