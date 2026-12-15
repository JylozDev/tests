namespace Models.References.Weapon;

public class WeaponDamage : IWeaponDamage
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<WeaponDamageInterval, Single> <>9__4_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal float <.ctor>b__4_0(WeaponDamageInterval interval) { }

	}

	[CompilerGenerated]
	private readonly IReadOnlyList<WeaponDamageInterval> <Intervals>k__BackingField; //Field offset: 0x10
	private readonly int _count; //Field offset: 0x18
	[CompilerGenerated]
	private readonly float <MaxDamageDistance>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	private readonly int <MaxDamage>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <MaxRange>k__BackingField; //Field offset: 0x24

	public override IReadOnlyList<WeaponDamageInterval> Intervals
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override int MaxDamage
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public override float MaxDamageDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public override float MaxRange
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public WeaponDamage(float maxDamageDistance, int maxDamage, IReadOnlyList<WeaponDamageInterval> intervals) { }

	public override int Calculate(float range) { }

	[CompilerGenerated]
	public override IReadOnlyList<WeaponDamageInterval> get_Intervals() { }

	[CompilerGenerated]
	public override int get_MaxDamage() { }

	[CompilerGenerated]
	public override float get_MaxDamageDistance() { }

	[CompilerGenerated]
	public override float get_MaxRange() { }

}

