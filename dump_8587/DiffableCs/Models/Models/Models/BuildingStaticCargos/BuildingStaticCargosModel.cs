namespace Models.Models.BuildingStaticCargos;

[DefaultMember("Item")]
public class BuildingStaticCargosModel
{
	private readonly Dictionary<LocationStaticCargoDescription, BuildingStaticCargoModel> _models; //Field offset: 0x10

	public BuildingStaticCargoModel Item
	{
		 get { } //Length: 83
	}

	public BuildingStaticCargosModel(ReferenceMapData<LocationStaticCargoDescription, IPrimitiveData`1<Boolean>> cargosData, ReadOnlyEnum<LocationStaticCargoDescription> descriptions) { }

	public BuildingStaticCargoModel get_Item(LocationStaticCargoDescription description) { }

}

