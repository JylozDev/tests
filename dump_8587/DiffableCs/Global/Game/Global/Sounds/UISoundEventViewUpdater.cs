namespace Game.Global.Sounds;

public class UISoundEventViewUpdater : IUpdater
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public UISoundEventView[] views; //Field offset: 0x10

		public <>c__DisplayClass3_0() { }

		internal void <.ctor>b__0() { }

	}

	private readonly UISoundEnumViewDescriptions[] _soundViewDescriptions; //Field offset: 0x10
	private readonly GameObject _uiEventObject; //Field offset: 0x18
	private readonly Queue<String> _postedKeys; //Field offset: 0x20

	public UISoundEventViewUpdater(UISoundEnumViewDescriptions[] soundViewDescriptions, UISoundEventView[] views, GameObject uiEventObject, IRegisterDisposable disposable) { }

	private void PostSound(string eventKey) { }

	private bool TryPost(UISoundEnumViewDescriptions descriptions, string eventKey) { }

	public override void Update() { }

}

