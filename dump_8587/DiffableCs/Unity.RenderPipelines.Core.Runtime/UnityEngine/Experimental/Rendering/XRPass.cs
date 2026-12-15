namespace UnityEngine.Experimental.Rendering;

public class XRPass
{
	private readonly List<XRView> m_Views; //Field offset: 0x10
	private readonly XROcclusionMesh m_OcclusionMesh; //Field offset: 0x18
	private readonly XRVisibleMesh m_VisibleMesh; //Field offset: 0x20
	[CompilerGenerated]
	private bool <copyDepth>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <hasMotionVectorPass>k__BackingField; //Field offset: 0x29
	[CompilerGenerated]
	private bool <spaceWarpRightHandedNDC>k__BackingField; //Field offset: 0x2A
	[CompilerGenerated]
	private bool <isLastCameraPass>k__BackingField; //Field offset: 0x2B
	[CompilerGenerated]
	private int <multipassId>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	private int <cullingPassId>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private int <renderTargetScaledWidth>k__BackingField; //Field offset: 0x34
	[CompilerGenerated]
	private int <renderTargetScaledHeight>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private RenderTargetIdentifier <renderTarget>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private RenderTextureDescriptor <renderTargetDesc>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private RenderTargetIdentifier <motionVectorRenderTarget>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	private RenderTextureDescriptor <motionVectorRenderTargetDesc>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	private ScriptableCullingParameters <cullingParams>k__BackingField; //Field offset: 0x100
	[CompilerGenerated]
	private IntPtr <foveatedRenderingInfo>k__BackingField; //Field offset: 0x738
	[CompilerGenerated]
	private float <occlusionMeshScale>k__BackingField; //Field offset: 0x740

	public private bool copyDepth
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private ScriptableCullingParameters cullingParams
	{
		[CompilerGenerated]
		 get { } //Length: 36
		[CompilerGenerated]
		private set { } //Length: 27
	}

	public private int cullingPassId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool enabled
	{
		 get { } //Length: 64
	}

