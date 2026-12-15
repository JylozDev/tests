//Type is in global namespace

public class AkAudioInterruptionCallbackInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool bEnterInterruption
	{
		 get { } //Length: 77
	}

	internal AkAudioInterruptionCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkAudioInterruptionCallbackInfo() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public bool get_bEnterInterruption() { }

	internal static IntPtr getCPtr(AkAudioInterruptionCallbackInfo obj) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

