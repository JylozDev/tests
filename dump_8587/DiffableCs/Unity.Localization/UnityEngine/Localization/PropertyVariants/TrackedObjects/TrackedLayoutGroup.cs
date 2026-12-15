namespace UnityEngine.Localization.PropertyVariants.TrackedObjects;

[CustomTrackedObject(typeof(LayoutGroup), True)]
[DisplayName("Layout Group", null)]
public class TrackedLayoutGroup : JsonSerializerTrackedObject
{

	public TrackedLayoutGroup() { }

	protected virtual void PostApplyTrackedProperties() { }

}

