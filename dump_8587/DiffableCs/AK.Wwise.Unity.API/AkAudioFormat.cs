//Type is in global namespace

public class AkAudioFormat : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkChannelConfig channelConfig
	{
		 get { } //Length: 154
		 set { } //Length: 104
	}

	public uint uBitsPerSample
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uBlockAlign
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uInterleaveID
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uSampleRate
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uTypeID
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkAudioFormat(IntPtr cPtr, bool cMemoryOwn) { }

	public AkAudioFormat() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkChannelConfig get_channelConfig() { }

	public uint get_uBitsPerSample() { }

	public uint get_uBlockAlign() { }

	public uint get_uInterleaveID() { }

	public uint get_uSampleRate() { }

	public uint get_uTypeID() { }

	public uint GetBitsPerSample() { }

	public uint GetBlockAlign() { }

	internal static IntPtr getCPtr(AkAudioFormat obj) { }

	public uint GetInterleaveID() { }

	public uint GetNumChannels() { }

	public uint GetTypeID() { }

	public void set_channelConfig(AkChannelConfig value) { }

	public void set_uBitsPerSample(uint value) { }

	public void set_uBlockAlign(uint value) { }

	public void set_uInterleaveID(uint value) { }

	public void set_uSampleRate(uint value) { }

	public void set_uTypeID(uint value) { }

	public void SetAll(uint in_uSampleRate, AkChannelConfig in_channelConfig, uint in_uBitsPerSample, uint in_uBlockAlign, uint in_uTypeID, uint in_uInterleaveID) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

