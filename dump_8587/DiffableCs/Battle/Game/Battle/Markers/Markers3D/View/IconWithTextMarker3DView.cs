namespace Game.Battle.Markers.Markers3D.View;

public class IconWithTextMarker3DView : Marker3DView
{
	internal enum TextMarkerState : int
	{
		Name = 0,
		NameAndDescription = 1,
	}

	[CompilerGenerated]
	[SerializeField]
	private MarkerIconView <IconView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private MarkerAlphaView <TextAlphaView>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	[SerializeField]
	private MarkerTextView <NameView>k__BackingField; //Field offset: 0x40
	[CompilerGenerated]
	[SerializeField]
	private MarkerTextView <DescriptionView>k__BackingField; //Field offset: 0x48
	[SerializeField]
	[Space]
	private EnumStateElement<TextMarkerState> _stateGroup; //Field offset: 0x50

	public private MarkerTextView DescriptionView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MarkerIconView IconView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MarkerTextView NameView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private MarkerAlphaView TextAlphaView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public IconWithTextMarker3DView() { }

	[CompilerGenerated]
	public MarkerTextView get_DescriptionView() { }

	[CompilerGenerated]
	public MarkerIconView get_IconView() { }

	[CompilerGenerated]
	public MarkerTextView get_NameView() { }

	[CompilerGenerated]
	public MarkerAlphaView get_TextAlphaView() { }

	protected virtual void ResetContent() { }

	[CompilerGenerated]
	private void set_DescriptionView(MarkerTextView value) { }

	[CompilerGenerated]
	private void set_IconView(MarkerIconView value) { }

	[CompilerGenerated]
	private void set_NameView(MarkerTextView value) { }

	[CompilerGenerated]
	private void set_TextAlphaView(MarkerAlphaView value) { }

	public void SetState(TextMarkerState state) { }

}

