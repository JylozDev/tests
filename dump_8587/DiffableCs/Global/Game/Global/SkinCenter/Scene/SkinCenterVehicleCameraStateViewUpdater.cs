namespace Game.Global.SkinCenter.Scene;

public class SkinCenterVehicleCameraStateViewUpdater : IUpdater
{
	private readonly SkinCenterSceneView _skinCenterView; //Field offset: 0x10
	private readonly SkinCenterSceneModel _skinCenterSceneModel; //Field offset: 0x18
	private readonly CarSkinViewDescriptions _carSkinViewDescriptions; //Field offset: 0x20
	private readonly HelicopterSkinViewDescriptions _helicopterSkinViewDescriptions; //Field offset: 0x28

	public SkinCenterVehicleCameraStateViewUpdater(SkinCenterSceneView skinCenterView, SkinCenterSceneModel skinCenterSceneModel, CarSkinViewDescriptions carSkinViewDescriptions, HelicopterSkinViewDescriptions helicopterSkinViewDescriptions) { }

	private bool GetCameraType(out SkinCenterVehicleCameraType cameraType) { }

	public override void Update() { }

}

