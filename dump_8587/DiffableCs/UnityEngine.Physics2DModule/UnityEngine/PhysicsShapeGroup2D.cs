namespace UnityEngine;

public class PhysicsShapeGroup2D
{
	[NativeHeader(Header = "Modules/Physics2D/Public/PhysicsScripting2D.h")]
	public struct GroupState
	{
		[NativeName("shapesList")]
		public List<PhysicsShape2D> m_Shapes; //Field offset: 0x0
		[NativeName("verticesList")]
		public List<Vector2> m_Vertices; //Field offset: 0x8
		[NativeName("localToWorld")]
		public Matrix4x4 m_LocalToWorld; //Field offset: 0x10

		public void ClearGeometry() { }

	}

	internal GroupState m_GroupState; //Field offset: 0x10

	internal List<PhysicsShape2D> groupShapes
	{
		internal get { } //Length: 7
	}

	internal List<Vector2> groupVertices
	{
		internal get { } //Length: 7
	}

	public int shapeCount
	{
		 get { } //Length: 60
	}

	public PhysicsShapeGroup2D(int shapeCapacity = 1, int vertexCapacity = 8) { }

	public void Clear() { }

	internal List<PhysicsShape2D> get_groupShapes() { }

	internal List<Vector2> get_groupVertices() { }

	public int get_shapeCount() { }

}

