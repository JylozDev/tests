//Type is in global namespace

public class AkMIDIEventCallbackInfo : AkEventCallbackInfo
{
	private IntPtr swigCPtr; //Field offset: 0x28

	public byte byAftertouchNote
	{
		 get { } //Length: 77
	}

	public AkMIDICcTypes byCc
	{
		 get { } //Length: 77
	}

	public byte byCcValue
	{
		 get { } //Length: 77
	}

	public byte byChan
	{
		 get { } //Length: 77
	}

	public byte byChanAftertouchValue
	{
		 get { } //Length: 77
	}

	public byte byNoteAftertouchValue
	{
		 get { } //Length: 77
	}

	public byte byOnOffNote
	{
		 get { } //Length: 77
	}

	public byte byParam1
	{
		 get { } //Length: 77
	}

	public byte byParam2
	{
		 get { } //Length: 77
	}

	public byte byProgramNum
	{
		 get { } //Length: 77
	}

	public AkMIDIEventTypes byType
	{
		 get { } //Length: 77
	}

	public byte byValueLsb
	{
		 get { } //Length: 77
	}

	public byte byValueMsb
	{
		 get { } //Length: 77
	}

	public byte byVelocity
	{
		 get { } //Length: 77
	}

	internal AkMIDIEventCallbackInfo(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMIDIEventCallbackInfo() { }

	protected virtual void Dispose(bool disposing) { }

	public byte get_byAftertouchNote() { }

	public AkMIDICcTypes get_byCc() { }

	public byte get_byCcValue() { }

	public byte get_byChan() { }

	public byte get_byChanAftertouchValue() { }

	public byte get_byNoteAftertouchValue() { }

	public byte get_byOnOffNote() { }

	public byte get_byParam1() { }

	public byte get_byParam2() { }

	public byte get_byProgramNum() { }

	public AkMIDIEventTypes get_byType() { }

	public byte get_byValueLsb() { }

	public byte get_byValueMsb() { }

	public byte get_byVelocity() { }

	internal static IntPtr getCPtr(AkMIDIEventCallbackInfo obj) { }

	internal virtual void setCPtr(IntPtr cPtr) { }

}

