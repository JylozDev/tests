namespace Game.Battle.EntityModel.BattleCharacter.Reloading;

public class CharacterReloadingProgressModelUpdater : IUpdater
{
	private readonly WeaponReloadModel _weaponReload; //Field offset: 0x10
	private readonly CharacterReloadingModel _reloadingModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private long _endTs; //Field offset: 0x28
	private bool _isPrecast; //Field offset: 0x30

	public CharacterReloadingProgressModelUpdater(WeaponReloadModel weaponReload, CharacterReloadingModel reloadingModel, INow now) { }

	public override void Update() { }

}

