namespace Sentry.Internal;

internal class ExceptionTypeFilter : IExceptionFilter
{
	[Nullable(1)]
	private readonly Type _filteredType; //Field offset: 0x0

	public ExceptionTypeFilter`1() { }

	[NullableContext(1)]
	public override bool Filter(Exception ex) { }

}

