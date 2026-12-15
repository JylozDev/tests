namespace Game.Start;

public class SaveSlotSelector : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_0
	{
		public List<Button> buttons; //Field offset: 0x10
		public SaveSlotSelector <>4__this; //Field offset: 0x18

		public <>c__DisplayClass3_0() { }

	}

	[CompilerGenerated]
	private sealed class <>c__DisplayClass3_1
	{
		public AuthorizationSetup setup; //Field offset: 0x10
		public <>c__DisplayClass3_0 CS$<>8__locals1; //Field offset: 0x18

		public <>c__DisplayClass3_1() { }

		internal void <ChooseSave>b__0() { }

	}

	[SerializeField]
	private GameObject _saveButtonTemplate; //Field offset: 0x20
	[SerializeField]
	private RectTransform _parent; //Field offset: 0x28
	private TaskCompletionSource<AuthorizationSetup> _tcs; //Field offset: 0x30

	public SaveSlotSelector() { }

	public Task<AuthorizationSetup> ChooseSave(AuthorizationSetup[] setups) { }

}

