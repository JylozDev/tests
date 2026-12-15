namespace UI;

public class RadioGroupView : MonoBehaviour
{
	internal class Toggle
	{
		[CompilerGenerated]
		[SerializeField]
		private ToggleStateView <View>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[SerializeField]
		private LocalizeStringEvent <Label>k__BackingField; //Field offset: 0x18

		public private LocalizeStringEvent Label
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public private ToggleStateView View
		{
			[CompilerGenerated]
			 get { } //Length: 5
			[CompilerGenerated]
			private set { } //Length: 13
		}

		public Toggle() { }

		[CompilerGenerated]
		public LocalizeStringEvent get_Label() { }

		[CompilerGenerated]
		public ToggleStateView get_View() { }

		[CompilerGenerated]
		private void set_Label(LocalizeStringEvent value) { }

		[CompilerGenerated]
		private void set_View(ToggleStateView value) { }

	}

	[CompilerGenerated]
	[SerializeField]
	private Toggle[] <Toggles>k__BackingField; //Field offset: 0x20

	public private Toggle[] Toggles
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public RadioGroupView() { }

	[CompilerGenerated]
	public Toggle[] get_Toggles() { }

	[CompilerGenerated]
	private void set_Toggles(Toggle[] value) { }

}

