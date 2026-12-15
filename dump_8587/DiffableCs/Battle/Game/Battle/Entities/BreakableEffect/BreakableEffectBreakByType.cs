namespace Game.Battle.Entities.BreakableEffect;

[Flags]
public enum BreakableEffectBreakByType : int
{
	None = 0,
	Melee = 1,
	Shot = 2,
	Grenade = 4,
}

