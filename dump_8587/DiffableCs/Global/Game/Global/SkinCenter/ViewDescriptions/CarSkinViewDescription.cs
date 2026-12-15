namespace Game.Global.SkinCenter.ViewDescriptions;

public class CarSkinViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CarDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReferenceT<GameObject> _decorativeVehicleView; //Field offset: 0x18
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <CarName>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Description>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private SkinCenterVehicleCameraType <CameraType>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private Sprite <KeysSprite>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private LoadedComponentContent<SkinCenterDecorativeCarView> <DecorativeVehicleView>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x68

	public private SkinCenterVehicleCameraType CameraType
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LocalizedString CarName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<SkinCenterDecorativeCarView> DecorativeVehicleView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override bool Empty
	{
		 get { } //Length: 3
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

	public private Sprite KeysSprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override RarityItem Rare
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private NotInstantiateLoadedContent<Sprite> Sprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CarSkinViewDescription() { }

	public override bool CanInteractWithSkin() { }

	[CompilerGenerated]
	public SkinCenterVehicleCameraType get_CameraType() { }

	[CompilerGenerated]
	public LocalizedString get_CarName() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public LoadedComponentContent<SkinCenterDecorativeCarView> get_DecorativeVehicleView() { }

	[CompilerGenerated]
	public LocalizedString get_Description() { }

	public override bool get_Empty() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CarDescription> get_Identified() { }

	[CompilerGenerated]
	public Sprite get_KeysSprite() { }

	[CompilerGenerated]
	public override LocalizedString get_Name() { }

	[CompilerGenerated]
	public override RarityItem get_Rare() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Sprite() { }

	public override LoadedContent<Sprite> GetIconBySexData(CharacterSexDescription sexData) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_CameraType(SkinCenterVehicleCameraType value) { }

	[CompilerGenerated]
	private void set_CarName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_DecorativeVehicleView(LoadedComponentContent<SkinCenterDecorativeCarView> value) { }

	[CompilerGenerated]
	private void set_Description(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CarDescription> value) { }

	[CompilerGenerated]
	private void set_KeysSprite(Sprite value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

}

