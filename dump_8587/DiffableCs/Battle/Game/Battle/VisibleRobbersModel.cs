namespace Game.Battle;

public class VisibleRobbersModel
{
	[CompilerGenerated]
	private readonly MapVisibleEntitiesData <Entities>k__BackingField; //Field offset: 0x10

	public MapVisibleEntitiesData Entities
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VisibleRobbersModel(MapVisibleEntitiesData entities) { }

	[CompilerGenerated]
	public MapVisibleEntitiesData get_Entities() { }

	public bool TryGetVisibleRobber(int entityId, out MapVisibleEntityData visibleEntityData) { }

}

