namespace Models.References.ClanBattle;

[BinarySerializable]
public class ClanBattleCompetitorsTeamsSizeDescription : EnumItem
{
	[CompilerGenerated]
	private readonly int <AttackersTeamCapacity>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly int <DefendersTeamCapacity>k__BackingField; //Field offset: 0x24

	public int AttackersTeamCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public int DefendersTeamCapacity
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public ClanBattleCompetitorsTeamsSizeDescription(string id, int index, int attackersTeamCapacity, int defendersTeamCapacity) { }

	[CompilerGenerated]
	public int get_AttackersTeamCapacity() { }

	[CompilerGenerated]
	public int get_DefendersTeamCapacity() { }

}

