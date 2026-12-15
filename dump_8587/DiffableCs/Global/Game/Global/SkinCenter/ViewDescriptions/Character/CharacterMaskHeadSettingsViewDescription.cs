namespace Game.Global.SkinCenter.ViewDescriptions.Character;

public class CharacterMaskHeadSettingsViewDescription : ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<CharacterHeadDescription> <HeadIdentified>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <Position>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <Scale>k__BackingField; //Field offset: 0x2C

	public private IdentifiedProperty<CharacterHeadDescription> HeadIdentified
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

	public CharacterMaskHeadSettingsViewDescription() { }

	[CompilerGenerated]
	public IdentifiedProperty<CharacterHeadDescription> get_HeadIdentified() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	[CompilerGenerated]
	public Vector3 get_Scale() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_HeadIdentified(IdentifiedProperty<CharacterHeadDescription> value) { }

	[CompilerGenerated]
	private void set_Position(Vector3 value) { }

	[CompilerGenerated]
	private void set_Scale(Vector3 value) { }

}

