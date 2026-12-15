//Type is in global namespace

public class AkMIDIProgramChange : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public byte byProgramNum
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkMIDIProgramChange(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMIDIProgramChange() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public byte get_byProgramNum() { }

	internal static IntPtr getCPtr(AkMIDIProgramChange obj) { }

	public void set_byProgramNum(byte value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

