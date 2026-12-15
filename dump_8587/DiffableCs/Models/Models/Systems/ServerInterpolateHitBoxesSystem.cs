namespace Models.Systems;

public class ServerInterpolateHitBoxesSystem : InterpolateHitBoxesSystem
{

	public ServerInterpolateHitBoxesSystem(HitBoxesModel hitBoxesModel, IInterpolatedHitBoxes interpolatedHitBoxes, WorldTickData worldTickData) { }

	public virtual void Update(ITick tick) { }

}

