namespace UnityEngine.Rendering.Universal;

public class UniversalRenderingData : ContextItem
{
	public CullingResults cullResults; //Field offset: 0x10
	public bool supportsDynamicBatching; //Field offset: 0x20
	public PerObjectData perObjectData; //Field offset: 0x24
	[CompilerGenerated]
	private RenderingMode <renderingMode>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private LayerMask <prepassLayerMask>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private LayerMask <opaqueLayerMask>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private LayerMask <transparentLayerMask>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private bool <stencilLodCrossFadeEnabled>k__BackingField; //Field offset: 0x38

	public internal LayerMask opaqueLayerMask
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal LayerMask prepassLayerMask
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal RenderingMode renderingMode
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal bool stencilLodCrossFadeEnabled
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public internal LayerMask transparentLayerMask
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		internal set { } //Length: 4
	}

	public UniversalRenderingData() { }

	[CompilerGenerated]
	public LayerMask get_opaqueLayerMask() { }

	[CompilerGenerated]
	public LayerMask get_prepassLayerMask() { }

	[CompilerGenerated]
	public RenderingMode get_renderingMode() { }

	[CompilerGenerated]
	public bool get_stencilLodCrossFadeEnabled() { }

	[CompilerGenerated]
	public LayerMask get_transparentLayerMask() { }

	public virtual void Reset() { }

	[CompilerGenerated]
	internal void set_opaqueLayerMask(LayerMask value) { }

	[CompilerGenerated]
	internal void set_prepassLayerMask(LayerMask value) { }

	[CompilerGenerated]
	internal void set_renderingMode(RenderingMode value) { }

	[CompilerGenerated]
	internal void set_stencilLodCrossFadeEnabled(bool value) { }

	[CompilerGenerated]
	internal void set_transparentLayerMask(LayerMask value) { }

}

