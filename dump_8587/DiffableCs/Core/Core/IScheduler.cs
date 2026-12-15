namespace Core;

public interface IScheduler
{

	public Coroutine StartCoroutine(IEnumerator enumerator) { }

	public void StopCoroutine(Coroutine coroutine) { }

}

