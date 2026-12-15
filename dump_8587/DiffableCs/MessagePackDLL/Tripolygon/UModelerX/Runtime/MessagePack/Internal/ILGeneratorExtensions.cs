namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

[Extension]
internal static class ILGeneratorExtensions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<ConstructorInfo, Boolean> <>9__24_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <EmitThrowNotimplemented>b__24_0(ConstructorInfo x) { }

	}


	[Extension]
	public static void EmitBoolean(ILGenerator il, bool value) { }

	[Extension]
	public static void EmitBoxOrDoNothing(ILGenerator il, Type type) { }

	[Extension]
	public static void EmitCall(ILGenerator il, MethodInfo methodInfo) { }

	[Extension]
	public static void EmitFalse(ILGenerator il) { }

	[Extension]
	public static void EmitIncrementFor(ILGenerator il, LocalBuilder conditionGreater, Action<LocalBuilder> emitBody) { }

	[Extension]
	public static void EmitIntZeroReturn(ILGenerator il) { }

	[Extension]
	public static void EmitLdarg(ILGenerator il, int index) { }

	[Extension]
	public static void EmitLdarga(ILGenerator il, int index) { }

	[Extension]
	public static void EmitLdc_I4(ILGenerator il, int value) { }

	[Extension]
	public static void EmitLdfld(ILGenerator il, FieldInfo fieldInfo) { }

	[Extension]
	public static void EmitLdloc(ILGenerator il, int index) { }

	[Extension]
	public static void EmitLdloc(ILGenerator il, LocalBuilder local) { }

	[Extension]
	public static void EmitLdloca(ILGenerator il, LocalBuilder local) { }

	[Extension]
	public static void EmitLdloca(ILGenerator il, int index) { }

	[Extension]
	public static void EmitLdsfld(ILGenerator il, FieldInfo fieldInfo) { }

	[Extension]
	public static void EmitLoadThis(ILGenerator il) { }

	[Extension]
	public static void EmitNullReturn(ILGenerator il) { }

	[Extension]
	public static void EmitPop(ILGenerator il, int count) { }

	[Extension]
	public static void EmitRet(ILGenerator il) { }

	[Extension]
	public static void EmitStarg(ILGenerator il, int index) { }

	[Extension]
	public static void EmitStloc(ILGenerator il, LocalBuilder local) { }

	[Extension]
	public static void EmitStloc(ILGenerator il, int index) { }

	[Extension]
	public static void EmitThrowNotimplemented(ILGenerator il) { }

	[Extension]
	public static void EmitTrue(ILGenerator il) { }

	[Extension]
	public static void EmitULong(ILGenerator il, ulong value) { }

	[Extension]
	public static void EmitUnboxOrCast(ILGenerator il, Type type) { }

}

