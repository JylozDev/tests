//Type is in global namespace

[DefaultMember("Item")]
public class AkMIDIPostArray
{
	private readonly int m_Count; //Field offset: 0x10
	private readonly int SIZE_OF; //Field offset: 0x14
	private IntPtr m_Buffer; //Field offset: 0x18

	public AkMIDIPost Item
	{
		 get { } //Length: 197
		 set { } //Length: 222
	}

	public AkMIDIPostArray(int size) { }

	public int Count() { }

	protected virtual void Finalize() { }

	public AkMIDIPost get_Item(int index) { }

	public IntPtr GetBuffer() { }

	private IntPtr GetObjectPtr(int index) { }

	public void PostOnEvent(uint in_eventID, GameObject gameObject) { }

	public void PostOnEvent(uint in_eventID, GameObject gameObject, int count) { }

	public void set_Item(int index, AkMIDIPost value) { }

}

