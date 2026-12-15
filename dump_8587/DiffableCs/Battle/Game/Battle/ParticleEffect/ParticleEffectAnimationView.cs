namespace Game.Battle.ParticleEffect;

public class ParticleEffectAnimationView : MonoBehaviour
{
	private struct ParticleSettings
	{
		[Header("Влияние направления ветра на Velocity")]
		public bool AffectVelocityDirection; //Field offset: 0x0
		[Header("Velocity speedModifier умноженный на силу ветра")]
		public bool AffectSpeedModifier; //Field offset: 0x1
		public Vector2 MinMaxWindSpeedCoeff; //Field offset: 0x4
		[Header("Минимальная и максимальная высота частиц")]
		public bool AffectMultiplierHeight; //Field offset: 0xC
		public Vector2 MinMaxVelocityMultiplierHeight; //Field offset: 0x10
		[Header("Минимум и максимум Emission Burst[0]")]
		public bool AffectEmissionBurst; //Field offset: 0x18
		public Vector2 MinMaxBurst; //Field offset: 0x1C
		[Header("Минимум и максимум Emission Rate")]
		public bool AffectEmissionRate; //Field offset: 0x24
		public Vector2 MinMaxEmissionRate; //Field offset: 0x28
		[Header("Минимальный и максимальный флипбук FPS")]
		public bool AffectFlipbookSpeed; //Field offset: 0x30
		public Vector2 MinMaxFlipbookSpeed; //Field offset: 0x34
		[Header("Минимальный и максимальный размер частицы")]
		public bool AffectSizeMultiplier; //Field offset: 0x3C
		public Vector2 MinMaxSizeMultiplier; //Field offset: 0x40
		[Header("При какой сонаправленности работает эффект (от MinCodirection до 1), иначе работают минимальные значения")]
		public bool AffectCheckCodirection; //Field offset: 0x48
		public Transform ParticleTransform; //Field offset: 0x50
		public bool AbsoluteCodirection; //Field offset: 0x58
		[Range(-1, 1)]
		public float MinCodirection; //Field offset: 0x5C
		[Header("С какой силы ветра начинают работать минимальные значения эффекта")]
		public bool AffectMinStrengthToActivation; //Field offset: 0x60
		[Range(0, 1)]
		public float StrengthForActivation; //Field offset: 0x64
		[Header("Добавляет рандомное число в параметр Time модуля Emission")]
		public bool AffectEmissionTime; //Field offset: 0x68

	}

	[SerializeField]
	private List<ParticleSystem> _particleSystems; //Field offset: 0x20
	[SerializeField]
	private List<ParticleSettings> _particleSystemsSettings; //Field offset: 0x28

	public ParticleEffectAnimationView() { }

	private void Awake() { }

	public void HideParticleSystem() { }

	public void ResetParticleSystem() { }

	public void UpdateParticleSystem() { }

}

