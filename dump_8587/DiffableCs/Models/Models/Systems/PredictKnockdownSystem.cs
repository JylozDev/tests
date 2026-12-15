namespace Models.Systems;

public class PredictKnockdownSystem : System<KnockdownModel>
{

	public PredictKnockdownSystem() { }

	protected virtual void Tick(ITick tick) { }

}

