//Type is in global namespace

public class AkExtent : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public float halfDepth
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float halfHeight
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float halfWidth
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	internal AkExtent(IntPtr cPtr, bool cMemoryOwn) { }

	public AkExtent() { }

	public AkExtent(float in_halfWidth, float in_halfHeight, float in_halfDepth) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public float get_halfDepth() { }

	public float get_halfHeight() { }

	public float get_halfWidth() { }

	internal static IntPtr getCPtr(AkExtent obj) { }

	public void set_halfDepth(float value) { }

	public void set_halfHeight(float value) { }

	public void set_halfWidth(float value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

