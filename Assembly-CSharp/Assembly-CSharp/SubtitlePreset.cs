using System;
using UnityEngine;

// Token: 0x0200002B RID: 43
[CreateAssetMenu(fileName = "New Subtitle Preset", menuName = "Perspective Asset/Subtitle Preset", order = -500)]
[SGLibraryMultiSelect]
public class SubtitlePreset : ScriptableObject
{
	// Token: 0x040003E3 RID: 995
	[Header("Camera")]
	public float fieldOfView = 60f;

	// Token: 0x040003E4 RID: 996
	[CustomLabel("Position")]
	public Vector3 positionOffset = Vector3.zero;

	// Token: 0x040003E5 RID: 997
	[CustomLabel("Rotation")]
	public Vector3 rotationOffset = Vector3.zero;

	// Token: 0x040003E6 RID: 998
	public Vector3 relativeTargetOffset = Vector3.zero;

	// Token: 0x040003E7 RID: 999
	public CameraGripMode gripMode;

	// Token: 0x040003E8 RID: 1000
	public float gripScaling = 1f;

	// Token: 0x040003E9 RID: 1001
	public float gripTimeScaling = 1f;

	// Token: 0x040003EA RID: 1002
	[Header("Lorelei")]
	public bool snapRelativeInteract;

	// Token: 0x040003EB RID: 1003
	public float snapPositionOffsetX;

	// Token: 0x040003EC RID: 1004
	public float snapPositionOffsetZ;

	// Token: 0x040003ED RID: 1005
	public float snapRotationOffset;
}
