namespace Game.Battle.Car;

public class CarViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CarDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReference _prefab; //Field offset: 0x18
	[SerializeField]
	private AssetReference _exhaustSmokeVfx; //Field offset: 0x20
	[CompilerGenerated]
	private LoadedComponentContent<CarEntityView> <EntityView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private PooledLoadedComponentContent<ExhaustSmokeVfx> <ExhaustSmoke>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <InteractDistance>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[Range(0, 10)]
	[SerializeField]
	[Tooltip("Дистанция камеры при нулевой скорости")]
	private float <CameraMinDistance>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[SerializeField]
	private float <WheelMaxRollPerFrame>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private float <WheelRollSlippingAngularAcceleration>k__BackingField; //Field offset: 0x44
	[CompilerGenerated]
	[SerializeField]
	private float <WheelRollSlowDownAngularAcceleration>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Визуальное дополнительное смещение колес передней оси вдоль подвески (значение >0 значит, что колесо сдвигается ближе к земле; <0 ближе к автомобилю)")]
	private float <ForwardAxleWheelsSuspensionVerticalOffset>k__BackingField; //Field offset: 0x4C
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Визуальное дополнительное смещение колес задней оси вдоль подвески (значение >0 значит, что колесо сдвигается ближе к земле; <0 ближе к автомобилю)")]
	private float <BackwardAxleWheelsSuspensionVerticalOffset>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Визуальный дополнительный наклон колес в градусах (изменение в сторону >0 => \\/; изменение в сторону <0 => /\\)")]
	private float <WheelsDefaultCamberAngleDegree>k__BackingField; //Field offset: 0x54
	[CompilerGenerated]
	private float <WheelsDefaultCamberAngleRad>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private CarEngineViewDescription <Engine>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	[SerializeField]
	private Switch <CarType>k__BackingField; //Field offset: 0x68
	[SerializeField]
	[Tooltip("Посадочные места, где нет двери для анимации персонажа при посадке")]
	private IdentifiedProperty<VehicleSeatSlotDescription>[] _noDoorsSeats; //Field offset: 0x70
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <CharacteristicSpeed>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <CharacteristicAcceleration>k__BackingField; //Field offset: 0x7C
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <CharacteristicHandling>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	[SerializeField]
	private WheelDrive <WheelDrive>k__BackingField; //Field offset: 0x84
	[CompilerGenerated]
	[Header("Skid parameters")]
	[SerializeField]
	private float <SkidVelocityThreshold>k__BackingField; //Field offset: 0x88
	[CompilerGenerated]
	[SerializeField]
	private float <SlipAngleThreshold>k__BackingField; //Field offset: 0x8C
	[CompilerGenerated]
	[SerializeField]
	private float <SkidTrailLifetime>k__BackingField; //Field offset: 0x90
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <DampingBySpeed>k__BackingField; //Field offset: 0x98
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Радиус окружности по которой ходит и наклоняется колесо в зависимости от хода подвески. Чем меньше радиус, тем сильнее заметен поворот и смещение при меньших изменениях длины пружины.")]
	private float <CamberRadius>k__BackingField; //Field offset: 0xA0
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <NoiseAmplitudeGainCurve>k__BackingField; //Field offset: 0xA8
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <NoiseFrequencyGainCurve>k__BackingField; //Field offset: 0xB0
	private HashSet<String> _noDoorsSeatsIds; //Field offset: 0xB8
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Погрешность хода подвески для определения состояния - находится ли колесо на лимите сжатия или нет. Чем ближе значение к 0, тем меньше диапазон, который можно воспринимать как лимит подвески. Пример: rest позиция хода = 0.3, ход подвески вверх по справочнику = 0.1, т.е. реальный лимит подвески будет на длине 0.2, но из-за погрешностей вычислений и в целом погрешностей игровых ситуаций может так получится, что длина будет равна 0.2001 и это не будет считаться лимитом. Для этого и нужно это значение, чтобы сгладить такие вещи.")]
	private float <SuspensionLimitCollisionThreshold>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[Header("LOD Distance")]
	[SerializeField]
	private float <FarLODDistance>k__BackingField; //Field offset: 0xC4
	[CompilerGenerated]
	[SerializeField]
	private float <MidLODDistance>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[SerializeField]
	private float <CloseLODDistance>k__BackingField; //Field offset: 0xCC
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0xD0

	public private float BackwardAxleWheelsSuspensionVerticalOffset
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CamberRadius
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float CameraMinDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Switch CarType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float CharacteristicAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CharacteristicHandling
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float CharacteristicSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CloseLODDistance
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AnimationCurve DampingBySpeed
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private CarEngineViewDescription Engine
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<CarEntityView> EntityView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<ExhaustSmokeVfx> ExhaustSmoke
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float FarLODDistance
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float ForwardAxleWheelsSuspensionVerticalOffset
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CarDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float InteractDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float MidLODDistance
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private AnimationCurve NoiseAmplitudeGainCurve
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private AnimationCurve NoiseFrequencyGainCurve
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private float SkidTrailLifetime
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 591
	}

	public private float SkidVelocityThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float SlipAngleThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private float SuspensionLimitCollisionThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 9
		[CompilerGenerated]
		private set { } //Length: 9
	}

	public private WheelDrive WheelDrive
	{
		[CompilerGenerated]
		 get { } //Length: 7
		[CompilerGenerated]
		private set { } //Length: 7
	}

	public private float WheelMaxRollPerFrame
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float WheelRollSlippingAngularAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float WheelRollSlowDownAngularAcceleration
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float WheelsDefaultCamberAngleDegree
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float WheelsDefaultCamberAngleRad
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public CarViewDescription() { }

	[CompilerGenerated]
	public float get_BackwardAxleWheelsSuspensionVerticalOffset() { }

	[CompilerGenerated]
	public float get_CamberRadius() { }

	[CompilerGenerated]
	public float get_CameraMinDistance() { }

	[CompilerGenerated]
	public Switch get_CarType() { }

	[CompilerGenerated]
	public float get_CharacteristicAcceleration() { }

	[CompilerGenerated]
	public float get_CharacteristicHandling() { }

	[CompilerGenerated]
	public float get_CharacteristicSpeed() { }

	[CompilerGenerated]
	public float get_CloseLODDistance() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public AnimationCurve get_DampingBySpeed() { }

	[CompilerGenerated]
	public CarEngineViewDescription get_Engine() { }

	[CompilerGenerated]
	public LoadedComponentContent<CarEntityView> get_EntityView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<ExhaustSmokeVfx> get_ExhaustSmoke() { }

	[CompilerGenerated]
	public float get_FarLODDistance() { }

	[CompilerGenerated]
	public float get_ForwardAxleWheelsSuspensionVerticalOffset() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CarDescription> get_Identified() { }

	[CompilerGenerated]
	public float get_InteractDistance() { }

	[CompilerGenerated]
	public float get_MidLODDistance() { }

	[CompilerGenerated]
	public AnimationCurve get_NoiseAmplitudeGainCurve() { }

	[CompilerGenerated]
	public AnimationCurve get_NoiseFrequencyGainCurve() { }

	[CompilerGenerated]
	public float get_SkidTrailLifetime() { }

	[CompilerGenerated]
	public float get_SkidVelocityThreshold() { }

	[CompilerGenerated]
	public float get_SlipAngleThreshold() { }

	[CompilerGenerated]
	public float get_SuspensionLimitCollisionThreshold() { }

	[CompilerGenerated]
	public WheelDrive get_WheelDrive() { }

	[CompilerGenerated]
	public float get_WheelMaxRollPerFrame() { }

	[CompilerGenerated]
	public float get_WheelRollSlippingAngularAcceleration() { }

	[CompilerGenerated]
	public float get_WheelRollSlowDownAngularAcceleration() { }

	[CompilerGenerated]
	public float get_WheelsDefaultCamberAngleDegree() { }

	[CompilerGenerated]
	public float get_WheelsDefaultCamberAngleRad() { }

	public bool NeedCharacterDoorAnim(VehicleSeatSlotDescription seat) { }

	[CompilerGenerated]
	private void set_BackwardAxleWheelsSuspensionVerticalOffset(float value) { }

	[CompilerGenerated]
	private void set_CamberRadius(float value) { }

	[CompilerGenerated]
	private void set_CameraMinDistance(float value) { }

	[CompilerGenerated]
	private void set_CarType(Switch value) { }

	[CompilerGenerated]
	private void set_CharacteristicAcceleration(float value) { }

	[CompilerGenerated]
	private void set_CharacteristicHandling(float value) { }

	[CompilerGenerated]
	private void set_CharacteristicSpeed(float value) { }

	[CompilerGenerated]
	private void set_CloseLODDistance(float value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_DampingBySpeed(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_Engine(CarEngineViewDescription value) { }

	[CompilerGenerated]
	private void set_EntityView(LoadedComponentContent<CarEntityView> value) { }

	[CompilerGenerated]
	private void set_ExhaustSmoke(PooledLoadedComponentContent<ExhaustSmokeVfx> value) { }

	[CompilerGenerated]
	private void set_FarLODDistance(float value) { }

	[CompilerGenerated]
	private void set_ForwardAxleWheelsSuspensionVerticalOffset(float value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CarDescription> value) { }

	[CompilerGenerated]
	private void set_InteractDistance(float value) { }

	[CompilerGenerated]
	private void set_MidLODDistance(float value) { }

	[CompilerGenerated]
	private void set_NoiseAmplitudeGainCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_NoiseFrequencyGainCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_SkidTrailLifetime(float value) { }

	[CompilerGenerated]
	private void set_SkidVelocityThreshold(float value) { }

	[CompilerGenerated]
	private void set_SlipAngleThreshold(float value) { }

	[CompilerGenerated]
	private void set_SuspensionLimitCollisionThreshold(float value) { }

	[CompilerGenerated]
	private void set_WheelDrive(WheelDrive value) { }

	[CompilerGenerated]
	private void set_WheelMaxRollPerFrame(float value) { }

	[CompilerGenerated]
	private void set_WheelRollSlippingAngularAcceleration(float value) { }

	[CompilerGenerated]
	private void set_WheelRollSlowDownAngularAcceleration(float value) { }

	[CompilerGenerated]
	private void set_WheelsDefaultCamberAngleDegree(float value) { }

	[CompilerGenerated]
	private void set_WheelsDefaultCamberAngleRad(float value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

