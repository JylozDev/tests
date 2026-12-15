namespace Models.References.VigilantNpc;

[BinarySerializable]
public class LocationVigilantNpcDescription
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass15_0
	{
		public VigilantNpcDescription description; //Field offset: 0x10

		public <>c__DisplayClass15_0() { }

		internal VigilantNpcDescription <New>b__0() { }

	}

	[CompilerGenerated]
	private readonly int <EntityId>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	private readonly Func<VigilantNpcDescription> <DescriptionFunc>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly OBB[] <ZoneObbs>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	private readonly bool <IsCashWithdrawalNpc>k__BackingField; //Field offset: 0x28

	public VigilantNpcDescription Description
	{
		 get { } //Length: 37
	}

	public Func<VigilantNpcDescription> DescriptionFunc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public int EntityId
	{
		[CompilerGenerated]
		 get { } //Length: 95
	}

	public bool IsCashWithdrawalNpc
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public OBB[] ZoneObbs
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public LocationVigilantNpcDescription(int entityId, Func<VigilantNpcDescription> descriptionFunc, OBB[] zoneObbs, bool isCashWithdrawalNpc) { }

	public VigilantNpcDescription get_Description() { }

	[CompilerGenerated]
	public Func<VigilantNpcDescription> get_DescriptionFunc() { }

	[CompilerGenerated]
	public int get_EntityId() { }

	[CompilerGenerated]
	public bool get_IsCashWithdrawalNpc() { }

	[CompilerGenerated]
	public OBB[] get_ZoneObbs() { }

	public static LocationVigilantNpcDescription New(int entityId, VigilantNpcDescription description, OBB[] zoneObbs, bool isCashWithdrawalNpc) { }

}

