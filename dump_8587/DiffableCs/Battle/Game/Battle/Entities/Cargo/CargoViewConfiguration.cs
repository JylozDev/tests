namespace Game.Battle.Entities.Cargo;

[CreateAssetMenu(fileName = "CargoViewConfiguration", menuName = "ScriptableObjects/ViewDescription/CargoViewConfiguration")]
public class CargoViewConfiguration : ScriptableObject, ISerializationCallbackReceiver, ILoadedContentScope
{
	[SerializeField]
	private AssetReference _groundPrefab; //Field offset: 0x18
	[SerializeField]
	private AssetReference _shelvingPrefab; //Field offset: 0x20
	[SerializeField]
	private AssetReference _handPrefab; //Field offset: 0x28
	[SerializeField]
	private AssetReference _leftHandPrefab; //Field offset: 0x30
	[SerializeField]
	private AssetReferenceT<GameObject> _breakVfx; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Sprite <CargoImage>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Description>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Type>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private PooledLoadedComponentContent<CargoView> <GroundView>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private PooledLoadedComponentContent<CargoView> <CargoOnShelvingView>k__BackingField; //Field offset: 0x68
	[CompilerGenerated]
	private PooledLoadedComponentContent<CargoHandView> <CargoRightHandView>k__BackingField; //Field offset: 0x70
	[CompilerGenerated]
	private PooledLoadedComponentContent<CargoHandView> <CargoLeftHandView>k__BackingField; //Field offset: 0x78
	[CompilerGenerated]
	private PooledLoadedComponentContent<CargoBreakVfxView> <BreakVfx>k__BackingField; //Field offset: 0x80
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x88

	public private PooledLoadedComponentContent<CargoBreakVfxView> BreakVfx
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Sprite CargoImage
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<CargoHandView> CargoLeftHandView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<CargoView> CargoOnShelvingView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<CargoHandView> CargoRightHandView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 8
		[CompilerGenerated]
		private set { } //Length: 19
	}

	public private LocalizedString Description
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private PooledLoadedComponentContent<CargoView> GroundView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Type
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CargoViewConfiguration() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CargoBreakVfxView> get_BreakVfx() { }

	[CompilerGenerated]
	public Sprite get_CargoImage() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CargoHandView> get_CargoLeftHandView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CargoView> get_CargoOnShelvingView() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CargoHandView> get_CargoRightHandView() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public LocalizedString get_Description() { }

	[CompilerGenerated]
	public PooledLoadedComponentContent<CargoView> get_GroundView() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public LocalizedString get_Type() { }

	private bool HasAsset(AssetReference asset) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_BreakVfx(PooledLoadedComponentContent<CargoBreakVfxView> value) { }

	[CompilerGenerated]
	private void set_CargoImage(Sprite value) { }

	[CompilerGenerated]
	private void set_CargoLeftHandView(PooledLoadedComponentContent<CargoHandView> value) { }

	[CompilerGenerated]
	private void set_CargoOnShelvingView(PooledLoadedComponentContent<CargoView> value) { }

	[CompilerGenerated]
	private void set_CargoRightHandView(PooledLoadedComponentContent<CargoHandView> value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Description(LocalizedString value) { }

	[CompilerGenerated]
	private void set_GroundView(PooledLoadedComponentContent<CargoView> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Type(LocalizedString value) { }

}

