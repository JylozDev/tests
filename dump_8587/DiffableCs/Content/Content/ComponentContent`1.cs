namespace Content;

public class ComponentContent : IComponentInstantiateContent<T>, IInstantiateContent<T>, IDisposeBehavior<T>
{
	private readonly T _component; //Field offset: 0x0

	public ComponentContent`1(T component) { }

	private override void Content.Disposable.IDisposeBehavior<T>.Dispose(IDisposableContent<T> content) { }

	private IDisposableContent<T> CreateDisposableContent(T content) { }

	public override IDisposableContent<T> Generate() { }

	public override IDisposableContent<T> Generate(Transform parent) { }

	public override IDisposableContent<T> Generate(Vector3 position, Quaternion rotation, Transform parent = null) { }

}

