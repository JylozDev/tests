//Type is in global namespace

public class AkRamp : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public float fNext
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	public float fPrev
	{
		 get { } //Length: 173
		 set { } //Length: 189
	}

	internal AkRamp(IntPtr cPtr, bool cMemoryOwn) { }

	public AkRamp() { }

	public AkRamp(float in_fPrev, float in_fNext) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public float get_fNext() { }

	public float get_fPrev() { }

	internal static IntPtr getCPtr(AkRamp obj) { }

	public void set_fNext(float value) { }

	public void set_fPrev(float value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

