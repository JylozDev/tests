namespace Game.Global.UI.SliceScroll;

public class SliceScrollView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ScrollRect <ScrollRect>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private GridLayoutGroup <Grid>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private bool <NeedUpdate>k__BackingField; //Field offset: 0x30

	public private GridLayoutGroup Grid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool NeedUpdate
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public private ScrollRect ScrollRect
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SliceScrollView() { }

	[CompilerGenerated]
	public GridLayoutGroup get_Grid() { }

	[CompilerGenerated]
	public bool get_NeedUpdate() { }

	[CompilerGenerated]
	public ScrollRect get_ScrollRect() { }

	protected void OnDisable() { }

	protected void OnEnable() { }

	private void OnValueChanged(Vector2 _) { }

	[CompilerGenerated]
	private void set_Grid(GridLayoutGroup value) { }

	[CompilerGenerated]
	public void set_NeedUpdate(bool value) { }

	[CompilerGenerated]
	private void set_ScrollRect(ScrollRect value) { }

}

