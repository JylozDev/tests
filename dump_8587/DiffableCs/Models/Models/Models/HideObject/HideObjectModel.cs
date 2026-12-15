namespace Models.Models.HideObject;

public class HideObjectModel
{
	private const int _emptyEntityId = -1; //Field offset: 0x0
	private int _entityId; //Field offset: 0x10
	[CompilerGenerated]
	private readonly LocationHideObjectDescription <Description>k__BackingField; //Field offset: 0x18

	public LocationHideObjectDescription Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		 get { } //Length: 95
	}

	public bool IsEmpty
	{
		 get { } //Length: 8
	}

	public HideObjectModel(LocationHideObjectDescription description) { }

	[CompilerGenerated]
	public LocationHideObjectDescription get_Description() { }

	public int get_EntityId() { }

	public bool get_IsEmpty() { }

	public void Set(int entityId) { }

	public void Unset() { }

}

