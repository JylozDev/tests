namespace Game.Battle.Entities.Cargo.Views;

public class CargoBreakVfxView : MonoBehaviour
{
	private static readonly int _worldToProjectionProperty; //Field offset: 0x0
	private static readonly int _projectionForwardAndProgressProperty; //Field offset: 0x4
	private static MaterialPropertyBlock _mpb; //Field offset: 0x8
	[SerializeField]
	private AnimationCurve _curve; //Field offset: 0x20
	[SerializeField]
	private MeshRenderer[] _vfxDecalMeshRenderers; //Field offset: 0x28
	[Header("Cycle FX")]
	[SerializeField]
	private ParticleSystem _cycleParticleSystem; //Field offset: 0x30
	[SerializeField]
	private float _emitProgressThreshold; //Field offset: 0x38
	[Header("Projection Root")]
	[SerializeField]
	private Transform _projectionRoot; //Field offset: 0x40
	[Header("Local movement points")]
	[SerializeField]
	private Vector3 _from; //Field offset: 0x48
	[SerializeField]
	private Vector3 _to; //Field offset: 0x54
	[Header("Random offset per cycle")]
	[SerializeField]
	private Vector3 _fromRandom; //Field offset: 0x60
	[SerializeField]
	private Vector3 _toRandom; //Field offset: 0x6C
	private readonly List<Material> _materialInstances; //Field offset: 0x78
	private readonly Dictionary<MeshRenderer, Material[]> _meshRendererToOriginalMaterials; //Field offset: 0x80
	private GameObject _vfxDecal; //Field offset: 0x88
	private bool _isPlaying; //Field offset: 0x90
	private float _cycleProgress; //Field offset: 0x94
	private Vector3 _currentFromLocal; //Field offset: 0x98
	private Vector3 _currentToLocal; //Field offset: 0xA4
	private float _lastCycleProgress; //Field offset: 0xB0
	private bool _particleEmittedThisCycle; //Field offset: 0xB4

	private static CargoBreakVfxView() { }

	public CargoBreakVfxView() { }

	private void ApplyProjectionData(float progress) { }

	private Vector3 GetRandomOffset(Vector3 range) { }

	public void ManualUpdate() { }

	private void MoveObject(float progress) { }

	private void OnDisable() { }

	public void Play(CargoView cargoView) { }

	private void PrepareNewCycle() { }

	public void Stop() { }

	private void StopCycleParticles() { }

}

