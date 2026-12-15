namespace Game.Global.Reputation.Updaters;

public class ReputationSceneViewAdapter : ICameraBrainSceneViewAdapter<ReputationCameraType>
{
	private readonly ReputationSceneView _sceneView; //Field offset: 0x10

	public override CinemachineBrain Brain
	{
		 get { } //Length: 27
	}

	public ReputationSceneViewAdapter(ReputationSceneView sceneView) { }

	public override void ApplyTransparencyHorizonLevel(float level) { }

	public override CinemachineBrain get_Brain() { }

	public override float GetTransparencyHorizonLevel(ReputationCameraType cameraType) { }

	public override void SetCameraTypeState(ReputationCameraType cameraType) { }

}

