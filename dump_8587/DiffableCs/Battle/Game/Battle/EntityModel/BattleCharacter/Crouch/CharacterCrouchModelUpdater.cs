namespace Game.Battle.EntityModel.BattleCharacter.Crouch;

public class CharacterCrouchModelUpdater : IUpdater
{
	private readonly CharacterCrouchModel _crouch; //Field offset: 0x10
	private readonly BattleCharacterModel _character; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20

	public CharacterCrouchModelUpdater(CharacterCrouchModel crouch, BattleCharacterModel character, INow now) { }

	public override void Update() { }

}

