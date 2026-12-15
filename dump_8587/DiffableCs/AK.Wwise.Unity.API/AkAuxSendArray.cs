//Type is in global namespace

[DefaultMember("Item")]
public class AkAuxSendArray : IDisposable
{
	private const int MAX_COUNT = 4; //Field offset: 0x0
	private readonly int SIZE_OF_AKAUXSENDVALUE; //Field offset: 0x10
	private IntPtr m_Buffer; //Field offset: 0x18
	private int m_Count; //Field offset: 0x20

	public bool isFull
	{
		 get { } //Length: 18
	}

	public AkAuxSendValue Item
	{
		 get { } //Length: 197
	}

	public AkAuxSendArray() { }

	public bool Add(GameObject in_listenerGameObj, uint in_AuxBusID, float in_fValue) { }

	public bool Add(uint in_AuxBusID, float in_fValue) { }

	public bool Contains(GameObject in_listenerGameObj, uint in_AuxBusID) { }

	public bool Contains(uint in_AuxBusID) { }

	public int Count() { }

	public override void Dispose() { }

	protected virtual void Finalize() { }

	public bool get_isFull() { }

	public AkAuxSendValue get_Item(int index) { }

	public IntPtr GetBuffer() { }

	private IntPtr GetObjectPtr(int index) { }

	public AKRESULT GetValues(GameObject gameObject) { }

	public void Reset() { }

	public AKRESULT SetValues(GameObject gameObject) { }

}

