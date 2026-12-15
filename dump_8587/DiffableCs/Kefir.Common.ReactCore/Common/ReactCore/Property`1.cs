namespace Common.ReactCore;

public class Property : IProperty<T>, ISetProperty<T>
{
	[CompilerGenerated]
	private PropertyChangedHandler<T> Changed; //Field offset: 0x0
	private T _value; //Field offset: 0x0

	public override event PropertyChangedHandler<T> Changed
	{
		[CompilerGenerated]
		 add { } //Length: 192
		[CompilerGenerated]
		 remove { } //Length: 192
	}

	public override T Value
	{
		 get { } //Length: 5
		 set { } //Length: 399
	}

	public Property`1(T value = null) { }

	[CompilerGenerated]
	public override void add_Changed(PropertyChangedHandler<T> value) { }

	public override T get_Value() { }

	[CompilerGenerated]
	public override void remove_Changed(PropertyChangedHandler<T> value) { }

	public override void set_Value(T value) { }

	public virtual string ToString() { }

}

