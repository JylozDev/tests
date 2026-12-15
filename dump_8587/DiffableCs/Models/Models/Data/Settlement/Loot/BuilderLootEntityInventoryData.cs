namespace Models.Data.Settlement.Loot;

public class BuilderLootEntityInventoryData : CompositeData
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<Int32, InventoryData> <>9__0_0; //Field offset: 0x8
		public static Func<Int32, CargoInventoryData> <>9__0_1; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal InventoryData <.ctor>b__0_0(int _) { }

		internal CargoInventoryData <.ctor>b__0_1(int _) { }

	}

	[CompilerGenerated]
	private readonly BuilderLootDescription <Description>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly DictionaryData<Int32, InventoryData> <InventoryPages>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DictionaryData<Int32, CargoInventoryData> <CargoInventoryPages>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly IPrimitiveData<Int32> <StartEntityId>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <OwnerNickname>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <OwnerClanTag>k__BackingField; //Field offset: 0x48

	public DictionaryData<Int32, CargoInventoryData> CargoInventoryPages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderLootDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, InventoryData> InventoryPages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> OwnerClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> OwnerNickname
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<Int32> StartEntityId
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuilderLootEntityInventoryData(BuilderLootDescription description) { }

	public BuilderLootEntityInventoryData(BuilderLootDescription description, DictionaryData<Int32, InventoryData> inventoryPages, DictionaryData<Int32, CargoInventoryData> cargoInventoryPages, IPrimitiveData<String> ownerNickname, IPrimitiveData<String> ownerClanTag) { }

	[CompilerGenerated]
	public DictionaryData<Int32, CargoInventoryData> get_CargoInventoryPages() { }

	[CompilerGenerated]
	public BuilderLootDescription get_Description() { }

	[CompilerGenerated]
	public DictionaryData<Int32, InventoryData> get_InventoryPages() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_OwnerClanTag() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_OwnerNickname() { }

	[CompilerGenerated]
	public IPrimitiveData<Int32> get_StartEntityId() { }

}

