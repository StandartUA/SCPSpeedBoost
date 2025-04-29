using CustomPlayerEffects;
using LabApi.Events.Arguments.PlayerEvents;
using MEC;

namespace SCPSpeedBoost
{
	// Event Handler class where all the events that are called are stored
	public class EventHandlers
	{
		public void ChangedRole(PlayerChangedRoleEventArgs ev)
		{
			if (!SCPSpeedBoost.plugin.Config.SpeedBoost.TryGetValue(ev.NewRole.RoleTypeId, out byte speedBoost)) return;
			if (speedBoost <= 0) return;
			Timing.CallDelayed(2f, () =>
			{
				ev.Player.EnableEffect<MovementBoost>(speedBoost);
			});
		}
	}
}
