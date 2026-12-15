namespace Game.Battle.Entities.VigilantNPC;

public class NpcViewDescriptions : ViewDescriptions<NPCDescription, NpcViewDescription>
{
	[CompilerGenerated]
	[SerializeField]
	private Vector3 <MarkerPosOffset>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <PoliceCallSound>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private Event <AlarmToCallSound>k__BackingField; //Field offset: 0x40

	public private Event AlarmToCallSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector3 MarkerPosOffset
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private Event PoliceCallSound
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public NpcViewDescriptions() { }

	[CompilerGenerated]
	public Event get_AlarmToCallSound() { }

	[CompilerGenerated]
	public Vector3 get_MarkerPosOffset() { }

	[CompilerGenerated]
	public Event get_PoliceCallSound() { }

	[CompilerGenerated]
	private void set_AlarmToCallSound(Event value) { }

	[CompilerGenerated]
	private void set_MarkerPosOffset(Vector3 value) { }

	[CompilerGenerated]
	private void set_PoliceCallSound(Event value) { }

}

