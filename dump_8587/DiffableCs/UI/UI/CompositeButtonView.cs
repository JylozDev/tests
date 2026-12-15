namespace UI;

[RequireComponent(typeof(ClickButtonView))]
[RequireComponent(typeof(PointerButtonView))]
public class CompositeButtonView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private ClickButtonView <ClickButtonView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private PointerButtonView <PointerButtonView>k__BackingField; //Field offset: 0x28

	public private ClickButtonView ClickButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public bool IsClicked
	{
		 get { } //Length: 27
	}

	public bool IsInteractable
	{
		 get { } //Length: 39
	}

	public private PointerButtonView PointerButtonView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public CompositeButtonView() { }

	[CompilerGenerated]
	public ClickButtonView get_ClickButtonView() { }

	public bool get_IsClicked() { }

	public bool get_IsInteractable() { }

	[CompilerGenerated]
	public PointerButtonView get_PointerButtonView() { }

	[CompilerGenerated]
	private void set_ClickButtonView(ClickButtonView value) { }

	[CompilerGenerated]
	private void set_PointerButtonView(PointerButtonView value) { }

	public void SetInteractable(bool isActive, bool instantly = false) { }

}

