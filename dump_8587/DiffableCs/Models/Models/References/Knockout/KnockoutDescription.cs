namespace Models.References.Knockout;

public static class KnockoutDescription
{
	public const long Duration = 60000; //Field offset: 0x0
	public const int MaxHealth = 150; //Field offset: 0x0
	public const long ReviveDuration = 7000; //Field offset: 0x0
	public const int ReviveHealth = 50; //Field offset: 0x0
	public const long DelayAfterReviveDuration = 1400; //Field offset: 0x0
	public const long ImmobileDurationAfterEnteringKnockout = 1400; //Field offset: 0x0
	public const long MobileKnockoutDuration = 58600; //Field offset: 0x0
	public static readonly HashSet<ValueTuple`2<PlayerRoleDescription, PlayerRoleDescription>> RevivalRole; //Field offset: 0x0

	private static KnockoutDescription() { }

}

