namespace IK;

public class AnimationPlayQueue
{
	private const int IkSteps = 5; //Field offset: 0x0
	private const int BufferSize = 4; //Field offset: 0x0
	private const int MaxAnimatedItemsCount = 16; //Field offset: 0x0
	private const int TotalBufferSize = 64; //Field offset: 0x0
	private const float _eps = 0,001; //Field offset: 0x0
	private readonly ITransformSource _transformSource; //Field offset: 0x10
	private readonly TransformBuffer[] _transformationBuffers; //Field offset: 0x18
	private readonly CinemachineOffsetBuffer[] _cinemachineOffsetBuffers; //Field offset: 0x20
	private readonly CameraFovBuffer[] _fovBuffers; //Field offset: 0x28
	private readonly Dictionary<Int32, Int32> _transformBuffersIndexesByHash; //Field offset: 0x30
	private readonly Dictionary<Int32, Int32> _fovBuffersIndexesByHash; //Field offset: 0x38
	private readonly Dictionary<Int32, Int32> _offsetBuffersIndexesByHash; //Field offset: 0x40
	private readonly Dictionary<Int32, Transform> _inUse; //Field offset: 0x48
	private readonly Dictionary<Int32, CinemachineVirtualCamera> _camerasInUse; //Field offset: 0x50
	private readonly Dictionary<Int32, CinemachineCameraOffset> _cameraOffsetsInUse; //Field offset: 0x58
	private AnimationIKClip _currentClip; //Field offset: 0x60
	private AnimationIKClip _nextClip; //Field offset: 0x68
	private float _currentTime; //Field offset: 0x70
	private float _nextTime; //Field offset: 0x74
	private float _blend; //Field offset: 0x78
	private int _bufferFrom; //Field offset: 0x7C
	private int _bufferTo; //Field offset: 0x80
	private int _bufferFallback; //Field offset: 0x84
	private int _bufferBlendResult; //Field offset: 0x88
	private int _inUseTransformCount; //Field offset: 0x8C
	private int _inUseCameraFovCount; //Field offset: 0x90
	private int _inUseCinemachineOffsetCount; //Field offset: 0x94

	public bool IsEmpty
	{
		 get { } //Length: 80
	}

	public AnimationPlayQueue(ITransformSource transformSource) { }

	private void ApplyTransformationsFrom(int bufferIndex) { }

	private void BlendCamera(int transformHash) { }

	private void BlendCameraOffset(int transformHash) { }

	private void BlendTransform(int transformHash, Transform transform) { }

	private void BlendTransformationsAndStashInto(int source1, int source2, int blendInto, int fallback) { }

	public void Clear() { }

	private void ClearBuffers() { }

	public void Enqueue(AnimationIKClip clip) { }

	public void Enqueue(AnimationIKClip clip, float timeOffset) { }

	public void Evaluate(VisibleDistance distance = 2147483647) { }

	public bool get_IsEmpty() { }

	private bool GetInterval(float normalizedTime, IReadOnlyList<AnimationPropertyKey> keys, out int from, out int to, out float t) { }

	private void KeepOriginalPositionAndRotation(int boneHash) { }

	private void ModifyCamera(CameraFovAnimationProperty property, float nt, int boneHash) { }

	private void ModifyCameraPosition(CameraPositionAnimationProperty property, float nt, int boneHash) { }

	private void ModifyOrientation(RotationAnimationProperty property, float nt, int boneHash) { }

	private void ModifyPosition(PositionAnimationProperty property, float nt, int boneHash) { }

	internal void ProcessCameraFov(CameraFovAnimationProperty property, float nt) { }

	internal void ProcessCameraPosition(CameraPositionAnimationProperty property, float nt) { }

	internal void ProcessIK(IKAnimationProperty property) { }

	internal void ProcessKeepPosition(int transformHash) { }

	internal void ProcessPosition(PositionAnimationProperty property, float nt) { }

	private void ProcessProperties(AnimationIKClip clip, float time, VisibleDistance distance, int from, int to) { }

	internal void ProcessRotation(RotationAnimationProperty property, float nt) { }

	private void ReplaceCurrentWithNext() { }

	private float SmoothTime(float time) { }

	public void Update(float dt) { }

	private void UpdateBlend(float dt) { }

	internal void UpdateCameraOffsetResourceInUse(int transformHash) { }

	internal void UpdateCameraResourceInUse(int transformHash) { }

	private void UpdateCurrent(float dt) { }

	internal void UpdateIKResourcesInUse(int targetHash, int edgeHash, int midHash, int rootHash) { }

	private void UpdateInUse(VisibleDistance distance, int bufferIndex) { }

	private void UpdateInUse(AnimationIKClip clip, VisibleDistance distance) { }

	private void UpdateNext(float dt) { }

	internal void UpdateTransformResourceInUse(int transformHash) { }

	private static bool ValidateDistance(VisibleDistance distance, AnimationProperty property) { }

}

