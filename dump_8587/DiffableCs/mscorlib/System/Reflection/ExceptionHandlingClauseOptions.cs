namespace System.Reflection;

[Flags]
public enum ExceptionHandlingClauseOptions : int
{
	Clause = 0,
	Filter = 1,
	Finally = 2,
	Fault = 4,
}

