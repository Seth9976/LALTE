using System;
using System.IO;
using UnityEngine;

// Token: 0x020000F3 RID: 243
[DisallowMultipleComponent]
public class CutsceneTrigger : RoomObjectBase
{
	// Token: 0x06000BCE RID: 3022 RVA: 0x00055148 File Offset: 0x00053348
	public override bool UsesVisibleFeature(RoomObjectBase.VisibleFeature nVisibleFeature)
	{
		return nVisibleFeature == RoomObjectBase.VisibleFeature.Update;
	}

	// Token: 0x06000BCF RID: 3023 RVA: 0x00055150 File Offset: 0x00053350
	public override bool UsesSaveFeature()
	{
		return true;
	}

	// Token: 0x06000BD0 RID: 3024 RVA: 0x00055153 File Offset: 0x00053353
	public override void Init()
	{
		CutsceneHandler.Instance.RegisterCutsceneAsset(this.cutsceneAsset);
	}

	// Token: 0x06000BD1 RID: 3025 RVA: 0x00055168 File Offset: 0x00053368
	public override void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			CutsceneTrigger.TRIGGERSTATE triggerstate = (CutsceneTrigger.TRIGGERSTATE)objectstate;
			this.m_fTriggerCooldown = triggerstate.fTriggerCooldown;
			this.m_bCanTrigger = triggerstate.bCanTrigger;
			this.m_bLoreleiInside = triggerstate.bLoreleiInside;
		}
	}

	// Token: 0x06000BD2 RID: 3026 RVA: 0x000551B0 File Offset: 0x000533B0
	public override void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		CutsceneTrigger.TRIGGERSTATE triggerstate = new CutsceneTrigger.TRIGGERSTATE();
		triggerstate.fTriggerCooldown = this.m_fTriggerCooldown;
		triggerstate.bCanTrigger = this.m_bCanTrigger;
		triggerstate.bLoreleiInside = this.m_bLoreleiInside;
		hSaveData.hObjectStates.Add(this, triggerstate);
	}

	// Token: 0x06000BD3 RID: 3027 RVA: 0x000551F4 File Offset: 0x000533F4
	private bool IsPositionInside(Vector3 vLocalPos)
	{
		CutsceneTrigger.TriggerBoundsType triggerBoundsType = this.boundType;
		if (triggerBoundsType != CutsceneTrigger.TriggerBoundsType.Sphere)
		{
			return triggerBoundsType == CutsceneTrigger.TriggerBoundsType.Bounds && this.bounds.Contains(vLocalPos);
		}
		vLocalPos.y -= this.radius;
		return vLocalPos.magnitude < this.radius;
	}

	// Token: 0x06000BD4 RID: 3028 RVA: 0x00055240 File Offset: 0x00053440
	private bool HasCutsceneInstance()
	{
		return this.cutsceneAsset != null;
	}

	// Token: 0x06000BD5 RID: 3029 RVA: 0x00055250 File Offset: 0x00053450
	public override void VisibleUpdate(float fDeltaTime, Vector3 vLoreleiPlayRoomPosition)
	{
		if (this.m_fTriggerCooldown >= 0f)
		{
			this.m_fTriggerCooldown -= fDeltaTime;
		}
		if (!base.gameObject.activeInHierarchy)
		{
			return;
		}
		if (this.m_bCanTrigger && this.activationMethod == CutsceneTrigger.ActivationMethod.InsideBounds)
		{
			Vector3 vector = base.transform.InverseTransformPoint(FuzzyGameState.LoreleiState.l_vCenterPosition);
			bool flag = this.IsPositionInside(vector);
			if (flag != this.m_bLoreleiInside)
			{
				this.m_bLoreleiInside = flag;
				if (global::UnityEngine.Random.value > (float)this.chanceOfTrigger / 100f)
				{
					this.m_fTriggerCooldown = this.cutsceneTriggerCooldown;
					return;
				}
				if (this.m_bLoreleiInside)
				{
					this.OnTriggerCutscene();
				}
			}
		}
	}

	// Token: 0x06000BD6 RID: 3030 RVA: 0x000552F3 File Offset: 0x000534F3
	public bool CanTrigger()
	{
		return this.m_bCanTrigger;
	}

	// Token: 0x06000BD7 RID: 3031 RVA: 0x000552FC File Offset: 0x000534FC
	public void OnTriggerCutscene()
	{
		if (!this.m_bCanTrigger || !this.HasCutsceneInstance() || this.m_fTriggerCooldown >= 0f)
		{
			return;
		}
		if (this.triggerType == CutsceneTrigger.TriggerType.Once)
		{
			this.m_bCanTrigger = false;
		}
		this.m_fTriggerCooldown = this.cutsceneTriggerCooldown;
		Vector3 vector = base.transform.TransformPoint(this.cutscenePosition);
		Quaternion quaternion = base.transform.rotation * Quaternion.Euler(this.cutsceneRotation);
		if (this.cutsceneAsset != null)
		{
			SGFW.GameLogic.LevelLogic.OnHierarchyBecomeVisible(base.transform);
			CutsceneHandler.Instance.StartCutscene(this.cutsceneAsset, vector, quaternion, -1, CutsceneHandler.StartCutsceneFlags.None, null, -1, -1f);
		}
	}

	// Token: 0x06000BD8 RID: 3032 RVA: 0x000553B8 File Offset: 0x000535B8
	public override void OnReset()
	{
		this.m_fTriggerCooldown = -1f;
		this.m_bCanTrigger = true;
		this.m_bLoreleiInside = false;
	}

	// Token: 0x04000CDC RID: 3292
	public CutsceneTrigger.ActivationMethod activationMethod;

	// Token: 0x04000CDD RID: 3293
	public CutsceneTrigger.TriggerType triggerType;

	// Token: 0x04000CDE RID: 3294
	[SGClampInt(1, 100, false)]
	public int chanceOfTrigger = 100;

	// Token: 0x04000CDF RID: 3295
	public CutsceneAsset cutsceneAsset;

	// Token: 0x04000CE0 RID: 3296
	public Vector3 cutscenePosition;

	// Token: 0x04000CE1 RID: 3297
	public Vector3 cutsceneRotation;

	// Token: 0x04000CE2 RID: 3298
	public CutsceneTrigger.TriggerBoundsType boundType;

	// Token: 0x04000CE3 RID: 3299
	public float cutsceneTriggerCooldown;

	// Token: 0x04000CE4 RID: 3300
	[Header("Box Params")]
	public Bounds bounds = new Bounds(new Vector3(0f, 0.9f, 0f), new Vector3(1f, 1.8f, 1f));

	// Token: 0x04000CE5 RID: 3301
	[Header("Sphere Params")]
	public float radius = 1f;

	// Token: 0x04000CE6 RID: 3302
	private float m_fTriggerCooldown = -1f;

	// Token: 0x04000CE7 RID: 3303
	private bool m_bCanTrigger = true;

	// Token: 0x04000CE8 RID: 3304
	private bool m_bLoreleiInside;

	// Token: 0x02000319 RID: 793
	public class TRIGGERSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001D76 RID: 7542 RVA: 0x000EC05B File Offset: 0x000EA25B
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.fTriggerCooldown = hBinaryReader.ReadSingle();
			this.bCanTrigger = hBinaryReader.ReadBoolean();
			this.bLoreleiInside = hBinaryReader.ReadBoolean();
		}

		// Token: 0x06001D77 RID: 7543 RVA: 0x000EC081 File Offset: 0x000EA281
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.fTriggerCooldown);
			hBinaryWriter.Write(this.bCanTrigger);
			hBinaryWriter.Write(this.bLoreleiInside);
		}

		// Token: 0x04002580 RID: 9600
		public float fTriggerCooldown;

		// Token: 0x04002581 RID: 9601
		public bool bCanTrigger;

		// Token: 0x04002582 RID: 9602
		public bool bLoreleiInside;
	}

	// Token: 0x0200031A RID: 794
	public enum TriggerType
	{
		// Token: 0x04002584 RID: 9604
		Repeatable,
		// Token: 0x04002585 RID: 9605
		Once
	}

	// Token: 0x0200031B RID: 795
	public enum TriggerBoundsType
	{
		// Token: 0x04002587 RID: 9607
		Sphere,
		// Token: 0x04002588 RID: 9608
		Bounds
	}

	// Token: 0x0200031C RID: 796
	public enum ActivationMethod
	{
		// Token: 0x0400258A RID: 9610
		InsideBounds,
		// Token: 0x0400258B RID: 9611
		OnEnterRoom
	}
}
