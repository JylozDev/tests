namespace Models.Systems;

public class ClearHitBoxesSystem : IUpdateSystem
{
	private readonly HitBoxesModel _hitBoxes; //Field offset: 0x10

	public ClearHitBoxesSystem(HitBoxesModel hitBoxes) { }

	public override void Update(ITick tick) { }

}

