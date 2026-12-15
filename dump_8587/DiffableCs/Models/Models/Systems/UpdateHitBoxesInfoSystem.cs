namespace Models.Systems;

public class UpdateHitBoxesInfoSystem : IUpdateSystem
{
	private readonly HitBoxesInfoModel _hitBoxesInfoModel; //Field offset: 0x10

	public UpdateHitBoxesInfoSystem(HitBoxesModel hitBoxesModel) { }

	public override void Update(ITick tick) { }

}

