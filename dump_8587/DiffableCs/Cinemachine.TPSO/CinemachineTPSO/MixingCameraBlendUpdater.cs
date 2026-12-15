namespace CinemachineTPSO;

public class MixingCameraBlendUpdater : IUpdater
{
	private readonly MixingCamera _mixingCamera; //Field offset: 0x10
	private readonly CinemachineBlenderSettings _blenderSettings; //Field offset: 0x18
	private readonly CinemachineBlendDefinition _defaultBlend; //Field offset: 0x20
	private readonly Dictionary<CinemachineVirtualCameraBase, Int32> _indexesByCamera; //Field offset: 0x30
	private readonly Dictionary<Int32, String> _namesByIndex; //Field offset: 0x38
	private readonly TimelineList<CameraBlendData> _blendList; //Field offset: 0x40
	private readonly Single[] _weights; //Field offset: 0x48
	private readonly MixingCameraBlendModel _mixingCameraBlendModel; //Field offset: 0x50
	private readonly int _camerasCount; //Field offset: 0x58
	private CinemachineVirtualCameraBase _targetCamera; //Field offset: 0x60

	public MixingCameraBlendUpdater(MixingCamera mixingCamera, MixingCameraBlendModel mixingCameraBlendModel, CinemachineBlenderSettings blenderSettings, CinemachineBlendDefinition defaultBlend) { }

	private void ActivateCamera(CinemachineVirtualCameraBase camera, bool needBlend) { }

	private void EvaluateBlend(float deltaTime) { }

	private void FillWeights() { }

	private void GetWeight(Single[] weights) { }

	public override void Update() { }

}

