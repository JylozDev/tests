namespace Tripolygon.UModelerX.Runtime;

internal class GenAIControlnetModuleValidationSetAttribute : ValidationSetAttribute
{

	public GenAIControlnetModuleValidationSetAttribute() { }

	public virtual object Check(object value) { }

	public virtual IEnumerable GetItems() { }

	public static void SetModuleList(String[] items) { }

}

