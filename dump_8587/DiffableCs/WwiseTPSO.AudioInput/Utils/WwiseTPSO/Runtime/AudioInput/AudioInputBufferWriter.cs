namespace Utils.WwiseTPSO.Runtime.AudioInput;

public static class AudioInputBufferWriter
{
	private const float _shortToFloat = 3,051758E-05; //Field offset: 0x0
	private const float _maxSampleAmplitude = 0,95; //Field offset: 0x0

	public static void SetFormat(AudioInputBuffer audioInputBuffer, uint channels, uint sampleRate) { }

	public static void Write(AudioInputBuffer audioInputBuffer, Span<Int16> input) { }

}

