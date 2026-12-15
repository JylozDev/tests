namespace UnityEngine;

[NativeHeader("Runtime/Camera/ReflectionProbes.h")]
public sealed class ReflectionProbe : Behaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass95_0
	{
		public Action<Cubemap> value; //Field offset: 0x10

		public <>c__DisplayClass95_0() { }

		internal void <add_defaultReflectionSet>b__0(Texture b) { }

		internal bool <add_defaultReflectionSet>b__1(Action<Texture> h) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass98_0
	{
		public Action<Texture> value; //Field offset: 0x10

		public <>c__DisplayClass98_0() { }

		internal bool <add_defaultReflectionTexture>b__0(Action<Texture> h) { }

	}

	internal enum ReflectionProbeEvent : int
	{
		ReflectionProbeAdded = 0,
		ReflectionProbeRemoved = 1,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static Action<ReflectionProbe, ReflectionProbeEvent> reflectionProbeChanged; //Field offset: 0x0
	private static Dictionary<Int32, Action`1<Texture>> registeredDefaultReflectionSetActions; //Field offset: 0x8
	private static List<Action`1<Texture>> registeredDefaultReflectionTextureActions; //Field offset: 0x10

	[Obsolete("ReflectionProbe.defaultReflectionSet has been deprecated. Use ReflectionProbe.defaultReflectionTexture. (UnityUpgradable) -> UnityEngine.ReflectionProbe.defaultReflectionTexture", False)]
	public static event Action<Cubemap> defaultReflectionSet
	{
		 add { } //Length: 459
		 remove { } //Length: 425
	}

	public static event Action<Texture> defaultReflectionTexture
	{
		 add { } //Length: 564
		 remove { } //Length: 121
	}

	public static event Action<ReflectionProbe, ReflectionProbeEvent> reflectionProbeChanged
	{
		[CompilerGenerated]
		 add { } //Length: 257
		[CompilerGenerated]
		 remove { } //Length: 257
	}

	public Color backgroundColor
	{
		 get { } //Length: 175
		 set { } //Length: 166
	}

	public Texture bakedTexture
	{
		 get { } //Length: 177
		 set { } //Length: 223
	}

	public float blendDistance
	{
		 get { } //Length: 151
		 set { } //Length: 167
	}

	[NativeName("GlobalAABB")]
	public Bounds bounds
	{
		 get { } //Length: 181
	}

	public bool boxProjection
	{
		 get { } //Length: 151
		 set { } //Length: 167
	}

	[NativeName("BoxOffset")]
	public Vector3 center
	{
		 get { } //Length: 177
		 set { } //Length: 166
	}

	public ReflectionProbeClearFlags clearFlags
	{
		 get { } //Length: 151
		 set { } //Length: 164
	}

	public int cullingMask
	{
		 get { } //Length: 151
		 set { } //Length: 164
	}

	public Texture customBakedTexture
	{
		 get { } //Length: 177
		 set { } //Length: 223
	}

	[StaticAccessor("GetReflectionProbes()")]
	public static Texture defaultTexture
	{
		 get { } //Length: 117
	}

	[StaticAccessor("GetReflectionProbes()")]
	public static Vector4 defaultTextureHDRDecodeValues
	{
		 get { } //Length: 109
	}

	[NativeName("Far")]
	public float farClipPlane
	{
		 get { } //Length: 151
		 set { } //Length: 167
	}

	[NativeName("HDR")]
	public bool hdr
	{
		 get { } //Length: 151
		 set { } //Length: 167
	}

	public int importance
	{
		 get { } //Length: 151
		 set { } //Length: 164
	}

	[NativeName("IntensityMultiplier")]
	public float intensity
	{
		 get { } //Length: 151
		 set { } //Length: 167
	}

	[StaticAccessor("GetReflectionProbes()")]
	public static int maxBakedCubemapResolution
	{
		 get { } //Length: 42
	}

	[StaticAccessor("GetReflectionProbes()")]
	public static int minBakedCubemapResolution
	{
		 get { } //Length: 42
	}

	public ReflectionProbeMode mode
	{
		 get { } //Length: 151
		 set { } //Length: 164
	}

	[NativeName("Near")]
	public float nearClipPlane
	{
		 get { } //Length: 151
		 set { } //Length: 167
	}

	public RenderTexture realtimeTexture
	{
		 get { } //Length: 177
		 set { } //Length: 223
	}

	public ReflectionProbeRefreshMode refreshMode
	{
		 get { } //Length: 151
		 set { } //Length: 164
	}

	[NativeName("RenderDynamicObjects")]
	public bool renderDynamicObjects
	{
		 get { } //Length: 151
		 set { } //Length: 167
	}

	public int resolution
	{
		 get { } //Length: 151
		 set { } //Length: 164
	}

	public float shadowDistance
	{
		 get { } //Length: 151
		 set { } //Length: 167
	}

	[NativeName("BoxSize")]
	public Vector3 size
	{
		 get { } //Length: 177
		 set { } //Length: 166
	}

	public Texture texture
	{
		 get { } //Length: 177
	}

	public Vector4 textureHDRDecodeValues
	{
		[NativeName("CalculateHDRDecodeValues")]
		 get { } //Length: 175
	}

	public ReflectionProbeTimeSlicingMode timeSlicingMode
	{
		 get { } //Length: 151
		 set { } //Length: 164
	}

	[EditorBrowsable(EditorBrowsableState::Never (1))]
	[NativeName("ProbeType")]
	[Obsolete("type property has been deprecated. Starting with Unity 5.4, the only supported reflection probe type is Cube.", True)]
	public ReflectionProbeType type
	{
		 get { } //Length: 151
		 set { } //Length: 164
	}

	private static ReflectionProbe() { }

	public ReflectionProbe() { }

	public static void add_defaultReflectionSet(Action<Cubemap> value) { }

	public static void add_defaultReflectionTexture(Action<Texture> value) { }

	[CompilerGenerated]
	public static void add_reflectionProbeChanged(Action<ReflectionProbe, ReflectionProbeEvent> value) { }

	[FreeFunction("CubemapGPUBlend")]
	[NativeHeader("Runtime/Camera/CubemapGPUUtility.h")]
	public static bool BlendCubemap(Texture src, Texture dst, float blend, RenderTexture target) { }

	private static bool BlendCubemap_Injected(IntPtr src, IntPtr dst, float blend, IntPtr target) { }

	[RequiredByNativeCode]
	private static void CallReflectionProbeEvent(ReflectionProbe probe, ReflectionProbeEvent probeEvent) { }

	[RequiredByNativeCode]
	private static void CallSetDefaultReflection(Texture defaultReflectionCubemap) { }

	public Color get_backgroundColor() { }

	private static void get_backgroundColor_Injected(IntPtr _unity_self, out Color ret) { }

	public Texture get_bakedTexture() { }

	private static IntPtr get_bakedTexture_Injected(IntPtr _unity_self) { }

	public float get_blendDistance() { }

	private static float get_blendDistance_Injected(IntPtr _unity_self) { }

	public Bounds get_bounds() { }

	private static void get_bounds_Injected(IntPtr _unity_self, out Bounds ret) { }

	public bool get_boxProjection() { }

	private static bool get_boxProjection_Injected(IntPtr _unity_self) { }

	public Vector3 get_center() { }

	private static void get_center_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public ReflectionProbeClearFlags get_clearFlags() { }

	private static ReflectionProbeClearFlags get_clearFlags_Injected(IntPtr _unity_self) { }

	public int get_cullingMask() { }

	private static int get_cullingMask_Injected(IntPtr _unity_self) { }

	public Texture get_customBakedTexture() { }

	private static IntPtr get_customBakedTexture_Injected(IntPtr _unity_self) { }

	public static Texture get_defaultTexture() { }

	private static IntPtr get_defaultTexture_Injected() { }

	public static Vector4 get_defaultTextureHDRDecodeValues() { }

	private static void get_defaultTextureHDRDecodeValues_Injected(out Vector4 ret) { }

	public float get_farClipPlane() { }

	private static float get_farClipPlane_Injected(IntPtr _unity_self) { }

	public bool get_hdr() { }

	private static bool get_hdr_Injected(IntPtr _unity_self) { }

	public int get_importance() { }

	private static int get_importance_Injected(IntPtr _unity_self) { }

	public float get_intensity() { }

	private static float get_intensity_Injected(IntPtr _unity_self) { }

	public static int get_maxBakedCubemapResolution() { }

	public static int get_minBakedCubemapResolution() { }

	public ReflectionProbeMode get_mode() { }

	private static ReflectionProbeMode get_mode_Injected(IntPtr _unity_self) { }

	public float get_nearClipPlane() { }

	private static float get_nearClipPlane_Injected(IntPtr _unity_self) { }

	public RenderTexture get_realtimeTexture() { }

	private static IntPtr get_realtimeTexture_Injected(IntPtr _unity_self) { }

	public ReflectionProbeRefreshMode get_refreshMode() { }

	private static ReflectionProbeRefreshMode get_refreshMode_Injected(IntPtr _unity_self) { }

	public bool get_renderDynamicObjects() { }

	private static bool get_renderDynamicObjects_Injected(IntPtr _unity_self) { }

	public int get_resolution() { }

	private static int get_resolution_Injected(IntPtr _unity_self) { }

	public float get_shadowDistance() { }

	private static float get_shadowDistance_Injected(IntPtr _unity_self) { }

	public Vector3 get_size() { }

	private static void get_size_Injected(IntPtr _unity_self, out Vector3 ret) { }

	public Texture get_texture() { }

	private static IntPtr get_texture_Injected(IntPtr _unity_self) { }

	[NativeName("CalculateHDRDecodeValues")]
	public Vector4 get_textureHDRDecodeValues() { }

	private static void get_textureHDRDecodeValues_Injected(IntPtr _unity_self, out Vector4 ret) { }

	public ReflectionProbeTimeSlicingMode get_timeSlicingMode() { }

	private static ReflectionProbeTimeSlicingMode get_timeSlicingMode_Injected(IntPtr _unity_self) { }

	public ReflectionProbeType get_type() { }

	private static ReflectionProbeType get_type_Injected(IntPtr _unity_self) { }

	public bool IsFinishedRendering(int renderId) { }

	private static bool IsFinishedRendering_Injected(IntPtr _unity_self, int renderId) { }

	public static void remove_defaultReflectionSet(Action<Cubemap> value) { }

	public static void remove_defaultReflectionTexture(Action<Texture> value) { }

	[CompilerGenerated]
	public static void remove_reflectionProbeChanged(Action<ReflectionProbe, ReflectionProbeEvent> value) { }

	public int RenderProbe() { }

	public int RenderProbe(RenderTexture targetTexture) { }

	public void Reset() { }

	private static void Reset_Injected(IntPtr _unity_self) { }

	private int ScheduleRender(ReflectionProbeTimeSlicingMode timeSlicingMode, RenderTexture targetTexture) { }

	private static int ScheduleRender_Injected(IntPtr _unity_self, ReflectionProbeTimeSlicingMode timeSlicingMode, IntPtr targetTexture) { }

	public void set_backgroundColor(Color value) { }

	private static void set_backgroundColor_Injected(IntPtr _unity_self, in Color value) { }

	public void set_bakedTexture(Texture value) { }

	private static void set_bakedTexture_Injected(IntPtr _unity_self, IntPtr value) { }

	public void set_blendDistance(float value) { }

	private static void set_blendDistance_Injected(IntPtr _unity_self, float value) { }

	public void set_boxProjection(bool value) { }

	private static void set_boxProjection_Injected(IntPtr _unity_self, bool value) { }

	public void set_center(Vector3 value) { }

	private static void set_center_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_clearFlags(ReflectionProbeClearFlags value) { }

	private static void set_clearFlags_Injected(IntPtr _unity_self, ReflectionProbeClearFlags value) { }

	public void set_cullingMask(int value) { }

	private static void set_cullingMask_Injected(IntPtr _unity_self, int value) { }

	public void set_customBakedTexture(Texture value) { }

	private static void set_customBakedTexture_Injected(IntPtr _unity_self, IntPtr value) { }

	public void set_farClipPlane(float value) { }

	private static void set_farClipPlane_Injected(IntPtr _unity_self, float value) { }

	public void set_hdr(bool value) { }

	private static void set_hdr_Injected(IntPtr _unity_self, bool value) { }

	public void set_importance(int value) { }

	private static void set_importance_Injected(IntPtr _unity_self, int value) { }

	public void set_intensity(float value) { }

	private static void set_intensity_Injected(IntPtr _unity_self, float value) { }

	public void set_mode(ReflectionProbeMode value) { }

	private static void set_mode_Injected(IntPtr _unity_self, ReflectionProbeMode value) { }

	public void set_nearClipPlane(float value) { }

	private static void set_nearClipPlane_Injected(IntPtr _unity_self, float value) { }

	public void set_realtimeTexture(RenderTexture value) { }

	private static void set_realtimeTexture_Injected(IntPtr _unity_self, IntPtr value) { }

	public void set_refreshMode(ReflectionProbeRefreshMode value) { }

	private static void set_refreshMode_Injected(IntPtr _unity_self, ReflectionProbeRefreshMode value) { }

	public void set_renderDynamicObjects(bool value) { }

	private static void set_renderDynamicObjects_Injected(IntPtr _unity_self, bool value) { }

	public void set_resolution(int value) { }

	private static void set_resolution_Injected(IntPtr _unity_self, int value) { }

	public void set_shadowDistance(float value) { }

	private static void set_shadowDistance_Injected(IntPtr _unity_self, float value) { }

	public void set_size(Vector3 value) { }

	private static void set_size_Injected(IntPtr _unity_self, in Vector3 value) { }

	public void set_timeSlicingMode(ReflectionProbeTimeSlicingMode value) { }

	private static void set_timeSlicingMode_Injected(IntPtr _unity_self, ReflectionProbeTimeSlicingMode value) { }

	public void set_type(ReflectionProbeType value) { }

	private static void set_type_Injected(IntPtr _unity_self, ReflectionProbeType value) { }

	[NativeMethod("UpdateSampleData")]
	[StaticAccessor("GetReflectionProbes()")]
	public static void UpdateCachedState() { }

}

