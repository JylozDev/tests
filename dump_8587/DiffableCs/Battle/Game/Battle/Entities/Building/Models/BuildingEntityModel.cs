namespace Game.Battle.Entities.Building.Models;

public class BuildingEntityModel : EntityModel
{
	[CompilerGenerated]
	private readonly IBuildingModel <ServerModel>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly BuildingClientModel <ClientModel>k__BackingField; //Field offset: 0x20

	public BuildingClientModel ClientModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IBuildingModel ServerModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BuildingEntityModel(int id, IBuildingModel serverModel, LocationDescription locationDescription, SectorDescription sectorDescription, BattleModeDescription battleMode, RegionUserSettlementModel settlementModel) { }

	[CompilerGenerated]
	public BuildingClientModel get_ClientModel() { }

	[CompilerGenerated]
	public IBuildingModel get_ServerModel() { }

}

