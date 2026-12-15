namespace Game.Global.CustomizeScene;

public interface ICameraBrainSceneViewAdapter
{

	public CinemachineBrain Brain
	{
		 get { } //Length: 0
	}

	public void ApplyTransparencyHorizonLevel(float level) { }

	public CinemachineBrain get_Brain() { }

	public float GetTransparencyHorizonLevel(TCameraType cameraType) { }

	public void SetCameraTypeState(TCameraType cameraType) { }

}

