namespace Analytics.Performance;

public class DeviceInfoPerformanceRequest : AnalyticsRequest
{

	[JsonPropertyName("compute_sub_group_size")]
	public int ComputeSubGroupSize
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("constant_buffer_offset_alignment")]
	public int ConstantBufferOffsetAlignment
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("current_resolution_height")]
	public int CurrentResolutionHeight
	{
		 get { } //Length: 49
	}

	[JsonPropertyName("current_resolution_refresh_rate_ratio")]
	public double CurrentResolutionRefreshRateRatio
	{
		 get { } //Length: 111
	}

	[JsonPropertyName("current_resolution_width")]
	public int CurrentResolutionWidth
	{
		 get { } //Length: 49
	}

	[JsonPropertyName("device_model")]
	public string DeviceModel
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("device_unique_identifier")]
	public string DeviceUniqueIdentifier
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("dpi")]
	public float Dpi
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("graphics_device_id")]
	public int GraphicsDeviceID
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("graphics_device_name")]
	public string GraphicsDeviceName
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("graphics_device_type")]
	public int GraphicsDeviceType
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("graphics_device_vendor")]
	public string GraphicsDeviceVendor
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("graphics_device_vendor_id")]
	public int GraphicsDeviceVendorID
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("graphics_device_version")]
	public string GraphicsDeviceVersion
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("graphics_memory_size")]
	public int GraphicsMemorySize
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("graphics_shader_level")]
	public int GraphicsShaderLevel
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("has_hidden_surface_removal_on_gpu")]
	public bool HasHiddenSurfaceRemovalOnGPU
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("max_compute_buffer_inputs_compute")]
	public int MaxComputeBufferInputsCompute
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("max_compute_buffer_inputs_fragment")]
	public int MaxComputeBufferInputsFragment
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("max_compute_buffer_inputs_vertex")]
	public int MaxComputeBufferInputsVertex
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("max_graphics_buffer_size")]
	public long MaxGraphicsBufferSize
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("operating_system")]
	public string OperatingSystem
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("processor_count")]
	public int ProcessorCount
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("processor_frequency")]
	public int ProcessorFrequency
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("processor_type")]
	public string ProcessorType
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("rendering_threading_mode")]
	public int RenderingThreadingMode
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supported_random_write_target_count")]
	public int SupportedRandomWriteTargetCount
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supported_render_target_count")]
	public int SupportedRenderTargetCount
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_2d_array_textures")]
	public bool Supports2DArrayTextures
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_async_compute")]
	public bool SupportsAsyncCompute
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_async_gpu_readback")]
	public bool SupportsAsyncGPUReadback
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_compute_shaders")]
	public bool SupportsComputeShaders
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_cubemap_array_textures")]
	public bool SupportsCubemapArrayTextures
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_indirect_arguments_buffer")]
	public bool SupportsIndirectArgumentsBuffer
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_instancing")]
	public bool SupportsInstancing
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_motion_vectors")]
	public bool SupportsMotionVectors
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_set_constant_buffer")]
	public bool SupportsSetConstantBuffer
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_store_and_resolve_action")]
	public bool SupportsStoreAndResolveAction
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("supports_tessellation_shaders")]
	public bool SupportsTessellationShaders
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("system_memory_size")]
	public int SystemMemorySize
	{
		 get { } //Length: 7
	}

	[JsonPropertyName("unsupported_identifier")]
	public string UnsupportedIdentifier
	{
		 get { } //Length: 44
	}

	[JsonPropertyName("uses_load_store_actions")]
	public bool UsesLoadStoreActions
	{
		 get { } //Length: 7
	}

	public DeviceInfoPerformanceRequest() { }

	public int get_ComputeSubGroupSize() { }

	public int get_ConstantBufferOffsetAlignment() { }

	public int get_CurrentResolutionHeight() { }

	public double get_CurrentResolutionRefreshRateRatio() { }

	public int get_CurrentResolutionWidth() { }

	public string get_DeviceModel() { }

	public string get_DeviceUniqueIdentifier() { }

	public float get_Dpi() { }

	public int get_GraphicsDeviceID() { }

	public string get_GraphicsDeviceName() { }

	public int get_GraphicsDeviceType() { }

	public string get_GraphicsDeviceVendor() { }

	public int get_GraphicsDeviceVendorID() { }

	public string get_GraphicsDeviceVersion() { }

	public int get_GraphicsMemorySize() { }

	public int get_GraphicsShaderLevel() { }

	public bool get_HasHiddenSurfaceRemovalOnGPU() { }

	public int get_MaxComputeBufferInputsCompute() { }

	public int get_MaxComputeBufferInputsFragment() { }

	public int get_MaxComputeBufferInputsVertex() { }

	public long get_MaxGraphicsBufferSize() { }

	public string get_OperatingSystem() { }

	public int get_ProcessorCount() { }

	public int get_ProcessorFrequency() { }

	public string get_ProcessorType() { }

	public int get_RenderingThreadingMode() { }

	public int get_SupportedRandomWriteTargetCount() { }

	public int get_SupportedRenderTargetCount() { }

	public bool get_Supports2DArrayTextures() { }

	public bool get_SupportsAsyncCompute() { }

	public bool get_SupportsAsyncGPUReadback() { }

	public bool get_SupportsComputeShaders() { }

	public bool get_SupportsCubemapArrayTextures() { }

	public bool get_SupportsIndirectArgumentsBuffer() { }

	public bool get_SupportsInstancing() { }

	public bool get_SupportsMotionVectors() { }

	public bool get_SupportsSetConstantBuffer() { }

	public bool get_SupportsStoreAndResolveAction() { }

	public bool get_SupportsTessellationShaders() { }

	public int get_SystemMemorySize() { }

	public string get_UnsupportedIdentifier() { }

	public bool get_UsesLoadStoreActions() { }

	public virtual JsonTypeInfo GetJsonTypeInfo() { }

}

