namespace UnityEngine.Rendering.Universal;

internal static class PlatformAutoDetect
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PlatformDetectionCache <.cctor>b__14_0() { }

	}

	private sealed class PlatformDetectionCache
	{
		public readonly bool isXRMobile; //Field offset: 0x10
		public readonly bool isShaderAPIMobileDefined; //Field offset: 0x11
		public readonly bool isSwitch; //Field offset: 0x12
		public readonly bool isSwitch2; //Field offset: 0x13
		public readonly bool isRunningOnPowerVRGPU; //Field offset: 0x14

		public PlatformDetectionCache() { }

	}

	private static readonly Lazy<PlatformDetectionCache> platformCache; //Field offset: 0x0

	internal static bool isRunningOnPowerVRGPU
	{
		internal get { } //Length: 121
	}

	internal static bool isShaderAPIMobileDefined
	{
		internal get { } //Length: 121
	}

	internal static bool isSwitch
	{
		internal get { } //Length: 121
	}

	internal static bool isSwitch2
	{
		internal get { } //Length: 121
	}

	internal static bool isXRMobile
	{
		internal get { } //Length: 121
	}

	private static PlatformAutoDetect() { }

	internal static bool get_isRunningOnPowerVRGPU() { }

	internal static bool get_isShaderAPIMobileDefined() { }

	internal static bool get_isSwitch() { }

	internal static bool get_isSwitch2() { }

	internal static bool get_isXRMobile() { }

	internal static void Initialize() { }

	internal static ShEvalMode ShAutoDetect(ShEvalMode mode) { }

}

