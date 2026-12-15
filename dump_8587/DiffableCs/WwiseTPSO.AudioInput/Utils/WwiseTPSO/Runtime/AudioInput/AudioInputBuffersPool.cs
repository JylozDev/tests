namespace Utils.WwiseTPSO.Runtime.AudioInput;

internal static class AudioInputBuffersPool
{
	private const int _bufferAlignment = 16; //Field offset: 0x0
	private static readonly Stack<IntPtr> _data; //Field offset: 0x0

	private static AudioInputBuffersPool() { }

	public static void Clear(AudioInputBufferData* data) { }

	public static AudioInputBufferData* Get() { }

	public static void Release(AudioInputBufferData* data) { }

}

