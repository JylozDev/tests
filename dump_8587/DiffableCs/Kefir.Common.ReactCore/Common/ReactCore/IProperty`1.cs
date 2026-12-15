namespace Common.ReactCore;

public interface IProperty
{

	public event PropertyChangedHandler<T> Changed
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	public T Value
	{
		 get { } //Length: 0
	}

	[CompilerGenerated]
	public void add_Changed(PropertyChangedHandler<T> value) { }

	public T get_Value() { }

	[CompilerGenerated]
	public void remove_Changed(PropertyChangedHandler<T> value) { }

}

