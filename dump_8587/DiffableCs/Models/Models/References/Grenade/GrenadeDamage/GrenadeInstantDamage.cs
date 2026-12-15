namespace Models.References.Grenade.GrenadeDamage;

public class GrenadeInstantDamage : IGrenadeInstantDamage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<GrenadeDamageInterval, Single> <>9__15_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float <.ctor>b__15_0(GrenadeDamageInterval interval) { }

	}

	[CompilerGenerated]
	private readonly float <MaxDamageDistance>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxDamage>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly IReadOnlyList<GrenadeDamageInterval> <Intervals>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <IntervalsCount>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <MaxRange>k__BackingField; //Field offset: 0x24

	public IReadOnlyList<GrenadeDamageInterval> Intervals
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int IntervalsCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxDamage
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float MaxDamageDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public override float MaxRange
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public GrenadeInstantDamage(float maxDamageDistance, int maxDamage, IReadOnlyList<GrenadeDamageInterval> intervals) { }

	public override int Calculate(float range) { }

	[CompilerGenerated]
	public IReadOnlyList<GrenadeDamageInterval> get_Intervals() { }

	[CompilerGenerated]
	public int get_IntervalsCount() { }

	[CompilerGenerated]
	public int get_MaxDamage() { }

	[CompilerGenerated]
	public float get_MaxDamageDistance() { }

	[CompilerGenerated]
	public override float get_MaxRange() { }

}

