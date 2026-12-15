namespace Game.Global.SkinCenter.ViewDescriptions;

public class HelicopterSkinViewDescription : ISerializationCallbackReceiver, ISkinCenterCellViewDescription, IIdentified, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<HelicopterDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReferenceT<GameObject> _decorativeVehicleView; //Field offset: 0x18
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <HelicopterName>k__BackingField; //Field offset: 0x30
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
	private LoadedComponentContent<SkinCenterDecorativeHelicopterView> <DecorativeVehicleView>k__BackingField; //Field offset: 0x58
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

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<SkinCenterDecorativeHelicopterView> DecorativeVehicleView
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

	public private LocalizedString HelicopterName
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

	public HelicopterSkinViewDescription() { }

	public override bool CanInteractWithSkin() { }

	[CompilerGenerated]
	public SkinCenterVehicleCameraType get_CameraType() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public LoadedComponentContent<SkinCenterDecorativeHelicopterView> get_DecorativeVehicleView() { }

	[CompilerGenerated]
	public LocalizedString get_Description() { }

	public override bool get_Empty() { }

	[CompilerGenerated]
	public LocalizedString get_HelicopterName() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<HelicopterDescription> get_Identified() { }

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
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_DecorativeVehicleView(LoadedComponentContent<SkinCenterDecorativeHelicopterView> value) { }

	[CompilerGenerated]
	private void set_Description(LocalizedString value) { }

	[CompilerGenerated]
	private void set_HelicopterName(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<HelicopterDescription> value) { }

	[CompilerGenerated]
	private void set_KeysSprite(Sprite value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

}

