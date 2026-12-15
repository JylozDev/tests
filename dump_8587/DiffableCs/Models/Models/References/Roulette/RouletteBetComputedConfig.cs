namespace Models.References.Roulette;

public class RouletteBetComputedConfig
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<BattleSettingsDescription, Int32> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal int <.ctor>b__0_0(BattleSettingsDescription item) { }

	}

	[CompilerGenerated]
	private readonly Dictionary<Int32, HashSet`1<RouletteBetDescription>> <BetsByField>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <MaxPlayersPerTable>k__BackingField; //Field offset: 0x18

	public Dictionary<Int32, HashSet`1<RouletteBetDescription>> BetsByField
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int MaxPlayersPerTable
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public RouletteBetComputedConfig(References references) { }

	[CompilerGenerated]
	public Dictionary<Int32, HashSet`1<RouletteBetDescription>> get_BetsByField() { }

	[CompilerGenerated]
	public int get_MaxPlayersPerTable() { }

}

