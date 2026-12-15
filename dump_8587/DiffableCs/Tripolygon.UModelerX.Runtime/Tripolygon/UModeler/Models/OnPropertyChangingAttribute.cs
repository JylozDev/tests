namespace Tripolygon.UModeler.Models;

public sealed class OnPropertyChangingAttribute : OnPropertyEventAttribute
{

	public OnPropertyChangingAttribute(string propertyName) { }

	protected virtual string GetPreferredMethodName(PropertyInfo propertyInfo) { }

}

