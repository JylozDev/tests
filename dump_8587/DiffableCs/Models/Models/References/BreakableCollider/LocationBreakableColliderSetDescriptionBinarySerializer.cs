namespace Models.References.BreakableCollider;

[Extension]
public static class LocationBreakableColliderSetDescriptionBinarySerializer
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static ItemWriteDelegate<LocationHideObjectDescription> <>9__0_0; //Field offset: 0x8
		public static Func<Func`1<LocationHideObjectDescription>, LocationHideObjectDescription> <>9__2_2; //Field offset: 0x10

		private static <>c() { }

		public <>c() { }

		internal LocationHideObjectDescription <TryReadLazy>b__2_2(Func<LocationHideObjectDescription> value1) { }

		internal void <WriteLocationBreakableColliderSetDescription>b__0_0(IBinaryWriteStream stream1, LocationHideObjectDescription value1) { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass2_0
	{
		public ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum; //Field offset: 0x10
		public IReadOnlyList<Func`1<LocationHideObjectDescription>> temp; //Field offset: 0x18

		public <>c__DisplayClass2_0() { }

		internal bool <TryReadLazy>b__0(IBinaryReadStream stream1, out Func<LocationHideObjectDescription>& value1) { }

		internal IReadOnlyList<LocationHideObjectDescription> <TryReadLazy>b__1() { }

	}


	[Extension]
	private static bool TryReadLazy(IBinaryReadStream stream0, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, out Lazy<IReadOnlyList`1<LocationHideObjectDescription>>& value0) { }

	[Extension]
	public static bool TryReadLocationBreakableColliderSetDescription(IBinaryReadStream stream0, ReadOnlyEnum<BreakableColliderSetDescription> BreakableColliderSetDescriptionEnum, ReadOnlyEnum<LocationHideObjectDescription> LocationHideObjectDescriptionEnum, out LocationBreakableColliderSetDescription value0) { }

	[Extension]
	public static void WriteLocationBreakableColliderSetDescription(IBinaryWriteStream stream0, LocationBreakableColliderSetDescription value) { }

}

