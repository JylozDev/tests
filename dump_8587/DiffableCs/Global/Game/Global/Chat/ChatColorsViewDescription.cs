namespace Game.Global.Chat;

public class ChatColorsViewDescription : ScriptableObject, ISerializationCallbackReceiver
{
	private struct ColorByType
	{
		public ChatMessageType Type; //Field offset: 0x0
		public PaletteColor PaletteColor; //Field offset: 0x8
		public PaletteColor BackgroundColor; //Field offset: 0x10

	}

	[SerializeField]
	private List<ColorByType> _colors; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"color", "backgroundColor"})]
	private readonly Dictionary<ChatMessageType, ValueTuple`2<String, PaletteColor>> _colorDict; //Field offset: 0x20

	public ChatColorsViewDescription() { }

	public ValueTuple<String, PaletteColor> GetColor(ChatMessageType type) { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

}

