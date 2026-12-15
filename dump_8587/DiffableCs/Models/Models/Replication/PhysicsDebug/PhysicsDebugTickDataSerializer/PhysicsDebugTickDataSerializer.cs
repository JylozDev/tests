namespace Models.Replication.PhysicsDebug.PhysicsDebugTickDataSerializer;

public class PhysicsDebugTickDataSerializer : IPhysicsDebugTickDataSerializer
{

	public PhysicsDebugTickDataSerializer() { }

	public override void Encode(IBinaryWriteStream stream, PhysicsDebugTickData data) { }

	private void EncodeBattleCharactersTickData(IBinaryWriteStream stream, Dictionary<Int32, PhysicsDebugBattleCharacterTickData> battleCharacters) { }

	private void EncodeBattleCharacterSubTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterSubTickData data) { }

	private void EncodeBattleCharacterSubTicksData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterSubTickData[] data) { }

	private void EncodeBattleCharacterTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterTickData data) { }

	private void EncodeCarsTickData(IBinaryWriteStream stream, Dictionary<Int32, PhysicsDebugCarTickData> cars) { }

	private void EncodeCarSubTickData(IBinaryWriteStream stream, PhysicsDebugCarSubTickData data) { }

	private void EncodeCarSubTicksData(IBinaryWriteStream stream, PhysicsDebugCarSubTickData[] data) { }

	private void EncodeCarTickData(IBinaryWriteStream stream, PhysicsDebugCarTickData data) { }

	private void EncodeCarWheelsTickData(IBinaryWriteStream stream, PhysicsDebugCarWheelTickData[] data) { }

	private void EncodeCarWheelTickData(IBinaryWriteStream stream, PhysicsDebugCarWheelTickData data) { }

	private void EncodeHelicoptersTickData(IBinaryWriteStream stream, Dictionary<Int32, PhysicsDebugHelicopterTickData> helicopters) { }

	private void EncodeHelicopterSubTickData(IBinaryWriteStream stream, PhysicsDebugHelicopterSubTickData data) { }

	private void EncodeHelicopterSubTicksData(IBinaryWriteStream stream, PhysicsDebugHelicopterSubTickData[] data) { }

	private void EncodeHelicopterTickData(IBinaryWriteStream stream, PhysicsDebugHelicopterTickData data) { }

	private void EncodeHelicopterWheelsTickData(IBinaryWriteStream stream, PhysicsDebugHelicopterWheelTickData[] data) { }

	private void EncodeHelicopterWheelTickData(IBinaryWriteStream stream, PhysicsDebugHelicopterWheelTickData data) { }

	private void EncodeKinematicObjectsControllersTickData(IBinaryWriteStream stream, Dictionary<Int32, PhysicsDebugKinematicObjectsControllerTickData> kinematicObjectsControllers) { }

	private void EncodeKinematicObjectsControllerSubTickData(IBinaryWriteStream stream, PhysicsDebugKinematicObjectsControllerSubTickData data) { }

	private void EncodeKinematicObjectsControllerSubTicksData(IBinaryWriteStream stream, PhysicsDebugKinematicObjectsControllerSubTickData[] data) { }

	private void EncodeKinematicObjectsControllerTickData(IBinaryWriteStream stream, PhysicsDebugKinematicObjectsControllerTickData data) { }

	private void EncodeKinematicObjectSubTickData(IBinaryWriteStream stream, PhysicsDebugKinematicObjectSubTickData data) { }

	private void EncodeManifold(IBinaryWriteStream stream, in ManifoldPoint manifold) { }

	private void EncodeManifolds(IBinaryWriteStream stream, ManifoldPoint[] manifolds, int manifoldsCount) { }

	private void EncodePhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData data) { }

	private void EncodePhysicsDebugBattleCharacterHeightAboveWaterTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterHeightAboveWaterTickData data) { }

	private void EncodePhysicsDebugBattleCharacterWaterCheckByCollisionsTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData data) { }

	private void EncodePhysicsDebugBattleCharacterWaterTickData(IBinaryWriteStream stream, PhysicsDebugBattleCharacterWaterTickData data) { }

	private void EncodePhysicsDebugCharacterControllerInputVelocitySystemTickData(IBinaryWriteStream stream, PhysicsDebugCharacterControllerInputVelocitySystemTickData data) { }

	public override bool TryDecode(IBinaryReadStream stream, out PhysicsDebugTickData data) { }

	private bool TryDecodeBattleCharactersTickData(IBinaryReadStream stream, Dictionary<Int32, PhysicsDebugBattleCharacterTickData> battleCharacters) { }

	private bool TryDecodeBattleCharacterSubTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterSubTickData data) { }

	private bool TryDecodeBattleCharacterSubTicksData(IBinaryReadStream stream, PhysicsDebugBattleCharacterSubTickData[] data) { }

	private bool TryDecodeBattleCharacterTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterTickData data) { }

	private bool TryDecodeCarsTickData(IBinaryReadStream stream, Dictionary<Int32, PhysicsDebugCarTickData> cars) { }

	private bool TryDecodeCarSubTickData(IBinaryReadStream stream, PhysicsDebugCarSubTickData data) { }

	private bool TryDecodeCarSubTicksData(IBinaryReadStream stream, PhysicsDebugCarSubTickData[] data) { }

	private bool TryDecodeCarTickData(IBinaryReadStream stream, PhysicsDebugCarTickData data) { }

	private bool TryDecodeCarWheelsTickData(IBinaryReadStream stream, PhysicsDebugCarWheelTickData[] data) { }

	private bool TryDecodeCarWheelTickData(IBinaryReadStream stream, PhysicsDebugCarWheelTickData data) { }

	private bool TryDecodeHelicoptersTickData(IBinaryReadStream stream, Dictionary<Int32, PhysicsDebugHelicopterTickData> helicopters) { }

	private bool TryDecodeHelicopterSubTickData(IBinaryReadStream stream, PhysicsDebugHelicopterSubTickData data) { }

	private bool TryDecodeHelicopterSubTicksData(IBinaryReadStream stream, PhysicsDebugHelicopterSubTickData[] data) { }

	private bool TryDecodeHelicopterTickData(IBinaryReadStream stream, PhysicsDebugHelicopterTickData data) { }

	private bool TryDecodeHelicopterWheelsTickData(IBinaryReadStream stream, PhysicsDebugHelicopterWheelTickData[] data) { }

	private bool TryDecodeHelicopterWheelTickData(IBinaryReadStream stream, PhysicsDebugHelicopterWheelTickData data) { }

	private bool TryDecodeKinematicObjectsControllersTickData(IBinaryReadStream stream, Dictionary<Int32, PhysicsDebugKinematicObjectsControllerTickData> kinematicObjects) { }

	private bool TryDecodeKinematicObjectsControllerSubTickData(IBinaryReadStream stream, PhysicsDebugKinematicObjectsControllerSubTickData data) { }

	private bool TryDecodeKinematicObjectsControllerSubTicksData(IBinaryReadStream stream, PhysicsDebugKinematicObjectsControllerSubTickData[] data) { }

	private bool TryDecodeKinematicObjectsControllerTickData(IBinaryReadStream stream, PhysicsDebugKinematicObjectsControllerTickData data) { }

	private bool TryDecodeKinematicObjectSubTickData(IBinaryReadStream stream, PhysicsDebugKinematicObjectSubTickData data) { }

	private bool TryDecodeManifold(IBinaryReadStream stream, ref ManifoldPoint manifold) { }

	private bool TryDecodeManifolds(IBinaryReadStream stream, ref ManifoldPoint[] manifolds, out int manifoldsCount) { }

	private bool TryDecodePhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterGroundAndWaterCheckBySphereCastTickData data) { }

	private bool TryDecodePhysicsDebugBattleCharacterHeightAboveWaterTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterHeightAboveWaterTickData data) { }

	private bool TryDecodePhysicsDebugBattleCharacterWaterCheckByCollisionsTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterWaterCheckByCollisionsTickData data) { }

	private bool TryDecodePhysicsDebugBattleCharacterWaterTickData(IBinaryReadStream stream, PhysicsDebugBattleCharacterWaterTickData data) { }

	private bool TryDecodePhysicsDebugCharacterControllerInputVelocitySystemTickData(IBinaryReadStream stream, PhysicsDebugCharacterControllerInputVelocitySystemTickData data) { }

}

