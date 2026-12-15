namespace Game.Battle.Entities.Plot;

public static class ClientMoneyLaunderingRules
{

	public static void GetLaunderingModelsByEntityId(int entityId, IBattleEntitiesModel battleEntities, out ClientMoneyWorkbenchModel clientWorkbench) { }

	public static bool IsLaunderingActionExceedsLaunderingCap(IItemMoveContext itemMoveContext, int entityId, IBattleEntitiesModel battleEntities) { }

	public static bool IsLaunderingActionExceedsLaunderingCap(IItemMoveContext itemMoveContext, ClientMoneyWorkbenchModel model) { }

}

