namespace Game.Global.UserColor;

public class UserColorViewDescription : ISerializationCallbackReceiver
{
	[HideInInspector]
	[SerializeField]
	private string _id; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private UserColorType <Type>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[SerializeField]
	private PaletteColor <Color>k__BackingField; //Field offset: 0x20

	public private PaletteColor Color
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private UserColorType Type
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public UserColorViewDescription() { }

	[CompilerGenerated]
	public PaletteColor get_Color() { }

	[CompilerGenerated]
	public UserColorType get_Type() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Color(PaletteColor value) { }

	[CompilerGenerated]
	private void set_Type(UserColorType value) { }

}

