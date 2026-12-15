namespace Game.Global.Prison;

public class TattooViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<TattooDescription> <Identified>k__BackingField; //Field offset: 0x18
	[SerializeField]
	private AssetReferenceSprite _icon; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Text <Name>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private NotInstantiateLoadedContent<Sprite> <Icon>k__BackingField; //Field offset: 0x30

	public private NotInstantiateLoadedContent<Sprite> Icon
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

	public private IdentifiedProperty<TattooDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Text Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public TattooViewDescription() { }

	[CompilerGenerated]
	public NotInstantiateLoadedContent<Sprite> get_Icon() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<TattooDescription> get_Identified() { }

	[CompilerGenerated]
	public Text get_Name() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Icon(NotInstantiateLoadedContent<Sprite> value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<TattooDescription> value) { }

	[CompilerGenerated]
	private void set_Name(Text value) { }

}

