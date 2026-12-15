namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"positionModel", "entityGridModels", "aoiModel"})]
public class UpdateEntityAoiSystem : System<ValueTuple`3<IPositionModel, IEntityGridModels, EntityAoiModel>>
{
	private readonly IRegularGrids _grids; //Field offset: 0x38
	private readonly LocationReplicationGridDescription _locationReplicationGridDescription; //Field offset: 0x40
	private readonly WorldTickData _worldTickData; //Field offset: 0x48

	public UpdateEntityAoiSystem(IRegularGrids grids, LocationReplicationGridDescription locationReplicationGridDescription, WorldTickData worldTickData) { }

	protected virtual void Tick(ITick tick) { }

	private void UpdateEntityGridModel(float x, float y, IRegularGrid grid, EntityGridModel entityGridModel, GridAreasModel gridAreasModel, ReplicationGridLayerDescription replicationGridLayerDescription) { }

}

