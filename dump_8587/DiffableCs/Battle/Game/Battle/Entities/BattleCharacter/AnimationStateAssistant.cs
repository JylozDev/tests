namespace Game.Battle.Entities.BattleCharacter;

[DefaultExecutionOrder(2000)]
[RequireComponent(typeof(Animator))]
public class AnimationStateAssistant : MonoBehaviour, IComponentContent
{
	private struct EventContainer
	{
		public Event Event1; //Field offset: 0x0
		public Event Event2; //Field offset: 0x1
		public Event Event3; //Field offset: 0x2
		public Event Event4; //Field offset: 0x3
		public AnimatorStateInfo AnimatorStateInfo; //Field offset: 0x4
		public int Count; //Field offset: 0x28

		public void Add(Event e) { }

		[IsReadOnly]
		public bool IsInvoked(Event e) { }

	}

	private readonly Dictionary<Layer, Dictionary`2<State, EventContainer>> _events; //Field offset: 0x20
	private readonly Dictionary<ValueTuple`2<Layer, State>, Int32> _enteredStatesByLayer; //Field offset: 0x28
	private readonly Dictionary<State, Int32> _enteredStates; //Field offset: 0x30

	public AnimationStateAssistant() { }

	public void Add(int layer, State state, Event e, AnimatorStateInfo stateInfo) { }

	private void Clear() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	public bool IsInState(State state) { }

	public bool IsInState(Layer layer, State state) { }

	public bool IsInvoked(Layer layer, State state, Event e) { }

	public bool TryGetInfo(Layer layer, State state, out AnimatorStateInfo stateInfo) { }

	private void Update() { }

}

