namespace Models.Systems;

public class ClearInterpolatedHitBoxesSystem : IUpdateSystem
{
	private readonly IInterpolatedHitBoxes _interpolatedHitBoxes; //Field offset: 0x10
	private readonly WorldTickData _worldTickData; //Field offset: 0x18

	public ClearInterpolatedHitBoxesSystem(IInterpolatedHitBoxes interpolatedHitBoxes, WorldTickData worldTickData) { }

	public override void Update(ITick tick) { }

}

