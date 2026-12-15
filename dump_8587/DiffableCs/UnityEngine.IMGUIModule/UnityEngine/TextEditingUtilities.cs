namespace UnityEngine;

[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
internal class TextEditingUtilities
{
	public struct KeyEvent : IEquatable<KeyEvent>
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private KeyCode <key>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		private EventModifiers <modifiers>k__BackingField; //Field offset: 0x4

		public KeyCode key
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 3
		}

		public EventModifiers modifiers
		{
			[CompilerGenerated]
			[IsReadOnly]
			 get { } //Length: 4
		}

		public KeyEvent(KeyCode key, EventModifiers modifiers) { }

		[CompilerGenerated]
		[IsReadOnly]
		public virtual bool Equals(object obj) { }

		[CompilerGenerated]
		[IsReadOnly]
		public override bool Equals(KeyEvent other) { }

		[CompilerGenerated]
		[IsReadOnly]
		public KeyCode get_key() { }

		[CompilerGenerated]
		[IsReadOnly]
		public EventModifiers get_modifiers() { }

		[CompilerGenerated]
		[IsReadOnly]
		public virtual int GetHashCode() { }

		[CompilerGenerated]
		public static bool op_Equality(KeyEvent left, KeyEvent right) { }

		[CompilerGenerated]
		[IsReadOnly]
		private bool PrintMembers(StringBuilder builder) { }

		[CompilerGenerated]
		[IsReadOnly]
		public virtual string ToString() { }

	}

	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"keyEvent", "operation"})]
	internal static readonly List<ValueTuple`2<KeyEvent, TextEditOp>> s_GlobalKeyMappings; //Field offset: 0x0
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"keyEvent", "operation"})]
	internal static readonly List<ValueTuple`2<KeyEvent, TextEditOp>> s_MacKeyMappings; //Field offset: 0x8
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"keyEvent", "operation"})]
	internal static readonly List<ValueTuple`2<KeyEvent, TextEditOp>> s_WindowsLinuxKeyMappings; //Field offset: 0x10
	private TextSelectingUtilities m_TextSelectingUtility; //Field offset: 0x10
	internal TextHandle textHandle; //Field offset: 0x18
	private int m_CursorIndexSavedState; //Field offset: 0x20
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool isCompositionActive; //Field offset: 0x24
	private bool m_UpdateImeWindowPosition; //Field offset: 0x25
	internal Action OnTextChanged; //Field offset: 0x28
	public bool multiline; //Field offset: 0x30
	private string m_Text; //Field offset: 0x38
	private char m_HighSurrogate; //Field offset: 0x40

	private int cursorIndex
	{
		private get { } //Length: 29
		private set { } //Length: 30
	}

	private int cursorIndexNoValidation
	{
		private get { } //Length: 29
		private set { } //Length: 30
	}

	private bool hasSelection
	{
		private get { } //Length: 29
	}

	internal bool revealCursor
	{
		internal set { } //Length: 30
	}

	private int selectIndex
	{
		private get { } //Length: 29
		private set { } //Length: 30
	}

	private int selectIndexNoValidation
	{
		private set { } //Length: 30
	}

	internal int stringCursorIndex
	{
		internal get { } //Length: 54
	}

	internal int stringSelectIndex
	{
		internal get { } //Length: 54
	}

	public string text
	{
		 get { } //Length: 5
		 set { } //Length: 107
	}

	private static TextEditingUtilities() { }

	public TextEditingUtilities(TextSelectingUtilities selectingUtilities, TextHandle textHandle, string text) { }

	public bool Backspace() { }

	public bool CanPaste() { }

	public bool Cut() { }

	public bool Delete() { }

	public bool DeleteLineBack() { }

	public bool DeleteSelection() { }

	public bool DeleteWordBack() { }

	public bool DeleteWordForward() { }

	public void EnableCursorPreviewState() { }

	public string GeneratePreviewString(bool richText) { }

	private int get_cursorIndex() { }

	private int get_cursorIndexNoValidation() { }

	private bool get_hasSelection() { }

	private int get_selectIndex() { }

	internal int get_stringCursorIndex() { }

	internal int get_stringSelectIndex() { }

	public string get_text() { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool HandleKeyEvent(KeyCode key, EventModifiers modifiers) { }

	public bool Insert(char c) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal void OnBlur() { }

	public bool Paste() { }

	private void PerformOperation(TextEditOp operation) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool PhysicalKeyboardCanBeUsed() { }

	private static string ReplaceNewlinesWithSpaces(string value) { }

	public void ReplaceSelection(string replace) { }

	public void RestoreCursorState() { }

	private void set_cursorIndex(int value) { }

	private void set_cursorIndexNoValidation(int value) { }

	internal void set_revealCursor(bool value) { }

	private void set_selectIndex(int value) { }

	private void set_selectIndexNoValidation(int value) { }

	public void set_text(string value) { }

	public void SetImeWindowPosition(Vector2 worldPosition) { }

	internal void SetTextWithoutNotify(string value) { }

	public bool ShouldUpdateImeWindowPosition() { }

	internal static Nullable<TextEditOp> TextEditOpFromEnum(KeyCode key, EventModifiers modifiers, bool IsMacOsFamily) { }

	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal bool TouchScreenKeyboardCanBeUsed() { }

	public bool UpdateImeState() { }

}

