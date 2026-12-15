namespace Tripolygon.UModelerX.Runtime.MessagePack.Internal;

internal static class DynamicObjectTypeBuilder
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<EmittableMember, Boolean> <>9__4_0; //Field offset: 0x8
		public static Func<EmittableMember, Boolean> <>9__4_1; //Field offset: 0x10
		public static Func<EmittableMember, Boolean> <>9__5_0; //Field offset: 0x18
		public static Func<EmittableMember, Boolean> <>9__5_1; //Field offset: 0x20
		public static Func<EmittableMember, Boolean> <>9__6_0; //Field offset: 0x28
		public static Func<Type, Boolean> <>9__7_0; //Field offset: 0x30
		public static Func<MethodInfo, Boolean> <>9__7_1; //Field offset: 0x38
		public static Func<EmittableMember, Boolean> <>9__7_2; //Field offset: 0x40
		public static Func<EmittableMember, Int32> <>9__7_3; //Field offset: 0x48
		public static Func<EmittableMember, Boolean> <>9__7_4; //Field offset: 0x50
		public static Func<EmittableMember, Int32> <>9__7_5; //Field offset: 0x58
		public static Func<EmittableMember, Boolean> <>9__7_8; //Field offset: 0x60
		public static Func<EmittableMember, Boolean> <>9__7_10; //Field offset: 0x68
		public static Func<MethodInfo, Int32> <>9__9_5; //Field offset: 0x70
		public static Func<EmittableMember, Int32> <>9__10_2; //Field offset: 0x78
		public static Func<EmittableMember, Int32> <>9__10_3; //Field offset: 0x80
		public static Func<DeserializeInfo, Label> <>9__10_9; //Field offset: 0x88
		public static Func<Type, Boolean> <>9__10_1; //Field offset: 0x90
		public static Func<MethodInfo, Boolean> <>9__10_10; //Field offset: 0x98
		public static Func<MethodInfo, Int32> <>9__12_0; //Field offset: 0xA0
		public static Func<DeserializeInfo, Boolean> <>9__13_1; //Field offset: 0xA8
		public static Func<DeserializeInfo, Boolean> <>9__13_3; //Field offset: 0xB0

		private static <>c() { }

		public <>c() { }

		internal bool <.cctor>b__29_0(MethodInfo x) { }

		internal MethodInfo <.cctor>b__29_1(Type t) { }

		internal MethodInfo <.cctor>b__29_2(Type t) { }

		internal bool <.cctor>b__29_3(ConstructorInfo x) { }

		internal bool <.cctor>b__29_4(ConstructorInfo x) { }

		internal bool <BuildConstructor>b__5_0(EmittableMember x) { }

		internal bool <BuildConstructor>b__5_1(EmittableMember x) { }

		internal bool <BuildCustomFormatterField>b__6_0(EmittableMember x) { }

		internal bool <BuildDeserialize>b__10_1(Type x) { }

		internal bool <BuildDeserialize>b__10_10(MethodInfo x) { }

		internal int <BuildDeserialize>b__10_2(EmittableMember x) { }

		internal int <BuildDeserialize>b__10_3(EmittableMember x) { }

		internal Label <BuildDeserialize>b__10_9(DeserializeInfo x) { }

		internal bool <BuildFormatterToDynamicMethod>b__4_0(EmittableMember x) { }

		internal bool <BuildFormatterToDynamicMethod>b__4_1(EmittableMember x) { }

		internal bool <BuildSerialize>b__7_0(Type x) { }

		internal bool <BuildSerialize>b__7_1(MethodInfo x) { }

		internal bool <BuildSerialize>b__7_10(EmittableMember x) { }

		internal bool <BuildSerialize>b__7_2(EmittableMember x) { }

		internal int <BuildSerialize>b__7_3(EmittableMember x) { }

		internal bool <BuildSerialize>b__7_4(EmittableMember x) { }

		internal int <BuildSerialize>b__7_5(EmittableMember x) { }

		internal bool <BuildSerialize>b__7_8(EmittableMember x) { }

		internal int <EmitDeserializeValue>b__12_0(MethodInfo x) { }

		internal bool <EmitNewObject>b__13_1(DeserializeInfo x) { }

		internal bool <EmitNewObject>b__13_3(DeserializeInfo x) { }

		internal int <EmitSerializeValue>b__9_5(MethodInfo x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public ILGenerator il; //Field offset: 0x10
		public Nullable<Label> gotoDefault; //Field offset: 0x18
		public ArgumentField argBytes; //Field offset: 0x20
		public ArgumentField argOffset; //Field offset: 0x30
		public ArgumentField argReadSize; //Field offset: 0x40
		public DeserializeInfo[] infoList; //Field offset: 0x50
		public Func<Int32, EmittableMember, Action> tryEmitLoadCustomFormatter; //Field offset: 0x58
		public ArgumentField argResolver; //Field offset: 0x60

		public <>c__DisplayClass10_0() { }

		internal DeserializeInfo <BuildDeserialize>b__0(EmittableMember item) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_1
	{
		public Dictionary<Int32, EmittableMember> intKeyMap; //Field offset: 0x10
		public <>c__DisplayClass10_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass10_1() { }

		internal DeserializeInfo <BuildDeserialize>b__4(int x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_2
	{
		public LocalBuilder keyArraySegment; //Field offset: 0x10
		public LocalBuilder buffer; //Field offset: 0x18
		public LocalBuilder p; //Field offset: 0x20
		public LocalBuilder rest; //Field offset: 0x28
		public AutomataDictionary automata; //Field offset: 0x30
		public LocalBuilder longKey; //Field offset: 0x38
		public <>c__DisplayClass10_0 CS$<>8__locals2; //Field offset: 0x40

		public <>c__DisplayClass10_2() { }

		internal void <BuildDeserialize>b__5(LocalBuilder forILocal) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_3
	{
		public Label loopEnd; //Field offset: 0x10
		public Label readNext; //Field offset: 0x14
		public <>c__DisplayClass10_2 CS$<>8__locals3; //Field offset: 0x18

		public <>c__DisplayClass10_3() { }

		internal void <BuildDeserialize>b__6(KeyValuePair<String, Int32> x) { }

		internal void <BuildDeserialize>b__7() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_4
	{
		public LocalBuilder key; //Field offset: 0x10
		public Label switchDefault; //Field offset: 0x18
		public <>c__DisplayClass10_0 CS$<>8__locals4; //Field offset: 0x20

		public <>c__DisplayClass10_4() { }

		internal void <BuildDeserialize>b__8(LocalBuilder forILocal) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_0
	{
		public EmittableMember item; //Field offset: 0x10

		public <>c__DisplayClass13_0() { }

		internal bool <EmitNewObject>b__0(DeserializeInfo x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass13_1
	{
		public EmittableMember item; //Field offset: 0x10

		public <>c__DisplayClass13_1() { }

		internal bool <EmitNewObject>b__2(DeserializeInfo x) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public FieldBuilder stringByteKeysField; //Field offset: 0x10
		public Dictionary<EmittableMember, FieldInfo> customFormatterLookup; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_1
	{
		public ILGenerator il; //Field offset: 0x10
		public <>c__DisplayClass3_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass3_1() { }

		internal void <BuildType>b__0() { }

		internal Action <BuildType>b__1(int index, EmittableMember member) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_2
	{
		public FieldInfo fi; //Field offset: 0x10
		public <>c__DisplayClass3_1 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass3_2() { }

		internal void <BuildType>b__2() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_3
	{
		public ILGenerator il; //Field offset: 0x10
		public <>c__DisplayClass3_0 CS$<>8__locals3; //Field offset: 0x18

		public <>c__DisplayClass3_3() { }

		internal Action <BuildType>b__3(int index, EmittableMember member) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_4
	{
		public FieldInfo fi; //Field offset: 0x10
		public <>c__DisplayClass3_3 CS$<>8__locals4; //Field offset: 0x18

		public <>c__DisplayClass3_4() { }

		internal void <BuildType>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_0
	{
		public List<Object> serializeCustomFormatters; //Field offset: 0x10
		public List<Object> deserializeCustomFormatters; //Field offset: 0x18

		public <>c__DisplayClass4_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_1
	{
		public ILGenerator il; //Field offset: 0x10
		public <>c__DisplayClass4_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass4_1() { }

		internal void <BuildFormatterToDynamicMethod>b__2() { }

		internal Action <BuildFormatterToDynamicMethod>b__3(int index, EmittableMember member) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_2
	{
		public int index; //Field offset: 0x10
		public <>c__DisplayClass4_1 CS$<>8__locals2; //Field offset: 0x18

		public <>c__DisplayClass4_2() { }

		internal void <BuildFormatterToDynamicMethod>b__4() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_3
	{
		public ILGenerator il; //Field offset: 0x10
		public <>c__DisplayClass4_0 CS$<>8__locals3; //Field offset: 0x18

		public <>c__DisplayClass4_3() { }

		internal Action <BuildFormatterToDynamicMethod>b__5(int index, EmittableMember member) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass4_4
	{
		public int index; //Field offset: 0x10
		public <>c__DisplayClass4_3 CS$<>8__locals4; //Field offset: 0x18

		public <>c__DisplayClass4_4() { }

		internal void <BuildFormatterToDynamicMethod>b__6() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		public ILGenerator il; //Field offset: 0x10
		public Action emitStringByteKeys; //Field offset: 0x18
		public Action <>9__7; //Field offset: 0x20

		public <>c__DisplayClass7_0() { }

		internal void <BuildSerialize>b__7() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_1
	{
		public int maxKey; //Field offset: 0x10
		public <>c__DisplayClass7_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass7_1() { }

		internal void <BuildSerialize>b__6() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_2
	{
		public int writeCount; //Field offset: 0x10
		public int index; //Field offset: 0x14
		public <>c__DisplayClass7_0 CS$<>8__locals2; //Field offset: 0x18
		public Action <>9__11; //Field offset: 0x20

		public <>c__DisplayClass7_2() { }

		internal void <BuildSerialize>b__11() { }

		internal void <BuildSerialize>b__9() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass9_0
	{
		public Action emitter; //Field offset: 0x10
		public ArgumentField argValue; //Field offset: 0x18
		public EmittableMember member; //Field offset: 0x28
		public ILGenerator il; //Field offset: 0x30
		public ArgumentField argResolver; //Field offset: 0x38
		public Type t; //Field offset: 0x48

		public <>c__DisplayClass9_0() { }

		internal void <EmitSerializeValue>b__0() { }

		internal void <EmitSerializeValue>b__1() { }

		internal void <EmitSerializeValue>b__2() { }

		internal void <EmitSerializeValue>b__3() { }

		internal void <EmitSerializeValue>b__4() { }

	}

	private class DeserializeInfo
	{
		[CompilerGenerated]
		private EmittableMember <MemberInfo>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		private LocalBuilder <LocalField>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		private Label <SwitchLabel>k__BackingField; //Field offset: 0x20

		public LocalBuilder LocalField
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public EmittableMember MemberInfo
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			 set { } //Length: 13
		}

		public Label SwitchLabel
		{
			[CompilerGenerated]
			 get { } //Length: 4
			[CompilerGenerated]
			 set { } //Length: 4
		}

		public DeserializeInfo() { }

		[CompilerGenerated]
		public LocalBuilder get_LocalField() { }

		[CompilerGenerated]
		public EmittableMember get_MemberInfo() { }

		[CompilerGenerated]
		public Label get_SwitchLabel() { }

		[CompilerGenerated]
		public void set_LocalField(LocalBuilder value) { }

		[CompilerGenerated]
		public void set_MemberInfo(EmittableMember value) { }

		[CompilerGenerated]
		public void set_SwitchLabel(Label value) { }

	}

	public static class EmitInfo
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0

			private static <>c() { }

			public <>c() { }

		}

		public static class MessagePackFormatterAttr
		{
			[CompilerGenerated]
			private sealed class <>c
			{
				public static readonly <>c <>9; //Field offset: 0x0

				private static <>c() { }

				public <>c() { }

			}

			internal static readonly MethodInfo FormatterType; //Field offset: 0x0
			internal static readonly MethodInfo Arguments; //Field offset: 0x8

			private static MessagePackFormatterAttr() { }

		}

		public static readonly MethodInfo GetTypeFromHandle; //Field offset: 0x0
		public static readonly MethodInfo TypeGetProperty; //Field offset: 0x8
		public static readonly MethodInfo TypeGetField; //Field offset: 0x10
		public static readonly MethodInfo GetCustomAttributeMessagePackFormatterAttribute; //Field offset: 0x18
		public static readonly MethodInfo ActivatorCreateInstance; //Field offset: 0x20

		private static EmitInfo() { }

	}

	public static class MessagePackBinaryTypeInfo
	{
		public static TypeInfo TypeInfo; //Field offset: 0x0
		public static readonly MethodInfo GetEncodedStringBytes; //Field offset: 0x8
		public static MethodInfo WriteFixedMapHeaderUnsafe; //Field offset: 0x10
		public static MethodInfo WriteFixedArrayHeaderUnsafe; //Field offset: 0x18
		public static MethodInfo WriteMapHeader; //Field offset: 0x20
		public static MethodInfo WriteArrayHeader; //Field offset: 0x28
		public static MethodInfo WritePositiveFixedIntUnsafe; //Field offset: 0x30
		public static MethodInfo WriteInt32; //Field offset: 0x38
		public static MethodInfo WriteBytes; //Field offset: 0x40
		public static MethodInfo WriteNil; //Field offset: 0x48
		public static MethodInfo ReadBytes; //Field offset: 0x50
		public static MethodInfo ReadInt32; //Field offset: 0x58
		public static MethodInfo ReadString; //Field offset: 0x60
		public static MethodInfo ReadStringSegment; //Field offset: 0x68
		public static MethodInfo IsNil; //Field offset: 0x70
		public static MethodInfo ReadNextBlock; //Field offset: 0x78
		public static MethodInfo WriteStringUnsafe; //Field offset: 0x80
		public static MethodInfo WriteStringBytes; //Field offset: 0x88
		public static MethodInfo WriteRaw; //Field offset: 0x90
		public static MethodInfo ReadArrayHeader; //Field offset: 0x98
		public static MethodInfo ReadMapHeader; //Field offset: 0xA0

		private static MessagePackBinaryTypeInfo() { }

	}

	private static readonly Regex SubtractFullNameRegex; //Field offset: 0x0
	private static int nameSequence; //Field offset: 0x8
	private static HashSet<Type> ignoreTypes; //Field offset: 0x10
	private static readonly Type refByte; //Field offset: 0x18
	private static readonly Type refInt; //Field offset: 0x20
	private static readonly MethodInfo getFormatterWithVerify; //Field offset: 0x28
	private static readonly MethodInfo securityDepthStep; //Field offset: 0x30
	private static readonly MethodInfo idisposableDispose; //Field offset: 0x38
	private static readonly Func<Type, MethodInfo> getSerialize; //Field offset: 0x40
	private static readonly Func<Type, MethodInfo> getDeserialize; //Field offset: 0x48
	private static readonly ConstructorInfo invalidOperationExceptionConstructor; //Field offset: 0x50
	private static readonly MethodInfo onBeforeSerialize; //Field offset: 0x58
	private static readonly MethodInfo onAfterDeserialize; //Field offset: 0x60
	private static readonly ConstructorInfo objectCtor; //Field offset: 0x68

	private static DynamicObjectTypeBuilder() { }

	private static void BuildConstructor(Type type, ObjectSerializationInfo info, ConstructorInfo method, FieldBuilder stringByteKeysField, ILGenerator il) { }

	private static Dictionary<EmittableMember, FieldInfo> BuildCustomFormatterField(TypeBuilder builder, ObjectSerializationInfo info, ILGenerator il) { }

	private static void BuildDeserialize(Type type, ObjectSerializationInfo info, ILGenerator il, Func<Int32, EmittableMember, Action> tryEmitLoadCustomFormatter, int firstArgIndex) { }

	public static object BuildFormatterToDynamicMethod(Type type, bool forceStringKey, bool contractless, bool allowPrivate) { }

	private static void BuildSerialize(Type type, ObjectSerializationInfo info, ILGenerator il, Action emitStringByteKeys, Func<Int32, EmittableMember, Action> tryEmitLoadCustomFormatter, int firstArgIndex) { }

	public static TypeInfo BuildType(DynamicAssembly assembly, Type type, bool forceStringKey, bool contractless) { }

	private static void EmitDeserializeValue(ILGenerator il, DeserializeInfo info, int index, Func<Int32, EmittableMember, Action> tryEmitLoadCustomFormatter, ArgumentField argBytes, ArgumentField argOffset, ArgumentField argResolver, ArgumentField argReadSize) { }

	private static LocalBuilder EmitNewObject(ILGenerator il, Type type, ObjectSerializationInfo info, DeserializeInfo[] members) { }

	private static void EmitOffsetPlusEqual(ILGenerator il, Action loadEmit, Action emit, ArgumentField argBytes, ArgumentField argOffset) { }

	private static void EmitOffsetPlusReadSize(ILGenerator il, ArgumentField argOffset, ArgumentField argReadSize) { }

	private static void EmitSerializeValue(ILGenerator il, TypeInfo type, EmittableMember member, int index, Func<Int32, EmittableMember, Action> tryEmitLoadCustomFormatter, ArgumentField argBytes, ArgumentField argOffset, ArgumentField argValue, ArgumentField argResolver) { }

	private static bool IsOptimizeTargetType(Type type) { }

}

