namespace Game.Battle.EntityModel.Player.Reload;

public class PlayerReloadingModelUpdater : IUpdater
{
	private readonly WeaponReloadModel _weaponReload; //Field offset: 0x10
	private readonly ReloadParamsModel _reloadParamsModel; //Field offset: 0x18
	private readonly CharacterReloadingModel _reloadingModel; //Field offset: 0x20
	private readonly IBattleCharacterStateModel _stateModel; //Field offset: 0x28

	public PlayerReloadingModelUpdater(WeaponReloadModel weaponReload, ReloadParamsModel reloadParamsModel, CharacterReloadingModel reloadingModel, IBattleCharacterStateModel stateModel) { }

	public override void Update() { }

}

