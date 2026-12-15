namespace Game.Battle.BreakableCollider;

public class BreakableColliderHitTypeViewDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<BreakableColliderHitTypeDescription> <Identified>k__BackingField; //Field offset: 0x10
	[Tooltip("Сила разброса")]
	public float SpreadPower; //Field offset: 0x18
	[Tooltip("Радиус разброса")]
	public float SpreadRadius; //Field offset: 0x1C
	[Tooltip("Сила толчка")]
	public float PushPower; //Field offset: 0x20
	[Tooltip("Радиус толчка")]
	public float PushPowerRadius; //Field offset: 0x24
	[Tooltip("Дополнительная сила")]
	public float AdditionalPushPower; //Field offset: 0x28
	[Tooltip("Радиус дополнительной силы")]
	public float AdditionalPushPowerRadius; //Field offset: 0x2C
	[Tooltip("Граница рендеринга")]
	public float BoundSize; //Field offset: 0x30
	[Tooltip("Время остановки движения")]
	public float PushFalloff; //Field offset: 0x34
	[Tooltip("Сила толчка по вертикальной оси")]
	public float GradientPush; //Field offset: 0x38
	[Tooltip("Минимальная сила толчка по вертикальной оси")]
	public float GradientPushRandomMin; //Field offset: 0x3C
	[Tooltip("Максимальная сила толчка по вертикальной оси")]
	public float GradientPushRandomMax; //Field offset: 0x40
	[Tooltip("Сила вращения")]
	public float GradientPushRotation; //Field offset: 0x44
	[Tooltip("Время остановки вращения")]
	public float GradientPushRotationFalloff; //Field offset: 0x48
	[Tooltip("Минимальная сила вращения")]
	public float MinRotation; //Field offset: 0x4C
	[Tooltip("Максимальная сила вращения")]
	public float MaxRotation; //Field offset: 0x50
	[Tooltip("Модификаторы вращения по осям вращения")]
	public Vector3 GradientPushAxisRotation; //Field offset: 0x54
	[Tooltip("Ширина функции замедления времени (для того, что б задерживать  партиклы в верхней точке)")]
	public float SlowMotionWidth; //Field offset: 0x60
	[Tooltip("Оффсет функции замедления времени")]
	public float SlowMotionOffset; //Field offset: 0x64
	[Tooltip("Амплитуда функции замедления времени")]
	public float SlowMotionAmplitude; //Field offset: 0x68
	[Tooltip("Индекс анимации для VAT шейдера")]
	public float AnimationIndex; //Field offset: 0x6C

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<BreakableColliderHitTypeDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BreakableColliderHitTypeViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<BreakableColliderHitTypeDescription> get_Identified() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<BreakableColliderHitTypeDescription> value) { }

}

