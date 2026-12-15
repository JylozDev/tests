namespace Models.References.Inventory;

public class QuickSlotDescription : EnumItem
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal PocketSlotDescription <.cctor>b__44_0() { }

		internal PocketSlotDescription <.cctor>b__44_1() { }

		internal PocketSlotDescription <.cctor>b__44_2() { }

		internal PocketSlotDescription <.cctor>b__44_3() { }

	}

	private static readonly Enum<QuickSlotDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly QuickSlotDescription <Weapon0>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly QuickSlotDescription <Weapon1>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly QuickSlotDescription <Pocket0>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly QuickSlotDescription <Pocket1>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly QuickSlotDescription <Pocket2>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly QuickSlotDescription <Pocket3>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static readonly QuickSlotDescription <Inventory>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <IsWeapon>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly EquipSlotDescription <WeaponSlot>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly bool <IsPocket>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<PocketSlotDescription> <PocketSlotFunc>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly bool <IsInventory>k__BackingField; //Field offset: 0x40

	public static ReadOnlyEnum<QuickSlotDescription> Enum
	{
		 get { } //Length: 78
	}

	public static QuickSlotDescription Inventory
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public bool IsInventory
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsPocket
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public bool IsWeapon
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static QuickSlotDescription Pocket0
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static QuickSlotDescription Pocket1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static QuickSlotDescription Pocket2
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static QuickSlotDescription Pocket3
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public PocketSlotDescription PocketSlot
	{
		 get { } //Length: 27
	}

	public Func<PocketSlotDescription> PocketSlotFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static QuickSlotDescription Weapon0
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static QuickSlotDescription Weapon1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public EquipSlotDescription WeaponSlot
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static QuickSlotDescription() { }

	private QuickSlotDescription(string id, EquipSlotDescription weaponSlot) { }

	private QuickSlotDescription(string id, Func<PocketSlotDescription> pocketSlotFunc) { }

	private QuickSlotDescription(string id) { }

	public static ReadOnlyEnum<QuickSlotDescription> get_Enum() { }

	[CompilerGenerated]
	public static QuickSlotDescription get_Inventory() { }

	[CompilerGenerated]
	public bool get_IsInventory() { }

	[CompilerGenerated]
	public bool get_IsPocket() { }

	[CompilerGenerated]
	public bool get_IsWeapon() { }

	[CompilerGenerated]
	public static QuickSlotDescription get_Pocket0() { }

	[CompilerGenerated]
	public static QuickSlotDescription get_Pocket1() { }

	[CompilerGenerated]
	public static QuickSlotDescription get_Pocket2() { }

	[CompilerGenerated]
	public static QuickSlotDescription get_Pocket3() { }

	public PocketSlotDescription get_PocketSlot() { }

	[CompilerGenerated]
	public Func<PocketSlotDescription> get_PocketSlotFunc() { }

	[CompilerGenerated]
	public static QuickSlotDescription get_Weapon0() { }

	[CompilerGenerated]
	public static QuickSlotDescription get_Weapon1() { }

	[CompilerGenerated]
	public EquipSlotDescription get_WeaponSlot() { }

}

