namespace Game.Global.Codex;

public struct CodexTip : ISerializationCallbackReceiver
{
	[SerializeField]
	private AssetReferenceSprite _image; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private Text <Title>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	[SerializeField]
	private Text <Description>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private ILoadedContent<Sprite> <Image>k__BackingField; //Field offset: 0x18

	public private Text Description
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private ILoadedContent<Sprite> Image
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text Title
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	[CompilerGenerated]
	[IsReadOnly]
	public Text get_Description() { }

	[CompilerGenerated]
	[IsReadOnly]
	public ILoadedContent<Sprite> get_Image() { }

	[CompilerGenerated]
	[IsReadOnly]
	public Text get_Title() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Description(Text value) { }

	[CompilerGenerated]
	private void set_Image(ILoadedContent<Sprite> value) { }

	[CompilerGenerated]
	private void set_Title(Text value) { }

}

