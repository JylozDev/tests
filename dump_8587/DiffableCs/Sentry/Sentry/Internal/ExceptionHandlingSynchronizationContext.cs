namespace Sentry.Internal;

[Nullable(0)]
[NullableContext(1)]
internal class ExceptionHandlingSynchronizationContext : SynchronizationContext
{
	[CompilerGenerated]
	private Action<Exception> <exceptionHandler>P; //Field offset: 0x18
	[CompilerGenerated]
	[Nullable(2)]
	private SynchronizationContext <innerContext>P; //Field offset: 0x20

	public ExceptionHandlingSynchronizationContext(Action<Exception> exceptionHandler, SynchronizationContext innerContext) { }

	public virtual void Post(SendOrPostCallback d, object state) { }

}

