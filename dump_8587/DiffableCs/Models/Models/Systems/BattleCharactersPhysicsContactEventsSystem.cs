namespace Models.Systems;

public class BattleCharactersPhysicsContactEventsSystem : System<IEventsSet`1<BattleCharacterContactEventData>>
{
	private readonly PhysicsSceneModel _physicsSceneModel; //Field offset: 0x38
	private readonly PhysicsBodiesModel _physicsBodiesModel; //Field offset: 0x40

	public BattleCharactersPhysicsContactEventsSystem(PhysicsSceneModel physicsSceneModel, PhysicsBodiesModel physicsBodiesModel) { }

	private void HandleBodiesContactEvents() { }

	protected virtual void Tick(ITick tick) { }

}

