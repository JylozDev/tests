namespace Models.References.WantedPoints;

[BinarySerializable]
public class WantedPointsConfig
{
	[CompilerGenerated]
	private readonly int <MaxPoints>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly int <NpcKillPoints>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, Int32>> <PointsByKilledPlayersRolesLazy>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly int <KilledByCopSalaryReward>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly float <KilledByCopEquipCostPercentReward>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly int <ArrestRobberReward>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly float <ArrestRobberCharacterCostModifier>k__BackingField; //Field offset: 0x2C

	public float ArrestRobberCharacterCostModifier
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int ArrestRobberReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public float KilledByCopEquipCostPercentReward
	{
		[CompilerGenerated]
		 get { } //Length: 6
	}

	public int KilledByCopSalaryReward
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int MaxPoints
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public int NpcKillPoints
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public IReadOnlyDictionary<PlayerRoleDescription, Int32> PointsByKilledPlayersRoles
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, Int32>> PointsByKilledPlayersRolesLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WantedPointsConfig(int maxPoints, int npcKillPoints, Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, Int32>> pointsByKilledPlayersRolesLazy, int killedByCopSalaryReward, float killedByCopEquipCostPercentReward, int arrestRobberReward, float arrestRobberCharacterCostModifier) { }

	[CompilerGenerated]
	public float get_ArrestRobberCharacterCostModifier() { }

	[CompilerGenerated]
	public int get_ArrestRobberReward() { }

	[CompilerGenerated]
	public float get_KilledByCopEquipCostPercentReward() { }

	[CompilerGenerated]
	public int get_KilledByCopSalaryReward() { }

	[CompilerGenerated]
	public int get_MaxPoints() { }

	[CompilerGenerated]
	public int get_NpcKillPoints() { }

	public IReadOnlyDictionary<PlayerRoleDescription, Int32> get_PointsByKilledPlayersRoles() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyDictionary`2<PlayerRoleDescription, Int32>> get_PointsByKilledPlayersRolesLazy() { }

}

