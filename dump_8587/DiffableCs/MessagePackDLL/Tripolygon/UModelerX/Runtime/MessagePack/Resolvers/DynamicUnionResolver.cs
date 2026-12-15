namespace Tripolygon.UModelerX.Runtime.MessagePack.Resolvers;

public sealed class DynamicUnionResolver : IFormatterResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<UnionAttribute, Int32> <>9__9_0; //Field offset: 0x8
		public static Func<<>f__AnonymousType0`2<Label, UnionAttribute>, Label> <>9__11_3; //Field offset: 0x10
		public static Func<<>f__AnonymousType0`2<Label, UnionAttribute>, Label> <>9__13_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__6_0(MethodInfo x) { }

		internal MethodInfo <.cctor>b__6_1(Type t) { }

		internal MethodInfo <.cctor>b__6_2(Type t) { }

		internal bool <.cctor>b__6_3(ConstructorInfo x) { }

		internal bool <.cctor>b__6_4(ConstructorInfo x) { }

		internal bool <.cctor>b__6_5(ConstructorInfo x) { }

		internal bool <.cctor>b__6_6(ConstructorInfo x) { }

		internal bool <.cctor>b__6_7(ConstructorInfo x) { }

		internal Label <BuildDeserialize>b__13_1(<>f__AnonymousType0<Label, UnionAttribute> x) { }

		internal Label <BuildSerialize>b__11_3(<>f__AnonymousType0<Label, UnionAttribute> x) { }

		internal int <BuildType>b__9_0(UnionAttribute x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_0
	{
		public ILGenerator il; //Field offset: 0x10
		public LocalBuilder keyPair; //Field offset: 0x18

		public <>c__DisplayClass11_0() { }

		internal void <BuildSerialize>b__0() { }

		internal void <BuildSerialize>b__1() { }

		internal <>f__AnonymousType0<Label, UnionAttribute> <BuildSerialize>b__2(UnionAttribute x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass11_1
	{
		public <>f__AnonymousType0<Label, UnionAttribute> item; //Field offset: 0x10
		public <>c__DisplayClass11_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass11_1() { }

		internal void <BuildSerialize>b__4() { }

		internal void <BuildSerialize>b__5() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public ILGenerator il; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal <>f__AnonymousType0<Label, UnionAttribute> <BuildDeserialize>b__0(UnionAttribute x) { }

	}

	private static class FormatterCache
	{
		public static readonly IMessagePackFormatter<T> formatter; //Field offset: 0x0

		private static FormatterCache`1() { }

	}

	private static class MessagePackBinaryTypeInfo
	{
		public static TypeInfo TypeInfo; //Field offset: 0x0
		public static MethodInfo WriteFixedMapHeaderUnsafe; //Field offset: 0x8
		public static MethodInfo WriteFixedArrayHeaderUnsafe; //Field offset: 0x10
		public static MethodInfo WriteMapHeader; //Field offset: 0x18
		public static MethodInfo WriteArrayHeader; //Field offset: 0x20
		public static MethodInfo WritePositiveFixedIntUnsafe; //Field offset: 0x28
		public static MethodInfo WriteInt32; //Field offset: 0x30
		public static MethodInfo WriteBytes; //Field offset: 0x38
		public static MethodInfo WriteNil; //Field offset: 0x40
		public static MethodInfo ReadBytes; //Field offset: 0x48
		public static MethodInfo ReadInt32; //Field offset: 0x50
		public static MethodInfo ReadString; //Field offset: 0x58
		public static MethodInfo IsNil; //Field offset: 0x60
		public static MethodInfo ReadNextBlock; //Field offset: 0x68
		public static MethodInfo WriteStringUnsafe; //Field offset: 0x70
		public static MethodInfo ReadArrayHeader; //Field offset: 0x78
		public static MethodInfo ReadMapHeader; //Field offset: 0x80

		private static MessagePackBinaryTypeInfo() { }

	}

	public static readonly DynamicUnionResolver Instance; //Field offset: 0x0
	private const string ModuleName = "MessagePack.Resolvers.DynamicUnionResolver"; //Field offset: 0x0
	private static readonly DynamicAssembly assembly; //Field offset: 0x8
	private static readonly Regex SubtractFullNameRegex; //Field offset: 0x10
	private static int nameSequence; //Field offset: 0x18
	private static readonly Type refByte; //Field offset: 0x20
	private static readonly Type refInt; //Field offset: 0x28
	private static readonly Type refKvp; //Field offset: 0x30
	private static readonly MethodInfo getFormatterWithVerify; //Field offset: 0x38
	private static readonly Func<Type, MethodInfo> getSerialize; //Field offset: 0x40
	private static readonly Func<Type, MethodInfo> getDeserialize; //Field offset: 0x48
	private static readonly FieldInfo runtimeTypeHandleEqualityComparer; //Field offset: 0x50
	private static readonly ConstructorInfo intIntKeyValuePairConstructor; //Field offset: 0x58
	private static readonly ConstructorInfo typeMapDictionaryConstructor; //Field offset: 0x60
	private static readonly MethodInfo typeMapDictionaryAdd; //Field offset: 0x68
	private static readonly MethodInfo typeMapDictionaryTryGetValue; //Field offset: 0x70
	private static readonly ConstructorInfo keyMapDictionaryConstructor; //Field offset: 0x78
	private static readonly MethodInfo keyMapDictionaryAdd; //Field offset: 0x80
	private static readonly MethodInfo keyMapDictionaryTryGetValue; //Field offset: 0x88
	private static readonly MethodInfo objectGetType; //Field offset: 0x90
	private static readonly MethodInfo getTypeHandle; //Field offset: 0x98
	private static readonly MethodInfo intIntKeyValuePairGetKey; //Field offset: 0xA0
	private static readonly MethodInfo intIntKeyValuePairGetValue; //Field offset: 0xA8
	private static readonly ConstructorInfo invalidOperationExceptionConstructor; //Field offset: 0xB0
	private static readonly ConstructorInfo objectCtor; //Field offset: 0xB8

	private static DynamicUnionResolver() { }

	private DynamicUnionResolver() { }

	private static void BuildConstructor(Type type, UnionAttribute[] infos, ConstructorInfo method, FieldBuilder typeToKeyAndJumpMap, FieldBuilder keyToJumpMap, ILGenerator il) { }

	private static void BuildDeserialize(Type type, UnionAttribute[] infos, MethodBuilder method, FieldBuilder keyToJumpMap, ILGenerator il) { }

	private static void BuildSerialize(Type type, UnionAttribute[] infos, MethodBuilder method, FieldBuilder typeToKeyAndJumpMap, ILGenerator il) { }

	private static TypeInfo BuildType(Type type) { }

	private static void EmitOffsetPlusEqual(ILGenerator il, Action loadEmit, Action emit) { }

	private static void EmitOffsetPlusReadSize(ILGenerator il) { }

	public override IMessagePackFormatter<T> GetFormatter() { }

	private static bool IsZeroStartSequential(UnionAttribute[] infos) { }

}

