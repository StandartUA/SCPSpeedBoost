using CustomPlayerEffects;
using Exiled.API.Features;

namespace SCPSpeedBoost
{
    public static class Methods
    {
        public static void AddEffect(Player player, byte intensity)
        {
            player.EnableEffect<MovementBoost>();
            player.ChangeEffectIntensity<MovementBoost>(intensity);
        }
    }

}
