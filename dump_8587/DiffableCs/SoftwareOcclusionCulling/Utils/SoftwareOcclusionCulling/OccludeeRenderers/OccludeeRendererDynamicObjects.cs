namespace Utils.SoftwareOcclusionCulling.OccludeeRenderers;

public class OccludeeRendererDynamicObjects : OccludeeRendererBase
{
	[CompilerGenerated]
	private static OccludeeRendererDynamicObjects <Instance>k__BackingField; //Field offset: 0x0
	private readonly HashSet<SoftwareOcclusionDynamicOccludee> _registeredOccludees; //Field offset: 0x40
	private readonly Dictionary<SoftwareOcclusionDynamicOccludee, Boolean> _pendingRegistrationStates; //Field offset: 0x48
	private readonly List<SoftwareOcclusionDynamicOccludee> _activeOccludees; //Field offset: 0x50
	private readonly Dictionary<SoftwareOcclusionDynamicOccludee, Int32> _activeOccludeeIds; //Field offset: 0x58
	private readonly List<Int32> _occludeesWithChangedRendererState; //Field offset: 0x60
	private readonly List<Transform> _activeOccludeeTransforms; //Field offset: 0x68
	private readonly List<Matrix4x4> _activeOccludeeLocalToWorldMatrices; //Field offset: 0x70
	private readonly List<Boolean> _shadowOccludeesDirty; //Field offset: 0x78
	private readonly List<Boolean> _rendererStateChanged; //Field offset: 0x80
	private NativeList<OcclusionObject> _dynamicOccludees; //Field offset: 0x88
	private NativeList<OccludeeScreenSizeCullingMode> _dynamicOccludeesScreenSizeCullingMode; //Field offset: 0x90
	private NativeList<Boolean> _renderersVisible; //Field offset: 0x98
	private NativeList<Boolean> _renderersShadowsVisible; //Field offset: 0xA0
	private NativeList<OcclusionObject> _shadowOccludees; //Field offset: 0xA8
	private NativeList<Bounds> _shadowOccludeesBounds; //Field offset: 0xB0
	private float3 _previousShadowLightForward; //Field offset: 0xB8
	private bool _shadowLightDirectionInitialized; //Field offset: 0xC4

	public private static OccludeeRendererDynamicObjects Instance
	{
		[CompilerGenerated]
		 get { } //Length: 54
		[CompilerGenerated]
		private set { } //Length: 81
	}

	public NativeArray<Boolean> RenderersShadowsVisible
	{
		 get { } //Length: 90
	}

	public NativeArray<OcclusionObject> ShadowOccludees
	{
		 get { } //Length: 90
	}

	public NativeArray<Bounds> ShadowOccludeesBounds
	{
		 get { } //Length: 90
	}

	public OccludeeRendererDynamicObjects() { }

	private void AddActiveOccludee(SoftwareOcclusionDynamicOccludee occludee) { }

	private void ApplyPendingRegistrationChanges() { }

	public void ApplyRendererStateChanges() { }

	public virtual void ChangeRenderersVisibility() { }

	public void ChangeShadowsVisibility(NativeList<Int32> renderersToEnableShadows, NativeList<Int32> renderersToDisableShadows) { }

	private void ChangeShadowVisibility(NativeList<Int32> occludeeIds, bool isVisible) { }

	private void ChangeVisibility(NativeList<Int32> occludeeIds, bool isVisible) { }

	public virtual void Dispose(JobHandle jobHandle) { }

	private void EnsureCapacity(int requiredCapacity) { }

	[CompilerGenerated]
	public static OccludeeRendererDynamicObjects get_Instance() { }

	public NativeArray<Boolean> get_RenderersShadowsVisible() { }

	public NativeArray<OcclusionObject> get_ShadowOccludees() { }

	public NativeArray<Bounds> get_ShadowOccludeesBounds() { }

	protected virtual NativeArray<OcclusionObject> GetOccludees() { }

	protected virtual NativeArray<OccludeeScreenSizeCullingMode> GetOccludeesScreenSizeCullingMode() { }

	protected virtual NativeArray<Boolean> GetRenderersVisible() { }

	private void MarkRendererStateChanged(int index) { }

	public virtual void RecalculateBoundsAndOBBsIfObjectsMoved() { }

	public void Register(SoftwareOcclusionDynamicOccludee occludee) { }

	private void RemapChangedRendererStateIndex(int removedIndex, int lastIndex) { }

	private void RemoveActiveOccludee(SoftwareOcclusionDynamicOccludee occludee) { }

	[CompilerGenerated]
	private static void set_Instance(OccludeeRendererDynamicObjects value) { }

	public void Unregister(SoftwareOcclusionDynamicOccludee occludee) { }

	public void UpdateShadowOccludees(float3 lightForward) { }

}

