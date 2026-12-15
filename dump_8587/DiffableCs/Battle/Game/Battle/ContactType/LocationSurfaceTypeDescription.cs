namespace Game.Battle.ContactType;

public class LocationSurfaceTypeDescription : IIdentified
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<LocationDescription> <Location>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[SerializeField]
	private SurfaceTypeViewDescriptions <ViewDescriptions>k__BackingField; //Field offset: 0x18

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<LocationDescription> Location
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private SurfaceTypeViewDescriptions ViewDescriptions
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public LocationSurfaceTypeDescription() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<LocationDescription> get_Location() { }

	[CompilerGenerated]
	public SurfaceTypeViewDescriptions get_ViewDescriptions() { }

	[CompilerGenerated]
	private void set_Location(IdentifiedProperty<LocationDescription> value) { }

	[CompilerGenerated]
	private void set_ViewDescriptions(SurfaceTypeViewDescriptions value) { }

}

