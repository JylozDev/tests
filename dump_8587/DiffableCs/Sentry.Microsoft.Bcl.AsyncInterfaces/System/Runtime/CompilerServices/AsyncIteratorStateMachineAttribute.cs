namespace System.Runtime.CompilerServices;

[AttributeUsage(AttributeTargets::Method (64), Inherited = False, AllowMultiple = False)]
internal sealed class AsyncIteratorStateMachineAttribute : StateMachineAttribute
{

	[NullableContext(1)]
	public AsyncIteratorStateMachineAttribute(Type stateMachineType) { }

}

