namespace UI;

internal class Box : ILocalizationArgument<T>, IFormattable, IBox
{
	private T _value; //Field offset: 0x0

	private override object UI.IBox.Value
	{
		private get { } //Length: 42
	}

	public T Value
	{
		 get { } //Length: 5
	}

	public Box`1() { }

	public T get_Value() { }

	public override bool SetValue(T value) { }

	public virtual string ToString() { }

	public override string ToString(string format, IFormatProvider formatProvider) { }

	private override object UI.IBox.get_Value() { }

	private override bool UI.IBox.TryAsConvertible(out IConvertible convertible) { }

}

