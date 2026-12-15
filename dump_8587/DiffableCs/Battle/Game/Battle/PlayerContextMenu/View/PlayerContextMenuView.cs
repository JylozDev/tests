namespace Game.Battle.PlayerContextMenu.View;

public abstract class PlayerContextMenuView : MonoBehaviour
{
	[CompilerGenerated]
	[SerializeField]
	private PointerHoverButtonView <BackgroundView>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[SerializeField]
	private float <ButtonAreaMinDistance>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[SerializeField]
	private float <ButtonAreaMaxDistance>k__BackingField; //Field offset: 0x2C
	[CompilerGenerated]
	[SerializeField]
	private ContextMenuButtonView[] <Buttons>k__BackingField; //Field offset: 0x30

	public private PointerHoverButtonView BackgroundView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private float ButtonAreaMaxDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private float ButtonAreaMinDistance
	{
		[CompilerGenerated]
		 get { } //Length: 6
		[CompilerGenerated]
		private set { } //Length: 6
	}

	public private ContextMenuButtonView[] Buttons
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	protected PlayerContextMenuView() { }

	[CompilerGenerated]
	public PointerHoverButtonView get_BackgroundView() { }

	[CompilerGenerated]
	public float get_ButtonAreaMaxDistance() { }

	[CompilerGenerated]
	public float get_ButtonAreaMinDistance() { }

	[CompilerGenerated]
	public ContextMenuButtonView[] get_Buttons() { }

	[CompilerGenerated]
	private void set_BackgroundView(PointerHoverButtonView value) { }

	[CompilerGenerated]
	private void set_ButtonAreaMaxDistance(float value) { }

	[CompilerGenerated]
	private void set_ButtonAreaMinDistance(float value) { }

	[CompilerGenerated]
	private void set_Buttons(ContextMenuButtonView[] value) { }

}

