namespace Game.Realm.ConquestSector.Updater;

public class ClanProtectorViewUpdater : IUpdater
{
	private readonly SectorDescription _objectType; //Field offset: 0x10
	private readonly ClanInfoProtectorView _protectorView; //Field offset: 0x18
	private readonly IRealmInfoSourceModel _realmInfoSourceModel; //Field offset: 0x20
	private readonly RealmInfoModel _realmInfoModel; //Field offset: 0x28
	private readonly ClanEmblemViewDescriptions _clanEmblemViewDescriptions; //Field offset: 0x30
	private bool _isInitialized; //Field offset: 0x38

	public ClanProtectorViewUpdater(SectorDescription objectType, ClanInfoProtectorView protectorView, IRealmInfoSourceModel realmInfoSourceModel, RealmInfoModel realmInfoModel, ClanEmblemViewDescriptions clanEmblemViewDescriptions) { }

	public override void Update() { }

	private void UpdateProtectorView() { }

}

