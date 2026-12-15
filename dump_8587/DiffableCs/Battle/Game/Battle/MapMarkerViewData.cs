namespace Game.Battle;

public struct MapMarkerViewData
{
	[CompilerGenerated]
	private MapMarkerView <View>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	private MapMarkerViewDescription <ViewDescription>k__BackingField; //Field offset: 0x8
	[CompilerGenerated]
	private IDisposable <Content>k__BackingField; //Field offset: 0x10

	public IDisposable Content
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MapMarkerView View
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 4
		[CompilerGenerated]
		 set { } //Length: 8
	}

	public MapMarkerViewDescription ViewDescription
	{
		[CompilerGenerated]
		[IsReadOnly]
		 get { } //Length: 5
		[CompilerGenerated]
		 set { } //Length: 13
	}

	public MapMarkerViewData(MapMarkerView view, MapMarkerViewDescription viewDescription, IDisposable content) { }

	[CompilerGenerated]
	[IsReadOnly]
	public IDisposable get_Content() { }

	[CompilerGenerated]
	[IsReadOnly]
	public MapMarkerView get_View() { }

	[CompilerGenerated]
	[IsReadOnly]
	public MapMarkerViewDescription get_ViewDescription() { }

	[CompilerGenerated]
	public void set_Content(IDisposable value) { }

	[CompilerGenerated]
	public void set_View(MapMarkerView value) { }

	[CompilerGenerated]
	public void set_ViewDescription(MapMarkerViewDescription value) { }

}

