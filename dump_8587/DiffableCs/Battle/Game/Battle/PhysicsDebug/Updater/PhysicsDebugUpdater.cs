namespace Game.Battle.PhysicsDebug.Updater;

public class PhysicsDebugUpdater : IUpdater
{
	private readonly IUpdater _updater; //Field offset: 0x10
	private readonly ICheatModel _cheatModel; //Field offset: 0x18

	public PhysicsDebugUpdater(PhysicsDebugView view, IRoomConnection roomConnection, IIncomingPhysicsDebugDataModel incomingPhysicsDebugDataModel, CarViewDescriptions carViewDescriptions, HelicopterViewDescriptions helicopterViewDescriptions, CharacterSexesViewDescription characterSexesViewDescription, TimeModel time, IBattleEntitiesModel battleEntitiesModel, PhysicsDebugEnabledModel physicsDebugEnabledModel, IPhysicsDebugModel physicsDebugModel, ICheatModel cheatModel) { }

	public override void Update() { }

}

