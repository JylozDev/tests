namespace Sentry.Unity;

[NullableContext(2)]
internal interface ISentryMonoBehaviour
{

	public event Action ApplicationResuming
	{
		[CompilerGenerated]
		 add { } //Length: 0
		[CompilerGenerated]
		 remove { } //Length: 0
	}

	[CompilerGenerated]
	public void add_ApplicationResuming(Action value) { }

	[NullableContext(1)]
	public void QueueCoroutine(IEnumerator routine) { }

	[CompilerGenerated]
	public void remove_ApplicationResuming(Action value) { }

	[NullableContext(1)]
	public Coroutine StartCoroutine(IEnumerator routine) { }

}

