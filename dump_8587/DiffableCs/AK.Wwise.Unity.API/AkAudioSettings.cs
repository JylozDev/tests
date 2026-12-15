//Type is in global namespace

public class AkAudioSettings : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint uNumSamplesPerFrame
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public uint uNumSamplesPerSecond
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkAudioSettings(IntPtr cPtr, bool cMemoryOwn) { }

	public AkAudioSettings() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public uint get_uNumSamplesPerFrame() { }

	public uint get_uNumSamplesPerSecond() { }

	internal static IntPtr getCPtr(AkAudioSettings obj) { }

	public void set_uNumSamplesPerFrame(uint value) { }

	public void set_uNumSamplesPerSecond(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

