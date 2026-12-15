namespace Framework.Http.Context;

[GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
[JsonSerializable(typeof(AppleAppStoreJwtReceipt))]
[JsonSerializable(typeof(GooglePlayReceipt))]
[JsonSerializable(typeof(SteamReceipt))]
[JsonSerializable(typeof(SamsungReceipt))]
[JsonSerializable(typeof(TestReceipt))]
[JsonSerializable(typeof(ReceiptError))]
[JsonSourceGenerationOptions(AllowOutOfOrderMetadataProperties = True)]
[Nullable(0)]
[NullableContext(1)]
public class PpsContext : JsonSerializerContext, IJsonTypeInfoResolver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		[Nullable(0)]
		public static readonly <>c <>9; //Field offset: 0x0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], Database> <>9__12_0; //Field offset: 0x8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__12_2; //Field offset: 0x10
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, DatabaseMessage> <>9__13_0; //Field offset: 0x18
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, DatabaseMessage> <>9__13_1; //Field offset: 0x20
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__13_2; //Field offset: 0x28
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], GameServer> <>9__23_0; //Field offset: 0x30
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__23_2; //Field offset: 0x38
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, GameServerMessage> <>9__24_0; //Field offset: 0x40
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, GameServerMessage> <>9__24_1; //Field offset: 0x48
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__24_2; //Field offset: 0x50
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], Receipt> <>9__34_0; //Field offset: 0x58
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__34_2; //Field offset: 0x60
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, ReceiptMessage> <>9__35_0; //Field offset: 0x68
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, ReceiptMessage> <>9__35_1; //Field offset: 0x70
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__35_2; //Field offset: 0x78
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], AppleAppStoreJwtReceipt> <>9__45_0; //Field offset: 0x80
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__45_2; //Field offset: 0x88
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__46_0; //Field offset: 0x90
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__46_1; //Field offset: 0x98
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__46_2; //Field offset: 0xA0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__46_3; //Field offset: 0xA8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__46_4; //Field offset: 0xB0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__46_5; //Field offset: 0xB8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], GooglePlayReceipt> <>9__52_0; //Field offset: 0xC0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__52_2; //Field offset: 0xC8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__53_0; //Field offset: 0xD0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__53_1; //Field offset: 0xD8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__53_2; //Field offset: 0xE0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__53_3; //Field offset: 0xE8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__53_4; //Field offset: 0xF0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__53_5; //Field offset: 0xF8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, Double> <>9__53_6; //Field offset: 0x100
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, Double> <>9__53_7; //Field offset: 0x108
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__53_8; //Field offset: 0x110
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__53_9; //Field offset: 0x118
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__53_10; //Field offset: 0x120
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__53_11; //Field offset: 0x128
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__53_12; //Field offset: 0x130
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__53_13; //Field offset: 0x138
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__53_14; //Field offset: 0x140
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], SamsungReceipt> <>9__59_0; //Field offset: 0x148
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__59_2; //Field offset: 0x150
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__60_0; //Field offset: 0x158
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__60_1; //Field offset: 0x160
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__60_2; //Field offset: 0x168
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__60_3; //Field offset: 0x170
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__60_4; //Field offset: 0x178
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__60_5; //Field offset: 0x180
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], SteamReceipt> <>9__66_0; //Field offset: 0x188
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__66_2; //Field offset: 0x190
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, UInt32> <>9__67_0; //Field offset: 0x198
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, UInt32> <>9__67_1; //Field offset: 0x1A0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__67_2; //Field offset: 0x1A8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, UInt64> <>9__67_3; //Field offset: 0x1B0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, UInt64> <>9__67_4; //Field offset: 0x1B8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__67_5; //Field offset: 0x1C0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, UInt64> <>9__67_6; //Field offset: 0x1C8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, UInt64> <>9__67_7; //Field offset: 0x1D0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__67_8; //Field offset: 0x1D8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__67_9; //Field offset: 0x1E0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__67_10; //Field offset: 0x1E8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__67_11; //Field offset: 0x1F0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1, 1})]
		public static Func<Object[], TestReceipt> <>9__73_0; //Field offset: 0x1F8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__73_2; //Field offset: 0x200
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__74_0; //Field offset: 0x208
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__74_1; //Field offset: 0x210
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__74_2; //Field offset: 0x218
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__74_3; //Field offset: 0x220
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__74_4; //Field offset: 0x228
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__74_5; //Field offset: 0x230
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, Int32> <>9__74_6; //Field offset: 0x238
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, Int32> <>9__74_7; //Field offset: 0x240
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__74_8; //Field offset: 0x248
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, Int64> <>9__74_9; //Field offset: 0x250
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, Int64> <>9__74_10; //Field offset: 0x258
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__74_11; //Field offset: 0x260
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<Object, Double> <>9__74_12; //Field offset: 0x268
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Action<Object, Double> <>9__74_13; //Field offset: 0x270
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__74_14; //Field offset: 0x278
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__74_15; //Field offset: 0x280
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__74_16; //Field offset: 0x288
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__74_17; //Field offset: 0x290
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__74_18; //Field offset: 0x298
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__74_19; //Field offset: 0x2A0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__74_20; //Field offset: 0x2A8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__74_21; //Field offset: 0x2B0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__74_22; //Field offset: 0x2B8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__74_23; //Field offset: 0x2C0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Func<Object, String> <>9__74_24; //Field offset: 0x2C8
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 2})]
		public static Action<Object, String> <>9__74_25; //Field offset: 0x2D0
		[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
		public static Func<ICustomAttributeProvider> <>9__74_26; //Field offset: 0x2D8

		private static <>c() { }

		public <>c() { }

		internal string <AppleAppStoreJwtReceiptPropInit>b__46_0(object obj) { }

		internal void <AppleAppStoreJwtReceiptPropInit>b__46_1(object obj, string value) { }

		internal ICustomAttributeProvider <AppleAppStoreJwtReceiptPropInit>b__46_2() { }

		internal string <AppleAppStoreJwtReceiptPropInit>b__46_3(object obj) { }

		internal void <AppleAppStoreJwtReceiptPropInit>b__46_4(object obj, string value) { }

		internal ICustomAttributeProvider <AppleAppStoreJwtReceiptPropInit>b__46_5() { }

		internal AppleAppStoreJwtReceipt <Create_AppleAppStoreJwtReceipt>b__45_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_AppleAppStoreJwtReceipt>b__45_2() { }

		internal Database <Create_Database>b__12_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_Database>b__12_2() { }

		internal GameServer <Create_GameServer>b__23_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_GameServer>b__23_2() { }

		internal GooglePlayReceipt <Create_GooglePlayReceipt>b__52_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_GooglePlayReceipt>b__52_2() { }

		internal Receipt <Create_Receipt>b__34_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_Receipt>b__34_2() { }

		internal SamsungReceipt <Create_SamsungReceipt>b__59_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_SamsungReceipt>b__59_2() { }

		internal SteamReceipt <Create_SteamReceipt>b__66_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_SteamReceipt>b__66_2() { }

		internal TestReceipt <Create_TestReceipt>b__73_0(Object[] args) { }

		internal ICustomAttributeProvider <Create_TestReceipt>b__73_2() { }

		internal DatabaseMessage <DatabasePropInit>b__13_0(object obj) { }

		internal void <DatabasePropInit>b__13_1(object obj, DatabaseMessage value) { }

		internal ICustomAttributeProvider <DatabasePropInit>b__13_2() { }

		internal GameServerMessage <GameServerPropInit>b__24_0(object obj) { }

		internal void <GameServerPropInit>b__24_1(object obj, GameServerMessage value) { }

		internal ICustomAttributeProvider <GameServerPropInit>b__24_2() { }

		internal string <GooglePlayReceiptPropInit>b__53_0(object obj) { }

		internal void <GooglePlayReceiptPropInit>b__53_1(object obj, string value) { }

		internal void <GooglePlayReceiptPropInit>b__53_10(object obj, string value) { }

		internal ICustomAttributeProvider <GooglePlayReceiptPropInit>b__53_11() { }

		internal string <GooglePlayReceiptPropInit>b__53_12(object obj) { }

		internal void <GooglePlayReceiptPropInit>b__53_13(object obj, string value) { }

		internal ICustomAttributeProvider <GooglePlayReceiptPropInit>b__53_14() { }

		internal ICustomAttributeProvider <GooglePlayReceiptPropInit>b__53_2() { }

		internal string <GooglePlayReceiptPropInit>b__53_3(object obj) { }

		internal void <GooglePlayReceiptPropInit>b__53_4(object obj, string value) { }

		internal ICustomAttributeProvider <GooglePlayReceiptPropInit>b__53_5() { }

		internal double <GooglePlayReceiptPropInit>b__53_6(object obj) { }

		internal void <GooglePlayReceiptPropInit>b__53_7(object obj, double value) { }

		internal ICustomAttributeProvider <GooglePlayReceiptPropInit>b__53_8() { }

		internal string <GooglePlayReceiptPropInit>b__53_9(object obj) { }

		internal ReceiptMessage <ReceiptPropInit>b__35_0(object obj) { }

		internal void <ReceiptPropInit>b__35_1(object obj, ReceiptMessage value) { }

		internal ICustomAttributeProvider <ReceiptPropInit>b__35_2() { }

		internal string <SamsungReceiptPropInit>b__60_0(object obj) { }

		internal void <SamsungReceiptPropInit>b__60_1(object obj, string value) { }

		internal ICustomAttributeProvider <SamsungReceiptPropInit>b__60_2() { }

		internal string <SamsungReceiptPropInit>b__60_3(object obj) { }

		internal void <SamsungReceiptPropInit>b__60_4(object obj, string value) { }

		internal ICustomAttributeProvider <SamsungReceiptPropInit>b__60_5() { }

		internal uint <SteamReceiptPropInit>b__67_0(object obj) { }

		internal void <SteamReceiptPropInit>b__67_1(object obj, uint value) { }

		internal void <SteamReceiptPropInit>b__67_10(object obj, string value) { }

		internal ICustomAttributeProvider <SteamReceiptPropInit>b__67_11() { }

		internal ICustomAttributeProvider <SteamReceiptPropInit>b__67_2() { }

		internal ulong <SteamReceiptPropInit>b__67_3(object obj) { }

		internal void <SteamReceiptPropInit>b__67_4(object obj, ulong value) { }

		internal ICustomAttributeProvider <SteamReceiptPropInit>b__67_5() { }

		internal ulong <SteamReceiptPropInit>b__67_6(object obj) { }

		internal void <SteamReceiptPropInit>b__67_7(object obj, ulong value) { }

		internal ICustomAttributeProvider <SteamReceiptPropInit>b__67_8() { }

		internal string <SteamReceiptPropInit>b__67_9(object obj) { }

		internal string <TestReceiptPropInit>b__74_0(object obj) { }

		internal void <TestReceiptPropInit>b__74_1(object obj, string value) { }

		internal void <TestReceiptPropInit>b__74_10(object obj, long value) { }

		internal ICustomAttributeProvider <TestReceiptPropInit>b__74_11() { }

		internal double <TestReceiptPropInit>b__74_12(object obj) { }

		internal void <TestReceiptPropInit>b__74_13(object obj, double value) { }

		internal ICustomAttributeProvider <TestReceiptPropInit>b__74_14() { }

		internal string <TestReceiptPropInit>b__74_15(object obj) { }

		internal void <TestReceiptPropInit>b__74_16(object obj, string value) { }

		internal ICustomAttributeProvider <TestReceiptPropInit>b__74_17() { }

		internal string <TestReceiptPropInit>b__74_18(object obj) { }

		internal void <TestReceiptPropInit>b__74_19(object obj, string value) { }

		internal ICustomAttributeProvider <TestReceiptPropInit>b__74_2() { }

		internal ICustomAttributeProvider <TestReceiptPropInit>b__74_20() { }

		internal string <TestReceiptPropInit>b__74_21(object obj) { }

		internal void <TestReceiptPropInit>b__74_22(object obj, string value) { }

		internal ICustomAttributeProvider <TestReceiptPropInit>b__74_23() { }

		internal string <TestReceiptPropInit>b__74_24(object obj) { }

		internal void <TestReceiptPropInit>b__74_25(object obj, string value) { }

		internal ICustomAttributeProvider <TestReceiptPropInit>b__74_26() { }

		internal string <TestReceiptPropInit>b__74_3(object obj) { }

		internal void <TestReceiptPropInit>b__74_4(object obj, string value) { }

		internal ICustomAttributeProvider <TestReceiptPropInit>b__74_5() { }

		internal int <TestReceiptPropInit>b__74_6(object obj) { }

		internal void <TestReceiptPropInit>b__74_7(object obj, int value) { }

		internal ICustomAttributeProvider <TestReceiptPropInit>b__74_8() { }

		internal long <TestReceiptPropInit>b__74_9(object obj) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass12_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass12_0() { }

		internal JsonPropertyInfo[] <Create_Database>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass23_0() { }

		internal JsonPropertyInfo[] <Create_GameServer>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass34_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass34_0() { }

		internal JsonPropertyInfo[] <Create_Receipt>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass45_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass45_0() { }

		internal JsonPropertyInfo[] <Create_AppleAppStoreJwtReceipt>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass52_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass52_0() { }

		internal JsonPropertyInfo[] <Create_GooglePlayReceipt>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass59_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass59_0() { }

		internal JsonPropertyInfo[] <Create_SamsungReceipt>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass66_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass66_0() { }

		internal JsonPropertyInfo[] <Create_SteamReceipt>b__1(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass7_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass7_0() { }

		internal JsonPropertyInfo[] <Create_ReceiptError>b__0(JsonSerializerContext _) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass73_0
	{
		[Nullable(0)]
		public JsonSerializerOptions options; //Field offset: 0x10

		public <>c__DisplayClass73_0() { }

		internal JsonPropertyInfo[] <Create_TestReceipt>b__1(JsonSerializerContext _) { }

	}

	private static readonly JsonSerializerOptions s_defaultOptions; //Field offset: 0x0
	private const BindingFlags InstanceMemberBindingFlags = 52; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly PpsContext <Default>k__BackingField; //Field offset: 0x8
	private static readonly JsonEncodedText PropName_message; //Field offset: 0x10
	private static readonly JsonEncodedText PropName_payload; //Field offset: 0x20
	private static readonly JsonEncodedText PropName_virtual_item_id; //Field offset: 0x30
	private static readonly JsonEncodedText PropName_json; //Field offset: 0x40
	private static readonly JsonEncodedText PropName_signature; //Field offset: 0x50
	private static readonly JsonEncodedText PropName_price; //Field offset: 0x60
	private static readonly JsonEncodedText PropName_currency; //Field offset: 0x70
	private static readonly JsonEncodedText PropName_purchase_id; //Field offset: 0x80
	private static readonly JsonEncodedText PropName_item_id; //Field offset: 0x90
	private static readonly JsonEncodedText PropName_order_id; //Field offset: 0xA0
	private static readonly JsonEncodedText PropName_transaction_id; //Field offset: 0xB0
	private static readonly JsonEncodedText PropName_payment_id; //Field offset: 0xC0
	private static readonly JsonEncodedText PropName_quantity; //Field offset: 0xD0
	private static readonly JsonEncodedText PropName_purchase_time; //Field offset: 0xE0
	[Nullable(2)]
	private JsonTypeInfo<Double> _Double; //Field offset: 0x18
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<ReceiptError> _ReceiptError; //Field offset: 0x20
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Database> _Database; //Field offset: 0x28
	[Nullable(2)]
	private JsonTypeInfo<DatabaseMessage> _DatabaseMessage; //Field offset: 0x30
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<GameServer> _GameServer; //Field offset: 0x38
	[Nullable(2)]
	private JsonTypeInfo<GameServerMessage> _GameServerMessage; //Field offset: 0x40
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<Receipt> _Receipt; //Field offset: 0x48
	[Nullable(2)]
	private JsonTypeInfo<ReceiptMessage> _ReceiptMessage; //Field offset: 0x50
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<AppleAppStoreJwtReceipt> _AppleAppStoreJwtReceipt; //Field offset: 0x58
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<GooglePlayReceipt> _GooglePlayReceipt; //Field offset: 0x60
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<SamsungReceipt> _SamsungReceipt; //Field offset: 0x68
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<SteamReceipt> _SteamReceipt; //Field offset: 0x70
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<TestReceipt> _TestReceipt; //Field offset: 0x78
	[Nullable(2)]
	private JsonTypeInfo<Int32> _Int32; //Field offset: 0x80
	[Nullable(2)]
	private JsonTypeInfo<Int64> _Int64; //Field offset: 0x88
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1})]
	private JsonTypeInfo<String> _String; //Field offset: 0x90
	[Nullable(2)]
	private JsonTypeInfo<UInt32> _UInt32; //Field offset: 0x98
	[Nullable(2)]
	private JsonTypeInfo<UInt64> _UInt64; //Field offset: 0xA0
	[CompilerGenerated]
	[Nullable(2)]
	private readonly JsonSerializerOptions <GeneratedSerializerOptions>k__BackingField; //Field offset: 0xA8

	[Nullable(0)]
	public JsonTypeInfo<AppleAppStoreJwtReceipt> AppleAppStoreJwtReceipt
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<Database> Database
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<DatabaseMessage> DatabaseMessage
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	public static PpsContext Default
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	[Nullable(0)]
	public JsonTypeInfo<Double> Double
	{
		[NullableContext(0)]
		 get { } //Length: 201
	}

	[Nullable(0)]
	public JsonTypeInfo<GameServer> GameServer
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<GameServerMessage> GameServerMessage
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(2)]
	protected virtual JsonSerializerOptions GeneratedSerializerOptions
	{
		[CompilerGenerated]
		[NullableContext(2)]
		 get { } //Length: 8
	}

	[Nullable(0)]
	public JsonTypeInfo<GooglePlayReceipt> GooglePlayReceipt
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<Int32> Int32
	{
		[NullableContext(0)]
		 get { } //Length: 210
	}

	[Nullable(0)]
	public JsonTypeInfo<Int64> Int64
	{
		[NullableContext(0)]
		 get { } //Length: 210
	}

	[Nullable(0)]
	public JsonTypeInfo<Receipt> Receipt
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<ReceiptError> ReceiptError
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<ReceiptMessage> ReceiptMessage
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<SamsungReceipt> SamsungReceipt
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<SteamReceipt> SteamReceipt
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<String> String
	{
		[NullableContext(0)]
		 get { } //Length: 210
	}

	[Nullable(0)]
	public JsonTypeInfo<TestReceipt> TestReceipt
	{
		[NullableContext(0)]
		 get { } //Length: 212
	}

	[Nullable(0)]
	public JsonTypeInfo<UInt32> UInt32
	{
		[NullableContext(0)]
		 get { } //Length: 210
	}

	[Nullable(0)]
	public JsonTypeInfo<UInt64> UInt64
	{
		[NullableContext(0)]
		 get { } //Length: 210
	}

	private static PpsContext() { }

	public PpsContext() { }

	public PpsContext(JsonSerializerOptions options) { }

	private static JsonParameterInfoValues[] AppleAppStoreJwtReceiptCtorParamInit() { }

	private static JsonPropertyInfo[] AppleAppStoreJwtReceiptPropInit(JsonSerializerOptions options) { }

	private void AppleAppStoreJwtReceiptSerializeHandler(Utf8JsonWriter writer, AppleAppStoreJwtReceipt value) { }

	private JsonTypeInfo<AppleAppStoreJwtReceipt> Create_AppleAppStoreJwtReceipt(JsonSerializerOptions options) { }

	private JsonTypeInfo<Database> Create_Database(JsonSerializerOptions options) { }

	private JsonTypeInfo<DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options) { }

	private JsonTypeInfo<Double> Create_Double(JsonSerializerOptions options) { }

	private JsonTypeInfo<GameServer> Create_GameServer(JsonSerializerOptions options) { }

	private JsonTypeInfo<GameServerMessage> Create_GameServerMessage(JsonSerializerOptions options) { }

	private JsonTypeInfo<GooglePlayReceipt> Create_GooglePlayReceipt(JsonSerializerOptions options) { }

	private JsonTypeInfo<Int32> Create_Int32(JsonSerializerOptions options) { }

	private JsonTypeInfo<Int64> Create_Int64(JsonSerializerOptions options) { }

	private JsonTypeInfo<Receipt> Create_Receipt(JsonSerializerOptions options) { }

	private JsonTypeInfo<ReceiptError> Create_ReceiptError(JsonSerializerOptions options) { }

	private JsonTypeInfo<ReceiptMessage> Create_ReceiptMessage(JsonSerializerOptions options) { }

	private JsonTypeInfo<SamsungReceipt> Create_SamsungReceipt(JsonSerializerOptions options) { }

	private JsonTypeInfo<SteamReceipt> Create_SteamReceipt(JsonSerializerOptions options) { }

	private JsonTypeInfo<String> Create_String(JsonSerializerOptions options) { }

	private JsonTypeInfo<TestReceipt> Create_TestReceipt(JsonSerializerOptions options) { }

	private JsonTypeInfo<UInt32> Create_UInt32(JsonSerializerOptions options) { }

	private JsonTypeInfo<UInt64> Create_UInt64(JsonSerializerOptions options) { }

	private static JsonParameterInfoValues[] DatabaseCtorParamInit() { }

	private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options) { }

	private void DatabaseSerializeHandler(Utf8JsonWriter writer, Database value) { }

	private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true) { }

	private static JsonParameterInfoValues[] GameServerCtorParamInit() { }

	private static JsonPropertyInfo[] GameServerPropInit(JsonSerializerOptions options) { }

	private void GameServerSerializeHandler(Utf8JsonWriter writer, GameServer value) { }

	[NullableContext(0)]
	public JsonTypeInfo<AppleAppStoreJwtReceipt> get_AppleAppStoreJwtReceipt() { }

	[NullableContext(0)]
	public JsonTypeInfo<Database> get_Database() { }

	[NullableContext(0)]
	public JsonTypeInfo<DatabaseMessage> get_DatabaseMessage() { }

	[CompilerGenerated]
	public static PpsContext get_Default() { }

	[NullableContext(0)]
	public JsonTypeInfo<Double> get_Double() { }

	[NullableContext(0)]
	public JsonTypeInfo<GameServer> get_GameServer() { }

	[NullableContext(0)]
	public JsonTypeInfo<GameServerMessage> get_GameServerMessage() { }

	[CompilerGenerated]
	[NullableContext(2)]
	protected virtual JsonSerializerOptions get_GeneratedSerializerOptions() { }

	[NullableContext(0)]
	public JsonTypeInfo<GooglePlayReceipt> get_GooglePlayReceipt() { }

	[NullableContext(0)]
	public JsonTypeInfo<Int32> get_Int32() { }

	[NullableContext(0)]
	public JsonTypeInfo<Int64> get_Int64() { }

	[NullableContext(0)]
	public JsonTypeInfo<Receipt> get_Receipt() { }

	[NullableContext(0)]
	public JsonTypeInfo<ReceiptError> get_ReceiptError() { }

	[NullableContext(0)]
	public JsonTypeInfo<ReceiptMessage> get_ReceiptMessage() { }

	[NullableContext(0)]
	public JsonTypeInfo<SamsungReceipt> get_SamsungReceipt() { }

	[NullableContext(0)]
	public JsonTypeInfo<SteamReceipt> get_SteamReceipt() { }

	[NullableContext(0)]
	public JsonTypeInfo<String> get_String() { }

	[NullableContext(0)]
	public JsonTypeInfo<TestReceipt> get_TestReceipt() { }

	[NullableContext(0)]
	public JsonTypeInfo<UInt32> get_UInt32() { }

	[NullableContext(0)]
	public JsonTypeInfo<UInt64> get_UInt64() { }

	private static JsonConverter GetRuntimeConverterForType(Type type, JsonSerializerOptions options) { }

	public virtual JsonTypeInfo GetTypeInfo(Type type) { }

	private override JsonTypeInfo global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options) { }

	private static JsonParameterInfoValues[] GooglePlayReceiptCtorParamInit() { }

	private static JsonPropertyInfo[] GooglePlayReceiptPropInit(JsonSerializerOptions options) { }

	private void GooglePlayReceiptSerializeHandler(Utf8JsonWriter writer, GooglePlayReceipt value) { }

	private static JsonParameterInfoValues[] ReceiptCtorParamInit() { }

	private static JsonPropertyInfo[] ReceiptErrorPropInit(JsonSerializerOptions options) { }

	private static JsonPropertyInfo[] ReceiptPropInit(JsonSerializerOptions options) { }

	private void ReceiptSerializeHandler(Utf8JsonWriter writer, Receipt value) { }

	private static JsonParameterInfoValues[] SamsungReceiptCtorParamInit() { }

	private static JsonPropertyInfo[] SamsungReceiptPropInit(JsonSerializerOptions options) { }

	private void SamsungReceiptSerializeHandler(Utf8JsonWriter writer, SamsungReceipt value) { }

	private static JsonParameterInfoValues[] SteamReceiptCtorParamInit() { }

	private static JsonPropertyInfo[] SteamReceiptPropInit(JsonSerializerOptions options) { }

	private void SteamReceiptSerializeHandler(Utf8JsonWriter writer, SteamReceipt value) { }

	private static JsonParameterInfoValues[] TestReceiptCtorParamInit() { }

	private static JsonPropertyInfo[] TestReceiptPropInit(JsonSerializerOptions options) { }

	private void TestReceiptSerializeHandler(Utf8JsonWriter writer, TestReceipt value) { }

	private static bool TryGetTypeInfoForRuntimeCustomConverter(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType>& jsonTypeInfo) { }

}

