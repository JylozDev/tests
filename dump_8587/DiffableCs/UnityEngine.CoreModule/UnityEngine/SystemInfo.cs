namespace UnityEngine;

[NativeHeader("Runtime/Misc/SystemInfoRendering.h")]
[NativeHeader("Runtime/Shaders/GraphicsCapsScriptBindings.h")]
[NativeHeader("Runtime/Input/GetInput.h")]
[NativeHeader("Runtime/Camera/RenderLoops/MotionVectorRenderLoop.h")]
[NativeHeader("Runtime/Graphics/GraphicsFormatUtility.bindings.h")]
[NativeHeader("Runtime/Graphics/Mesh/MeshScriptBindings.h")]
[NativeHeader("Runtime/Misc/SystemInfoAudio.h")]
[NativeHeader("Runtime/Misc/SystemInfo.h")]
[NativeHeader("Runtime/Misc/SystemInfoMemory.h")]
public sealed class SystemInfo
{

	[NativeProperty]
	public static float batteryLevel
	{
		 get { } //Length: 42
	}

	public static BatteryStatus batteryStatus
	{
		 get { } //Length: 42
	}

	public static int computeSubGroupSize
	{
		 get { } //Length: 42
	}

	public static int constantBufferOffsetAlignment
	{
		 get { } //Length: 42
	}

	public static CopyTextureSupport copyTextureSupport
	{
		 get { } //Length: 42
	}

	public static string deviceModel
	{
		 get { } //Length: 9
	}

	public static string deviceName
	{
		 get { } //Length: 9
	}

	public static DeviceType deviceType
	{
		 get { } //Length: 42
	}

	public static string deviceUniqueIdentifier
	{
		 get { } //Length: 9
	}

	public static FoveatedRenderingCaps foveatedRenderingCaps
	{
		 get { } //Length: 42
	}

	public static int graphicsDeviceID
	{
		 get { } //Length: 42
	}

	public static string graphicsDeviceName
	{
		 get { } //Length: 9
	}

	public static GraphicsDeviceType graphicsDeviceType
	{
		 get { } //Length: 42
	}

	public static string graphicsDeviceVendor
	{
		 get { } //Length: 9
	}

	public static int graphicsDeviceVendorID
	{
		 get { } //Length: 42
	}

	public static string graphicsDeviceVersion
	{
		 get { } //Length: 9
	}

	public static int graphicsMemorySize
	{
		 get { } //Length: 42
	}

	public static bool graphicsMultiThreaded
	{
		 get { } //Length: 42
	}

	public static int graphicsShaderLevel
	{
		 get { } //Length: 42
	}

	public static bool graphicsUVStartsAtTop
	{
		 get { } //Length: 42
	}

	public static bool hasHiddenSurfaceRemovalOnGPU
	{
		 get { } //Length: 42
	}

	public static HDRDisplaySupportFlags hdrDisplaySupportFlags
	{
		 get { } //Length: 42
	}

	public static int maxComputeBufferInputsCompute
	{
		 get { } //Length: 42
	}

	public static int maxComputeBufferInputsFragment
	{
		 get { } //Length: 42
	}

	public static int maxComputeBufferInputsVertex
	{
		 get { } //Length: 42
	}

	public static int maxComputeWorkGroupSize
	{
		 get { } //Length: 42
	}

	public static int maxComputeWorkGroupSizeX
	{
		 get { } //Length: 42
	}

	public static int maxComputeWorkGroupSizeY
	{
		 get { } //Length: 42
	}

	public static int maxComputeWorkGroupSizeZ
	{
		 get { } //Length: 42
	}

	public static long maxGraphicsBufferSize
	{
		 get { } //Length: 42
	}

	internal static int maxRenderTextureSize
	{
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
		internal get { } //Length: 42
	}

	public static int maxTexture3DSize
	{
		 get { } //Length: 42
	}

	public static int maxTextureArraySlices
	{
		 get { } //Length: 42
	}

	public static int maxTextureSize
	{
		 get { } //Length: 42
	}

	public static int maxTiledPixelStorageSize
	{
		 get { } //Length: 42
	}

	public static NPOTSupport npotSupport
	{
		 get { } //Length: 42
	}

	public static string operatingSystem
	{
		 get { } //Length: 9
	}

	public static OperatingSystemFamily operatingSystemFamily
	{
		 get { } //Length: 42
	}

	public static int processorCount
	{
		 get { } //Length: 42
	}

	public static int processorFrequency
	{
		 get { } //Length: 42
	}

