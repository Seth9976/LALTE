using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000026 RID: 38
[CreateAssetMenu(fileName = "New Poser Settings", menuName = "Perspective Asset/Config/Poser Settings", order = -500)]
public class PoserSettings : ScriptableObject
{
	// Token: 0x06000150 RID: 336 RVA: 0x0000D518 File Offset: 0x0000B718
	public PoserSettings.PoseData GetStateSettings(int nStateID)
	{
		PoserSettings.PoseData poseData = null;
		for (int i = 0; i < this.poseData.Count; i++)
		{
			if (this.poseData[i].stateID == nStateID)
			{
				poseData = this.poseData[i];
				break;
			}
		}
		return poseData;
	}

	// Token: 0x06000151 RID: 337 RVA: 0x0000D564 File Offset: 0x0000B764
	public int GetDefaultExpressionID()
	{
		int num = 0;
		for (int i = 0; i < this.dropdownFaceExpressions.Count; i++)
		{
			if (this.dropdownFaceExpressions[i].ToLower().Contains("default"))
			{
				num = Animator.StringToHash(this.dropdownFaceExpressions[i]);
				break;
			}
		}
		return num;
	}

	// Token: 0x040003C6 RID: 966
	public GameObject sharedPoolPrefab;

	// Token: 0x040003C7 RID: 967
	public bool isLorelei;

	// Token: 0x040003C8 RID: 968
	public List<PoserSettings.PoseData> poseData = new List<PoserSettings.PoseData>();

	// Token: 0x040003C9 RID: 969
	public List<string> dropdownItems = new List<string>();

	// Token: 0x040003CA RID: 970
	public List<string> dropdownAdditiveStates = new List<string>();

	// Token: 0x040003CB RID: 971
	public List<string> dropdownIKTargetParents = new List<string>();

	// Token: 0x040003CC RID: 972
	public List<string> dropdownFaceExpressions = new List<string>();

	// Token: 0x020001F5 RID: 501
	[Serializable]
	public class PoseData
	{
		// Token: 0x04001FC1 RID: 8129
		[HideInInspector]
		public int stateID;

		// Token: 0x04001FC2 RID: 8130
		public string stateName;

		// Token: 0x04001FC3 RID: 8131
		public string additiveName = string.Empty;

		// Token: 0x04001FC4 RID: 8132
		public PoserSettings.LoreleiState loreleiState;

		// Token: 0x04001FC5 RID: 8133
		public float variantStateMinDelay = 3f;

		// Token: 0x04001FC6 RID: 8134
		public float variantStateMaxDelay = 8f;

		// Token: 0x04001FC7 RID: 8135
		public List<PoserSettings.VariantState> variantStates = new List<PoserSettings.VariantState>();

		// Token: 0x04001FC8 RID: 8136
		public bool leftArmIK;

		// Token: 0x04001FC9 RID: 8137
		public Vector3 leftArmIKPos;

		// Token: 0x04001FCA RID: 8138
		public Quaternion leftArmIKRot;

		// Token: 0x04001FCB RID: 8139
		public string leftArmIKTargetParent;

		// Token: 0x04001FCC RID: 8140
		public bool rightArmIK;

		// Token: 0x04001FCD RID: 8141
		public Vector3 rightArmIKPos;

		// Token: 0x04001FCE RID: 8142
		public Quaternion rightArmIKRot;

		// Token: 0x04001FCF RID: 8143
		public string rightArmIKTargetParent;

		// Token: 0x04001FD0 RID: 8144
		public List<string> activeItems = new List<string>();
	}

	// Token: 0x020001F6 RID: 502
	[Serializable]
	public class LoreleiState
	{
		// Token: 0x04001FD1 RID: 8145
		public bool jacketEnabled;
	}

	// Token: 0x020001F7 RID: 503
	[Serializable]
	public class VariantState
	{
		// Token: 0x04001FD2 RID: 8146
		public string stateName = string.Empty;

		// Token: 0x04001FD3 RID: 8147
		public int chanceOfPlay = 100;
	}
}
