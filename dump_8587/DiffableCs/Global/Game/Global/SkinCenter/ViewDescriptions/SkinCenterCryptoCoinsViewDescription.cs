namespace Game.Global.SkinCenter.ViewDescriptions;

public class SkinCenterCryptoCoinsViewDescription : ISkinCenterCellViewDescription, IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<SkinCenterCryptoCoinsTierDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private int <MinCryptoCoins>k__BackingField; //Field offset: 0x18
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x20
	[SerializeField]
	private AssetReferenceT<Transform> _model; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private RarityItem <Rare>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Sprite>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private LoadedComponentContent<Transform> <Model>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x50

	public private override ILoadedContent[] Content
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

	public private IdentifiedProperty<SkinCenterCryptoCoinsTierDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private int MinCryptoCoins
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LoadedComponentContent<Transform> Model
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

	public SkinCenterCryptoCoinsViewDescription() { }

	public override bool CanInteractWithSkin() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	public override bool get_Empty() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<SkinCenterCryptoCoinsTierDescription> get_Identified() { }

	[CompilerGenerated]
	public int get_MinCryptoCoins() { }

	[CompilerGenerated]
	public LoadedComponentContent<Transform> get_Model() { }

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
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<SkinCenterCryptoCoinsTierDescription> value) { }

	[CompilerGenerated]
	private void set_MinCryptoCoins(int value) { }

	[CompilerGenerated]
	private void set_Model(LoadedComponentContent<Transform> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_Rare(RarityItem value) { }

	[CompilerGenerated]
	private void set_Sprite(NotInstantiateLoadedContent<Sprite> value) { }

}

