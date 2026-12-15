namespace Game.Global.Chat;

public class ChatContextView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private TextLabel<String, String> <Title>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private RectTransform <Parent>k__BackingField; //Field offset: 0x28
	private RectTransform _rectTransform; //Field offset: 0x30
	private readonly Vector3[] _corners; //Field offset: 0x38

	public private RectTransform Parent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	private RectTransform RectTransform
	{
		private get { } //Length: 99
	}

	public private TextLabel<String, String> Title
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public ChatContextView() { }

	[CompilerGenerated]
	public RectTransform get_Parent() { }

	private RectTransform get_RectTransform() { }

	[CompilerGenerated]
	public TextLabel<String, String> get_Title() { }

	public bool IsPointInsideRect(Vector2 worldPoint) { }

	[CompilerGenerated]
	private void set_Parent(RectTransform value) { }

	[CompilerGenerated]
	private void set_Title(TextLabel<String, String> value) { }

}

