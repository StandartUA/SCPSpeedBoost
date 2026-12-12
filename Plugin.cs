using System;
using LabApi.Features;
using LabApi.Loader.Features.Plugins;

namespace SCPSpeedBoost
{
	public class SCPSpeedBoost : Plugin<Config>
	{
		public override string Name => "SCP Speed Boost";
		public override string Author => "TtroubleTT & TiBarification";
		public override Version Version => new Version(3, 0, 0);
		public static SCPSpeedBoost plugin { get; private set; }

		public override string Description => "This plugin gives SCPs a speed boost when they spawn in as their respective roles.";

        public override System.Version RequiredApiVersion => new Version(LabApiProperties.CompiledVersion);

		EventHandlers eventHandlers;

		public override void Enable()
		{
			plugin = this;
			eventHandlers = new EventHandlers();
			LabApi.Events.Handlers.PlayerEvents.ChangedRole += eventHandlers.ChangedRole;
		}

		public override void Disable()
		{
			plugin = null;
			LabApi.Events.Handlers.PlayerEvents.ChangedRole -= eventHandlers.ChangedRole;
		}
	}
}
