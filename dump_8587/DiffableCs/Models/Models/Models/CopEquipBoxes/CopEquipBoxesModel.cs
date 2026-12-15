namespace Models.Models.CopEquipBoxes;

[DefaultMember("Item")]
public class CopEquipBoxesModel
{
	private readonly Dictionary<LocationCopEquipBoxDescription, CopEquipBoxModel> _models; //Field offset: 0x10

	public CopEquipBoxModel Item
	{
		 get { } //Length: 83
	}

	public CopEquipBoxesModel(ReadOnlyEnum<LocationCopEquipBoxDescription> descriptions, ReferenceMapData<LocationCopEquipBoxDescription, IPrimitiveData`1<Boolean>> copEquipBoxesData) { }

	public CopEquipBoxModel get_Item(LocationCopEquipBoxDescription description) { }

}

