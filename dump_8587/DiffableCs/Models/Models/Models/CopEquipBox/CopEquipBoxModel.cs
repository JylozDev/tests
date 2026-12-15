namespace Models.Models.CopEquipBox;

public class CopEquipBoxModel
{
	[CompilerGenerated]
	private readonly LocationCopEquipBoxDescription <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly InteractableObjectOpenedModel <OpenedModel>k__BackingField; //Field offset: 0x18

	public LocationCopEquipBoxDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public InteractableObjectOpenedModel OpenedModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public CopEquipBoxModel(LocationCopEquipBoxDescription description, IPrimitiveData<Boolean> data) { }

	[CompilerGenerated]
	public LocationCopEquipBoxDescription get_Description() { }

	[CompilerGenerated]
	public InteractableObjectOpenedModel get_OpenedModel() { }

}

