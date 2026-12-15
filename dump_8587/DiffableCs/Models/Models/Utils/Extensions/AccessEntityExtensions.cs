namespace Models.Utils.Extensions;

[Extension]
public static class AccessEntityExtensions
{

	[Extension]
	public static bool HasAvailableActions(AccessEntityModel accessEntityModel, PlayerRoleDescription role, ProlongedInteractionModel prolongedInteraction, ComputedLocationDescription location, Dictionary<Int32, StaticLootObjectModel> staticLootObjects) { }

	public static bool IsColliderDisabledByAccessEntity(PhysicsBodiesModel physicsBodiesModel, PhysicsBodyId bodyId) { }

	public static bool IsColliderDisabledByAccessEntity(PhysicsBodyId bodyId, AccessEntityModel accessEntityModel) { }

	[Extension]
	public static bool IsLockedLootObjectAvailable(AccessEntityModel accessEntityModel, PlayerRoleDescription role) { }

	[Extension]
	public static bool IsLockedLootObjectTaken(AccessEntityModel accessEntityModel, ComputedLocationDescription location, Dictionary<Int32, StaticLootObjectModel> staticLootObjects) { }

	[Extension]
	public static bool TryGetLockedLootObject(AccessEntityModel accessEntityModel, ComputedLocationDescription location, Dictionary<Int32, StaticLootObjectModel> staticLootObjects, out StaticLootObjectModel lootObjectModel) { }

	[Extension]
	public static bool TryGetLockingAccessEntity(StaticLootObjectModel lootObjectModel, ComputedLocationDescription location, Dictionary<Int32, AccessEntityModel> accessEntities, out AccessEntityModel accessEntityModel) { }

}

