//Type is in global namespace

public class MsgContext : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public bool in_bIsBus
	{
		 get { } //Length: 178
		 set { } //Length: 187
	}

	public ulong in_gameObjID
	{
		 get { } //Length: 173
		 set { } //Length: 188
	}

	public uint in_playingID
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	public uint in_soundID
	{
		 get { } //Length: 173
		 set { } //Length: 186
	}

	internal MsgContext(IntPtr cPtr, bool cMemoryOwn) { }

	public MsgContext() { }

	public MsgContext(uint pId, ulong goId) { }

	public MsgContext(uint pId, ulong goId, uint nodeId) { }

	public MsgContext(uint pId, ulong goId, uint nodeId, bool isBus) { }

	public MsgContext(uint pId) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public bool get_in_bIsBus() { }

	public ulong get_in_gameObjID() { }

	public uint get_in_playingID() { }

	public uint get_in_soundID() { }

	internal static IntPtr getCPtr(MsgContext obj) { }

	public void set_in_bIsBus(bool value) { }

	public void set_in_gameObjID(ulong value) { }

	public void set_in_playingID(uint value) { }

	public void set_in_soundID(uint value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

