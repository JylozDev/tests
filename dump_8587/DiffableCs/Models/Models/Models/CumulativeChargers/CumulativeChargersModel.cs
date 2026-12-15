namespace Models.Models.CumulativeChargers;

[DefaultMember("Item")]
public class CumulativeChargersModel
{
	private readonly Dictionary<LocationCumulativeChargerDescription, CumulativeChargerModel> _models; //Field offset: 0x10

	public CumulativeChargerModel Item
	{
		 get { } //Length: 83
	}

	public CumulativeChargersModel(ReferenceMapData<LocationCumulativeChargerDescription, CumulativeChargerData> cumulativeChargersData, ReadOnlyEnum<LocationCumulativeChargerDescription> descriptions) { }

	public CumulativeChargerModel get_Item(LocationCumulativeChargerDescription description) { }

	public void Reset() { }

}