	public static string processorManufacturer
	{
		 get { } //Length: 9
	}

	public static string processorType
	{
		 get { } //Length: 9
	}

	public static RenderingThreadingMode renderingThreadingMode
	{
		 get { } //Length: 42
	}

	public static int supportedRandomWriteTargetCount
	{
		 get { } //Length: 42
	}

	public static int supportedRenderTargetCount
	{
		 get { } //Length: 42
	}

	public static bool supports2DArrayTextures
	{
		 get { } //Length: 42
	}

	public static bool supports3DRenderTextures
	{
		 get { } //Length: 42
	}

	public static bool supports3DTextures
	{
		 get { } //Length: 42
	}

	public static bool supportsAsyncCompute
	{
		 get { } //Length: 42
	}

	public static bool supportsAsyncGPUReadback
	{
		 get { } //Length: 42
	}

	public static bool supportsComputeShaders
	{
		 get { } //Length: 42
	}

	public static bool supportsCubemapArrayTextures
	{
		 get { } //Length: 42
	}

	public static bool supportsGeometryShaders
	{
		 get { } //Length: 42
	}

	public static bool supportsGraphicsFence
	{
		 get { } //Length: 42
	}

	public static bool supportsIndirectArgumentsBuffer
	{
		 get { } //Length: 42
	}

	public static bool supportsInstancing
	{
		 get { } //Length: 42
	}

	public static bool supportsMemorylessTextures
	{
		 get { } //Length: 42
	}

	public static bool supportsMotionVectors
	{
		 get { } //Length: 42
	}

	public static bool supportsMultisampleAutoResolve
	{
		 get { } //Length: 42
	}

	public static bool supportsMultisampled2DArrayTextures
	{
		 get { } //Length: 42
	}

	public static bool supportsMultisampledBackBuffer
	{
		 get { } //Length: 42
	}

	public static bool supportsMultisampledShaderResolve
	{
		 get { } //Length: 42
	}

	public static int supportsMultisampledTextures
	{
		 get { } //Length: 42
	}

	public static bool supportsMultisampleResolveDepth
	{
		 get { } //Length: 42
	}

	public static bool supportsMultisampleResolveStencil
	{
		 get { } //Length: 42
	}

	public static bool supportsMultiview
	{
		 get { } //Length: 42
	}

	public static bool supportsRayTracing
	{
		 get { } //Length: 42
	}

	public static bool supportsRenderTargetArrayIndexFromVertexShader
	{
		 get { } //Length: 42
	}

	public static bool supportsSetConstantBuffer
	{
		 get { } //Length: 42
	}

	public static bool supportsShadows
	{
		 get { } //Length: 42
	}

	public static bool supportsStoreAndResolveAction
	{
		 get { } //Length: 42
	}

	public static bool supportsTessellationShaders
	{
		 get { } //Length: 42
	}

	public static bool supportsVibration
	{
		 get { } //Length: 42
	}

	public static int systemMemorySize
	{
		 get { } //Length: 42
	}

	public static bool usesLoadStoreActions
	{
		 get { } //Length: 42
	}

	public static bool usesReversedZBuffer
	{
		 get { } //Length: 42
	}

	public static float get_batteryLevel() { }

	public static BatteryStatus get_batteryStatus() { }

	public static int get_computeSubGroupSize() { }

	public static int get_constantBufferOffsetAlignment() { }

	public static CopyTextureSupport get_copyTextureSupport() { }

	public static string get_deviceModel() { }

	public static string get_deviceName() { }

	public static DeviceType get_deviceType() { }

	public static string get_deviceUniqueIdentifier() { }

	public static FoveatedRenderingCaps get_foveatedRenderingCaps() { }

	public static int get_graphicsDeviceID() { }

	public static string get_graphicsDeviceName() { }

	public static GraphicsDeviceType get_graphicsDeviceType() { }

	public static string get_graphicsDeviceVendor() { }

	public static int get_graphicsDeviceVendorID() { }

	public static string get_graphicsDeviceVersion() { }

	public static int get_graphicsMemorySize() { }

	public static bool get_graphicsMultiThreaded() { }

	public static int get_graphicsShaderLevel() { }

	public static bool get_graphicsUVStartsAtTop() { }

	public static bool get_hasHiddenSurfaceRemovalOnGPU() { }

	public static HDRDisplaySupportFlags get_hdrDisplaySupportFlags() { }

	public static int get_maxComputeBufferInputsCompute() { }

