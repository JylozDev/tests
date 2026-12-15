namespace Models.Models.Content;

public class ContentCacheModel : IDisposable
{
	private readonly Dictionary<String, IAwaiter`1<Boolean>> _loadingContentPath; //Field offset: 0x10
	private readonly HashSet<String> _loadedContentPath; //Field offset: 0x18
	private readonly Dictionary<LocationDescription, PhysicsData> _locationStaticGeometry; //Field offset: 0x20
	private readonly Dictionary<LocationDescription, LocationRandomStaticGeometryDescription> _locationRandomStaticGeometry; //Field offset: 0x28
	private readonly Dictionary<Int32, AnimationBlendTree> _animations; //Field offset: 0x30

	public ContentCacheModel() { }

	public void AddAnimations(Dictionary<Int32, AnimationBlendTree> animations) { }

	public void AddLoadingContent(string path, IAwaiter<Boolean> awaiter) { }

	public void AddLocationRandomStaticGeometry(LocationDescription location, LocationRandomStaticGeometryDescription randomStaticGeometryDescription) { }

	public void AddLocationStaticGeometry(LocationDescription location, PhysicsData physicsData) { }

	public override void Dispose() { }

	public void FinishLoadingContent(string path) { }

	public AnimationBlendTree GetAnimation(BlendTreeDescription blendTree) { }

	public AnimationBlendTree GetAnimation(EmotionBlendTreeDescription blendTree) { }

	public LocationRandomStaticGeometryDescription GetLocationRandomStaticGeometry(LocationDescription location) { }

	public PhysicsData GetLocationStaticGeometry(LocationDescription location) { }

	public bool IsLoaded(string path) { }

	public void RemoveLoadingContent(string path) { }

	public bool TryGetLoadingAwaiter(string path, out IAwaiter<Boolean>& awaiter) { }

}

