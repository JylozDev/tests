namespace Game.Battle.Achievement;

public class AchievementsDialogModel : ScreenModel
{
	[CompilerGenerated]
	private Vector3 <EntityPosition>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	private bool <HasSelection>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	private string <SelectedId>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private Vector2 <SelectedMapPosition>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	private readonly MapModel <MapModel>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private readonly TooltipMarginModel <TooltipMargin>k__BackingField; //Field offset: 0x40

	public private Vector3 EntityPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 16
	}

	public private bool HasSelection
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 4
	}

	public MapModel MapModel
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public private string SelectedId
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private Vector2 SelectedMapPosition
	{
		[CompilerGenerated]
		 get { } //Length: 19
		[CompilerGenerated]
		private set { } //Length: 5
	}

	public TooltipMarginModel TooltipMargin
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public AchievementsDialogModel() { }

	public void ClearSelection() { }

	[CompilerGenerated]
	public Vector3 get_EntityPosition() { }

	[CompilerGenerated]
	public bool get_HasSelection() { }

	[CompilerGenerated]
	public MapModel get_MapModel() { }

	[CompilerGenerated]
	public string get_SelectedId() { }

	[CompilerGenerated]
	public Vector2 get_SelectedMapPosition() { }

	[CompilerGenerated]
	public TooltipMarginModel get_TooltipMargin() { }

	public void Open(Vector3 entityPosition) { }

	public void Select(string id, Vector2 mapPosition) { }

	[CompilerGenerated]
	private void set_EntityPosition(Vector3 value) { }

	[CompilerGenerated]
	private void set_HasSelection(bool value) { }

	[CompilerGenerated]
	private void set_SelectedId(string value) { }

	[CompilerGenerated]
	private void set_SelectedMapPosition(Vector2 value) { }

}

