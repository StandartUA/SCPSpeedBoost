using Exiled.Events.EventArgs.Player;
using MEC;

namespace SCPSpeedBoost
{
    // Event Handler class where all the events that are called are stored
    public static class EventHandlers
    {
        public static void ChangingRole(ChangingRoleEventArgs ev)
        {
            if (!Plugin.plugin.Config.SpeedBoost.TryGetValue(ev.NewRole, out byte speedBoost)) return;
            if (speedBoost <= 0) return;
            Timing.CallDelayed(2f, () => Methods.AddEffect(ev.Player, speedBoost));
        }
    }
}
