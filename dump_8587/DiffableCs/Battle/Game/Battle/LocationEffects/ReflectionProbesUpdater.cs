namespace Game.Battle.LocationEffects;

public class ReflectionProbesUpdater : IUpdater
{
	private readonly ReflectionProbesCullingController _reflectionProbesCullingController; //Field offset: 0x10

	public ReflectionProbesUpdater(ReflectionProbesCullingController reflectionProbesCullingController) { }

	public override void Update() { }

}

