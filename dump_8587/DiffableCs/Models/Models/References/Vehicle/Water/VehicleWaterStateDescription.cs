namespace Models.References.Vehicle.Water;

public class VehicleWaterStateDescription : EnumItem
{
	private static readonly Enum<VehicleWaterStateDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly VehicleWaterStateDescription <NotInWater>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly VehicleWaterStateDescription <UnderWater>k__BackingField; //Field offset: 0x10

	public static ReadOnlyEnum<VehicleWaterStateDescription> Enum
	{
		 get { } //Length: 78
	}

	public static VehicleWaterStateDescription NotInWater
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VehicleWaterStateDescription UnderWater
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	private static VehicleWaterStateDescription() { }

	private VehicleWaterStateDescription(string id) { }

	public static ReadOnlyEnum<VehicleWaterStateDescription> get_Enum() { }

	[CompilerGenerated]
	public static VehicleWaterStateDescription get_NotInWater() { }

	[CompilerGenerated]
	public static VehicleWaterStateDescription get_UnderWater() { }

}

