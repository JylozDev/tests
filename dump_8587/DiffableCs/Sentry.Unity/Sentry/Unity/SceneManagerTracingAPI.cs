namespace Sentry.Unity;

[Nullable(0)]
[NullableContext(1)]
public class SceneManagerTracingAPI : SceneManagerAPI
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass5_0
	{
		[Nullable(0)]
		public ITransactionTracer transaction; //Field offset: 0x10
		[Nullable(0)]
		public SceneManagerTracingAPI <>4__this; //Field offset: 0x18
		[Nullable(0)]
		public string sceneName; //Field offset: 0x20
		[Nullable(0)]
		public ISpan span; //Field offset: 0x28

		public <>c__DisplayClass5_0() { }

		internal void <LoadSceneAsyncByNameOrIndex>b__0(Scope scope) { }

		[NullableContext(0)]
		internal void <LoadSceneAsyncByNameOrIndex>b__1(AsyncOperation _) { }

	}

	public const string TransactionOperation = "scene.load"; //Field offset: 0x0
	private const string SpanOperation = "scene.load"; //Field offset: 0x0
	private const string SceneLoadOrigin = "auto.navigation.unity"; //Field offset: 0x0
	[Nullable(2)]
	private readonly IDiagnosticLogger _logger; //Field offset: 0x10

	[NullableContext(2)]
	public SceneManagerTracingAPI(IDiagnosticLogger logger) { }

	protected virtual AsyncOperation LoadSceneAsyncByNameOrIndex(string sceneName, int sceneBuildIndex, LoadSceneParameters parameters, bool mustCompleteNextFrame) { }

}

