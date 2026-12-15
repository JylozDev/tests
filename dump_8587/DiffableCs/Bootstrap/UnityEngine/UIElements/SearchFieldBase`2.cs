namespace UnityEngine.UIElements;

public abstract class SearchFieldBase : VisualElement, INotifyValueChanged<T>
{
	internal class UxmlTraits : UxmlTraits
	{

		public UxmlTraits() { }

	}

	public static readonly string ussClassName; //Field offset: 0x0
	public static readonly string textUssClassName; //Field offset: 0x0
	public static readonly string searchButtonUssClassName; //Field offset: 0x0
	public static readonly string cancelButtonUssClassName; //Field offset: 0x0
	public static readonly string cancelButtonOffVariantUssClassName; //Field offset: 0x0
	private readonly VisualElement _searchElement; //Field offset: 0x0
	private readonly VisualElement _cancelButton; //Field offset: 0x0
	private readonly TextInputType _textInput; //Field offset: 0x0

	public override T value
	{
		 get { } //Length: 45
		 set { } //Length: 45
	}

	private static SearchFieldBase`2() { }

	protected SearchFieldBase`2() { }

	protected abstract void ClearTextField() { }

	protected abstract bool FieldIsEmpty(T fieldValue) { }

	public override T get_value() { }

	private void OnAttachToPanelEvent(AttachToPanelEvent evt) { }

	private void OnCancelButtonClick(ClickEvent evt) { }

	private void OnTextFieldKeyDown(KeyDownEvent evt) { }

	private void OnValueChanged(ChangeEvent<T> change) { }

	public override void set_value(T value) { }

	public override void SetValueWithoutNotify(T newValue) { }

	private void UpdateCancelButton() { }

}

