namespace Game.Global.SkinCenter.UI.ViewUpdaters;

public class SkinCenterNewlyUnlockedSkinsOnNavigationBarUpdater : IUpdater
{
	private readonly UnlockedSkinsPrefsModel _unlockedSkinsPrefsModel; //Field offset: 0x10
	private readonly NewContentIndicatorView _characterWithEmotions; //Field offset: 0x18
	private readonly NewContentIndicatorView _vehicles; //Field offset: 0x20
	private readonly NewContentIndicatorView _weaponSkins; //Field offset: 0x28
	private int _wasCharacters; //Field offset: 0x30
	private int _wasVehicles; //Field offset: 0x34
	private int _wasWeapons; //Field offset: 0x38

	public SkinCenterNewlyUnlockedSkinsOnNavigationBarUpdater(SkinCenterDialogView view, UnlockedSkinsPrefsModel unlockedSkinsPrefsModel) { }

	private void ResolveIndicator(int count, ref int wasCount, NewContentIndicatorView indicator) { }

	public override void Update() { }

}

