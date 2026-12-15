namespace Core;

public class Scheduler : IScheduler
{
	private readonly MonoBehaviour _behaviour; //Field offset: 0x10

	public Scheduler(MonoBehaviour behaviour) { }

	public override Coroutine StartCoroutine(IEnumerator enumerator) { }

	public override void StopCoroutine(Coroutine coroutine) { }

}

