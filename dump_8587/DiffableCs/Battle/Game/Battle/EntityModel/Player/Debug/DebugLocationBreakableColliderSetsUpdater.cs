namespace Game.Battle.EntityModel.Player.Debug;

public class DebugLocationBreakableColliderSetsUpdater : IUpdater
{
	private const float _duration = 0,03; //Field offset: 0x0
	private readonly Color[] _colors; //Field offset: 0x10
	private readonly LocationDescription _location; //Field offset: 0x18
	private readonly Dictionary<Int32, BreakableColliderModel> _breakableColliderModels; //Field offset: 0x20
	private readonly List<List`1<Vector3>> _groups; //Field offset: 0x28

	public DebugLocationBreakableColliderSetsUpdater(LocationDescription location, BattleScreenView battleScreenView, WorldEntitiesModel worldEntitiesModel) { }

	private void DrawLabel(string text, Vector3 position, GUIStyle style) { }

	private void DrawLocationBreakableColliderSetDescription(LocationBreakableColliderSetDescription locationBreakableColliderSetDescription, Color color) { }

	private void OnDrawGizmos() { }

	public override void Update() { }

}

