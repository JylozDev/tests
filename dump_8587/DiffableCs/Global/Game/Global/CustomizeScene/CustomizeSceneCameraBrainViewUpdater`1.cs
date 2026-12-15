namespace Game.Global.CustomizeScene;

public class CustomizeSceneCameraBrainViewUpdater : IUpdater
{
	private readonly ICameraBrainSceneViewAdapter<TCameraType> _adapter; //Field offset: 0x0
	private readonly Func<TCameraType> _getCameraType; //Field offset: 0x0
	private readonly EqualityComparer<TCameraType> _comparer; //Field offset: 0x0
	private float _startTransparencyHorizonLevel; //Field offset: 0x0
	private float _transparencyHorizonLevel; //Field offset: 0x0
	private TCameraType _wasCameraType; //Field offset: 0x0
	private CinemachineBlend _wasActiveBlend; //Field offset: 0x0
	private double _timeInBlend; //Field offset: 0x0

	public CustomizeSceneCameraBrainViewUpdater`1(ICameraBrainSceneViewAdapter<TCameraType> adapter, Func<TCameraType> getCameraType) { }

	private void SetStartValues() { }

	public override void Update() { }

	private void UpdateViewValues() { }

}

