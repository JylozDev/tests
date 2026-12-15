namespace Game.Battle.EntityModel.BattleCharacter.Reloading;

public class CharacterReloadingModelUpdater : IUpdater
{
	private readonly WeaponReloadModel _weaponReload; //Field offset: 0x10
	private readonly CharacterReloadingModel _reloadingModel; //Field offset: 0x18
	private readonly IWeaponModel _weaponModel; //Field offset: 0x20
	private readonly IPrimitiveModel<Boolean> _isBackgroundReload; //Field offset: 0x28
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x30

	public CharacterReloadingModelUpdater(WeaponReloadModel weaponReload, CharacterReloadingModel reloadingModel, IWeaponModel weaponModel, IPrimitiveModel<Boolean> isBackgroundReload, IBattleCharacterStateModel stateModel) { }

	public override void Update() { }

}

