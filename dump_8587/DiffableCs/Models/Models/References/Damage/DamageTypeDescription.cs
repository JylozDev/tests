namespace Models.References.Damage;

public class DamageTypeDescription : EnumItem
{
	private static readonly Enum<DamageTypeDescription> _enum; //Field offset: 0x0
	public static DamageTypeDescription Gas; //Field offset: 0x8

	public static ReadOnlyEnum<DamageTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	private static DamageTypeDescription() { }

	private DamageTypeDescription(string id) { }

	public static ReadOnlyEnum<DamageTypeDescription> get_Enum() { }

}

