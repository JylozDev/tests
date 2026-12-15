namespace Models.Models.CryptoWorkbenchInitialize;

public class CryptoWorkbenchInitializeModel
{
	private readonly CryptoWorkbenchPublicModel _model; //Field offset: 0x10
	private readonly HashSet<PhysicsBodyId> _interactIgnoreBodyIds; //Field offset: 0x18
	private readonly CollidersIdData _collidersIdData; //Field offset: 0x20

	public CryptoWorkbenchInitializeModel(CryptoWorkbenchPublicModel model, HashSet<PhysicsBodyId> interactIgnoreBodyIds, CollidersIdData collidersIdData) { }

	public void Initialize(PhysicsSceneModel physicsSceneModel, WorldEntitiesModel worldEntitiesModel, OutbuildingSlotDescription outbuildingSlotDescription) { }

	private void InitializePhysics(PhysicsSceneModel physicsSceneModel) { }

}

