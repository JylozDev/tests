namespace UnityEngine;

[NativeHeader("Modules/ScreenCapture/Public/CaptureScreenshot.h")]
public static class ScreenCapture
{
	internal enum StereoScreenCaptureMode : int
	{
		LeftEye = 1,
		RightEye = 2,
		BothEyes = 3,
		MotionVectors = 4,
	}


	public static void CaptureScreenshot(string filename) { }

	private static void CaptureScreenshot(string filename, int superSize, StereoScreenCaptureMode CaptureMode) { }

	private static void CaptureScreenshot_Injected(ref ManagedSpanWrapper filename, int superSize, StereoScreenCaptureMode CaptureMode) { }

	public static void CaptureScreenshotIntoRenderTexture(RenderTexture renderTexture) { }

	private static void CaptureScreenshotIntoRenderTexture_Injected(IntPtr renderTexture) { }

}

