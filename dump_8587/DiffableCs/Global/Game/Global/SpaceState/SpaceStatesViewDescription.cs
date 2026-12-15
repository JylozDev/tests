namespace Game.Global.SpaceState;

public class SpaceStatesViewDescription : ScriptableObject
{
	[SerializeField]
	public Event InteractiveMusic; //Field offset: 0x18
	[SerializeField]
	[Space]
	private State None; //Field offset: 0x20
	[SerializeField]
	private State MainMenu; //Field offset: 0x28
	[SerializeField]
	private State Battle; //Field offset: 0x30
	[SerializeField]
	private State Realm; //Field offset: 0x38
	[SerializeField]
	private State SkinCenter; //Field offset: 0x40
	[SerializeField]
	private State Reputation; //Field offset: 0x48
	[SerializeField]
	private State SideMenu; //Field offset: 0x50
	[SerializeField]
	private State LoadingScreen; //Field offset: 0x58
	[SerializeField]
	private State GVG; //Field offset: 0x60
	[SerializeField]
	private State Roulette; //Field offset: 0x68

	public SpaceStatesViewDescription() { }

	public State GetState(SpaceSoundStates state) { }

}

