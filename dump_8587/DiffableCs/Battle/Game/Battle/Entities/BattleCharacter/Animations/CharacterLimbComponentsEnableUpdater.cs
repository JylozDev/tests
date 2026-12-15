namespace Game.Battle.Entities.BattleCharacter.Animations;

public class CharacterLimbComponentsEnableUpdater : IUpdater
{
	private readonly BattleCharacterEntityView _entityView; //Field offset: 0x10
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x18
	private Nullable<Boolean> _areLimbsEnabled; //Field offset: 0x20

	public CharacterLimbComponentsEnableUpdater(BattleCharacterEntityView entityView, BattleCharacterModel serverModel) { }

	private void EnableLimbComponents(bool isLimbIKEnabled) { }

	public override void Update() { }

}

