namespace Game.Global;

[DefaultExecutionOrder(1000)]
[RequireComponent(typeof(Animator))]
public class AnimatorEventView : MonoBehaviour, IComponentContent
{
	internal enum Event : int
	{
		WeaponReloadPostCast = 1,
		GameLogo = 2,
	}

	private readonly HashSet<Event> _events; //Field offset: 0x20

	public AnimatorEventView() { }

	private override void Content.ContentWrappers.IComponentContent.ResetOnDisposeContent() { }

	public bool IsRaised(Event event) { }

	private void PushEvent(int id) { }

	private void Update() { }

}

