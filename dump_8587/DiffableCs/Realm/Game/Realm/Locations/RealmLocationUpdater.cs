namespace Game.Realm.Locations;

public class RealmLocationUpdater : IUpdater
{
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x10
	private readonly RealmModel _realmModel; //Field offset: 0x18
	private readonly RealmLocationView _cellsView; //Field offset: 0x20
	private readonly LocationDescription _locationDescription; //Field offset: 0x28
	private readonly TierViewDescriptions _tierViewDescriptions; //Field offset: 0x30
	private bool _isHovered; //Field offset: 0x38
	private Color _cellColor; //Field offset: 0x3C

	public RealmLocationUpdater(GlobalModel globalModel, RealmModel realmModel, RealmLocationView cellsView, LocationDescription description, TierViewDescriptions tierViewDescriptions, IRegisterDisposable disposable) { }

	public override void Update() { }

}

