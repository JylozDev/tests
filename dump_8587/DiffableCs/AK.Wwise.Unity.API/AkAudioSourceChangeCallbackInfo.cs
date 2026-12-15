//Type is in global namespace

public class AkAudioSourceChangeCallbackInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool bOtherAudioPlaying
	{
		 get { } //Length: 77
	}

	internal AkAudioSourceChangeCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkAudioSourceChangeCallbackInfo() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public bool get_bOtherAudioPlaying() { }

	internal static IntPtr getCPtr(AkAudioSourceChangeCallbackInfo obj) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

