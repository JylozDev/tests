namespace Models.ReferencesProject.Descriptions.Storage;

public static class StorageDescriptions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InventoryItemDescription <.cctor>b__28_0() { }

		internal InventoryItemDescription <.cctor>b__28_1() { }

		internal InventoryItemDescription <.cctor>b__28_2() { }

		internal InventoryItemDescription <.cctor>b__28_3() { }

		internal InventoryItemDescription <.cctor>b__28_4() { }

		internal InventoryItemDescription <.cctor>b__28_5() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public InventoryCellsSizeDescription inventoryCellsSizeDescription; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal InventoryCellsSizeDescription <New>b__0() { }

	}

	private static readonly Enum<StorageDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly StorageDescription <StorageSmall>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly StorageDescription <StorageMedium>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly StorageDescription <StorageBig>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly StorageDescription <OpenedStorageSmall>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly StorageDescription <OpenedStorageMedium>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly StorageDescription <OpenedStorageBig>k__BackingField; //Field offset: 0x30

	public static ReadOnlyEnum<StorageDescription> Enum
	{
		 get { } //Length: 78
	}

	public static StorageDescription OpenedStorageBig
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static StorageDescription OpenedStorageMedium
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static StorageDescription OpenedStorageSmall
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static StorageDescription StorageBig
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static StorageDescription StorageMedium
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static StorageDescription StorageSmall
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static StorageDescriptions() { }

	private static StorageBoxContext CreateOpenedStorageBigContext() { }

	private static StorageBoxContext CreateOpenedStorageMediumContext() { }

	private static StorageBoxContext CreateOpenedStorageSmallContext() { }

	private static StorageBoxContext CreateStorageBigContext() { }

	private static StorageBoxContext CreateStorageMediumContext() { }

	private static StorageBoxContext CreateStorageSmallContext() { }

	public static ReadOnlyEnum<StorageDescription> get_Enum() { }

	[CompilerGenerated]
	public static StorageDescription get_OpenedStorageBig() { }

	[CompilerGenerated]
	public static StorageDescription get_OpenedStorageMedium() { }

	[CompilerGenerated]
	public static StorageDescription get_OpenedStorageSmall() { }

	[CompilerGenerated]
	public static StorageDescription get_StorageBig() { }

	[CompilerGenerated]
	public static StorageDescription get_StorageMedium() { }

	[CompilerGenerated]
	public static StorageDescription get_StorageSmall() { }

	private static StorageDescription New(string id, Func<InventoryItemDescription> inventoryItemFunc, InventoryCellsSizeDescription inventoryCellsSizeDescription, StorageBoxContext context, bool breachWithoutKey, long breachTime) { }

}

