namespace Models.References.BreakableCollider;

[BinarySerializable]
public class LocationBreakableColliderSetDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass14_0
	{
		public BreakableColliderSetDescription description; //Field offset: 0x10

		public <>c__DisplayClass14_0() { }

		internal BreakableColliderSetDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly Func<BreakableColliderSetDescription> <DescriptionFunc>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly AABB <ResetZoneAabb>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly Lazy<IReadOnlyList`1<LocationHideObjectDescription>> <HideObjectsLazy>k__BackingField; //Field offset: 0x30

	public BreakableColliderSetDescription Description
	{
		 get { } //Length: 37
	}

	public Func<BreakableColliderSetDescription> DescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public IReadOnlyList<LocationHideObjectDescription> HideObjects
	{
		 get { } //Length: 68
	}

	public Lazy<IReadOnlyList`1<LocationHideObjectDescription>> HideObjectsLazy
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AABB ResetZoneAabb
	{
		[CompilerGenerated]
		 get { } //Length: 21
	}

	public LocationBreakableColliderSetDescription(Func<BreakableColliderSetDescription> descriptionFunc, AABB resetZoneAabb, Lazy<IReadOnlyList`1<LocationHideObjectDescription>> hideObjectsLazy) { }

	public BreakableColliderSetDescription get_Description() { }

	[CompilerGenerated]
	public Func<BreakableColliderSetDescription> get_DescriptionFunc() { }

	public IReadOnlyList<LocationHideObjectDescription> get_HideObjects() { }

	[CompilerGenerated]
	public Lazy<IReadOnlyList`1<LocationHideObjectDescription>> get_HideObjectsLazy() { }

	[CompilerGenerated]
	public AABB get_ResetZoneAabb() { }

	public static LocationBreakableColliderSetDescription New(BreakableColliderSetDescription description, AABB resetZoneAabb, IReadOnlyList<LocationHideObjectDescription> hideObjects) { }

}

