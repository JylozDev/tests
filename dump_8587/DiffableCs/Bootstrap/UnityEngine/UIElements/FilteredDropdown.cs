namespace UnityEngine.UIElements;

public class FilteredDropdown : FilteredField
{
	internal class UxmlFactory : UxmlFactory<FilteredDropdown, UxmlTraits>
	{

		public UxmlFactory() { }

	}

	internal class UxmlTraits : UxmlTraits
	{

		public UxmlTraits() { }

		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}


	public ReactiveList<String> MenuItems
	{
		 get { } //Length: 42
	}

	public FilteredDropdown() { }

	public FilteredDropdown(string label) { }

	public FilteredDropdown(List<String> choices) { }

	public FilteredDropdown(string label, List<String> choices) { }

	public ReactiveList<String> get_MenuItems() { }

	public void SetItems(IEnumerable<String> choices) { }

}