	public private IntPtr foveatedRenderingInfo
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 8
	}

	public private bool hasMotionVectorPass
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool hasValidOcclusionMesh
	{
		 get { } //Length: 205
	}

	public bool hasValidVisibleMesh
	{
		 get { } //Length: 349
	}

	public ColorGamut hdrDisplayOutputColorGamut
	{
		 get { } //Length: 161
	}

	public HDRDisplayInformation hdrDisplayOutputInformation
	{
		 get { } //Length: 623
	}

	public bool isFirstCameraPass
	{
		 get { } //Length: 8
	}

	public bool isHDRDisplayOutputActive
	{
		 get { } //Length: 161
	}

	public private bool isLastCameraPass
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private RenderTargetIdentifier motionVectorRenderTarget
	{
		[CompilerGenerated]
		 get { } //Length: 38
		[CompilerGenerated]
		private set { } //Length: 35
	}

	public private RenderTextureDescriptor motionVectorRenderTargetDesc
	{
		[CompilerGenerated]
		 get { } //Length: 45
		[CompilerGenerated]
		private set { } //Length: 42
	}

	public private int multipassId
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private float occlusionMeshScale
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private RenderTargetIdentifier renderTarget
	{
		[CompilerGenerated]
		 get { } //Length: 29
		[CompilerGenerated]
		private set { } //Length: 26
	}

	public private RenderTextureDescriptor renderTargetDesc
	{
		[CompilerGenerated]
		 get { } //Length: 39
		[CompilerGenerated]
		private set { } //Length: 36
	}

	public private int renderTargetScaledHeight
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private int renderTargetScaledWidth
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool singlePassEnabled
	{
		 get { } //Length: 64
	}

	public private bool spaceWarpRightHandedNDC
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public bool supportsFoveatedRendering
	{
		 get { } //Length: 200
	}

	public int viewCount
	{
		 get { } //Length: 60
	}

	public XRPass() { }

	internal void AddView(XRView xrView) { }

	public Vector4 ApplyXRViewCenterOffset(Vector2 center) { }

	internal void AssignCullingParams(int cullingPassId, ScriptableCullingParameters cullingParams) { }

	internal void AssignView(int viewId, XRView xrView) { }

	public static XRPass CreateDefault(XRPassCreateInfo createInfo) { }

	[CompilerGenerated]
	public bool get_copyDepth() { }

	[CompilerGenerated]
	public ScriptableCullingParameters get_cullingParams() { }

	[CompilerGenerated]
	public int get_cullingPassId() { }

	public bool get_enabled() { }

	[CompilerGenerated]
	public IntPtr get_foveatedRenderingInfo() { }

	[CompilerGenerated]
	public bool get_hasMotionVectorPass() { }

	public bool get_hasValidOcclusionMesh() { }

	public bool get_hasValidVisibleMesh() { }

	public ColorGamut get_hdrDisplayOutputColorGamut() { }

	public HDRDisplayInformation get_hdrDisplayOutputInformation() { }

	public bool get_isFirstCameraPass() { }

	public bool get_isHDRDisplayOutputActive() { }

	[CompilerGenerated]
	public bool get_isLastCameraPass() { }

	[CompilerGenerated]
	public RenderTargetIdentifier get_motionVectorRenderTarget() { }

	[CompilerGenerated]
	public RenderTextureDescriptor get_motionVectorRenderTargetDesc() { }

	[CompilerGenerated]
	public int get_multipassId() { }

	[CompilerGenerated]
	public float get_occlusionMeshScale() { }

	[CompilerGenerated]
	public RenderTargetIdentifier get_renderTarget() { }

	[CompilerGenerated]
	public RenderTextureDescriptor get_renderTargetDesc() { }

	[CompilerGenerated]
	public int get_renderTargetScaledHeight() { }

	[CompilerGenerated]
	public int get_renderTargetScaledWidth() { }

	public bool get_singlePassEnabled() { }

	[CompilerGenerated]
	public bool get_spaceWarpRightHandedNDC() { }

	public bool get_supportsFoveatedRendering() { }

	public int get_viewCount() { }

	public Mesh GetOcclusionMesh(int viewIndex = 0) { }

	public Matrix4x4 GetPrevViewMatrix(int viewIndex = 0) { }

	public bool GetPrevViewValid(int viewIndex = 0) { }

	public Matrix4x4 GetProjMatrix(int viewIndex = 0) { }

	public int GetTextureArraySlice(int viewIndex = 0) { }

	public Matrix4x4 GetViewMatrix(int viewIndex = 0) { }

	public Rect GetViewport(int viewIndex = 0) { }

	public Mesh GetVisibleMesh(int viewIndex = 0) { }

	public void InitBase(XRPassCreateInfo createInfo) { }

	public override void Release() { }

	public void RenderDebugXRViewsFrustum() { }

	public void RenderOcclusionMesh(RasterCommandBuffer cmd, bool renderIntoTexture = false) { }

	public void RenderOcclusionMesh(CommandBuffer cmd, bool renderIntoTexture = false) { }

	public void RenderVisibleMeshCustomMaterial(CommandBuffer cmd, float occlusionMeshScale, Material material, MaterialPropertyBlock materialBlock, int shaderPass = 0, bool renderIntoTexture = false) { }

	public void RenderVisibleMeshCustomMaterial(RasterCommandBuffer cmd, float occlusionMeshScale, Material material, MaterialPropertyBlock materialBlock, int shaderPass, bool renderIntoTexture = false) { }

	[CompilerGenerated]
	private void set_copyDepth(bool value) { }

	[CompilerGenerated]
	private void set_cullingParams(ScriptableCullingParameters value) { }

	[CompilerGenerated]
	private void set_cullingPassId(int value) { }

	[CompilerGenerated]
	private void set_foveatedRenderingInfo(IntPtr value) { }

	[CompilerGenerated]
	private void set_hasMotionVectorPass(bool value) { }

	[CompilerGenerated]
	private void set_isLastCameraPass(bool value) { }

	[CompilerGenerated]
	private void set_motionVectorRenderTarget(RenderTargetIdentifier value) { }

	[CompilerGenerated]
	private void set_motionVectorRenderTargetDesc(RenderTextureDescriptor value) { }

	[CompilerGenerated]
	private void set_multipassId(int value) { }

	[CompilerGenerated]
	private void set_occlusionMeshScale(float value) { }

	[CompilerGenerated]
	private void set_renderTarget(RenderTargetIdentifier value) { }

	[CompilerGenerated]
	private void set_renderTargetDesc(RenderTextureDescriptor value) { }

	[CompilerGenerated]
	private void set_renderTargetScaledHeight(int value) { }

	[CompilerGenerated]
	private void set_renderTargetScaledWidth(int value) { }

	[CompilerGenerated]
	private void set_spaceWarpRightHandedNDC(bool value) { }

	public void StartSinglePass(IRasterCommandBuffer cmd) { }

	public void StartSinglePass(CommandBuffer cmd) { }

	public void StopSinglePass(BaseCommandBuffer cmd) { }

	public void StopSinglePass(CommandBuffer cmd) { }

	internal void UpdateCombinedOcclusionMesh() { }

}

