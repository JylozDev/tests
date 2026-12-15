namespace Models.Data.FurnitureLoot;

public class FurnitureLootEntityInventoryData : CompositeData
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
	private readonly IPrimitiveData<String> <Name>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly IPrimitiveData<String> <ClanTag>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly DictionaryData<Int32, InventoryData> <InventoryPages>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly DictionaryData<Int32, CargoInventoryData> <CargoInventoryPages>k__BackingField; //Field offset: 0x38

	public DictionaryData<Int32, CargoInventoryData> CargoInventoryPages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> ClanTag
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DictionaryData<Int32, InventoryData> InventoryPages
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IPrimitiveData<String> Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public FurnitureLootEntityInventoryData() { }

	[CompilerGenerated]
	public DictionaryData<Int32, CargoInventoryData> get_CargoInventoryPages() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_ClanTag() { }

	[CompilerGenerated]
	public DictionaryData<Int32, InventoryData> get_InventoryPages() { }

	[CompilerGenerated]
	public IPrimitiveData<String> get_Name() { }

}

