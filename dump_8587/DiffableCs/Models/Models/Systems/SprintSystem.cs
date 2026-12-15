namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"sprintRequest", "sprintModel", "interruptModel"})]
public class SprintSystem : System<ValueTuple`3<RequestModel`1<SprintInputDescription>, SprintModel, CharacterInterruptModel>>
{
	private readonly IWorldInterruptModel _worldInterruptModel; //Field offset: 0x38

	public SprintSystem(IWorldInterruptModel worldInterruptModel) { }

	protected virtual void Tick(ITick tick) { }

}

