namespace UnityEngine;

public struct RenderParams
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <layer>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private uint <renderingLayerMask>k__BackingField; //Field offset: 0x4
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <rendererPriority>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private EntityId <entityId>k__BackingField; //Field offset: 0xC
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Bounds <worldBounds>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Camera <camera>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private MotionVectorGenerationMode <motionVectorMode>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ReflectionProbeUsage <reflectionProbeUsage>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private Material <material>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private MaterialPropertyBlock <matProps>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ShadowCastingMode <shadowCastingMode>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <receiveShadows>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private LightProbeUsage <lightProbeUsage>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private LightProbeProxyVolume <lightProbeProxyVolume>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private bool <overrideSceneCullingMask>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private ulong <sceneCullingMask>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private int <forceMeshLod>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private float <meshLodSelectionBias>k__BackingField; //Field offset: 0x74

	public Camera camera
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public EntityId entityId
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int forceMeshLod
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int layer
	{
		[CompilerGenerated]
		 set { } //Length: 3
	}

	public LightProbeProxyVolume lightProbeProxyVolume
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public LightProbeUsage lightProbeUsage
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Material material
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MaterialPropertyBlock matProps
	{
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public float meshLodSelectionBias
	{
		[CompilerGenerated]
		 set { } //Length: 6
	}

	public MotionVectorGenerationMode motionVectorMode
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool overrideSceneCullingMask
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool receiveShadows
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ReflectionProbeUsage reflectionProbeUsage
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public int rendererPriority
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public uint renderingLayerMask
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public ulong sceneCullingMask
	{
		[CompilerGenerated]
		 set { } //Length: 5
	}

	public ShadowCastingMode shadowCastingMode
	{
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public Bounds worldBounds
	{
		[CompilerGenerated]
		 set { } //Length: 18
	}

	public RenderParams(Material mat) { }

	[CompilerGenerated]
	[IsReadOnly]
	public Material get_material() { }

	[CompilerGenerated]
	public void set_camera(Camera value) { }

	[CompilerGenerated]
	public void set_entityId(EntityId value) { }

	[CompilerGenerated]
	public void set_forceMeshLod(int value) { }

	[CompilerGenerated]
	public void set_layer(int value) { }

	[CompilerGenerated]
	public void set_lightProbeProxyVolume(LightProbeProxyVolume value) { }

	[CompilerGenerated]
	public void set_lightProbeUsage(LightProbeUsage value) { }

	[CompilerGenerated]
	public void set_material(Material value) { }

	[CompilerGenerated]
	public void set_matProps(MaterialPropertyBlock value) { }

	[CompilerGenerated]
	public void set_meshLodSelectionBias(float value) { }

	[CompilerGenerated]
	public void set_motionVectorMode(MotionVectorGenerationMode value) { }

	[CompilerGenerated]
	public void set_overrideSceneCullingMask(bool value) { }

	[CompilerGenerated]
	public void set_receiveShadows(bool value) { }

	[CompilerGenerated]
	public void set_reflectionProbeUsage(ReflectionProbeUsage value) { }

	[CompilerGenerated]
	public void set_rendererPriority(int value) { }

	[CompilerGenerated]
	public void set_renderingLayerMask(uint value) { }

	[CompilerGenerated]
	public void set_sceneCullingMask(ulong value) { }

	[CompilerGenerated]
	public void set_shadowCastingMode(ShadowCastingMode value) { }

	[CompilerGenerated]
	public void set_worldBounds(Bounds value) { }

}

