namespace DevToDev.Utils;

internal static class WebGLStorageSync
{

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	private static void Boot() { }

	internal static void Flush() { }

}

