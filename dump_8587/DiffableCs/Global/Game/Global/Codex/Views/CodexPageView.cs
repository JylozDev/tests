namespace Game.Global.Codex.Views;

public class CodexPageView : MonoBehaviour
{
	internal enum CodexMode : int
	{
		OnlyImage = 0,
		ImageDescription = 1,
		ImageTitleDescription = 2,
	}

	internal struct Tip
	{
		public GameObject Root; //Field offset: 0x0
		public Image Image; //Field offset: 0x8
		public LocalizeStringEvent Title; //Field offset: 0x10
		public LocalizeStringEvent Description; //Field offset: 0x18
		public LoadingView LoadingView; //Field offset: 0x20

	}

	[SerializeField]
	private EnumStateElement<CodexMode> _mode; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Tip[] <Tips>k__BackingField; //Field offset: 0x28

	public private Tip[] Tips
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CodexPageView() { }

	[CompilerGenerated]
	public Tip[] get_Tips() { }

	[CompilerGenerated]
	private void set_Tips(Tip[] value) { }

	public void SetMode(CodexMode mode) { }

}

