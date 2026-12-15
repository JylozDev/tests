namespace Game.Battle.EntityModel.Plot.Builder;

public class PlotMainBuildingViewDescription : IIdentified, ISerializationCallbackReceiver, ILoadedContentScope
{
	[CompilerGenerated]
	[SerializeField]
	private IdentifiedProperty<MainBuildingDescription> <Identified>k__BackingField; //Field offset: 0x10
	[SerializeField]
	private AssetReference _view; //Field offset: 0x18
	[SerializeField]
	private AssetReference _mapView; //Field offset: 0x20
	[CompilerGenerated]
	private LoadedComponentContent<PlotMainBuildingView> <View>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	private LoadedComponentContent<Renderer> <MapView>k__BackingField; //Field offset: 0x30
	[CompilerGenerated]
	[SerializeField]
	private LocalizedString <Name>k__BackingField; //Field offset: 0x38
	[CompilerGenerated]
	private ILoadedContent[] <Content>k__BackingField; //Field offset: 0x40

	public private override ILoadedContent[] Content
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public override string Id
	{
		 get { } //Length: 61
	}

	public private IdentifiedProperty<MainBuildingDescription> Identified
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<Renderer> MapView
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LocalizedString Name
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public private LoadedComponentContent<PlotMainBuildingView> View
	{
		[CompilerGenerated]
		 get { } //Length: 5
		[CompilerGenerated]
		private set { } //Length: 13
	}

	public PlotMainBuildingViewDescription() { }

	[CompilerGenerated]
	public override ILoadedContent[] get_Content() { }

	public override string get_Id() { }

	[CompilerGenerated]
	public IdentifiedProperty<MainBuildingDescription> get_Identified() { }

	[CompilerGenerated]
	public LoadedComponentContent<Renderer> get_MapView() { }

	[CompilerGenerated]
	public LocalizedString get_Name() { }

	[CompilerGenerated]
	public LoadedComponentContent<PlotMainBuildingView> get_View() { }

	[CompilerGenerated]
	private void set_Content(ILoadedContent[] value) { }

	[CompilerGenerated]
	private void set_Identified(IdentifiedProperty<MainBuildingDescription> value) { }

	[CompilerGenerated]
	private void set_MapView(LoadedComponentContent<Renderer> value) { }

	[CompilerGenerated]
	private void set_Name(LocalizedString value) { }

	[CompilerGenerated]
	private void set_View(LoadedComponentContent<PlotMainBuildingView> value) { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

