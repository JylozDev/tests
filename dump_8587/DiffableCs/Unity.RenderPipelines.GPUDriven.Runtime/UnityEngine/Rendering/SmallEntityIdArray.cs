namespace UnityEngine.Rendering;

[DefaultMember("Item")]
internal struct SmallEntityIdArray : IDisposable
{
	private FixedList32Bytes<EntityId> m_FixedArray; //Field offset: 0x0
	private UnsafeList<EntityId> m_List; //Field offset: 0x20
	private readonly bool m_IsEmbedded; //Field offset: 0x38
	[CompilerGenerated]
	private bool <Valid>k__BackingField; //Field offset: 0x39
	public readonly int Length; //Field offset: 0x3C

	public EntityId Item
	{
		 get { } //Length: 233
		 set { } //Length: 251
	}

	public private bool Valid
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public SmallEntityIdArray(int length, Allocator allocator) { }

	public override void Dispose() { }

	public EntityId get_Item(int index) { }

	[CompilerGenerated]
	[IsReadOnly]
	public bool get_Valid() { }

	public void set_Item(int index, EntityId value) { }

	[CompilerGenerated]
	private void set_Valid(bool value) { }

}

