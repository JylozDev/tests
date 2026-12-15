namespace Models.References.Camera;

[BinarySerializable]
public class LocationCameraDescription : MyEnumItem
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass23_0
	{
		public PhysicsCameraDescription physicsDescription; //Field offset: 0x10
		public LocationSecurityAlarmDescription securityAlarm; //Field offset: 0x18

		public <>c__DisplayClass23_0() { }

		internal PhysicsCameraDescription <New>b__0() { }

		internal LocationSecurityAlarmDescription <New>b__1() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly Func<PhysicsCameraDescription> <PhysicsDescriptionFunc>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private readonly Vector3 <Position>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly Quaternion <Orientation>k__BackingField; //Field offset: 0x3C
	[CompilerGenerated]
	private readonly OBB[] <ZoneObbs>k__BackingField; //Field offset: 0x50
	[CompilerGenerated]
	private readonly Func<LocationSecurityAlarmDescription> <SecurityAlarmFunc>k__BackingField; //Field offset: 0x58

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 4
	}

	public Quaternion Orientation
	{
		[CompilerGenerated]
		 get { } //Length: 11
	}

	public PhysicsCameraDescription PhysicsDescription
	{
		 get { } //Length: 37
	}

	public Func<PhysicsCameraDescription> PhysicsDescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public Vector3 Position
	{
		[CompilerGenerated]
		 get { } //Length: 19
	}

	public LocationSecurityAlarmDescription SecurityAlarm
	{
		 get { } //Length: 37
	}

	public Func<LocationSecurityAlarmDescription> SecurityAlarmFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OBB[] ZoneObbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationCameraDescription(string id, int index, int entityId, Func<PhysicsCameraDescription> physicsDescriptionFunc, Vector3 position, Quaternion orientation, OBB[] zoneObbs, Func<LocationSecurityAlarmDescription> securityAlarmFunc) { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public Quaternion get_Orientation() { }

	public PhysicsCameraDescription get_PhysicsDescription() { }

	[CompilerGenerated]
	public Func<PhysicsCameraDescription> get_PhysicsDescriptionFunc() { }

	[CompilerGenerated]
	public Vector3 get_Position() { }

	public LocationSecurityAlarmDescription get_SecurityAlarm() { }

	[CompilerGenerated]
	public Func<LocationSecurityAlarmDescription> get_SecurityAlarmFunc() { }

	[CompilerGenerated]
	public OBB[] get_ZoneObbs() { }

	public static LocationCameraDescription New(string id, int index, int entityId, PhysicsCameraDescription physicsDescription, Vector3 position, Quaternion orientation, OBB[] zoneObbs, LocationSecurityAlarmDescription securityAlarm) { }

}

