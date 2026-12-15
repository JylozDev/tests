namespace Game.Battle.Entities.BattleCharacter.Weapon;

public class SelectedWeaponVisibilityUpdater : IUpdater
{
	private readonly CharacterWeaponView _weaponView; //Field offset: 0x10
	private readonly BattleCharacterModel _serverModel; //Field offset: 0x18
	private readonly AnimationStateAssistant _animationStateAssistant; //Field offset: 0x20

	public SelectedWeaponVisibilityUpdater(CharacterWeaponView weaponView, BattleCharacterModel serverModel, AnimationStateAssistant animationStateAssistant) { }

	public override void Update() { }

}

