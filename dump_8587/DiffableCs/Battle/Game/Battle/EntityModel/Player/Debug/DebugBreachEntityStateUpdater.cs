namespace Game.Battle.EntityModel.Player.Debug;

public class DebugBreachEntityStateUpdater : IUpdater
{
	private readonly int _id; //Field offset: 0x10
	private readonly BreachStateEntityModel _breachStateEntityModel; //Field offset: 0x18
	private readonly IPositionModel _positionModel; //Field offset: 0x20
	private readonly IDataModels _dataModels; //Field offset: 0x28
	private readonly IBattleEntitiesModel _battleEntitiesModel; //Field offset: 0x30
	private readonly GUIStyle _style; //Field offset: 0x38
	private readonly INow _serverNow; //Field offset: 0x40
	private bool _canUpdate; //Field offset: 0x48

	public DebugBreachEntityStateUpdater(int id, BreachStateEntityModel breachStateEntityModel, IPositionModel positionModel, BattleScreenView battleScreenView, TimeModel timeModel) { }

	private void DrawLabel() { }

	private void OnDrawGizmos() { }

	public override void Update() { }

}

