namespace Models.Models.WorldBuildings;

public class WorldBuildingsModel
{
	private readonly Dictionary<Int32, IBuildingModel> _models; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Dictionary<Int32, IBuildingModel> <BuildingDependEntities>k__BackingField; //Field offset: 0x18

	public Dictionary<Int32, IBuildingModel> BuildingDependEntities
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public WorldBuildingsModel() { }

	public void AddModel(int entityId, IBuildingModel model) { }

	[CompilerGenerated]
	public Dictionary<Int32, IBuildingModel> get_BuildingDependEntities() { }

	public void RemoveModel(int entityId) { }

}

