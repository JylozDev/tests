namespace Game.Global.Settings;

public abstract class CompositeChangeBuffer : IChangeBuffer
{
	private static readonly Type _changeBuffer; //Field offset: 0x0
	private readonly List<IChangeBuffer> _changeBuffers; //Field offset: 0x10

	public override bool IsDirty
	{
		 get { } //Length: 317
	}

	private static CompositeChangeBuffer() { }

	protected CompositeChangeBuffer() { }

	public T Add(T value) { }

	public override void Apply() { }

	public override void Discard() { }

	public override bool get_IsDirty() { }

}

