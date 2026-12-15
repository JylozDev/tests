namespace UnityEngine.Localization.SmartFormat.PersistentVariables;

internal class VariableNameValuePair
{
	public string name; //Field offset: 0x10
	[SerializeReference]
	public IVariable variable; //Field offset: 0x18

	public VariableNameValuePair() { }

	public virtual string ToString() { }

}

