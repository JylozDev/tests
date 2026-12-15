//Type is in global namespace

public class AkMIDIWwiseCmd : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint uArg
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public ushort uCmd
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	internal AkMIDIWwiseCmd(IntPtr cPtr, bool cMemoryOwn) { }

	public AkMIDIWwiseCmd() { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public uint get_uArg() { }

	public ushort get_uCmd() { }

	internal static IntPtr getCPtr(AkMIDIWwiseCmd obj) { }

	public void set_uArg(uint value) { }

	public void set_uCmd(ushort value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

