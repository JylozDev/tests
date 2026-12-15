namespace Tripolygon.UModelerX.Runtime;

public abstract class ScriptablePropertyCommand : PropertyCommand
{
	[CompilerGenerated]
	[SerializeReference]
	private T <Target>k__BackingField; //Field offset: 0x0

	private PropertyInfo PropertyInfo
	{
		private get { } //Length: 61
	}

	[ValidationNotNull]
	public T Target
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	protected ScriptablePropertyCommand`1() { }

	private PropertyInfo get_PropertyInfo() { }

	[CompilerGenerated]
	public T get_Target() { }

	protected virtual object GetValue() { }

	[CompilerGenerated]
	public void set_Target(T value) { }

	protected virtual void SetValue(object value) { }

}

