namespace Models.Data.Settlement;

public class CollectionSlotData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<IPrimitiveData`1<CollectionDescription>> <>9__0_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal IPrimitiveData<CollectionDescription> <.ctor>b__0_0() { }

	}

	[CompilerGenerated]
	private readonly IPrimitiveData<CollectionDescription> <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly ListData<IPrimitiveData`1<CollectionDescription>> <LastSelectedCollections>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly IPrimitiveData<Int64> <RefreshCooldownEndTs>k__BackingField; //Field offset: 0x30

	public IPrimitiveData<CollectionDescription> Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ListData<IPrimitiveData`1<CollectionDescription>> LastSelectedCollections
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int64> RefreshCooldownEndTs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CollectionSlotData() { }

	[CompilerGenerated]
	public IPrimitiveData<CollectionDescription> get_Description() { }

	[CompilerGenerated]
	public ListData<IPrimitiveData`1<CollectionDescription>> get_LastSelectedCollections() { }

	[CompilerGenerated]
	public IPrimitiveData<Int64> get_RefreshCooldownEndTs() { }

}

