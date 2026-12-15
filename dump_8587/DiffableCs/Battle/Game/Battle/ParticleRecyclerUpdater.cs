namespace Game.Battle;

public class ParticleRecyclerUpdater : IUpdater
{
	private readonly ParticleRecyclerModel _particleRecyclerModel; //Field offset: 0x10
	private readonly ParticleSpawner _spawner; //Field offset: 0x18

	public ParticleRecyclerUpdater(ParticleRecyclerModel particleRecyclerModel, ParticleSpawner spawner) { }

	public override void Update() { }

}

