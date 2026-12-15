namespace UnityEngine;

[RequireComponent(typeof(Transform))]
[StaticAccessor("AudioListenerBindings", StaticAccessorType::DoubleColon (2))]
public sealed class AudioListener : AudioBehaviour
{

	public AudioListener() { }

	public static void GetOutputData(Single[] samples, int channel) { }

	[NativeThrows]
	private static void GetOutputDataHelper(out Single[] samples, int channel) { }

	private static void GetOutputDataHelper_Injected(out BlittableArrayWrapper samples, int channel) { }

	public static void GetSpectrumData(Single[] samples, int channel, FFTWindow window) { }

	[NativeThrows]
	private static void GetSpectrumDataHelper(out Single[] samples, int channel, FFTWindow window) { }

	private static void GetSpectrumDataHelper_Injected(out BlittableArrayWrapper samples, int channel, FFTWindow window) { }

}

