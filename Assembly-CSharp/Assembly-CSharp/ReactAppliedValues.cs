using System;
using System.IO;
using UnityEngine;

// Token: 0x0200014C RID: 332
public class ReactAppliedValues : MonoBehaviour
{
	// Token: 0x06001038 RID: 4152 RVA: 0x00084DA0 File Offset: 0x00082FA0
	public void CopyFrom(ReactAppliedValues.REACTOBJECTSTATE hReactObjectState)
	{
		this.fTotalAmbience = hReactObjectState.fTotalAmbience;
		this.fTotalAlphaScaler = hReactObjectState.fTotalAlphaScaler;
		this.fTotalColorTarget = hReactObjectState.fTotalColorTarget;
		this.vAppliedPos = hReactObjectState.vAppliedPos;
		this.qAppliedRot = hReactObjectState.qAppliedRot;
		this.vAppliedScale = hReactObjectState.vAppliedScale;
		this.vInitialLocalPos = hReactObjectState.vInitialLocalPos;
		this.qInitialLocalRot = hReactObjectState.qInitialLocalRot;
	}

	// Token: 0x0400128C RID: 4748
	public float fTotalAmbience;

	// Token: 0x0400128D RID: 4749
	public float fTotalAlphaScaler;

	// Token: 0x0400128E RID: 4750
	public float fTotalColorTarget;

	// Token: 0x0400128F RID: 4751
	public Vector3 vAppliedPos = Vector3.zero;

	// Token: 0x04001290 RID: 4752
	public Quaternion qAppliedRot = Quaternion.identity;

	// Token: 0x04001291 RID: 4753
	public Vector3 vAppliedScale = Vector3.one;

	// Token: 0x04001292 RID: 4754
	public Vector3 vInitialLocalPos = Vector3.zero;

	// Token: 0x04001293 RID: 4755
	public Quaternion qInitialLocalRot = Quaternion.identity;

	// Token: 0x020003CF RID: 975
	public class REACTOBJECTSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001E98 RID: 7832 RVA: 0x000EF5FC File Offset: 0x000ED7FC
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.fTotalAmbience = hBinaryReader.ReadSingle();
			this.fTotalAlphaScaler = hBinaryReader.ReadSingle();
			this.fTotalColorTarget = hBinaryReader.ReadSingle();
			this.vAppliedPos = hBinaryReader.ReadVector3();
			this.qAppliedRot = hBinaryReader.ReadQuaternion();
			this.vAppliedScale = hBinaryReader.ReadVector3();
			this.vInitialLocalPos = hBinaryReader.ReadVector3();
			this.qInitialLocalRot = hBinaryReader.ReadQuaternion();
		}

		// Token: 0x06001E99 RID: 7833 RVA: 0x000EF66C File Offset: 0x000ED86C
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.fTotalAmbience);
			hBinaryWriter.Write(this.fTotalAlphaScaler);
			hBinaryWriter.Write(this.fTotalColorTarget);
			hBinaryWriter.Write(this.vAppliedPos);
			hBinaryWriter.Write(this.qAppliedRot);
			hBinaryWriter.Write(this.vAppliedScale);
			hBinaryWriter.Write(this.vInitialLocalPos);
			hBinaryWriter.Write(this.qInitialLocalRot);
		}

		// Token: 0x04002868 RID: 10344
		public float fTotalAmbience;

		// Token: 0x04002869 RID: 10345
		public float fTotalAlphaScaler;

		// Token: 0x0400286A RID: 10346
		public float fTotalColorTarget;

		// Token: 0x0400286B RID: 10347
		public Vector3 vAppliedPos = Vector3.zero;

		// Token: 0x0400286C RID: 10348
		public Quaternion qAppliedRot = Quaternion.identity;

		// Token: 0x0400286D RID: 10349
		public Vector3 vAppliedScale = Vector3.one;

		// Token: 0x0400286E RID: 10350
		public Vector3 vInitialLocalPos = Vector3.zero;

		// Token: 0x0400286F RID: 10351
		public Quaternion qInitialLocalRot = Quaternion.identity;
	}
}
