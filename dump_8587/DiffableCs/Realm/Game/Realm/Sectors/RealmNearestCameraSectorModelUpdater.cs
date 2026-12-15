namespace Game.Realm.Sectors;

public class RealmNearestCameraSectorModelUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly RealmGridView _realmGridView; //Field offset: 0x18
	private readonly Camera _camera; //Field offset: 0x20

	public RealmNearestCameraSectorModelUpdater(RealmModel realmModel, RealmGridView realmGridView, Camera camera) { }

	public override void Update() { }

}

