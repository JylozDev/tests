namespace Models.References.VendorTree;

[Extension]
public static class VendorTreeNodeParamsBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<VendorTreeNodeDescription> <>9__0_0; //Field offset: 0x8
		public static Func<Func`1<VendorTreeNodeDescription>, VendorTreeNodeDescription> <>9__2_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal VendorTreeNodeDescription <TryReadLazy>b__2_2(Func<VendorTreeNodeDescription> value1) { }

		internal void <WriteVendorTreeNodeParams>b__0_0(IBinaryWriteStream stream1, VendorTreeNodeDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<VendorTreeNodeDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<VendorTreeNodeDescription>& value1) { }

		internal IReadOnlyList<VendorTreeNodeDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum, out Lazy<IReadOnlyList`1<VendorTreeNodeDescription>>& value0) { }

	[Extension]
	public static bool TryReadVendorTreeNodeParams(IBinaryReadStream stream0, ReadOnlyEnum<InventoryItemDescription> InventoryItemDescriptionEnum, ReadOnlyEnum<TierDescription> TierDescriptionEnum, ReadOnlyEnum<VendorTreeNodeDescription> VendorTreeNodeDescriptionEnum, out VendorTreeNodeParams value0) { }

	[Extension]
	public static void WriteVendorTreeNodeParams(IBinaryWriteStream stream0, VendorTreeNodeParams value) { }

}

