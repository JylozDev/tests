namespace Game.Battle.EntityModel.BattleCharacter.HeadManualControl;

public class CharacterHeadManualControlRulesModel
{
	[CompilerGenerated]
	private readonly ICharacterHeadManualControlRule <NeckControlRule>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ICharacterHeadManualControlRule <HeadControlRule>k__BackingField; //Field offset: 0x18

	public ICharacterHeadManualControlRule HeadControlRule
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ICharacterHeadManualControlRule NeckControlRule
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CharacterHeadManualControlRulesModel(ICharacterHeadManualControlRule neckControlRule, ICharacterHeadManualControlRule headControlRule) { }

	[CompilerGenerated]
	public ICharacterHeadManualControlRule get_HeadControlRule() { }

	[CompilerGenerated]
	public ICharacterHeadManualControlRule get_NeckControlRule() { }

}

