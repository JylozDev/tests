namespace Models.Models.VigilantNpcs;

[DefaultMember("Item")]
public class VigilantNpcsModel
{
	private readonly List<VigilantNpcModel> _models; //Field offset: 0x10
	[CompilerGenerated]
	private readonly ShotEventsModel <ShotEvents>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private readonly ShotEventsModel <MeleeHitEvents>k__BackingField; //Field offset: 0x20

	public int Count
	{
		 get { } //Length: 60
	}

	public VigilantNpcModel Item
	{
		 get { } //Length: 81
	}

	public VigilantNpcModel Item
	{
		 get { } //Length: 88
	}

	public ShotEventsModel MeleeHitEvents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public ShotEventsModel ShotEvents
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public VigilantNpcsModel(ReferenceMapData<LocationNpcDescription, VigilantNpcData> data, ReadOnlyEnum<LocationNpcDescription> npcDescriptions) { }

	public int get_Count() { }

	public VigilantNpcModel get_Item(int index) { }

	public VigilantNpcModel get_Item(LocationNpcDescription description) { }

	[CompilerGenerated]
	public ShotEventsModel get_MeleeHitEvents() { }

	[CompilerGenerated]
	public ShotEventsModel get_ShotEvents() { }

	public void Reset(PhysicsSceneModel physicsSceneModel) { }

}

