namespace UnityEngine.UIElements;

public class ToolbarSearchField : SearchFieldBase<TextField, String>
{
	internal class UxmlFactory : UxmlFactory<ToolbarSearchField, UxmlTraits>
	{

		public UxmlFactory() { }

	}

	internal class UxmlTraits : UxmlTraits<TextField, String>
	{

		public UxmlTraits() { }

	}


	public ToolbarSearchField() { }

	protected virtual void ClearTextField() { }

	protected virtual bool FieldIsEmpty(string fieldValue) { }

}

