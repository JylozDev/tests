namespace Game.Global.SettingsDialog;

public class KeyboardControlBindings
{
	public const short CheckAllCategory = -1; //Field offset: 0x0
	private const short _movementCategory = 0; //Field offset: 0x0
	private const short _battleCategory = 1; //Field offset: 0x0
	private const short _carCategory = 2; //Field offset: 0x0
	private const short _helicopterGtaCategory = 3; //Field offset: 0x0
	private const short _otherCategory = 4; //Field offset: 0x0
	private const short _helicopterCodCategory = 5; //Field offset: 0x0
	private readonly List<ControlBindingRow> _rows; //Field offset: 0x10
	private readonly List<ControlBindingListItem> _items; //Field offset: 0x18
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"action", "binderIndex", "subAction", "subActionBinderIndex"})]
	private readonly Dictionary<ValueTuple`2<InputAction, Int32>, ValueTuple`2<InputAction, Int32>> _relatedActions; //Field offset: 0x20
	private InputActionBinderData _bindingRequest; //Field offset: 0x28
	[CompilerGenerated]
	private readonly ControlBindingRow <VoiceChat>k__BackingField; //Field offset: 0x48
	[CompilerGenerated]
	private bool <IsBindingNow>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private bool <HasBindingRequest>k__BackingField; //Field offset: 0x51

	public private bool HasBindingRequest
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public private bool IsBindingNow
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public IReadOnlyList<ControlBindingListItem> Items
	{
		 get { } //Length: 5
	}

	public ControlBindingRow VoiceChat
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public KeyboardControlBindings(InputActions inputActions, ControlBinderKeys keys) { }

	private ControlBindingRow Add(LocalizedString name, InputAction action, int primaryIndex, int secondaryIndex, short category) { }

	private void AddHold(LocalizedString name, InputAction action, int primaryIndex, int secondaryIndex, short category) { }

	private static void AddIfMatching(ControlBindingRow row, int rowBinderIndex, InputAction action, int binderIndex, string effectivePath, List<ControlBindingSlot> matchingSlots) { }

	private ControlBindingRow AddRow(ControlBindingRow row) { }

	private void AddSection(LocalizedString header) { }

	private void AddWithoutMouseScroll(LocalizedString name, InputAction action, int primaryIndex, int secondaryIndex, short category) { }

	public void ApplyRelatedBinding(InputAction action, int binderIndex) { }

	public bool FindMatchingBindings(InputAction action, int binderIndex, short category, List<ControlBindingSlot> matchingSlots) { }

	public void FinishBinding() { }

	[CompilerGenerated]
	public bool get_HasBindingRequest() { }

	[CompilerGenerated]
	public bool get_IsBindingNow() { }

	public IReadOnlyList<ControlBindingListItem> get_Items() { }

	[CompilerGenerated]
	public ControlBindingRow get_VoiceChat() { }

	public void RequestBinding(InputActionBinderData binder) { }

	[CompilerGenerated]
	private void set_HasBindingRequest(bool value) { }

	[CompilerGenerated]
	private void set_IsBindingNow(bool value) { }

	public InputActionBinderData TakeBindingRequest() { }

}

