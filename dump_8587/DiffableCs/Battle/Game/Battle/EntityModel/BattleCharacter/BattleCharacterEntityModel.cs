namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterEntityModel : EntityModel
{
	private readonly ClientCharacterSlotsModel _slots; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BattleCharacterClientModel <ClientModel>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly BattleCharacterModel <ServerModel>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly BattleCharacterModel <SimulatedModel>k__BackingField; //Field offset: 0x30

	public BattleCharacterSlotModel BattleCharacterSlotModel
	{
		 get { } //Length: 36
	}

	public BattleCharacterClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public long PublicId
	{
		 get { } //Length: 51
	}

	public BattleCharacterModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterModel SimulatedModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BattleCharacterEntityModel(int id, BattleCharacterModel serverModel, BattleCharacterModel simulatedModel, ClientCharacterSlotsModel slots) { }

	public BattleCharacterSlotModel get_BattleCharacterSlotModel() { }

	[CompilerGenerated]
	public BattleCharacterClientModel get_ClientModel() { }

	public long get_PublicId() { }

	[CompilerGenerated]
	public BattleCharacterModel get_ServerModel() { }

	[CompilerGenerated]
	public BattleCharacterModel get_SimulatedModel() { }

}

