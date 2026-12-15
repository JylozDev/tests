namespace Game.Battle.Entities.BattleCharacter.Armed;

public class CharacterArmedModelUpdater : IUpdater
{
	private const float _speed = 8; //Field offset: 0x0
	private readonly BattleCharacterModel _characterModel; //Field offset: 0x10
	private readonly CharacterArmedModel _characterArmedModel; //Field offset: 0x18
	private float _armed; //Field offset: 0x20

	public CharacterArmedModelUpdater(CharacterClientModel client, BattleCharacterModel characterModel) { }

	public override void Update() { }

}

