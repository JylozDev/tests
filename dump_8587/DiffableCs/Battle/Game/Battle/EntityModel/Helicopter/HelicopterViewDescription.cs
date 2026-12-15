namespace Game.Battle.EntityModel.Helicopter;

public class HelicopterViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<HelicopterDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReference _prefab; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Switch <HelicopterType>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private LoadedComponentContent<HelicopterEntityView> <EntityView>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private AnimationCurve <EngineSpeedCurve>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private float <MainRotorMaxRotationSpeed>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private float <SecondaryRotorMaxRotationSpeed>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <CharacteristicSpeed>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[Range(0, 1)]
	[SerializeField]
	private float <CharacteristicHandling>k__BackingField; //Field offset: 0x44
	[SerializeField]
	[Tooltip("Посадочные места, где нет двери для анимации персонажа при посадке")]
	private IdentifiedProperty<VehicleSeatSlotDescription>[] _noDoorsSeats; //Field offset: 0x48
	private HashSet<String> _noDoorsSeatsIds; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	[Tooltip("Погрешность хода подвески для определения состояния - находится ли колесо (у вертолета тоже колеса внутри игровой логики, просто рисуются как шасси) на лимите сжатия или нет. Чем ближе значение к 0, тем меньше диапазон, который можно воспринимать как лимит подвески. Пример: rest позиция хода = 0.3, ход подвески вверх по справочнику = 0.1, т.е. реальный лимит подвески будет на длине 0.2, но из-за погрешностей вычислений и в целом погрешностей игровых ситуаций может так получится, что длина будет равна 0.2001 и это не будет считаться лимитом. Для этого и нужно это значение, чтобы сгладить такие вещи.")]
	private float <SuspensionLimitCollisionThreshold>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	[SerializeField]
	private Sprite <Sprite>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x68

	public private float CharacteristicHandling
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float CharacteristicSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private AnimationCurve EngineSpeedCurve
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<HelicopterEntityView> EntityView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Switch HelicopterType
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<HelicopterDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float MainRotorMaxRotationSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float SecondaryRotorMaxRotationSpeed
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private Sprite Sprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float SuspensionLimitCollisionThreshold
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public HelicopterViewDescription() { }

	[CompilerGenerated]
	public float get_CharacteristicHandling() { }

	[CompilerGenerated]
	public float get_CharacteristicSpeed() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public AnimationCurve get_EngineSpeedCurve() { }

	[CompilerGenerated]
	public LoadedComponentContent<HelicopterEntityView> get_EntityView() { }

	[CompilerGenerated]
	public Switch get_HelicopterType() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<HelicopterDescription> get_Identified() { }

	[CompilerGenerated]
	public float get_MainRotorMaxRotationSpeed() { }

	[CompilerGenerated]
	public float get_SecondaryRotorMaxRotationSpeed() { }

	[CompilerGenerated]
	public Sprite get_Sprite() { }

	[CompilerGenerated]
	public float get_SuspensionLimitCollisionThreshold() { }

	public bool NeedCharacterDoorAnim(VehicleSeatSlotDescription seat) { }

	[CompilerGenerated]
	private void set_CharacteristicHandling(float value) { }

	[CompilerGenerated]
	private void set_CharacteristicSpeed(float value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_EngineSpeedCurve(AnimationCurve value) { }

	[CompilerGenerated]
	private void set_EntityView(LoadedComponentContent<HelicopterEntityView> value) { }

	[CompilerGenerated]
	private void set_HelicopterType(Switch value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<HelicopterDescription> value) { }

	[CompilerGenerated]
	private void set_MainRotorMaxRotationSpeed(float value) { }

	[CompilerGenerated]
	private void set_SecondaryRotorMaxRotationSpeed(float value) { }

	[CompilerGenerated]
	private void set_Sprite(Sprite value) { }

	[CompilerGenerated]
	private void set_SuspensionLimitCollisionThreshold(float value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

