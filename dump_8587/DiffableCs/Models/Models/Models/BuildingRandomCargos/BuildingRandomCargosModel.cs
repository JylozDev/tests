namespace Models.Models.BuildingRandomCargos;

[DefaultMember("Item")]
public class BuildingRandomCargosModel
{
	private readonly Dictionary<LocationRandomCargoDescription, BuildingRandomCargoModel> _models; //Field offset: 0x10

	public BuildingRandomCargoModel Item
	{
		 get { } //Length: 83
	}

	public BuildingRandomCargosModel(ReferenceMapData<LocationRandomCargoDescription, RandomCargoData> cargosData, ReadOnlyEnum<LocationRandomCargoDescription> descriptions) { }

	public BuildingRandomCargoModel get_Item(LocationRandomCargoDescription description) { }

}

