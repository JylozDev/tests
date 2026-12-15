namespace UI;

public class InputFieldCultureCurrencyView : MonoBehaviour
{
	private const string _numberFormat = "N0"; //Field offset: 0x0
	private static CultureInfo _currencyCulture; //Field offset: 0x0
	private int _newCaretPosition; //Field offset: 0x20
	private int _lastAnchorPosition; //Field offset: 0x24
	private int _lastFocusPosition; //Field offset: 0x28
	private int _caretPositionBeforeEdit; //Field offset: 0x2C
	private bool _wasFocused; //Field offset: 0x30
	[SerializeField]
	private TMP_InputField _inputField; //Field offset: 0x38
	[CompilerGenerated]
	private int <Value>k__BackingField; //Field offset: 0x40

	public private int Value
	{
		[CompilerGenerated]
		 get { } //Length: 4
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public InputFieldCultureCurrencyView() { }

	private void DeleteDigit(string text, int digitIndex) { }

	[CompilerGenerated]
	public int get_Value() { }

	private int GetDeletedDigitIndex(string text, int separatorPosition) { }

	private static int GetDigitsCount(string text, int beforePosition) { }

	private static int GetDigitsValue(string text, int skipDigitIndex = -1) { }

	private static NumberFormatInfo GetNumberFormatInfo() { }

	private static int GetPositionAfterDigits(string text, int digitsCount) { }

	public string GetValueFormated(int value) { }

	private static bool IsDigit(char symbol) { }

	private static bool IsGroupSeparator(string text, int index) { }

	private bool IsGroupSeparatorDeleted(string text, out int separatorPosition) { }

	private static bool IsPositionAfterGroupSeparator(string text, int position) { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnValueChanged(string newValue) { }

	[CompilerGenerated]
	private void set_Value(int value) { }

	public void SetValue(int value) { }

	private void SnapCaretOffGroupSeparator(int position) { }

	private int SnapPositionOffGroupSeparator(int position, int previousPosition) { }

	private void SnapSelectionOffGroupSeparator(int anchorPosition, int focusPosition) { }

	public void UpdateCaretPosition() { }

}

