namespace Models.ReferencesProject.Descriptions.Inventory;

public static class AmmoDescriptions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InventoryItemSellPriceModifier <.cctor>b__16_0() { }

		internal InventoryItemSellPriceModifier <.cctor>b__16_1() { }

		internal InventoryItemSellPriceModifier <.cctor>b__16_2() { }

		internal InventoryItemSellPriceModifier <.cctor>b__16_3() { }

	}

	private static readonly Enum<AmmoDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly AmmoDescription <Rifle>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly AmmoDescription <MP>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly AmmoDescription <Shotgun>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly AmmoDescription <Pistol>k__BackingField; //Field offset: 0x20

	public static ReadOnlyEnum<AmmoDescription> Enum
	{
		 get { } //Length: 78
	}

	public static AmmoDescription MP
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static AmmoDescription Pistol
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static AmmoDescription Rifle
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static AmmoDescription Shotgun
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static AmmoDescriptions() { }

	public static ReadOnlyEnum<AmmoDescription> get_Enum() { }

	[CompilerGenerated]
	public static AmmoDescription get_MP() { }

	[CompilerGenerated]
	public static AmmoDescription get_Pistol() { }

	[CompilerGenerated]
	public static AmmoDescription get_Rifle() { }

	[CompilerGenerated]
	public static AmmoDescription get_Shotgun() { }

	private static AmmoDescription New(string id, int basePrice, Func<InventoryItemSellPriceModifier> sellPriceModifierFunc) { }

}

