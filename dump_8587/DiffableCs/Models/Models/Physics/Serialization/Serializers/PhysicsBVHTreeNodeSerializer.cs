namespace Models.Physics.Serialization.Serializers;

public class PhysicsBVHTreeNodeSerializer : ISerializer<BVHTreeNode>
{

	public PhysicsBVHTreeNodeSerializer() { }

	public override void Put(BVHTreeNode value, IBinaryWriteStream stream) { }

	public override bool TryGet(IBinaryReadStream stream, out BVHTreeNode value) { }

}

