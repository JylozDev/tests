namespace Models.Models.RentSign;

public class RentSignInitializeModel
{
	private readonly OrientedPoint _spotPoint; //Field offset: 0x10
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x18

	public RentSignInitializeModel(OrientedPoint spotPoint, CollidersIdData collidersIdData) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel) { }

}

