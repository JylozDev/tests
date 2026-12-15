namespace Game.Global.SkinCenter.ViewDescriptions;

public class CharacterTabViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CharacterTabDescription> <Identified>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Title>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Int32[] <AnimationActionIndexes>k__BackingField; //Field offset: 0x28

	public private Int32[] AnimationActionIndexes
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

	public private IdentifiedProperty<CharacterTabDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CharacterTabViewDescription() { }

	[CompilerGenerated]
	public Int32[] get_AnimationActionIndexes() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterTabDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Title() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_AnimationActionIndexes(Int32[] value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CharacterTabDescription> value) { }

	[CompilerGenerated]
	private void set_Title(LocalizedString value) { }

}

