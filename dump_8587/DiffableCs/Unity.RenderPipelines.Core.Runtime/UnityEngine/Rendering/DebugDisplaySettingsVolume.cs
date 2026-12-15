namespace UnityEngine.Rendering;

public class DebugDisplaySettingsVolume : IDebugDisplaySettingsData, IDebugDisplaySettingsQuery
{
	[CompilerGenerated]
	private sealed class <>c__DisplayClass10_0
	{
		public Type value; //Field offset: 0x10

		public <>c__DisplayClass10_0() { }

		internal bool <set_selectedComponentType>b__0(ValueTuple<String, Type> t) { }

	}

	[DisplayInfo(name = "Volume", order = 2147483647)]
	public class SettingsPanel : DebugDisplaySettingsPanel<DebugDisplaySettingsVolume>
	{
		[CompilerGenerated]
		private sealed class <>c__DisplayClass3_0
		{
			public SettingsPanel <>4__this; //Field offset: 0x10
			public DebugDisplaySettingsVolume data; //Field offset: 0x18

			public <>c__DisplayClass3_0() { }

			internal void <.ctor>b__0(Field<Object> _, object __) { }

			internal void <.ctor>b__1(Field<Int32> _, int __) { }

			internal bool <.ctor>b__2() { }

		}

		private Table m_VolumeTable; //Field offset: 0x28

		public virtual Flags Flags
		{
			 get { } //Length: 6
		}

		public SettingsPanel(DebugDisplaySettingsVolume data) { }

		public virtual void Dispose() { }

		public virtual Flags get_Flags() { }

		private void OnVolumeInfluenceChanged(ObservableList<Volume> sender, ListChangedEventArgs<Volume> e) { }

		private void Refresh() { }

	}

	private static class Strings
	{
		public static readonly string cameraNeedsRendering; //Field offset: 0x0
		public static readonly string none; //Field offset: 0x8
		public static readonly string parameter; //Field offset: 0x10
		public static readonly string component; //Field offset: 0x18
		public static readonly string debugViewNotSupported; //Field offset: 0x20
		public static readonly string volumeInfo; //Field offset: 0x28
		public static readonly string gameObject; //Field offset: 0x30
		public static readonly string priority; //Field offset: 0x38
		public static readonly string resultValue; //Field offset: 0x40
		public static readonly string resultValueTooltip; //Field offset: 0x48
		public static readonly string globalDefaultValue; //Field offset: 0x50
		public static readonly string globalDefaultValueTooltip; //Field offset: 0x58
		public static readonly string qualityLevelValue; //Field offset: 0x60
		public static readonly string qualityLevelValueTooltip; //Field offset: 0x68
		public static readonly string global; //Field offset: 0x70
		public static readonly string local; //Field offset: 0x78
		public static readonly string volumeProfile; //Field offset: 0x80
		public static readonly string parameterNotCalculated; //Field offset: 0x88

		private static Strings() { }

	}

	private static class Styles
	{
		public static readonly GUIContent none; //Field offset: 0x0

		private static Styles() { }

	}

	public static class WidgetFactory
	{
		[CompilerGenerated]
		private sealed class <>c
		{
			public static readonly <>c <>9; //Field offset: 0x0
			public static Func<Object> <>9__2_0; //Field offset: 0x8
			public static Func<Boolean> <>9__7_0; //Field offset: 0x10
			public static Func<Object> <>9__8_3; //Field offset: 0x18

			private static <>c() { }

			public <>c() { }

			internal object <.cctor>b__10_0() { }

			internal object <CreateVolumeParameterWidget>b__2_0() { }

			internal bool <CreateVolumeTable>b__7_0() { }

			internal object <GenerateTableColumns>b__8_3() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass0_0
		{
			public SettingsPanel panel; //Field offset: 0x10

			public <>c__DisplayClass0_0() { }

			internal int <CreateComponentSelector>b__0() { }

			internal void <CreateComponentSelector>b__1(int value) { }

			internal int <CreateComponentSelector>b__2() { }

