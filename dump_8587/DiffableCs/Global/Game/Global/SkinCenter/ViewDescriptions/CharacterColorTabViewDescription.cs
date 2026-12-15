namespace Game.Global.SkinCenter.ViewDescriptions;

public class CharacterColorTabViewDescription : IIdentified, ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CharacterColorTabDescription> <Identified>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Title>k__BackingField; //Field offset: 0x20

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<CharacterColorTabDescription> Identified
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

	public CharacterColorTabViewDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterColorTabDescription> get_Identified() { }

	[CompilerGenerated]
	public LocalizedString get_Title() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<CharacterColorTabDescription> value) { }

	[CompilerGenerated]
	private void set_Title(LocalizedString value) { }

}

