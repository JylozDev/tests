namespace Game.Realm.Map.Camera;

public class MapSceneHoverInputUpdater : IUpdater
{
	private readonly RealmModel _realmModel; //Field offset: 0x10
	private readonly CameraHoverInputView _cameraInput; //Field offset: 0x18
	private readonly CameraDragInputView _cameraDragInput; //Field offset: 0x20
	private readonly RealmGridView _realmGridView; //Field offset: 0x28
	private readonly Camera _camera; //Field offset: 0x30

	public MapSceneHoverInputUpdater(RealmModel realmModel, CameraHoverInputView cameraInput, CameraDragInputView cameraDragInput, RealmGridView realmGridView, Camera camera) { }

	private RealmSelection GetHoverByHomeMarker() { }

	private RealmSelection GetHoverByLocationMarker() { }

	public override void Update() { }

}

