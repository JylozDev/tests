namespace UnityEngine;

[NativeHeader("Runtime/Graphics/LightingSettings.h")]
[PreventReadOnlyInstanceModification]
public sealed class LightingSettings : object
{

	[NativeName("EnableBakedLightmaps")]
	public bool bakedGI
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	[NativeName("RealtimeEnvironmentLighting")]
	public bool realtimeEnvironmentLighting
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	[NativeName("EnableRealtimeLightmaps")]
	public bool realtimeGI
	{
		 get { } //Length: 118
		 set { } //Length: 134
	}

	internal bool usingShadowmask
	{
		internal get { } //Length: 118
		internal set { } //Length: 134
	}

	public LightingSettings() { }

	public bool get_bakedGI() { }

	private static bool get_bakedGI_Injected(IntPtr _unity_self) { }

	public bool get_realtimeEnvironmentLighting() { }

	private static bool get_realtimeEnvironmentLighting_Injected(IntPtr _unity_self) { }

	public bool get_realtimeGI() { }

	private static bool get_realtimeGI_Injected(IntPtr _unity_self) { }

	internal bool get_usingShadowmask() { }

	private static bool get_usingShadowmask_Injected(IntPtr _unity_self) { }

	[FreeFunction("GetLightingSettingsPtr")]
	internal static LightingSettings GetActiveSettings() { }

	private static IntPtr GetActiveSettings_Injected() { }

	private static void Internal_Create(LightingSettings self) { }

	[RequiredByNativeCode]
	internal void LightingSettingsDontStripMe() { }

	public void set_bakedGI(bool value) { }

	private static void set_bakedGI_Injected(IntPtr _unity_self, bool value) { }

	public void set_realtimeEnvironmentLighting(bool value) { }

	private static void set_realtimeEnvironmentLighting_Injected(IntPtr _unity_self, bool value) { }

	public void set_realtimeGI(bool value) { }

	private static void set_realtimeGI_Injected(IntPtr _unity_self, bool value) { }

	internal void set_usingShadowmask(bool value) { }

	private static void set_usingShadowmask_Injected(IntPtr _unity_self, bool value) { }

}

