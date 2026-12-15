namespace Game.Realm.Map.Camera;

public class MapSceneSelectionInputUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly CameraClickInputView _clickInputView; //Field offset: 0x18
	private readonly RealmGridView _realmGridView; //Field offset: 0x20
	private readonly Camera _camera; //Field offset: 0x28

	public MapSceneSelectionInputUpdater(RealmModel realmModel, CameraClickInputView clickInputView, RealmGridView realmGridView, Camera camera) { }

	public override void Update() { }

}

