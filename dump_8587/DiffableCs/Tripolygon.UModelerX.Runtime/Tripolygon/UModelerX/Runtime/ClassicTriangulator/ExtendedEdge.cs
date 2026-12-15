namespace Tripolygon.UModelerX.Runtime.ClassicTriangulator;

public class ExtendedEdge : Edge
{
	private Vector2 uv0_; //Field offset: 0x28
	private Vector2 uv1_; //Field offset: 0x30

	public virtual Vector2 uv0
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public virtual Vector2 uv1
	{
		 get { } //Length: 19
		 set { } //Length: 5
	}

	public ExtendedEdge() { }

	public ExtendedEdge(Vector3 _p0, Vector3 _p1, Vector2 _uv0, Vector2 _uv1) { }

	public virtual Edge Clone() { }

	public virtual bool ContainsUVs() { }

	public virtual Vector2 get_uv0() { }

	public virtual Vector2 get_uv1() { }

	public virtual Edge Invert() { }

	public virtual void set_uv0(Vector2 value) { }

	public virtual void set_uv1(Vector2 value) { }

}

