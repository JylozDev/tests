namespace System.Reflection.Metadata;

internal sealed class HandleComparer : IEqualityComparer<Handle>, IComparer<Handle>, IEqualityComparer<EntityHandle>, IComparer<EntityHandle>
{
	private static readonly HandleComparer s_default; //Field offset: 0x0

	[Nullable(1)]
	public static HandleComparer Default
	{
		[NullableContext(1)]
		 get { } //Length: 78
	}

	private static HandleComparer() { }

	private HandleComparer() { }

	public override int Compare(Handle x, Handle y) { }

	public override int Compare(EntityHandle x, EntityHandle y) { }

	public override bool Equals(Handle x, Handle y) { }

	public override bool Equals(EntityHandle x, EntityHandle y) { }

	[NullableContext(1)]
	public static HandleComparer get_Default() { }

	public override int GetHashCode(Handle obj) { }

	public override int GetHashCode(EntityHandle obj) { }

}

