namespace Content;

[CreateAssetMenu(menuName = "ScriptableObjects/SpriteAtlasResolution", fileName = "SpriteAtlasGroup")]
public class SpriteAtlasContent : ScriptableObject, INotInstantiateContent<SpriteAtlas>, ILoadedContent, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private struct <Load>d__21 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SpriteAtlasContent <>4__this; //Field offset: 0x20
		private TaskAwaiter<SpriteAtlas> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	[CompilerGenerated]
	private struct <Unload>d__22 : IAsyncStateMachine
	{
		public int <>1__state; //Field offset: 0x0
		public AsyncTaskMethodBuilder <>t__builder; //Field offset: 0x8
		public SpriteAtlasContent <>4__this; //Field offset: 0x20
		private TaskAwaiter<SpriteAtlas> <>u__1; //Field offset: 0x28

		private override void MoveNext() { }

		[DebuggerHidden]
		private override void SetStateMachine(IAsyncStateMachine stateMachine) { }

	}

	private static readonly Dictionary<String, SpriteAtlasContent> Registry; //Field offset: 0x0
	private static readonly Dictionary<String, List`1<Action`1<SpriteAtlas>>> RequestedAtlases; //Field offset: 0x8
	[SerializeField]
	[Tooltip("Должны быть отсортированы по возрастанию")]
	private List<SpriteAtlasResolution> _spriteAtlasesByResolution; //Field offset: 0x18
	[SerializeField]
	private AssetReferenceT<SpriteAtlas> _defaultSpriteAtlas; //Field offset: 0x20
	[SerializeField]
	private List<String> _spriteAtlasFamily; //Field offset: 0x28
	private int _counter; //Field offset: 0x30
	private bool _isLoading; //Field offset: 0x34
	[CompilerGenerated]
	private string <LoadedAssetGuid>k__BackingField; //Field offset: 0x38
	private AsyncOperationHandle<SpriteAtlas> _handle; //Field offset: 0x40

	public override bool IsLoaded
	{
		 get { } //Length: 96
	}

	public private string LoadedAssetGuid
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override float PercentComplete
	{
		 get { } //Length: 99
	}

	public override SpriteAtlas Value
	{
		 get { } //Length: 98
	}

	private static SpriteAtlasContent() { }

	public SpriteAtlasContent() { }

	public override bool get_IsLoaded() { }

	[CompilerGenerated]
	public string get_LoadedAssetGuid() { }

	public override float get_PercentComplete() { }

	public override SpriteAtlas get_Value() { }

	[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType::BeforeSceneLoad (1))]
	public static void Init() { }

	[AsyncStateMachine(typeof(<Load>d__21))]
	public override Task Load() { }

	private AssetReferenceT<SpriteAtlas> PickAtlasForResolution(int resolutionHeight) { }

	private static void Requested(string spriteAtlasName, Action<SpriteAtlas> callback) { }

	[CompilerGenerated]
	private void set_LoadedAssetGuid(string value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

	[AsyncStateMachine(typeof(<Unload>d__22))]
	public override Task Unload() { }

}

