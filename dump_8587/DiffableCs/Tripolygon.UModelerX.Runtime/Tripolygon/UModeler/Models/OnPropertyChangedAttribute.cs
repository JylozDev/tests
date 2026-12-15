namespace Tripolygon.UModeler.Models;

public sealed class OnPropertyChangedAttribute : OnPropertyEventAttribute
{

	public OnPropertyChangedAttribute(string propertyName) { }

	protected virtual string GetPreferredMethodName(PropertyInfo propertyInfo) { }

}

