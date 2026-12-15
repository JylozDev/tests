namespace Models.References.Inventory;

public class EquipAmmoOrArmorSlotDescription : EnumItem
{
	private static readonly Enum<EquipAmmoOrArmorSlotDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly EquipAmmoOrArmorSlotDescription <VestArmor>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly EquipAmmoOrArmorSlotDescription <Weapon0Ammo>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly EquipAmmoOrArmorSlotDescription <Weapon1Ammo>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly bool <HasAmmo>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <HasArmor>k__BackingField; //Field offset: 0x21

	public static ReadOnlyEnum<EquipAmmoOrArmorSlotDescription> Enum
	{
		 get { } //Length: 78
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

	public static EquipAmmoOrArmorSlotDescription VestArmor
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipAmmoOrArmorSlotDescription Weapon0Ammo
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipAmmoOrArmorSlotDescription Weapon1Ammo
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static EquipAmmoOrArmorSlotDescription() { }

	private EquipAmmoOrArmorSlotDescription(string id, bool hasAmmo, bool hasArmor) { }

	public static ReadOnlyEnum<EquipAmmoOrArmorSlotDescription> get_Enum() { }

	[CompilerGenerated]
	public bool get_HasAmmo() { }

	[CompilerGenerated]
	public bool get_HasArmor() { }

	[CompilerGenerated]
	public static EquipAmmoOrArmorSlotDescription get_VestArmor() { }

	[CompilerGenerated]
	public static EquipAmmoOrArmorSlotDescription get_Weapon0Ammo() { }

	[CompilerGenerated]
	public static EquipAmmoOrArmorSlotDescription get_Weapon1Ammo() { }

}

