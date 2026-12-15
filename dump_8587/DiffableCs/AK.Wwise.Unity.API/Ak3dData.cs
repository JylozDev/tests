//Type is in global namespace

public class Ak3dData : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public float focus
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public float spread
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public uint uEmitterChannelMask
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public AkTransform xform
	{
		 get { } //Length: 153
		 set { } //Length: 106
	}

	internal Ak3dData(IntPtr cPtr, bool cMemoryOwn) { }

	public Ak3dData() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public float get_focus() { }

	public float get_spread() { }

	public uint get_uEmitterChannelMask() { }

	public AkTransform get_xform() { }

	internal static IntPtr getCPtr(Ak3dData obj) { }

	public void set_focus(float value) { }

	public void set_spread(float value) { }

	public void set_uEmitterChannelMask(uint value) { }

	public void set_xform(AkTransform value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

