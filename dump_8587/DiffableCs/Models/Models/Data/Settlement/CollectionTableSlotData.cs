namespace Models.Data.Settlement;

public class CollectionTableSlotData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<CollectionItemSlotDescription, IPrimitiveData`1<Int32>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<Int32> <.ctor>b__0_0(CollectionItemSlotDescription _) { }

	}

	[CompilerGenerated]
	private readonly CollectionSlotData <CollectionSlot>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ReferenceMapData<CollectionItemSlotDescription, IPrimitiveData`1<Int32>> <Items>k__BackingField; //Field offset: 0x28

	public CollectionSlotData CollectionSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ReferenceMapData<CollectionItemSlotDescription, IPrimitiveData`1<Int32>> Items
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionTableSlotData() { }

	[CompilerGenerated]
	public CollectionSlotData get_CollectionSlot() { }

	[CompilerGenerated]
	public ReferenceMapData<CollectionItemSlotDescription, IPrimitiveData`1<Int32>> get_Items() { }

}

