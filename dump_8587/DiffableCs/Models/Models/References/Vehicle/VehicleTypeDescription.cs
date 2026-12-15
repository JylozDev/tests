namespace Models.References.Vehicle;

public class VehicleTypeDescription : EnumItem
{
	private static readonly Enum<VehicleTypeDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly VehicleTypeDescription <Car>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly VehicleTypeDescription <Helicopter>k__BackingField; //Field offset: 0x10

	public static VehicleTypeDescription Car
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<VehicleTypeDescription> Enum
	{
		 get { } //Length: 78
	}

	public static VehicleTypeDescription Helicopter
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static VehicleTypeDescription() { }

	private VehicleTypeDescription(string id) { }

	[CompilerGenerated]
	public static VehicleTypeDescription get_Car() { }

	public static ReadOnlyEnum<VehicleTypeDescription> get_Enum() { }

	[CompilerGenerated]
	public static VehicleTypeDescription get_Helicopter() { }

}