			internal void <CreateComponentSelector>b__3(int value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass1_0
		{
			public SettingsPanel panel; //Field offset: 0x10

			public <>c__DisplayClass1_0() { }

			internal object <CreateCameraSelector>b__0() { }

			internal void <CreateCameraSelector>b__1(object value) { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_0
		{
			public DebugDisplaySettingsVolume data; //Field offset: 0x10

			public <>c__DisplayClass8_0() { }

		}

		[CompilerGenerated]
		private sealed class <>c__DisplayClass8_1
		{
			public VolumeParameterChain chain; //Field offset: 0x10
			public <>c__DisplayClass8_0 CS$<>8__locals1; //Field offset: 0x38

			public <>c__DisplayClass8_1() { }

			internal object <GenerateTableColumns>b__0() { }

			internal object <GenerateTableColumns>b__1() { }

			internal object <GenerateTableColumns>b__2() { }

			internal object <GenerateTableColumns>b__4() { }

		}

		private struct VolumeParameterChain
		{
			public NameAndTooltip nameAndTooltip; //Field offset: 0x0
			public VolumeProfile volumeProfile; //Field offset: 0x10
			public VolumeComponent volumeComponent; //Field offset: 0x18
			public Volume volume; //Field offset: 0x20

		}

		private static Value s_EmptyDebugUIValue; //Field offset: 0x0

		private static WidgetFactory() { }

		public static CameraSelector CreateCameraSelector(SettingsPanel panel, Action<Field`1<Object>, Object> refresh) { }

		public static EnumField CreateComponentSelector(SettingsPanel panel, Action<Field`1<Int32>, Int32> refresh) { }

		internal static Widget CreateVolumeParameterWidget(string name, bool isResultParameter, VolumeParameter param) { }

		public static Table CreateVolumeTable(DebugDisplaySettingsVolume data) { }

		private static void GenerateTableColumns(Table table, DebugDisplaySettingsVolume data, List<VolumeParameterChain> resolutionChain) { }

		private static void GenerateTableRows(Table table, List<VolumeParameterChain> resolutionChain) { }

		private static List<VolumeParameterChain> GetResolutionChain(DebugDisplaySettingsVolume data) { }

		private static VolumeComponent GetSelectedVolumeComponent(VolumeProfile profile, Type selectedType) { }

	}

	private const string k_PanelTitle = "Volume"; //Field offset: 0x0
	[CompilerGenerated]
	private readonly IVolumeDebugSettings <volumeDebugSettings>k__BackingField; //Field offset: 0x10
	private int m_SelectedComponentIndex; //Field offset: 0x18
	private Camera m_SelectedCamera; //Field offset: 0x20
	private VolumeComponent m_VolumeInterpolatedResults; //Field offset: 0x28
	private bool m_StoreStackInterpolatedValues; //Field offset: 0x30
	private ObservableList<Volume> m_InfluenceVolumes; //Field offset: 0x38
	[TupleElementNames(new IL2CPP_TYPE_STRING[] {"volume", "weight"})]
	private List<ValueTuple`2<Volume, Single>> m_VolumesWeights; //Field offset: 0x40
	internal int volumeComponentEnumIndex; //Field offset: 0x48

	public override bool AreAnySettingsActive
	{
		 get { } //Length: 3
	}

	internal VolumeComponent resultVolumeComponent
	{
		internal get { } //Length: 281
	}

	public Camera selectedCamera
	{
		 get { } //Length: 5
		 set { } //Length: 209
	}

	public int selectedComponent
	{
		 get { } //Length: 4
		 set { } //Length: 113
	}

	public Type selectedComponentType
	{
		 get { } //Length: 109
		 set { } //Length: 257
	}

	public List<ValueTuple`2<String, Type>> volumeComponentsPathAndType
	{
		 get { } //Length: 134
	}

	[Obsolete("This property has been obsoleted and will be removed in a future version. #from(6000.2)")]
	public IVolumeDebugSettings volumeDebugSettings
	{
		[CompilerGenerated]
		 get { } //Length: 5
	}

	public DebugDisplaySettingsVolume() { }

	[Obsolete("This constructor has been obsoleted and will be removed in a future version. #from(6000.2)")]
	public DebugDisplaySettingsVolume(IVolumeDebugSettings volumeDebugSettings) { }

	private static bool AreVolumesChanged(ObservableList<Volume> influenceVolumes, List<ValueTuple`2<Volume, Single>> volumesWeights) { }

	private void ClearInterpolationData() { }

	public override IDebugDisplaySettingsPanelDisposable CreatePanel() { }

	private void DestroyVolumeInterpolatedResults() { }

	internal static string ExtractResult(VolumeParameter param) { }

	public override bool get_AreAnySettingsActive() { }

	internal VolumeComponent get_resultVolumeComponent() { }

	public Camera get_selectedCamera() { }

	public int get_selectedComponent() { }

	public Type get_selectedComponentType() { }

	public List<ValueTuple`2<String, Type>> get_volumeComponentsPathAndType() { }

	[CompilerGenerated]
	public IVolumeDebugSettings get_volumeDebugSettings() { }

	public ObservableList<Volume> GetVolumesList() { }

	public float GetVolumeWeight(Volume volume) { }

	private void OnBeginVolumeStackUpdate(VolumeStack stack, Camera camera) { }

	private void OnEndVolumeStackUpdate(VolumeStack stack, Camera camera) { }

	private void OnSelectionChanged() { }

	private void OnVolumeStackInterpolated(VolumeStack stack, Volume volume, float interpolationFactor) { }

	public void set_selectedCamera(Camera value) { }

	public void set_selectedComponent(int value) { }

	public void set_selectedComponentType(Type value) { }

	private override void UnityEngine.Rendering.IDebugDisplaySettingsData.Reset() { }

}

