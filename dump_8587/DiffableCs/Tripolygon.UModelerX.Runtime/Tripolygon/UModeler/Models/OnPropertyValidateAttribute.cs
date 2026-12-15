namespace Tripolygon.UModeler.Models;

public sealed class OnPropertyValidateAttribute : OnPropertyEventAttribute
{

	public OnPropertyValidateAttribute(string propertyName) { }

	protected virtual string GetPreferredMethodName(PropertyInfo propertyInfo) { }

}

