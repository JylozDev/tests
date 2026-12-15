namespace Utils.WwiseTPSO.Runtime.AudioInput;

public struct AudioInputBufferData
{
	public int WriteIndex; //Field offset: 0x0
	public int ReadIndex; //Field offset: 0x4
	public int IsInitialized; //Field offset: 0x8
	public int IsFormatChanged; //Field offset: 0xC
	public uint Channels; //Field offset: 0x10
	public uint SampleRate; //Field offset: 0x14
	public uint PlayingId; //Field offset: 0x18
	public int IsPlaying; //Field offset: 0x1C
	public int IsPrebuffering; //Field offset: 0x20
	public int IsReadingActiveSamples; //Field offset: 0x24
	public float LastReadingSample; //Field offset: 0x28
	public int WriteCount; //Field offset: 0x2C
	public int ReadCount; //Field offset: 0x30
	public int OverflowCount; //Field offset: 0x34
	public int UnderrunCount; //Field offset: 0x38

}

