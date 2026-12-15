//Type is in global namespace

public class AkMIDIPitchbend : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public byte byValueLsb
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public byte byValueMsb
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkMIDIPitchbend(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMIDIPitchbend() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public byte get_byValueLsb() { }

	public byte get_byValueMsb() { }

	internal static IntPtr getCPtr(AkMIDIPitchbend obj) { }

	public void set_byValueLsb(byte value) { }

	public void set_byValueMsb(byte value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

