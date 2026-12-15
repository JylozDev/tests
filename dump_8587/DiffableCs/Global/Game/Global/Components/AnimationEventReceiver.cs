namespace Game.Global.Components;

[AddComponentMenu("Kefir/Animation/AnimationEventReceiver")]
[RequireComponent(typeof(Animation))]
public class AnimationEventReceiver : MonoBehaviour
{
	[CompilerGenerated]
	private Action OnEvent; //Field offset: 0x20

	public event Action OnEvent
	{
		[CompilerGenerated]
		 add { } //Length: 158
		[CompilerGenerated]
		 remove { } //Length: 158
	}

	public AnimationEventReceiver() { }

	[CompilerGenerated]
	public void add_OnEvent(Action value) { }

	private void EventCallback() { }

	[CompilerGenerated]
	public void remove_OnEvent(Action value) { }

}

