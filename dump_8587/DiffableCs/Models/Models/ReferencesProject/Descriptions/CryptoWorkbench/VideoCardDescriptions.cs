namespace Models.ReferencesProject.Descriptions.CryptoWorkbench;

public static class VideoCardDescriptions
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0

		private static <>c() { }

		public <>c() { }

		internal InventoryItemDescription <.cctor>b__10_0() { }

		internal InventoryItemDescription <.cctor>b__10_1() { }

	}

	private static readonly Enum<VideoCardDescription> _enum; //Field offset: 0x0
	[CompilerGenerated]
	private static readonly VideoCardDescription <Card1>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private static readonly VideoCardDescription <BrokenCard>k__BackingField; //Field offset: 0x10

	public static VideoCardDescription BrokenCard
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static VideoCardDescription Card1
	{
		[CompilerGenerated]
		 get { } //Length: 79
	}

	public static ReadOnlyEnum<VideoCardDescription> Enum
	{
		 get { } //Length: 78
	}

	private static VideoCardDescriptions() { }

	[CompilerGenerated]
	public static VideoCardDescription get_BrokenCard() { }

	[CompilerGenerated]
	public static VideoCardDescription get_Card1() { }

	public static ReadOnlyEnum<VideoCardDescription> get_Enum() { }

	private static VideoCardDescription New(string id, int resource, int power, Func<InventoryItemDescription> itemFunc) { }

}

