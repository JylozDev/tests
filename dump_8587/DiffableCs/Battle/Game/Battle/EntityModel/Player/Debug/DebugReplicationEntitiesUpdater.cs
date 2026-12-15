namespace Game.Battle.EntityModel.Player.Debug;

public class DebugReplicationEntitiesUpdater : IUpdater
{
	private readonly IDataModels _dataModels; //Field offset: 0x10
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x18
	private readonly GUIStyle _style; //Field offset: 0x20

	public DebugReplicationEntitiesUpdater(IDataModels dataModels, IBattleEntitiesModel battleEntitiesModel, BattleScreenView battleScreenView) { }

	private void DrawEntity(int entityId, Vector3 position, string entityType) { }

	private void DrawEntity(int entityId, Vector3 position, string entityType) { }

	private void DrawLabel(Vector3 textPosition, int entityId, string entityType) { }

	private void OnDrawGizmos() { }

	public override void Update() { }

}

