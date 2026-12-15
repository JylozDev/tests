namespace System.Reflection;

[Flags]
internal enum MethodSemanticsAttributes : int
{
	Setter = 1,
	Getter = 2,
	Other = 4,
	Adder = 8,
	Remover = 16,
	Raiser = 32,
}