	public static int get_maxComputeBufferInputsFragment() { }

	public static int get_maxComputeBufferInputsVertex() { }

	public static int get_maxComputeWorkGroupSize() { }

	public static int get_maxComputeWorkGroupSizeX() { }

	public static int get_maxComputeWorkGroupSizeY() { }

	public static int get_maxComputeWorkGroupSizeZ() { }

	public static long get_maxGraphicsBufferSize() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static int get_maxRenderTextureSize() { }

	public static int get_maxTexture3DSize() { }

	public static int get_maxTextureArraySlices() { }

	public static int get_maxTextureSize() { }

	public static int get_maxTiledPixelStorageSize() { }

	public static NPOTSupport get_npotSupport() { }

	public static string get_operatingSystem() { }

	public static OperatingSystemFamily get_operatingSystemFamily() { }

	public static int get_processorCount() { }

	public static int get_processorFrequency() { }

	public static string get_processorManufacturer() { }

	public static string get_processorType() { }

	public static RenderingThreadingMode get_renderingThreadingMode() { }

	public static int get_supportedRandomWriteTargetCount() { }

	public static int get_supportedRenderTargetCount() { }

	public static bool get_supports2DArrayTextures() { }

	public static bool get_supports3DRenderTextures() { }

	public static bool get_supports3DTextures() { }

	public static bool get_supportsAsyncCompute() { }

	public static bool get_supportsAsyncGPUReadback() { }

	public static bool get_supportsComputeShaders() { }

	public static bool get_supportsCubemapArrayTextures() { }

	public static bool get_supportsGeometryShaders() { }

	public static bool get_supportsGraphicsFence() { }

	public static bool get_supportsIndirectArgumentsBuffer() { }

	public static bool get_supportsInstancing() { }

	public static bool get_supportsMemorylessTextures() { }

	public static bool get_supportsMotionVectors() { }

	public static bool get_supportsMultisampleAutoResolve() { }

	public static bool get_supportsMultisampled2DArrayTextures() { }

	public static bool get_supportsMultisampledBackBuffer() { }

	public static bool get_supportsMultisampledShaderResolve() { }

	public static int get_supportsMultisampledTextures() { }

	public static bool get_supportsMultisampleResolveDepth() { }

	public static bool get_supportsMultisampleResolveStencil() { }

	public static bool get_supportsMultiview() { }

	public static bool get_supportsRayTracing() { }

	public static bool get_supportsRenderTargetArrayIndexFromVertexShader() { }

	public static bool get_supportsSetConstantBuffer() { }

	public static bool get_supportsShadows() { }

	public static bool get_supportsStoreAndResolveAction() { }

	public static bool get_supportsTessellationShaders() { }

	public static bool get_supportsVibration() { }

	public static int get_systemMemorySize() { }

	public static bool get_usesLoadStoreActions() { }

	public static bool get_usesReversedZBuffer() { }

	[FreeFunction("systeminfo::GetBatteryLevel")]
	private static float GetBatteryLevel() { }

	[FreeFunction("systeminfo::GetBatteryStatus")]
	private static BatteryStatus GetBatteryStatus() { }

	[FreeFunction("ScriptingGraphicsCaps::GetCompatibleFormat")]
	public static GraphicsFormat GetCompatibleFormat(GraphicsFormat format, GraphicsFormatUsage usage) { }

	[FreeFunction("ScriptingGraphicsCaps::GetComputeSubGroupSize")]
	private static int GetComputeSubGroupSize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetCopyTextureSupport")]
	private static CopyTextureSupport GetCopyTextureSupport() { }

	[FreeFunction("systeminfo::GetDeviceModel")]
	private static string GetDeviceModel() { }

