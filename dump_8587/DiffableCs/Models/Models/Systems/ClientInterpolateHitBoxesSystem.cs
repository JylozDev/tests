namespace Models.Systems;

public class ClientInterpolateHitBoxesSystem : InterpolateHitBoxesSystem
{
	private readonly LastSimulatedTickModel _lastSimulatedTickModel; //Field offset: 0x28

	public ClientInterpolateHitBoxesSystem(HitBoxesModel hitBoxesModel, IInterpolatedHitBoxes interpolatedHitBoxes, WorldTickData worldTickData, LastSimulatedTickModel lastSimulatedTickModel) { }

	public virtual void Update(ITick tick) { }

}

