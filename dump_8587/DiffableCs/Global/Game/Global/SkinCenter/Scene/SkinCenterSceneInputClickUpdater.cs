namespace Game.Global.SkinCenter.Scene;

public class SkinCenterSceneInputClickUpdater : IUpdater
{
	private const float _maxDistance = 100; //Field offset: 0x0
	private const string _customizeLayerName = "Customize"; //Field offset: 0x0
	private readonly SkinCenterSceneView _sceneView; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterDialogModel; //Field offset: 0x18
	private readonly SceneRotationInputModel _swipeCharacterModel; //Field offset: 0x20
	private readonly GlobalUISoundModel _uiSoundModel; //Field offset: 0x28
	private readonly int _layerMask; //Field offset: 0x30

	public SkinCenterSceneInputClickUpdater(SkinCenterSceneView sceneView, SkinCenterSceneModel skinCenterDialogModel, GlobalUISoundModel uiSoundModel) { }

	public override void Update() { }

}

