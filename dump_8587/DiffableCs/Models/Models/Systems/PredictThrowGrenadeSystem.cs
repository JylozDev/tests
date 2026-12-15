namespace Models.Systems;

public class PredictThrowGrenadeSystem : System<RequestModel`1<ValueTuple`3<GrenadeDescription, Vector3, Vector3>>>
{

	public PredictThrowGrenadeSystem() { }

	protected virtual void Tick(ITick tick) { }

}

