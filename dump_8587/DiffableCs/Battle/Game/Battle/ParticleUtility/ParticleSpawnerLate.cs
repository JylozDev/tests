namespace Game.Battle.ParticleUtility;

public class ParticleSpawnerLate : MonoBehaviour
{
	[Flags]
	internal enum Modification : int
	{
		None = 0,
		RandomForwardVelocity = 1,
		Burst0 = 2,
	}

	private readonly Dictionary<ParticleSystem, Single> _playingParticles; //Field offset: 0x20
	private readonly HashSet<ParticleSystem> _stoppingParticles; //Field offset: 0x28
	private readonly List<ValueTuple`3<ParticleSystem, Transform, Modification>> _lateEmitted; //Field offset: 0x30

	public ParticleSpawnerLate() { }

	public void CancelEmits(ParticleSystem particleSystem) { }

	public void Emit(ParticleSystem particleSystem, Transform parent, Modification modification = 0) { }

	private void LateUpdate() { }

	private void OnDisable() { }

	public void Play(ParticleSystem particleSystem) { }

	public void Stop(ParticleSystem particleSystem) { }

	private void Update() { }

}

