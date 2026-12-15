namespace Game.Battle.Ui.Aim;

public class AmmoBarVisibilityViewUpdater : IUpdater
{
	private readonly CharacterReloadingModel _reloadingModel; //Field offset: 0x10
	private readonly CharacterArmedModel _characterArmedModel; //Field offset: 0x18
	private readonly INow _now; //Field offset: 0x20
	private readonly AmmoBarView _view; //Field offset: 0x28
	private readonly WeaponViewDescriptions _weaponViewDescriptions; //Field offset: 0x30
	private float _alpha; //Field offset: 0x38
	private long _tsToEndReload; //Field offset: 0x40

	public AmmoBarVisibilityViewUpdater(CharacterReloadingModel reloadingModel, CharacterArmedModel characterArmedModel, INow now, AmmoBarView view, WeaponViewDescriptions weaponViewDescriptions) { }

	private void SetAlpha(float alpha) { }

	public override void Update() { }

}

