namespace Models.References.BreakableCollider;

[BinarySerializable]
public class BreakableColliderSetDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public LocationSecurityAlarmDescription securityAlarmDescription; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal LocationSecurityAlarmDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private readonly ReadOnlyEnum<LocationBreakableColliderDescription> <BreakableColliders>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Func<LocationSecurityAlarmDescription> <SecurityAlarmDescriptionFunc>k__BackingField; //Field offset: 0x38

	public ReadOnlyEnum<LocationBreakableColliderDescription> BreakableColliders
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationSecurityAlarmDescription SecurityAlarmDescription
	{
		 get { } //Length: 37
	}

	public Func<LocationSecurityAlarmDescription> SecurityAlarmDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public BreakableColliderSetDescription(string id, int index, int entityId, Vector3 position, ReadOnlyEnum<LocationBreakableColliderDescription> breakableColliders, Func<LocationSecurityAlarmDescription> securityAlarmDescriptionFunc) { }

	[CompilerGenerated]
	public ReadOnlyEnum<LocationBreakableColliderDescription> get_BreakableColliders() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public LocationSecurityAlarmDescription get_SecurityAlarmDescription() { }

	[CompilerGenerated]
	public Func<LocationSecurityAlarmDescription> get_SecurityAlarmDescriptionFunc() { }

	public static BreakableColliderSetDescription New(string id, int index, int entityId, Vector3 position, ReadOnlyEnum<LocationBreakableColliderDescription> breakableColliders, LocationSecurityAlarmDescription securityAlarmDescription) { }

}

