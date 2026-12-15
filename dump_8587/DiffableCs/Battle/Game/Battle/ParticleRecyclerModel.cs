namespace Game.Battle;

public class ParticleRecyclerModel
{
	private readonly float _maxSize; //Field offset: 0x10
	private readonly float _minProbability; //Field offset: 0x14
	private readonly float _maxProbability; //Field offset: 0x18
	private readonly float _minProbabilityPlayer; //Field offset: 0x1C
	private readonly float _maxProbabilityPlayer; //Field offset: 0x20
	public readonly Queue<IDisposableContent`1<ParticleSystem>> PlayedParticles; //Field offset: 0x28

	public float Probability
	{
		 get { } //Length: 18
	}

	public float ProbabilityPlayer
	{
		 get { } //Length: 18
	}

	public ParticleRecyclerModel(float maxSize, float minProbability, float maxProbability, float minProbabilityPlayer, float maxProbabilityPlayer) { }

	public float get_Probability() { }

	public float get_ProbabilityPlayer() { }

	private float GetProbability(float minBoundary, float maxBoundary) { }

}

