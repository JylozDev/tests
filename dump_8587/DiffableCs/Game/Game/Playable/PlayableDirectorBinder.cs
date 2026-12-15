namespace Game.Playable;

[ExecuteAlways]
[RequireComponent(typeof(PlayableDirector))]
public class PlayableDirectorBinder : MonoBehaviour, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Func<KeyValuePair`2<String, Object>, Binding> <>9__5_0; //Field offset: 0x8
		public static Func<Binding, String> <>9__8_0; //Field offset: 0x10
		public static Func<Binding, Object> <>9__8_1; //Field offset: 0x18

		private static <>c() { }

		public <>c() { }

		internal string <InitializeMap>b__8_0(Binding b) { }

		internal object <InitializeMap>b__8_1(Binding b) { }

		internal Binding <SyncBindingsFromDirector>b__5_0(KeyValuePair<String, Object> kvp) { }

	}

	internal class Binding
	{
		public string TrackName; //Field offset: 0x10
		public object BoundObject; //Field offset: 0x18

		public Binding() { }

	}

	[SerializeField]
	private PlayableDirector _director; //Field offset: 0x20
	[SerializeField]
	private List<Binding> _bindings; //Field offset: 0x28
	private Dictionary<String, Object> _bindingMap; //Field offset: 0x30
	private PlayableAsset _playable; //Field offset: 0x38

	public PlayableDirectorBinder() { }

	private void ApplyBindings() { }

	private void InitializeMap() { }

	public override void OnAfterDeserialize() { }

	public override void OnBeforeSerialize() { }

	private void Reset() { }

	[ContextMenu("Sync")]
	public void SyncBindingsFromDirector() { }

	private void Update() { }

}

