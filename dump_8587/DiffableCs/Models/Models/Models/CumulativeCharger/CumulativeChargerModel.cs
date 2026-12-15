namespace Models.Models.CumulativeCharger;

public class CumulativeChargerModel
{
	[CompilerGenerated]
	private readonly LocationCumulativeChargerDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly IPrimitiveModel<Boolean> <ChargeReadyModel>k__BackingField; //Field offset: 0x18

	public IPrimitiveModel<Boolean> ChargeReadyModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationCumulativeChargerDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CumulativeChargerModel(CumulativeChargerData data, LocationCumulativeChargerDescription description) { }

	[CompilerGenerated]
	public IPrimitiveModel<Boolean> get_ChargeReadyModel() { }

	[CompilerGenerated]
	public LocationCumulativeChargerDescription get_Description() { }

	public void Reset() { }

}

