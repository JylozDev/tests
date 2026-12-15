namespace Models.ReferencesProject.Vehicle;

public static class VehicleCollidersDescriptions
{
	private static readonly Enum<VehicleCollidersDescription> _enum; //Field offset: 0x0
	public static VehicleCollidersDescription PoliceCar_1; //Field offset: 0x8
	public static VehicleCollidersDescription PoliceLonghornOutrider_1; //Field offset: 0x10
	public static VehicleCollidersDescription FukurouSpark_1; //Field offset: 0x18
	public static VehicleCollidersDescription FukurouTensa_1; //Field offset: 0x20
	public static VehicleCollidersDescription LonghornVan_1; //Field offset: 0x28
	public static VehicleCollidersDescription LonghornVan_2; //Field offset: 0x30
	public static VehicleCollidersDescription LonghornVan_3; //Field offset: 0x38
	public static VehicleCollidersDescription LonghornVan_4; //Field offset: 0x40
	public static VehicleCollidersDescription LonghornTitan_1; //Field offset: 0x48
	public static VehicleCollidersDescription LonghornTitan_2; //Field offset: 0x50
	public static VehicleCollidersDescription LonghornWild_1; //Field offset: 0x58
	public static VehicleCollidersDescription LonghornWild_2; //Field offset: 0x60
	public static VehicleCollidersDescription LonghornWild_3; //Field offset: 0x68
	public static VehicleCollidersDescription PoliceLonghornWild_1; //Field offset: 0x70
	public static VehicleCollidersDescription RoyalE_1; //Field offset: 0x78
	public static VehicleCollidersDescription RoyalJ_1; //Field offset: 0x80
	public static VehicleCollidersDescription BulettiSoltempra_1; //Field offset: 0x88
	public static VehicleCollidersDescription RomanovR8_1; //Field offset: 0x90

	public static ReadOnlyEnum<VehicleCollidersDescription> Enum
	{
		 get { } //Length: 78
	}

	private static VehicleCollidersDescriptions() { }

	public static ReadOnlyEnum<VehicleCollidersDescription> get_Enum() { }

	public static VehicleCollidersDescription New(string id, TransformHitBoxDescription transformHitBoxDescription, CompoundShape collidersShapeRelativeToPivot, in Vector3 boundingBoxLocalPositionRelativeToPivot, in Vector3 boundingBoxSize) { }

}

