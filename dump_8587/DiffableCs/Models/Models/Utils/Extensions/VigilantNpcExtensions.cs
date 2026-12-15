namespace Models.Utils.Extensions;

public static class VigilantNpcExtensions
{

	public static bool CanHandsUp(VigilantNpcModel model) { }

	public static bool CanInteract(WorldEntitiesModel worldEntitiesModel, VigilantNpcModel model) { }

	public static bool CanScanZone(VigilantNpcModel model) { }

	public static bool IsAlive(VigilantNpcModel model) { }

	public static bool IsAliveNpc(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId, out VigilantNpcModel vigilantNpcModel) { }

	public static bool IsNpcInAlarmedBuilding(WorldEntitiesModel worldEntitiesModel, VigilantNpcModel model) { }

	public static bool IsVigilantNpc(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

}

