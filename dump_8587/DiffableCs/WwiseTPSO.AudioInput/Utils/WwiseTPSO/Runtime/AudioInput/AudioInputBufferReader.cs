namespace Utils.WwiseTPSO.Runtime.AudioInput;

public static class AudioInputBufferReader
{
	private const int _prebufferSize = 4096; //Field offset: 0x0
	private const int _bufferOverflowThreshold = 12288; //Field offset: 0x0
	private const int _samplesToKeepWhenOverflow = 4096; //Field offset: 0x0
	private const int _overflowCrossfadeSize = 256; //Field offset: 0x0
	private const float _activeSampleThreshold = 0,003; //Field offset: 0x0

	public static bool Read(AudioInputBufferData* data, Single* output, int samplesToRead) { }

	public static void StartReading(uint playingId, AudioInputBufferData* data) { }

	public static void StopReading(AudioInputBufferData* data) { }

}

