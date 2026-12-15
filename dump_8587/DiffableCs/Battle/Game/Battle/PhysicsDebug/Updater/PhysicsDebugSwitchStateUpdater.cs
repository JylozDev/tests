namespace Game.Battle.PhysicsDebug.Updater;

public class PhysicsDebugSwitchStateUpdater : IUpdater
{
	private readonly PhysicsDebugView _view; //Field offset: 0x10
	private readonly PhysicsDebugModel _model; //Field offset: 0x18

	public PhysicsDebugSwitchStateUpdater(PhysicsDebugView view, PhysicsDebugModel model) { }

	private void FindGameObjectsToHideForDebugMode(List<GameObject> result) { }

	private void FreeDebugMode() { }

	private Material GenerateMaterialForDebug(Color32 color) { }

	private void InitDebugMode() { }

	private void SetEnabledForGameObjects(List<GameObject> gameObjects, bool enabled) { }

	public override void Update() { }

}

