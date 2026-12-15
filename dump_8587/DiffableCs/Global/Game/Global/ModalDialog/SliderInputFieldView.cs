namespace Game.Global.ModalDialog;

public class SliderInputFieldView : SliderView
{
	[SerializeField]
	private InputFieldCultureCurrencyView _cultureCurrencyView; //Field offset: 0x40
	[SerializeField]
	private TextMeshProUGUI _minValueText; //Field offset: 0x48
	[SerializeField]
	private TextMeshProUGUI _maxValueText; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private InputFieldView <InputField>k__BackingField; //Field offset: 0x58

	public private InputFieldView InputField
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public int Value
	{
		 get { } //Length: 26
		 set { } //Length: 52
	}

	public SliderInputFieldView() { }

	[CompilerGenerated]
	public InputFieldView get_InputField() { }

	public int get_Value() { }

	public string GetValueFormated(int value) { }

	[CompilerGenerated]
	private void set_InputField(InputFieldView value) { }

	public void set_Value(int value) { }

	public void SetMinMaxText(LocalizedString pattern, int min, int max, bool thousandsSeparator) { }

}

