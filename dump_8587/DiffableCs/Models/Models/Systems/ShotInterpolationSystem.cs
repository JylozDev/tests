namespace Models.Systems;

[TupleElementNames(new IL2CPP_TYPE_STRING[] {"transformModel", "lastLookDirectionModel", "shotInterpolationModel"})]
public class ShotInterpolationSystem : System<ValueTuple`3<ITransformModel, LastLookDirectionModel, ShotInterpolationModel>>
{

	public ShotInterpolationSystem() { }

	protected virtual void Tick(ITick tick) { }

}

