namespace Utils.Grass.Scripts;

[ExecuteInEditMode]
public class GrassRenderer : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<InstancesPerPrototype> <>9__30_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <CreateInstancedRenderer>b__30_0(InstancesPerPrototype x) { }

	}

	private static readonly int _grassOnTerrainTexture; //Field offset: 0x0
	public const uint LightLayerGrass = 4; //Field offset: 0x0
	private static readonly int _grassOnTerrainTextureParams2; //Field offset: 0x4
	public static readonly int GrassOnTerrainTextureParams; //Field offset: 0x8
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <VisibleDistanceFactor>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private bool _drawGizmos; //Field offset: 0x24
	[SerializeField]
	private bool _debugLods; //Field offset: 0x25
	[CompilerGenerated]
	private int <GrassCount>k__BackingField; //Field offset: 0x28
	private InstancedRendererBase _instancedRenderer; //Field offset: 0x30
	private PrototypesSettingsViewDescriptions _prototypesSettingsViewDescriptions; //Field offset: 0x38
	private bool _tryUseRendererIndirect; //Field offset: 0x40
	private bool _isLodCrossFadeEnabled; //Field offset: 0x41
	private bool _isShadowsEnabled; //Field offset: 0x42
	private bool _isDebugLodsEnabled; //Field offset: 0x43
	private float _visibleDistanceFactor; //Field offset: 0x44
	private float _distanceForLodCalculations; //Field offset: 0x48
	private bool _isRendered; //Field offset: 0x4C
	private INativeDisposable[] _rendererDisposableDataPerPrototype; //Field offset: 0x50
	private List<PrototypeViewDescription> _prototypes; //Field offset: 0x58
	private GrassData _grassData; //Field offset: 0x60
	private List<OrientedBoundingRect> _dynamicCullingRects; //Field offset: 0x68

	public private int GrassCount
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public float VisibleDistanceFactor
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		 set { } //Length: 6
	}

	private static GrassRenderer() { }

	public GrassRenderer() { }

	public void Clear() { }

	private void CreateInstancedRenderer() { }

	[CompilerGenerated]
	public int get_GrassCount() { }

	[CompilerGenerated]
	public float get_VisibleDistanceFactor() { }

	public Material[] GetMaterials() { }

	public void Initialize(List<PrototypeViewDescription> prototypes, GrassData grassData, PrototypesSettingsViewDescriptions prototypesSettingsViewDescriptions, bool tryUseRendererIndirect, List<OrientedBoundingRect> dynamicCullingRects = null) { }

	private void LateUpdate() { }

	public void ManualUpdate(GrassQualityPreset grassQualityPreset, Light mainLight, bool isShadowsEnabled, float shadowsDistance) { }

	private void OnDrawGizmosSelected() { }

	private bool PrototypeDistancesAreSame() { }

	[ContextMenu("ReInitializeRenderer")]
	public void ReInitializeRenderer() { }

	[CompilerGenerated]
	private void set_GrassCount(int value) { }

	[CompilerGenerated]
	public void set_VisibleDistanceFactor(float value) { }

}

