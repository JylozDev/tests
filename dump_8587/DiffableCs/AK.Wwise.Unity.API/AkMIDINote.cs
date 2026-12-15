//Type is in global namespace

public class AkMIDINote : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public byte byNote
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byVelocity
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkMIDINote(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMIDINote() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public byte get_byNote() { }

	public byte get_byVelocity() { }

	internal static IntPtr getCPtr(AkMIDINote obj) { }

	public void set_byNote(byte value) { }

	public void set_byVelocity(byte value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

