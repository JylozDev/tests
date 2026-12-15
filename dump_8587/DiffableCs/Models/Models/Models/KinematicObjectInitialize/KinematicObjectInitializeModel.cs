namespace Models.Models.KinematicObjectInitialize;

public class KinematicObjectInitializeModel
{
	private readonly KinematicObjectModel _model; //Field offset: 0x10
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x18

	public KinematicObjectInitializeModel(KinematicObjectModel model, CollidersIdData collidersIdData) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, in Vector3 position, in Quaternion orientation) { }

}

