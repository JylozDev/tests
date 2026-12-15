namespace Framework.Utility.TimeFormatter;

public abstract class TimeFormatter : ITimeFormatter
{

	protected TimeFormatter() { }

	[NullableContext(1)]
	protected abstract string Format() { }

	[NullableContext(1)]
	public virtual string ToString() { }

}

