namespace Game.Battle;

[DefaultExecutionOrder(900)]
public class BulletTrailVfxSpawner : MonoBehaviour
{
	[SerializeField]
	private float _maximumParticleTravelDistance; //Field offset: 0x20
	[SerializeField]
	private float _maximumVisibilityDistance; //Field offset: 0x24
	[SerializeField]
	private float _particleLifeTime; //Field offset: 0x28
	[SerializeField]
	private float _farParticleSpeed; //Field offset: 0x2C
	[SerializeField]
	private float _farParticlePercent; //Field offset: 0x30
	[SerializeField]
	private ParticleSystem _normalParticleSystem; //Field offset: 0x38
	[SerializeField]
	private float _farParticlesDistance; //Field offset: 0x40
	[SerializeField]
	private ParticleSystem _farParticleSystem; //Field offset: 0x48
	[SerializeField]
	private float _extraFarParticlesDistance; //Field offset: 0x50
	[SerializeField]
	private ParticleSystem _extraFarParticleSystem; //Field offset: 0x58
	private Vector3 _startPosition; //Field offset: 0x60
	private Vector3 _endPosition; //Field offset: 0x6C
	private int _farParticlesCounter; //Field offset: 0x78

	public BulletTrailVfxSpawner() { }

	public void Emit(Vector3 start, Vector3 end, float currentDistance = 0) { }

	private void OnDisable() { }

	private void OnDrawGizmos() { }

}

