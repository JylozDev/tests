namespace Game.Rendering.SDFEffects;

public static class SDFEffectsSupport
{

	public static bool IsSupported
	{
		 get { } //Length: 64
	}

	public static bool get_IsSupported() { }

	public static bool SupportsKernel(ComputeShader shader, string kernelName) { }

	public static bool SupportsTextureFormat(GraphicsFormat format, bool linearFiltering) { }

}