	private static void GetDeviceModel_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("systeminfo::GetDeviceName")]
	private static string GetDeviceName() { }

	private static void GetDeviceName_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("systeminfo::GetDeviceType")]
	private static DeviceType GetDeviceType() { }

	[FreeFunction("systeminfo::GetDeviceUniqueIdentifier")]
	private static string GetDeviceUniqueIdentifier() { }

	private static void GetDeviceUniqueIdentifier_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("ScriptingGraphicsCaps::GetFoveatedRenderingCaps")]
	private static FoveatedRenderingCaps GetFoveatedRenderingCaps() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceID")]
	private static int GetGraphicsDeviceID() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceName")]
	private static string GetGraphicsDeviceName() { }

	private static void GetGraphicsDeviceName_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceType")]
	private static GraphicsDeviceType GetGraphicsDeviceType() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendor")]
	private static string GetGraphicsDeviceVendor() { }

	private static void GetGraphicsDeviceVendor_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVendorID")]
	private static int GetGraphicsDeviceVendorID() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsDeviceVersion")]
	private static string GetGraphicsDeviceVersion() { }

	private static void GetGraphicsDeviceVersion_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsFormat")]
	public static GraphicsFormat GetGraphicsFormat(DefaultFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsMemorySize")]
	private static int GetGraphicsMemorySize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsMultiThreaded")]
	private static bool GetGraphicsMultiThreaded() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsShaderLevel")]
	private static int GetGraphicsShaderLevel() { }

	[FreeFunction("ScriptingGraphicsCaps::GetGraphicsUVStartsAtTop")]
	private static bool GetGraphicsUVStartsAtTop() { }

	[FreeFunction("ScriptingGraphicsCaps::GetHDRDisplaySupportFlags")]
	private static HDRDisplaySupportFlags GetHDRDisplaySupportFlags() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxComputeWorkGroupSize")]
	private static int GetMaxComputeWorkGroupSize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxComputeWorkGroupSizeX")]
	private static int GetMaxComputeWorkGroupSizeX() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxComputeWorkGroupSizeY")]
	private static int GetMaxComputeWorkGroupSizeY() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxComputeWorkGroupSizeZ")]
	private static int GetMaxComputeWorkGroupSizeZ() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxRenderTextureSize")]
	private static int GetMaxRenderTextureSize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxTexture3DSize")]
	private static int GetMaxTexture3DSize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxTextureArraySlices")]
	private static int GetMaxTextureArraySlices() { }

	[FreeFunction("ScriptingGraphicsCaps::GetMaxTextureSize")]
	private static int GetMaxTextureSize() { }

	[FreeFunction("ScriptingGraphicsCaps::GetNPOTSupport")]
	private static NPOTSupport GetNPOTSupport() { }

	[FreeFunction("systeminfo::GetOperatingSystem")]
	private static string GetOperatingSystem() { }

	private static void GetOperatingSystem_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("systeminfo::GetOperatingSystemFamily")]
	private static OperatingSystemFamily GetOperatingSystemFamily() { }

	[FreeFunction("systeminfo::GetPhysicalMemoryMB")]
	private static int GetPhysicalMemoryMB() { }

	[FreeFunction("systeminfo::GetProcessorCount")]
	private static int GetProcessorCount() { }

	[FreeFunction("systeminfo::GetProcessorFrequencyMHz")]
	private static int GetProcessorFrequencyMHz() { }

	[FreeFunction("systeminfo::GetProcessorManufacturer")]
	private static string GetProcessorManufacturer() { }

	private static void GetProcessorManufacturer_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("systeminfo::GetProcessorType")]
	private static string GetProcessorType() { }

	private static void GetProcessorType_Injected(out ManagedSpanWrapper ret) { }

	[FreeFunction("ScriptingGraphicsCaps::GetRenderingThreadingMode")]
	private static RenderingThreadingMode GetRenderingThreadingMode() { }

	[FreeFunction("ScriptingGraphicsCaps::GetRenderTextureSupportedMSAASampleCount")]
	public static int GetRenderTextureSupportedMSAASampleCount(RenderTextureDescriptor desc) { }

	private static int GetRenderTextureSupportedMSAASampleCount_Injected(in RenderTextureDescriptor desc) { }

	[FreeFunction("ScriptingGraphicsCaps::GetTiledRenderTargetStorageSize")]
	public static int GetTiledRenderTargetStorageSize(GraphicsFormat format, int sampleCount) { }

	[FreeFunction("ScriptingGraphicsCaps::HasHiddenSurfaceRemovalOnGPU")]
	private static bool HasHiddenSurfaceRemovalOnGPU() { }

	[FreeFunction("ScriptingGraphicsCaps::HasRenderTexture")]
	private static bool HasRenderTextureNative(RenderTextureFormat format) { }

	[Obsolete("Use overload with a GraphicsFormatUsage parameter instead", False)]
	public static bool IsFormatSupported(GraphicsFormat format, FormatUsage usage) { }

	[FreeFunction("ScriptingGraphicsCaps::IsFormatSupported")]
	public static bool IsFormatSupported(GraphicsFormat format, GraphicsFormatUsage usage) { }

	private static bool IsValidEnumValue(Enum value) { }

	[FreeFunction("ScriptingGraphicsCaps::MaxComputeBufferInputsCompute")]
	private static int MaxComputeBufferInputsCompute() { }

	[FreeFunction("ScriptingGraphicsCaps::MaxComputeBufferInputsFragment")]
	private static int MaxComputeBufferInputsFragment() { }

	[FreeFunction("ScriptingGraphicsCaps::MaxComputeBufferInputsVertex")]
	private static int MaxComputeBufferInputsVertex() { }

	[FreeFunction("ScriptingGraphicsCaps::MaxGraphicsBufferSize")]
	private static long MaxGraphicsBufferSize() { }

	[FreeFunction("ScriptingGraphicsCaps::MaxTiledPixelStorageSize")]
	private static int MaxTiledPixelStorageSize() { }

	[FreeFunction("ScriptingGraphicsCaps::MinConstantBufferOffsetAlignment")]
	private static int MinConstantBufferOffsetAlignment() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportedRandomWriteTargetCount")]
	private static int SupportedRandomWriteTargetCount() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportedRenderTargetCount")]
	private static int SupportedRenderTargetCount() { }

	[FreeFunction("ScriptingGraphicsCaps::Supports2DArrayTextures")]
	private static bool Supports2DArrayTextures() { }

	[FreeFunction("ScriptingGraphicsCaps::Supports3DRenderTextures")]
	private static bool Supports3DRenderTextures() { }

	[FreeFunction("ScriptingGraphicsCaps::Supports3DTextures")]
	private static bool Supports3DTextures() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsAsyncCompute")]
	private static bool SupportsAsyncCompute() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsAsyncGPUReadback")]
	private static bool SupportsAsyncGPUReadback() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsComputeShaders")]
	private static bool SupportsComputeShaders() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsCubemapArrayTextures")]
	private static bool SupportsCubemapArrayTextures() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsGeometryShaders")]
	private static bool SupportsGeometryShaders() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsGPUFence")]
	private static bool SupportsGPUFence() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsIndirectArgumentsBuffer")]
	private static bool SupportsIndirectArgumentsBuffer() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsInstancing")]
	private static bool SupportsInstancing() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMemorylessTextures")]
	private static bool SupportsMemorylessTextures() { }

	[FreeFunction("SupportsMotionVectors")]
	private static bool SupportsMotionVectors() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultisampleAutoResolve")]
	private static bool SupportsMultisampleAutoResolve() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultisampled2DArrayTextures")]
	private static bool SupportsMultisampled2DArrayTextures() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultisampledBackBuffer")]
	private static bool SupportsMultisampledBackBuffer() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultisampledShaderResolve")]
	private static bool SupportsMultisampledShaderResolve() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultisampledTextures")]
	private static int SupportsMultisampledTextures() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultisampleResolveDepth")]
	private static bool SupportsMultisampleResolveDepth() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultisampleResolveStencil")]
	private static bool SupportsMultisampleResolveStencil() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsMultiview")]
	private static bool SupportsMultiview() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsRayTracing")]
	private static bool SupportsRayTracing() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsRenderTargetArrayIndexFromVertexShader")]
	private static bool SupportsRenderTargetArrayIndexFromVertexShader() { }

	public static bool SupportsRenderTextureFormat(RenderTextureFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsSetConstantBuffer")]
	private static bool SupportsSetConstantBuffer() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsShadows")]
	private static bool SupportsShadows() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsStoreAndResolveAction")]
	private static bool SupportsStoreAndResolveAction() { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsTessellationShaders")]
	private static bool SupportsTessellationShaders() { }

	public static bool SupportsTextureFormat(TextureFormat format) { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsTextureFormat")]
	private static bool SupportsTextureFormatNative(TextureFormat format) { }

	public static bool SupportsTypedUAVShaderLoadStoreOnGraphicsFormat(GraphicsFormat graphicsFormat, bool isLoad) { }

	[FreeFunction("ScriptingGraphicsCaps::SupportsTypedUAVShaderLoadStoreOnGraphicsFormat")]
	private static bool SupportsTypedUAVShaderLoadStoreOnGraphicsFormatNative(GraphicsFormat graphicsFormat, bool isLoad) { }

	[FreeFunction("systeminfo::SupportsVibration")]
	private static bool SupportsVibration() { }

	[FreeFunction("ScriptingGraphicsCaps::UsesLoadStoreActions")]
	private static bool UsesLoadStoreActions() { }

	[FreeFunction("ScriptingGraphicsCaps::UsesReversedZBuffer")]
	private static bool UsesReversedZBuffer() { }

}

