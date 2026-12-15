namespace Models.Models.CharacterSpeed;

public class CharacterSpeedModel
{
	private readonly BattleCharacterConfig _battleCharacterConfig; //Field offset: 0x10
	private readonly IWeaponModel _weaponModel; //Field offset: 0x18
	private readonly UsableItemModel _usableItemModel; //Field offset: 0x20
	private readonly ThrowableItemModel _throwableItemModel; //Field offset: 0x28
	private readonly ItemActionProcessModel _itemActionProcessModel; //Field offset: 0x30
	private readonly IPrimitiveModel<CharacterControllerStateDescription> _characterControllerState; //Field offset: 0x38
	private readonly CharacterCargoModel _cargoModel; //Field offset: 0x40
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x48

	public CharacterSpeedModel(BattleCharacterConfig battleCharacterConfig, IWeaponModel weaponModel, UsableItemModel usableItemModel, CharacterCargoModel cargoModel, IBattleCharacterStateModel stateModel, ThrowableItemModel throwableItemModel, ItemActionProcessModel itemActionProcessModel, IPrimitiveModel<CharacterControllerStateDescription> characterControllerState) { }

	public CharacterSpeed Get() { }

}

