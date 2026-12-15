//Type is in global namespace

public class AkMIDINoteAftertouch : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public byte byNote
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byValue
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkMIDINoteAftertouch(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMIDINoteAftertouch() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public byte get_byNote() { }

	public byte get_byValue() { }

	internal static IntPtr getCPtr(AkMIDINoteAftertouch obj) { }

	public void set_byNote(byte value) { }

	public void set_byValue(byte value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

