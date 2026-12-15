namespace Game.Global.BattlePass;

public class BattlePassViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<BattlePassDescription> <Identified>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private Text <Title>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Text <Description>k__BackingField; //Field offset: 0x20
	[SerializeField]
	private AssetReferenceSprite _artSprite; //Field offset: 0x28
	[SerializeField]
	private AssetReference _sceneContent; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private bool <IsBlurBackground>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ILoadedContent<Sprite> <ArtSprite>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	private LoadedComponentContent<Transform> <Scene>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x50

	public private ILoadedContent<Sprite> ArtSprite
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text Description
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

	public private IdentifiedProperty<BattlePassDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private bool IsBlurBackground
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private LoadedComponentContent<Transform> Scene
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public BattlePassViewDescription() { }

	[CompilerGenerated]
	public ILoadedContent<Sprite> get_ArtSprite() { }

	[CompilerGenerated]
	public ILoadedContent[] get_Content() { }

	[CompilerGenerated]
	public Text get_Description() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<BattlePassDescription> get_Identified() { }

	[CompilerGenerated]
	public bool get_IsBlurBackground() { }

	[CompilerGenerated]
	public LoadedComponentContent<Transform> get_Scene() { }

	[CompilerGenerated]
	public Text get_Title() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_ArtSprite(ILoadedContent<Sprite> value) { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Description(Text value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<BattlePassDescription> value) { }

	[CompilerGenerated]
	private void set_IsBlurBackground(bool value) { }

	[CompilerGenerated]
	private void set_Scene(LoadedComponentContent<Transform> value) { }

	[CompilerGenerated]
	private void set_Title(Text value) { }

}

