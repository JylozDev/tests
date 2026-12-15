namespace Game.Realm.Map;

public class RealmSectorNameUiViewUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmSectorNameUiView _view; //Field offset: 0x18
	private readonly SectorsViewDescription _sectorsViewDescription; //Field offset: 0x20
	private readonly LocationNameViewDescriptions _locationNameViewDescriptions; //Field offset: 0x28
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x30
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x38
	private readonly RealmVersion _realmVersion; //Field offset: 0x40

	public RealmSectorNameUiViewUpdater(GlobalModel globalModel, RealmModel realmModel, RealmSectorNameUiView view, SectorsViewDescription sectorsViewDescription, LocationNameViewDescriptions locationNameViewDescriptions, ClanEmblemViewDescriptions clanEmblemViewDescriptions) { }

	public override void Update() { }

}

