//Type is in global namespace

public class AkAuxSendValue : IDisposable
{
	private IntPtr swigCPtr; //Field offset: 0x10
	protected bool swigCMemOwn; //Field offset: 0x18

	public uint auxBusID
	{
		 get { } //Length: 77
		 set { } //Length: 91
	}

	public float fControlValue
	{
		 get { } //Length: 77
		 set { } //Length: 94
	}

	public ulong listenerID
	{
		 get { } //Length: 77
		 set { } //Length: 93
	}

	internal AkAuxSendValue(IntPtr cPtr, bool cMemoryOwn) { }

	public override void Dispose() { }

	protected override void Dispose(bool disposing) { }

	protected virtual void Finalize() { }

	public uint get_auxBusID() { }

	public float get_fControlValue() { }

	public ulong get_listenerID() { }

	internal static IntPtr getCPtr(AkAuxSendValue obj) { }

	public static int GetSizeOf() { }

	public bool IsSame(ulong listener, uint id) { }

	public bool IsSame(GameObject listener, uint id) { }

	public void Set(ulong listener, uint id, float value) { }

	public void Set(GameObject listener, uint id, float value) { }

	public void set_auxBusID(uint value) { }

	public void set_fControlValue(float value) { }

	public void set_listenerID(ulong value) { }

	internal override void setCPtr(IntPtr cPtr) { }

}

