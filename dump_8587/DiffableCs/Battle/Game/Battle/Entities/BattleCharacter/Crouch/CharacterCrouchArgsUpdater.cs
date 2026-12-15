namespace Game.Battle.Entities.BattleCharacter.Crouch;

public class CharacterCrouchArgsUpdater : IUpdater
{
	private readonly BlendArgs _blendArgs; //Field offset: 0x10
	private readonly CharacterCrouchModel _characterCrouchModel; //Field offset: 0x18

	public CharacterCrouchArgsUpdater(BlendArgs blendArgs, CharacterCrouchModel characterCrouchModel) { }

	public override void Update() { }

}

