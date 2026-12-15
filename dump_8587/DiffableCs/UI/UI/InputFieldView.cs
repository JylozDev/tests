namespace UI;

public class InputFieldView : MonoBehaviour
{
	[SerializeField]
	private TMP_InputField _inputField; //Field offset: 0x20
	[SerializeField]
	private TMP_InputValidator _inputValidator; //Field offset: 0x28
	[SerializeField]
	private ScrollbarVisibility _scrollbarVisibility; //Field offset: 0x30
	[SerializeField]
	private StateGroup _interactableStateGroup; //Field offset: 0x38
	private TMP_InputValidator _wasValidator; //Field offset: 0x40
	private CharacterValidation _wasValidation; //Field offset: 0x48
	private bool _isExternalValidatorSet; //Field offset: 0x4C
	[CompilerGenerated]
	private bool <IsSubmitTriggered>k__BackingField; //Field offset: 0x4D
	[CompilerGenerated]
	private bool <IsValueChangeTriggered>k__BackingField; //Field offset: 0x4E
	[CompilerGenerated]
	private bool <IsOnEditEndTriggered>k__BackingField; //Field offset: 0x4F

	public int CharacterLimit
	{
		 get { } //Length: 29
		 set { } //Length: 30
	}

	public bool IsFocused
	{
		 get { } //Length: 30
	}

	public bool IsOnEditEndTriggered
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsSubmitTriggered
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public bool IsValueChangeTriggered
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 4
	}

	public string Text
	{
		 get { } //Length: 30
		 set { } //Length: 30
	}

	public TMP_InputField TMPInputField
	{
		 get { } //Length: 5
	}

	public InputFieldView() { }

	public void Clear() { }

	public int get_CharacterLimit() { }

	public bool get_IsFocused() { }

	[CompilerGenerated]
	public bool get_IsOnEditEndTriggered() { }

	[CompilerGenerated]
	public bool get_IsSubmitTriggered() { }

	[CompilerGenerated]
	public bool get_IsValueChangeTriggered() { }

	public string get_Text() { }

	public TMP_InputField get_TMPInputField() { }

	private void LateUpdate() { }

	private void OnDisable() { }

	private void OnEnable() { }

	private void OnEndEdit(string value) { }

	private void OnSubmit(string value) { }

	private void OnValueChanged(string value) { }

	public void set_CharacterLimit(int value) { }

	[CompilerGenerated]
	public void set_IsOnEditEndTriggered(bool value) { }

	[CompilerGenerated]
	public void set_IsSubmitTriggered(bool value) { }

	[CompilerGenerated]
	public void set_IsValueChangeTriggered(bool value) { }

	public void set_Text(string value) { }

	public void SetInteractable(bool isInteractable) { }

	public void SetString(string value) { }

	public void SetValidator(TMP_InputValidator inputValidator, IRegisterDisposable disposable) { }

	private void SetVisibleScrollbar(bool visible) { }

	private void UnsetValidator() { }

	private void UpdateScrollbarVisibility() { }

}

