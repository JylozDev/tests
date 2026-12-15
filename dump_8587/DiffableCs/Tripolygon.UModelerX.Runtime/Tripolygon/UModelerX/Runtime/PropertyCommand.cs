namespace Tripolygon.UModelerX.Runtime;

public abstract class PropertyCommand : UMXCommand
{
	[SerializeField]
	private string propertyTypeName; //Field offset: 0x30
	[SerializeField]
	private string oldValue; //Field offset: 0x38
	[SerializeField]
	private string newValue; //Field offset: 0x40
	[SerializeField]
	private object oldObject; //Field offset: 0x48
	[SerializeField]
	private object newObject; //Field offset: 0x50
	[CompilerGenerated]
	[SerializeField]
	private string <PropertyName>k__BackingField; //Field offset: 0x58
	[CompilerGenerated]
	private object <OldValue>k__BackingField; //Field offset: 0x60
	[CompilerGenerated]
	private object <NewValue>k__BackingField; //Field offset: 0x68

	public object NewValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public object OldValue
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[ValidationString(AllowEmpty = False)]
	public string PropertyName
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	[ValidationNotNull]
	public Type PropertyType
	{
		 get { } //Length: 77
		 set { } //Length: 101
	}

	protected PropertyCommand() { }

	[CompilerGenerated]
	public object get_NewValue() { }

	[CompilerGenerated]
	public object get_OldValue() { }

	[CompilerGenerated]
	public string get_PropertyName() { }

	public Type get_PropertyType() { }

	protected abstract object GetValue() { }

	protected virtual void OnAfterDeserialize() { }

	protected virtual void OnBeforeSerialize() { }

	protected virtual void OnExecute(UMXCommandContext commandContext) { }

	protected virtual void OnUndo(UMXCommandContext commandContext) { }

	protected virtual void OnValidate() { }

	[CompilerGenerated]
	public void set_NewValue(object value) { }

	[CompilerGenerated]
	public void set_OldValue(object value) { }

	[CompilerGenerated]
	public void set_PropertyName(string value) { }

	public void set_PropertyType(Type value) { }

	protected abstract void SetValue(object value) { }

	public override void UpdateValue(object newValue) { }

}

