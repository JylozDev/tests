namespace UnityEngine.UIElements;

internal sealed class VisualTreeAuthoringUpdater : BaseVisualTreeUpdater
{
	private static readonly ProfilerMarker s_UpdateProfilerMarker; //Field offset: 0x0
	private static readonly ProfilerMarker s_UpdateChangeProfilerMarker; //Field offset: 0x8
	private readonly List<IVisualElementChangeProcessor> m_RegisteredProcessors; //Field offset: 0x28
	private readonly List<IVisualElementChangeProcessor> m_ProcessorRegistrationList; //Field offset: 0x30
	private readonly List<IVisualElementChangeProcessor> m_ProcessorUnregistrationList; //Field offset: 0x38
	private BaseVisualElementPanel m_AttachedPanel; //Field offset: 0x40
	private readonly AuthoringChanges m_Changes1; //Field offset: 0x48
	private readonly AuthoringChanges m_Changes2; //Field offset: 0x50
	private AuthoringChanges m_Accumulator; //Field offset: 0x58
	private AuthoringChanges m_Notifier; //Field offset: 0x60
	private bool m_AccumulatingChanges; //Field offset: 0x68

	public virtual ProfilerMarker profilerMarker
	{
		 get { } //Length: 78
	}

	private bool shouldUpdate
	{
		private get { } //Length: 82
	}

	private static VisualTreeAuthoringUpdater() { }

	public VisualTreeAuthoringUpdater() { }

	protected virtual void Dispose(bool disposing) { }

	public virtual ProfilerMarker get_profilerMarker() { }

	private bool get_shouldUpdate() { }

	private void OnHierarchyChange(VisualElement ve, HierarchyChangeType type, IReadOnlyList<VisualElement> additionalContext = null) { }

	private void OnPanelChanged(BaseVisualElementPanel p) { }

	public virtual void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	private void SwapBuffers() { }

	public virtual void Update() { }

}

