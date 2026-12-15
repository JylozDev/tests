//Type is in global namespace

public class AkPositioningData : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkBehavioralPositioningData behavioral
	{
		 get { } //Length: 248
		 set { } //Length: 201
	}

	public Ak3dData threeD
	{
		 get { } //Length: 248
		 set { } //Length: 201
	}

	internal AkPositioningData(IntPtr cPtr, bool cMemoryOwn) { }

	public AkPositioningData() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkBehavioralPositioningData get_behavioral() { }

	public Ak3dData get_threeD() { }

	internal static IntPtr getCPtr(AkPositioningData obj) { }

	public void set_behavioral(AkBehavioralPositioningData value) { }

	public void set_threeD(Ak3dData value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

