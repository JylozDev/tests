namespace UnityEngine.Rendering;

public sealed class VolumeProfile : ScriptableObject
{
	[CompilerGenerated]
	private sealed class <>c
	{
		public static readonly <>c <>9; //Field offset: 0x0
		public static Predicate<VolumeComponent> <>9__6_0; //Field offset: 0x8

		private static <>c() { }

		public <>c() { }

		internal bool <OnEnable>b__6_0(VolumeComponent x) { }

	}

	[Flags]
	public enum DirtyState : int
	{
		None = 0,
		DirtyByComponentChange = 1,
		DirtyByProfileReset = 2,
		Other = 4,
	}

	public List<VolumeComponent> components; //Field offset: 0x18
	internal DirtyState dirtyState; //Field offset: 0x20

	[Obsolete("This field was only public for editor access. #from(6000.0)")]
	public bool isDirty
	{
		 get { } //Length: 8
		 set { } //Length: 25
	}

	public VolumeProfile() { }

	public VolumeComponent Add(Type type, bool overrides = false) { }

	public T Add(bool overrides = false) { }

	public bool get_isDirty() { }

	internal int GetComponentListHashCode() { }

	public int GetStateHash() { }

	public bool Has(Type type) { }

	public bool Has() { }

	public bool HasSubclassOf(Type type) { }

	internal void OnDisable() { }

	private void OnEnable() { }

	public void Remove() { }

	public void Remove(Type type) { }

	public void Reset() { }

	internal void Sanitize() { }

	public void set_isDirty(bool value) { }

	public bool TryGet(out T component) { }

	public bool TryGet(Type type, out T component) { }

	public bool TryGetAllSubclassOf(Type type, List<T> result) { }

	public bool TryGetSubclassOf(Type type, out T component) { }

}

