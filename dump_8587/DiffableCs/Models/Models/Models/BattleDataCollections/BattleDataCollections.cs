namespace Models.Models.BattleDataCollections;

public class BattleDataCollections : IBattleDataCollections
{
	[CompilerGenerated]
	private readonly IDataCollection <Players>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IDataCollection <PlayerCharacters>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly IDataCollection <Entities>k__BackingField; //Field offset: 0x20

	public override IDataCollection Entities
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataCollection PlayerCharacters
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public override IDataCollection Players
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleDataCollections() { }

	[CompilerGenerated]
	public override IDataCollection get_Entities() { }

	[CompilerGenerated]
	public override IDataCollection get_PlayerCharacters() { }

	[CompilerGenerated]
	public override IDataCollection get_Players() { }

}

