namespace Models.References.Inventory;

public class EquipSlotDescription : EnumItem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal HashSet<AmmoDescription> <.cctor>b__45_0() { }

		internal HashSet<AmmoDescription> <.cctor>b__45_1() { }

		internal HashSet<AmmoDescription> <.cctor>b__45_2() { }

		internal HashSet<AmmoDescription> <.cctor>b__45_3() { }

		internal HashSet<AmmoDescription> <.cctor>b__45_4() { }

	}

	private static readonly Enum<EquipSlotDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly EquipSlotDescription <Vest>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly EquipSlotDescription <Backpack>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly EquipSlotDescription <Belt>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly EquipSlotDescription <Weapon0>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly EquipSlotDescription <Weapon1>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly EquipSlotType <EquipSlotType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Lazy<HashSet`1<AmmoDescription>> <WeaponsFilterLazy>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly EquipAmmoOrArmorSlotDescription <EquipAmmoOrArmorSlot>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly EquipSlotDelayDescription <DelayDescription>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <HasEquipDelay>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly bool <HasAmmo>k__BackingField; //Field offset: 0x41
	[CompilerGenerated]
	private readonly bool <HasArmor>k__BackingField; //Field offset: 0x42
	[CompilerGenerated]
	private readonly bool <HasArmorOrAmmo>k__BackingField; //Field offset: 0x43

	public static EquipSlotDescription Backpack
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipSlotDescription Belt
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public EquipSlotDelayDescription DelayDescription
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static ReadOnlyEnum<EquipSlotDescription> Enum
	{
		 get { } //Length: 78
	}

	public EquipAmmoOrArmorSlotDescription EquipAmmoOrArmorSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public EquipSlotType EquipSlotType
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasAmmo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasArmor
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasArmorOrAmmo
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool HasEquipDelay
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static EquipSlotDescription Vest
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipSlotDescription Weapon0
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipSlotDescription Weapon1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public HashSet<AmmoDescription> WeaponsFilter
	{
		 get { } //Length: 68
	}

	public Lazy<HashSet`1<AmmoDescription>> WeaponsFilterLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static EquipSlotDescription() { }

	private EquipSlotDescription(string id, EquipSlotType equipSlotType, Lazy<HashSet`1<AmmoDescription>> weaponsFilterLazy, EquipAmmoOrArmorSlotDescription equipAmmoOrArmorSlotDescription, EquipSlotDelayDescription delayDescription) { }

	[CompilerGenerated]
	public static EquipSlotDescription get_Backpack() { }

	[CompilerGenerated]
	public static EquipSlotDescription get_Belt() { }

	[CompilerGenerated]
	public EquipSlotDelayDescription get_DelayDescription() { }

	public static ReadOnlyEnum<EquipSlotDescription> get_Enum() { }

	[CompilerGenerated]
	public EquipAmmoOrArmorSlotDescription get_EquipAmmoOrArmorSlot() { }

	[CompilerGenerated]
	public EquipSlotType get_EquipSlotType() { }

	[CompilerGenerated]
	public bool get_HasAmmo() { }

	[CompilerGenerated]
	public bool get_HasArmor() { }

	[CompilerGenerated]
	public bool get_HasArmorOrAmmo() { }

	[CompilerGenerated]
	public bool get_HasEquipDelay() { }

	[CompilerGenerated]
	public static EquipSlotDescription get_Vest() { }

	[CompilerGenerated]
	public static EquipSlotDescription get_Weapon0() { }

	[CompilerGenerated]
	public static EquipSlotDescription get_Weapon1() { }

	public HashSet<AmmoDescription> get_WeaponsFilter() { }

	[CompilerGenerated]
	public Lazy<HashSet`1<AmmoDescription>> get_WeaponsFilterLazy() { }

}

