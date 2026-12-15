namespace Game.Global.UserColor;

[CreateAssetMenu(fileName = "UserColorViewDescriptions", menuName = "ScriptableObjects/UserColorViewDescriptions", order = 0)]
[DefaultMember("Item")]
public class UserColorViewDescriptions : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[SerializeField]
	private UserColorViewDescription[] <Colors>k__BackingField; //Field offset: 0x18
	private readonly Dictionary<UserColorType, PaletteColor> _colorsByTypes; //Field offset: 0x20

	private UserColorViewDescription[] Colors
	{
		[CompilerGenerated]
		private get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PaletteColor Item
	{
		 get { } //Length: 81
	}

	public UserColorViewDescriptions() { }

	[CompilerGenerated]
	private UserColorViewDescription[] get_Colors() { }

	public PaletteColor get_Item(UserColorType type) { }

	public PaletteColor GetByParty(int index) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	[CompilerGenerated]
	private void set_Colors(UserColorViewDescription[] value) { }

}

