namespace Models.References.Inventory;

public class EquipSlotDelayDescription : EnumItem
{
	public static readonly long NoDelayValue; //Field offset: 0x0
	private static readonly Enum<EquipSlotDelayDescription> _enum; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly EquipSlotDelayDescription <PrimaryWeapon>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly EquipSlotDelayDescription <SecondaryWeapon>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly EquipSlotDelayDescription <Vest>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly long <DelayTime>k__BackingField; //Field offset: 0x20

	public long DelayTime
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static ReadOnlyEnum<EquipSlotDelayDescription> Enum
	{
		 get { } //Length: 79
	}

	public static EquipSlotDelayDescription PrimaryWeapon
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipSlotDelayDescription SecondaryWeapon
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipSlotDelayDescription Vest
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static EquipSlotDelayDescription() { }

	private EquipSlotDelayDescription(string id, long delayTime) { }

	[CompilerGenerated]
	public long get_DelayTime() { }

	public static ReadOnlyEnum<EquipSlotDelayDescription> get_Enum() { }

	[CompilerGenerated]
	public static EquipSlotDelayDescription get_PrimaryWeapon() { }

	[CompilerGenerated]
	public static EquipSlotDelayDescription get_SecondaryWeapon() { }

	[CompilerGenerated]
	public static EquipSlotDelayDescription get_Vest() { }

}

