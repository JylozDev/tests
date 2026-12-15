namespace GGame.Global.SkinCenter.Scene;

public class SkinCenterSceneViewAdapter : ICameraBrainSceneViewAdapter<SkinCenterCameraType>
{
	private readonly SkinCenterSceneView _sceneView; //Field offset: 0x10

	public override CinemachineBrain Brain
	{
		 get { } //Length: 27
	}

	public SkinCenterSceneViewAdapter(SkinCenterSceneView sceneView) { }

	public override void ApplyTransparencyHorizonLevel(float level) { }

	public override CinemachineBrain get_Brain() { }

	public override float GetTransparencyHorizonLevel(SkinCenterCameraType cameraType) { }

	public override void SetCameraTypeState(SkinCenterCameraType cameraType) { }

}

