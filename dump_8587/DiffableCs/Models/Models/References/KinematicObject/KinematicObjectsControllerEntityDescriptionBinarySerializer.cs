namespace Models.References.KinematicObject;

[Extension]
public static class KinematicObjectsControllerEntityDescriptionBinarySerializer
{

	[Extension]
	public static bool TryReadKinematicObjectsControllerEntityDescription(IBinaryReadStream stream0, ReadOnlyEnum<DamageZoneEffectDescription> DamageZoneEffectDescriptionEnum, ReadOnlyEnum<KinematicObjectMovementStateDescription> KinematicObjectMovementStateDescriptionEnum, out KinematicObjectsControllerEntityDescription value0) { }

	[Extension]
	public static void WriteKinematicObjectsControllerEntityDescription(IBinaryWriteStream stream0, KinematicObjectsControllerEntityDescription value) { }

}

