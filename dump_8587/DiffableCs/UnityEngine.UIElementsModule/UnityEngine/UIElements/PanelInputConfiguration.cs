namespace UnityEngine.UIElements;

[AddComponentMenu("UI Toolkit/Panel Input Configuration", 1)]
[DisallowMultipleComponent]
[ExecuteAlways]
[HelpURL("UIE-get-started-with-runtime-ui")]
public sealed class PanelInputConfiguration : MonoBehaviour
{
	internal enum PanelInputRedirection : int
	{
		AutoSwitch = 0,
		Never = 1,
		Always = 2,
	}

	public struct Settings
	{
		private static Settings s_Default; //Field offset: 0x0
		[SerializeField]
		[Tooltip("Determines whether world space panels process input events. Disable this if you need UGUI support but do not require world space input to improve performance.")]
		internal bool m_ProcessWorldSpaceInput; //Field offset: 0x0
		[SerializeField]
		[Tooltip("Determines which layers can block input events on world space panels.")]
		internal LayerMask m_InteractionLayers; //Field offset: 0x4
		[SerializeField]
		[Tooltip("Sets how far away interactions with world-space UI are possible. Defaults to unlimited (infinity), but you can customize it for XR or performance needs. The distance uses GameObject units, consistent with transform positions and Camera clipping planes.")]
		internal float m_MaxInteractionDistance; //Field offset: 0x8
		[SerializeField]
		[Tooltip("Defines whether the Main Camera is used as the Event Camera for world space panels. Disable to specify alternative Event Camera(s) for raycasting input.")]
		internal bool m_DefaultEventCameraIsMainCamera; //Field offset: 0xC
		[SerializeField]
		[Tooltip("Defines the Event Camera(s) used for world space raycasting input.")]
		internal Camera[] m_EventCameras; //Field offset: 0x10
		[SerializeField]
		[Tooltip("Determines which input event system is used for UI interactions when combining UI Toolkit and UGUI.")]
		internal PanelInputRedirection m_PanelInputRedirection; //Field offset: 0x18
		[SerializeField]
		[Tooltip("Automatically adds UI Toolkit components under the EventSystem to handle input redirection between UI Toolkit and UGUI panels. Disable to manually assign these components through code.")]
		internal bool m_AutoCreatePanelComponents; //Field offset: 0x1C

		public bool autoCreatePanelComponents
		{
			 get { } //Length: 5
		}

		public static Settings Default
		{
			 get { } //Length: 98
		}

		public bool defaultEventCameraIsMainCamera
		{
			 get { } //Length: 5
		}

		public Camera[] eventCameras
		{
			 get { } //Length: 5
		}

		public LayerMask interactionLayers
		{
			 get { } //Length: 4
		}

		public float maxInteractionDistance
		{
			 get { } //Length: 6
		}

		public PanelInputRedirection panelInputRedirection
		{
			 get { } //Length: 4
		}

		public bool processWorldSpaceInput
		{
			 get { } //Length: 4
		}

		private static Settings() { }

		public bool get_autoCreatePanelComponents() { }

		public static Settings get_Default() { }

		public bool get_defaultEventCameraIsMainCamera() { }

		public Camera[] get_eventCameras() { }

		public LayerMask get_interactionLayers() { }

		public float get_maxInteractionDistance() { }

		public PanelInputRedirection get_panelInputRedirection() { }

		public bool get_processWorldSpaceInput() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	private static PanelInputConfiguration <current>k__BackingField; //Field offset: 0x0
	internal const string SettingsProperty = "m_Settings"; //Field offset: 0x0
	internal static int s_ActiveInstances; //Field offset: 0x8
	internal static Action<PanelInputConfiguration> onApply; //Field offset: 0x10
	[SerializeField]
	private Settings m_Settings; //Field offset: 0x20

	public bool autoCreatePanelComponents
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	internal static PanelInputConfiguration current
	{
		[CompilerGenerated]
		internal get { } //Length: 54
		[CompilerGenerated]
		internal set { } //Length: 81
	}

	public bool defaultEventCameraIsMainCamera
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	public Camera[] eventCameras
	{
		 get { } //Length: 5
		 set { } //Length: 49
	}

	public LayerMask interactionLayers
	{
		 get { } //Length: 4
		 set { } //Length: 74
	}

	public float maxInteractionDistance
	{
		 get { } //Length: 6
		 set { } //Length: 25
	}

	public PanelInputRedirection panelInputRedirection
	{
		 get { } //Length: 4
		 set { } //Length: 16
	}

	public bool processWorldSpaceInput
	{
		 get { } //Length: 5
		 set { } //Length: 16
	}

	internal Settings settings
	{
		internal get { } //Length: 19
	}

	public PanelInputConfiguration() { }

	private static void Apply(PanelInputConfiguration input) { }

	public bool get_autoCreatePanelComponents() { }

	[CompilerGenerated]
	internal static PanelInputConfiguration get_current() { }

	public bool get_defaultEventCameraIsMainCamera() { }

	public Camera[] get_eventCameras() { }

	public LayerMask get_interactionLayers() { }

	public float get_maxInteractionDistance() { }

	public PanelInputRedirection get_panelInputRedirection() { }

	public bool get_processWorldSpaceInput() { }

	internal Settings get_settings() { }

	private void OnDisable() { }

	private void OnEnable() { }

	public void set_autoCreatePanelComponents(bool value) { }

	[CompilerGenerated]
	internal static void set_current(PanelInputConfiguration value) { }

	public void set_defaultEventCameraIsMainCamera(bool value) { }

	public void set_eventCameras(Camera[] value) { }

	public void set_interactionLayers(LayerMask value) { }

	public void set_maxInteractionDistance(float value) { }

	public void set_panelInputRedirection(PanelInputRedirection value) { }

	public void set_processWorldSpaceInput(bool value) { }

}

