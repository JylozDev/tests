namespace UnityEngine;

[NativeHeader(Header = "Modules/Physics2D/Public/PhysicsScripting2D.h")]
[UsedByNativeCode]
public struct PhysicsShape2D
{
	private PhysicsShapeType2D m_ShapeType; //Field offset: 0x0
	private float m_Radius; //Field offset: 0x4
	private int m_VertexStartIndex; //Field offset: 0x8
	private int m_VertexCount; //Field offset: 0xC
	private int m_UseAdjacentStart; //Field offset: 0x10
	private int m_UseAdjacentEnd; //Field offset: 0x14
	private Vector2 m_AdjacentStart; //Field offset: 0x18
	private Vector2 m_AdjacentEnd; //Field offset: 0x20

	public float radius
	{
		 get { } //Length: 8
	}

	public PhysicsShapeType2D shapeType
	{
		 get { } //Length: 5
	}

	public int vertexCount
	{
		 get { } //Length: 6
	}

	public int vertexStartIndex
	{
		 get { } //Length: 6
	}

	public float get_radius() { }

	public PhysicsShapeType2D get_shapeType() { }

	public int get_vertexCount() { }

	public int get_vertexStartIndex() { }

}

