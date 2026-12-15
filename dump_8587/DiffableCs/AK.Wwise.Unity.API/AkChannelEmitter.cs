//Type is in global namespace

public class AkChannelEmitter : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public AkWorldTransform position
	{
		 get { } //Length: 153
		 set { } //Length: 106
	}

	public uint uInputChannels
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	internal AkChannelEmitter(IntPtr cPtr, bool cMemoryOwn) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public AkWorldTransform get_position() { }

	public uint get_uInputChannels() { }

	internal static IntPtr getCPtr(AkChannelEmitter obj) { }

	public void set_position(AkWorldTransform value) { }

	public void set_uInputChannels(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

