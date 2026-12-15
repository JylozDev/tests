//Type is in global namespace

public class AkMIDIGen : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public byte byParam1
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byParam2
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkMIDIGen(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMIDIGen() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public byte get_byParam1() { }

	public byte get_byParam2() { }

	internal static IntPtr getCPtr(AkMIDIGen obj) { }

	public void set_byParam1(byte value) { }

	public void set_byParam2(byte value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

