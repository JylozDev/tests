namespace Models.Data;

public class LocationReplicationGroupData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, LootNodeData> <>9__0_0; //Field offset: 0x8
		public static Func<Int32, IPrimitiveData`1<Boolean>> <>9__0_1; //Field offset: 0x10
		public static Func<Int32, RandomLootObjectData> <>9__0_2; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal LootNodeData <.ctor>b__0_0(int _) { }

		internal IPrimitiveData<Boolean> <.ctor>b__0_1(int _) { }

		internal RandomLootObjectData <.ctor>b__0_2(int _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass0_0
	{
		public ComputedLocationDescription computedLocation; //Field offset: 0x10
		public Int32[] pointOfInterestEntityIds; //Field offset: 0x18

		public <>c__DisplayClass0_0() { }

		internal PointOfInterestData <.ctor>b__3(int index) { }

	}

	[CompilerGenerated]
	private readonly LocationReplicationGroupDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DictionaryData<Int32, LootNodeData> <LootNodeStates>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DictionaryData<Int32, IPrimitiveData`1<Boolean>> <StaticLootObjectStates>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly DictionaryData<Int32, RandomLootObjectData> <RandomLootObjectStates>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly DictionaryData<Int32, PointOfInterestData> <PointOfInterestStates>k__BackingField; //Field offset: 0x40

	public LocationReplicationGroupDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, LootNodeData> LootNodeStates
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, PointOfInterestData> PointOfInterestStates
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, RandomLootObjectData> RandomLootObjectStates
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, IPrimitiveData`1<Boolean>> StaticLootObjectStates
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationReplicationGroupData(LocationReplicationGroupDescription description, ComputedLocationDescription computedLocation, BattleModeDescription battleMode) { }

	private DictionaryData<Int32, TValue> AddGroupStates(string name, int count, Func<Int32, TValue> build) { }

	[CompilerGenerated]
	public LocationReplicationGroupDescription get_Description() { }

	[CompilerGenerated]
	public DictionaryData<Int32, LootNodeData> get_LootNodeStates() { }

	[CompilerGenerated]
	public DictionaryData<Int32, PointOfInterestData> get_PointOfInterestStates() { }

	[CompilerGenerated]
	public DictionaryData<Int32, RandomLootObjectData> get_RandomLootObjectStates() { }

	[CompilerGenerated]
	public DictionaryData<Int32, IPrimitiveData`1<Boolean>> get_StaticLootObjectStates() { }

}

