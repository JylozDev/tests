namespace OccaSoftware.MotionBlur.Runtime;

internal static class Params
{
	public const string KernelId = "ComputeMotionBlur"; //Field offset: 0x0
	public static int _ScreenTexture; //Field offset: 0x0
	public static int _ScreenSizePx; //Field offset: 0x4
	public static int _DepthSeparationEnabled; //Field offset: 0x8
	public static int _DepthSeparationInverseDistance; //Field offset: 0xC
	public static int _VelocityScale; //Field offset: 0x10
	public static int _MaxSamples; //Field offset: 0x14
	public static int _FrameId; //Field offset: 0x18
	public static int _MotionBlurTarget; //Field offset: 0x1C
	public static int os_MotionBlurMask; //Field offset: 0x20
	public static int _HasMask; //Field offset: 0x24
	public static int _InvertMask; //Field offset: 0x28
	public static int _StrictMask; //Field offset: 0x2C
	public static int _MotionVectorTexture; //Field offset: 0x30

	private static Params() { }

}

