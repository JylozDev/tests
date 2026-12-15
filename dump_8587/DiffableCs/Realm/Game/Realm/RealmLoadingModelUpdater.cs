namespace Game.Realm;

public class RealmLoadingModelUpdater : IUpdater
{
	private readonly LoadingModel _loadingModel; //Field offset: 0x10
	private readonly RegionUserModel _regionUserModel; //Field offset: 0x18
	private bool _initialized; //Field offset: 0x20

	public RealmLoadingModelUpdater(GlobalModel globalModel) { }

	public override void Update() { }

}

