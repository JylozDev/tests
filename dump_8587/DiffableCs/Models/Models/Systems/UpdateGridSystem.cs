namespace Models.Systems;

public class UpdateGridSystem : System<IPositionModel>
{
	private readonly IRegularGrid _grid; //Field offset: 0x38
	private readonly WorldTickData _worldTickData; //Field offset: 0x40

	public UpdateGridSystem(IRegularGrid grid, WorldTickData worldTickData) { }

	protected virtual void Tick(ITick tick) { }

}

