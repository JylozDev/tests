namespace Models.Systems;

public abstract class InterpolateHitBoxesSystem : IUpdateSystem
{
	private readonly IInterpolatedHitBoxes _interpolatedHitBoxes; //Field offset: 0x10
	private readonly WorldTickData _worldTickData; //Field offset: 0x18
	private readonly IHitBoxesDataCollection _hitBoxesDataCollection; //Field offset: 0x20

	protected InterpolateHitBoxesSystem(HitBoxesModel hitBoxesModel, IInterpolatedHitBoxes interpolatedHitBoxes, WorldTickData worldTickData) { }

	protected void Interpolate(long tickPeriod) { }

	public abstract void Update(ITick tick) { }

}

