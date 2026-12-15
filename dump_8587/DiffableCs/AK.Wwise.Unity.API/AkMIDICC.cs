//Type is in global namespace

public class AkMIDICC : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public byte byCc
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byValue
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkMIDICC(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMIDICC() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public byte get_byCc() { }

	public byte get_byValue() { }

	internal static IntPtr getCPtr(AkMIDICC obj) { }

	public void set_byCc(byte value) { }

	public void set_byValue(byte value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

