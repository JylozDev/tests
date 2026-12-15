namespace Game.Global.SkinCenter.ViewDescriptions.Character;

public class CharacterFMaskHeadSettingsViewDescription : ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CharacterFHeadDescription> <HeadIdentified>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <Scale>k__BackingField; //Field offset: 0x2C

	public private IdentifiedProperty<CharacterFHeadDescription> HeadIdentified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Vector3 Scale
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public CharacterFMaskHeadSettingsViewDescription() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterFHeadDescription> get_HeadIdentified() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public Vector3 get_Scale() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_HeadIdentified(IdentifiedProperty<CharacterFHeadDescription> value) { }

	[CompilerGenerated]
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	private void set_Scale(Vector3 value) { }

}

