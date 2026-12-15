namespace Models.References.Weapon;

public class WeaponReloadStateDescription : EnumItem
{
	private static readonly Enum<WeaponReloadStateDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly WeaponReloadStateDescription <Precast>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly WeaponReloadStateDescription <Cast>k__BackingField; //Field offset: 0x10

	public static WeaponReloadStateDescription Cast
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<WeaponReloadStateDescription> Enum
	{
		 get { } //Length: 78
	}

	public static WeaponReloadStateDescription Precast
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static WeaponReloadStateDescription() { }

	private WeaponReloadStateDescription(string id) { }

	[CompilerGenerated]
	public static WeaponReloadStateDescription get_Cast() { }

	public static ReadOnlyEnum<WeaponReloadStateDescription> get_Enum() { }

	[CompilerGenerated]
	public static WeaponReloadStateDescription get_Precast() { }

}

