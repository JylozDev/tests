namespace UI;

public class DropdownView : MonoBehaviour
{
	private enum DropdownState : int
	{
		Folded = 0,
		Expanded = 1,
	}

	private const int _emptyIndex = -1; //Field offset: 0x0
	[CompilerGenerated]
	[SerializeField]
	private TMP_Dropdown <Dropdown>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <Button>k__BackingField; //Field offset: 0x28
	private int _cacheIndex; //Field offset: 0x30
	[EnumInfo(typeof(DropdownState))]
	[SerializeField]
	private EnumStateElement<DropdownState> _dropdownState; //Field offset: 0x38
	[SerializeField]
	private bool _isPlayClickSound; //Field offset: 0x40
	[SerializeField]
	private bool _isPlayHoverSound; //Field offset: 0x41
	private int _index; //Field offset: 0x44
	private bool _wasHovered; //Field offset: 0x48
	private bool _isExpanded; //Field offset: 0x49
	private bool _isClicked; //Field offset: 0x4A
	private readonly List<PointerButtonView> _options; //Field offset: 0x50

	public private PointerButtonView Button
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private TMP_Dropdown Dropdown
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public DropdownView() { }

	private bool ConsumeClicked(PointerButtonView view) { }

	public bool ConsumeClicked() { }

	public int FindHoverIndex() { }

	[CompilerGenerated]
	public PointerButtonView get_Button() { }

	[CompilerGenerated]
	public TMP_Dropdown get_Dropdown() { }

	[CompilerGenerated]
	private void set_Button(PointerButtonView value) { }

	[CompilerGenerated]
	private void set_Dropdown(TMP_Dropdown value) { }

	private void Update() { }

	public void UpdateTextInDropdown() { }

}

