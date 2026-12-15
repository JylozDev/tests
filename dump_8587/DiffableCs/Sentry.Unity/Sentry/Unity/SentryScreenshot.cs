namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
internal static class SentryScreenshot
{

	public static Texture2D CreateNewScreenshotTexture2D(SentryUnityOptions options) { }

	internal static Texture2D CreateNewScreenshotTexture2D(SentryUnityOptions options, int width, int height) { }

	internal static int GetTargetResolution(ScreenshotQuality quality) { }

}

