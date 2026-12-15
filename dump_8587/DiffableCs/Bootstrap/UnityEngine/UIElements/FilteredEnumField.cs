namespace UnityEngine.UIElements;

public class FilteredEnumField : FilteredField
{
	internal class UxmlFactory : UxmlFactory<FilteredEnumField, UxmlTraits>
	{

		public UxmlFactory() { }

	}

	internal class UxmlTraits : UxmlTraits
	{
		private readonly UxmlTypeAttributeDescription<Enum> type; //Field offset: 0x128
		private readonly UxmlStringAttributeDescription value; //Field offset: 0x130

		public UxmlTraits() { }

		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	private Type _enumType; //Field offset: 0x380

	public Enum value
	{
		 get { } //Length: 188
		 set { } //Length: 63
	}

	public FilteredEnumField(string label, Enum defaultValue) { }

	public FilteredEnumField(Enum defaultValue) { }

	public FilteredEnumField() { }

	public Enum get_value() { }

	public void Init(Enum value) { }

	private void Init(Type enumType, string defaultValue) { }

	public void set_value(Enum value) { }

	public bool TryGetValue(out Enum result) { }

}

