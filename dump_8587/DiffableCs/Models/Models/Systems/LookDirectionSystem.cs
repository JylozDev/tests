namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"lookDirectionInput", "lookDirection", "replicatedLookDirectionModel", "physicsCharacterDescription"})]
public class LookDirectionSystem : System<ValueTuple`4<LookDirectionInputModel, LookDirectionModel, ReplicatedLookDirectionModel, PhysicsCharacterConfig>>
{

	public LookDirectionSystem() { }

	protected virtual void Tick(ITick tick) { }

}

