namespace Models.Utils.Extensions;

public static class TakeLootNodeExtensions
{

	public static bool CanLoot(LootNodeModel lootNodeModel, PlayerRoleDescription role) { }

	public static bool CheckTake(LootNodeModel lootNodeModel, Dictionary<Int32, IInteractEntityModel> interactEntities, IPositionModel positionModel) { }

	public static bool IsTakeLootNodeAnimation(ProlongedInteractionModel prolongedInteraction, PlayerRoleDescription role) { }

	public static bool IsTakeLootNodeDiggingAnimation(ProlongedInteractionModel prolongedInteraction, PlayerRoleDescription role) { }

}

