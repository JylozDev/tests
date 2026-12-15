//Type is in global namespace

public class AkMonitoringCallbackInfo : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkMonitorErrorCode errorCode
	{
		 get { } //Length: 77
	}

	public AkMonitorErrorLevel errorLevel
	{
		 get { } //Length: 77
	}

	public ulong gameObjID
	{
		 get { } //Length: 77
	}

	public string message
	{
		 get { } //Length: 123
	}

	public uint playingID
	{
		 get { } //Length: 77
	}

	internal AkMonitoringCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMonitoringCallbackInfo() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkMonitorErrorCode get_errorCode() { }

	public AkMonitorErrorLevel get_errorLevel() { }

	public ulong get_gameObjID() { }

	public string get_message() { }

	public uint get_playingID() { }

	internal static IntPtr getCPtr(AkMonitoringCallbackInfo obj) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

