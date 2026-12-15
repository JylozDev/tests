namespace Game.Realm.Sectors;

public class RealmSectorRoadView : MonoBehaviour
{
	internal enum RoadConquestState : int
	{
		Default = 0,
		Conquest = 1,
	}

	internal enum RoadZoomState : int
	{
		ZoomIn = 0,
		ZoomOut = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<SectorDescription> <FromSector>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<SectorDescription> <ToSector>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<RoadConquestState> <ConquestState>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private EnumStateElement<RoadZoomState> <ZoomState>k__BackingField; //Field offset: 0x38

	public private EnumStateElement<RoadConquestState> ConquestState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IdentifiedProperty<SectorDescription> FromSector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private IdentifiedProperty<SectorDescription> ToSector
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private EnumStateElement<RoadZoomState> ZoomState
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RealmSectorRoadView() { }

	[CompilerGenerated]
	public EnumStateElement<RoadConquestState> get_ConquestState() { }

	[CompilerGenerated]
	public IdentifiedProperty<SectorDescription> get_FromSector() { }

	[CompilerGenerated]
	public IdentifiedProperty<SectorDescription> get_ToSector() { }

	[CompilerGenerated]
	public EnumStateElement<RoadZoomState> get_ZoomState() { }

	[CompilerGenerated]
	private void set_ConquestState(EnumStateElement<RoadConquestState> value) { }

	[CompilerGenerated]
	private void set_FromSector(IdentifiedProperty<SectorDescription> value) { }

	[CompilerGenerated]
	private void set_ToSector(IdentifiedProperty<SectorDescription> value) { }

	[CompilerGenerated]
	private void set_ZoomState(EnumStateElement<RoadZoomState> value) { }

}

