namespace Game.Battle.Entities.BattleCharacter.SoundHandling.Views;

[RequireComponent(typeof(Animator))]
public class SwimEventView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private GameObject <SoundGameObject>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private Event <SwimEvent>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private Event <SwimForwardEvent>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private Event <WaterDropEvent>k__BackingField; //Field offset: 0x38

	public private GameObject SoundGameObject
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event SwimEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event SwimForwardEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Event WaterDropEvent
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public SwimEventView() { }

	[CompilerGenerated]
	public GameObject get_SoundGameObject() { }

	[CompilerGenerated]
	public Event get_SwimEvent() { }

	[CompilerGenerated]
	public Event get_SwimForwardEvent() { }

	[CompilerGenerated]
	public Event get_WaterDropEvent() { }

	[CompilerGenerated]
	private void set_SoundGameObject(GameObject value) { }

	[CompilerGenerated]
	private void set_SwimEvent(Event value) { }

	[CompilerGenerated]
	private void set_SwimForwardEvent(Event value) { }

	[CompilerGenerated]
	private void set_WaterDropEvent(Event value) { }

	private void Swim() { }

	private void SwimForward() { }

	private void WaterDrop() { }

}

