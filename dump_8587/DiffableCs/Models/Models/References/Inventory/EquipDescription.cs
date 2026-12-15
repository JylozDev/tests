namespace Models.References.Inventory;

public class EquipDescription
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal WeaponPreset <.cctor>b__39_0() { }

		internal WeaponPreset <.cctor>b__39_1() { }

		internal WeaponPreset <.cctor>b__39_10() { }

		internal WeaponPreset <.cctor>b__39_11() { }

		internal WeaponPreset <.cctor>b__39_12() { }

		internal WeaponPreset <.cctor>b__39_13() { }

		internal WeaponPreset <.cctor>b__39_14() { }

		internal WeaponPreset <.cctor>b__39_15() { }

		internal WeaponPreset <.cctor>b__39_2() { }

		internal WeaponPreset <.cctor>b__39_3() { }

		internal WeaponPreset <.cctor>b__39_4() { }

		internal WeaponPreset <.cctor>b__39_5() { }

		internal WeaponPreset <.cctor>b__39_6() { }

		internal WeaponPreset <.cctor>b__39_7() { }

		internal WeaponPreset <.cctor>b__39_8() { }

		internal WeaponPreset <.cctor>b__39_9() { }

	}

	public static readonly List<EquipDescription> Items; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly EquipDescription <DevelopStart>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly EquipDescription <DevelopRespawn>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private static readonly EquipDescription <PlaytestStart>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private static readonly EquipDescription <PlaytestRespawn>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private static readonly EquipDescription <ProductionStart>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private static readonly EquipDescription <ProductionRespawn>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private static readonly EquipDescription <PerformanceStart>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private static readonly EquipDescription <PerformanceRespawn>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private readonly Func<WeaponPreset> <PrimaryWeaponFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<WeaponPreset> <SecondaryWeaponFunc>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly EquipPresetDescription <EquipPreset>k__BackingField; //Field offset: 0x20

	public static EquipDescription DevelopRespawn
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipDescription DevelopStart
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public EquipPresetDescription EquipPreset
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static EquipDescription PerformanceRespawn
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipDescription PerformanceStart
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipDescription PlaytestRespawn
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipDescription PlaytestStart
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public WeaponPreset PrimaryWeapon
	{
		 get { } //Length: 37
	}

	public Func<WeaponPreset> PrimaryWeaponFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public static EquipDescription ProductionRespawn
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static EquipDescription ProductionStart
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public WeaponPreset SecondaryWeapon
	{
		 get { } //Length: 37
	}

	public Func<WeaponPreset> SecondaryWeaponFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	private static EquipDescription() { }

	private EquipDescription(Func<WeaponPreset> primaryWeaponFunc, Func<WeaponPreset> secondaryWeaponFunc, EquipPresetDescription equipPreset) { }

	[CompilerGenerated]
	public static EquipDescription get_DevelopRespawn() { }

	[CompilerGenerated]
	public static EquipDescription get_DevelopStart() { }

	[CompilerGenerated]
	public EquipPresetDescription get_EquipPreset() { }

	[CompilerGenerated]
	public static EquipDescription get_PerformanceRespawn() { }

	[CompilerGenerated]
	public static EquipDescription get_PerformanceStart() { }

	[CompilerGenerated]
	public static EquipDescription get_PlaytestRespawn() { }

	[CompilerGenerated]
	public static EquipDescription get_PlaytestStart() { }

	public WeaponPreset get_PrimaryWeapon() { }

	[CompilerGenerated]
	public Func<WeaponPreset> get_PrimaryWeaponFunc() { }

	[CompilerGenerated]
	public static EquipDescription get_ProductionRespawn() { }

	[CompilerGenerated]
	public static EquipDescription get_ProductionStart() { }

	public WeaponPreset get_SecondaryWeapon() { }

	[CompilerGenerated]
	public Func<WeaponPreset> get_SecondaryWeaponFunc() { }

}

