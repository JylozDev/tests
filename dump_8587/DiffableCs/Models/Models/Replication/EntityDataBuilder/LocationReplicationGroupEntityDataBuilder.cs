namespace Models.Replication.EntityDataBuilder;

public class LocationReplicationGroupEntityDataBuilder : IEntityDataBuilder
{
	private readonly ComputedLocationDescription _computedLocation; //Field offset: 0x10
	private readonly BattleModeDescription _battleMode; //Field offset: 0x18

	public LocationReplicationGroupEntityDataBuilder(ComputedLocationDescription computedLocation, BattleModeDescription battleMode) { }

	public override IData Build(int id) { }

}

