namespace Game.Battle.EntityModel.BattleCharacter;

public class BattleCharacterClientModel : CharacterClientModel
{
	[CompilerGenerated]
	private readonly CharacterReceiveDamageFromPlayerModel <ReceiveDamageFromPlayerModel>k__BackingField; //Field offset: 0x128
	[CompilerGenerated]
	private readonly bool <IsInstantDead>k__BackingField; //Field offset: 0x130

	public bool IsInstantDead
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public CharacterReceiveDamageFromPlayerModel ReceiveDamageFromPlayerModel
	{
		[CompilerGenerated]
		 get { } //Length: 8
	}

	public BattleCharacterClientModel(BattleCharacterModel serverModel) { }

	[CompilerGenerated]
	public bool get_IsInstantDead() { }

	[CompilerGenerated]
	public CharacterReceiveDamageFromPlayerModel get_ReceiveDamageFromPlayerModel() { }

}

