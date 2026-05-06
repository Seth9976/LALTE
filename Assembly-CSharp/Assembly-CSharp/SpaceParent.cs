using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x02000164 RID: 356
public class SpaceParent : MonoBehaviour
{
	// Token: 0x0600116A RID: 4458 RVA: 0x0008ED84 File Offset: 0x0008CF84
	public void Init()
	{
		switch (this.spawnMode)
		{
		case SpaceParent.SpawnMode.Default:
			this.m_bInitiated = this.worldStart != null;
			break;
		case SpaceParent.SpawnMode.RandomStart:
		{
			for (int i = 0; i < this.randomStart.Count; i++)
			{
				if (this.randomStart[i] != null)
				{
					RoomParent componentInParent = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(this.randomStart[i]);
					if (componentInParent != null)
					{
						this.m_hRandomStartsInSpace.Add(new SpaceParent.SpaceRandomStart
						{
							hTransform = this.randomStart[i],
							hRoomParent = componentInParent
						});
					}
				}
			}
			this.m_bInitiated = this.m_hRandomStartsInSpace.Count > 0;
			break;
		}
		case SpaceParent.SpawnMode.SpaceBasedStart:
		{
			this.m_bInitiated = this.worldStart != null;
			for (int j = 0; j < this.spaceBasedStarts.Count; j++)
			{
				SpaceParent.SpaceBasedStart spaceBasedStart = this.spaceBasedStarts[j];
				if (spaceBasedStart.space != null && spaceBasedStart.worldStart != null && !this.m_hSpaceToWorldStartLookup.ContainsKey(spaceBasedStart.space))
				{
					this.m_hSpaceToWorldStartLookup.Add(spaceBasedStart.space, spaceBasedStart.worldStart);
				}
			}
			break;
		}
		}
		this.OnReset();
	}

	// Token: 0x0600116B RID: 4459 RVA: 0x0008EED4 File Offset: 0x0008D0D4
	public void OnReset()
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		SpaceParent.SpawnMode spawnMode = this.spawnMode;
		if (spawnMode == SpaceParent.SpawnMode.Default)
		{
			this.m_vLastPos = this.worldStart.position;
			this.m_qLastRot = this.worldStart.rotation;
			this.m_hLastRoom = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(this.worldStart);
			return;
		}
		if (spawnMode != SpaceParent.SpawnMode.RandomStart)
		{
			return;
		}
		this.m_nLastRandomIndex = -1;
	}

	// Token: 0x0600116C RID: 4460 RVA: 0x0008EF34 File Offset: 0x0008D134
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			SpaceParent.SPACESTATE spacestate = (SpaceParent.SPACESTATE)objectstate;
			this.m_hLastRoom = LevelConfig.Active.GetRoomParentByID(spacestate.nLastRoomID);
			this.m_vLastPos = spacestate.vLastPos;
			this.m_qLastRot = spacestate.qLastRot;
		}
	}

	// Token: 0x0600116D RID: 4461 RVA: 0x0008EF84 File Offset: 0x0008D184
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		SpaceParent.SPACESTATE spacestate = new SpaceParent.SPACESTATE();
		spacestate.nLastRoomID = ((this.m_hLastRoom != null) ? this.m_hLastRoom.GetRoomID() : (-1));
		spacestate.vLastPos = this.m_vLastPos;
		spacestate.qLastRot = this.m_qLastRot;
		hSaveData.hObjectStates.Add(this, spacestate);
	}

	// Token: 0x0600116E RID: 4462 RVA: 0x0008EFE0 File Offset: 0x0008D1E0
	public void OnEnter(bool bKeepMomentum)
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		Lorelei l_hLoreleiInstance = FuzzyGameState.LoreleiState.l_hLoreleiInstance;
		SpaceParent.SpawnMode spawnMode = this.spawnMode;
		if (spawnMode != SpaceParent.SpawnMode.RandomStart)
		{
			if (spawnMode == SpaceParent.SpawnMode.SpaceBasedStart)
			{
				Transform transform;
				if (this.m_hSpaceToWorldStartLookup.TryGetValue(l_hLoreleiInstance.GetCurrentSpace(), out transform))
				{
					this.m_vLastPos = transform.position;
					this.m_qLastRot = transform.rotation;
					this.m_hLastRoom = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(transform);
				}
				else if (this.m_hLastRoom == null)
				{
					this.m_vLastPos = this.worldStart.position;
					this.m_qLastRot = this.worldStart.rotation;
					this.m_hLastRoom = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(this.worldStart);
				}
			}
		}
		else
		{
			if (this.m_hRandomStartsInSpace.Count > 1)
			{
				int num;
				for (num = global::UnityEngine.Random.Range(0, this.m_hRandomStartsInSpace.Count); num == this.m_nLastRandomIndex; num = global::UnityEngine.Random.Range(0, this.m_hRandomStartsInSpace.Count))
				{
				}
				this.m_nLastRandomIndex = num;
			}
			else
			{
				this.m_nLastRandomIndex = 0;
			}
			SpaceParent.SpaceRandomStart spaceRandomStart = this.m_hRandomStartsInSpace[this.m_nLastRandomIndex];
			this.m_hLastRoom = spaceRandomStart.hRoomParent;
			this.m_vLastPos = spaceRandomStart.hTransform.position;
			this.m_qLastRot = spaceRandomStart.hTransform.rotation;
		}
		if (this.m_hLastRoom != null)
		{
			if (bKeepMomentum)
			{
				levelLogic.ChangeLoreleiRoom(this.m_hLastRoom, true);
				l_hLoreleiInstance.TeleportWithMomentum(this.m_vLastPos, l_hLoreleiInstance.GetTransform().localRotation);
				return;
			}
			l_hLoreleiInstance.SetInitialTransform(this.m_vLastPos, this.m_qLastRot, false, false, false);
			levelLogic.ChangeLoreleiRoom(this.m_hLastRoom, true);
		}
	}

	// Token: 0x0600116F RID: 4463 RVA: 0x0008F188 File Offset: 0x0008D388
	public void OnLeave()
	{
		if (!this.m_bInitiated)
		{
			return;
		}
		Lorelei l_hLoreleiInstance = FuzzyGameState.LoreleiState.l_hLoreleiInstance;
		this.m_hLastRoom = l_hLoreleiInstance.GetCurrentRoom();
		this.m_vLastPos = l_hLoreleiInstance.GetCurrentPos();
		this.m_qLastRot = l_hLoreleiInstance.GetTransform().localRotation;
	}

	// Token: 0x04001436 RID: 5174
	public SpaceParent.SpawnMode spawnMode;

	// Token: 0x04001437 RID: 5175
	public Transform worldStart;

	// Token: 0x04001438 RID: 5176
	public List<Transform> randomStart = new List<Transform>();

	// Token: 0x04001439 RID: 5177
	public List<SpaceParent.SpaceBasedStart> spaceBasedStarts = new List<SpaceParent.SpaceBasedStart>();

	// Token: 0x0400143A RID: 5178
	private bool m_bInitiated;

	// Token: 0x0400143B RID: 5179
	private RoomParent m_hLastRoom;

	// Token: 0x0400143C RID: 5180
	private Vector3 m_vLastPos = Vector3.zero;

	// Token: 0x0400143D RID: 5181
	private Quaternion m_qLastRot = Quaternion.identity;

	// Token: 0x0400143E RID: 5182
	private int m_nLastRandomIndex = -1;

	// Token: 0x0400143F RID: 5183
	private List<SpaceParent.SpaceRandomStart> m_hRandomStartsInSpace = new List<SpaceParent.SpaceRandomStart>();

	// Token: 0x04001440 RID: 5184
	private Dictionary<SpaceParent, Transform> m_hSpaceToWorldStartLookup = new Dictionary<SpaceParent, Transform>();

	// Token: 0x020003F3 RID: 1011
	public enum SpawnMode
	{
		// Token: 0x040028FC RID: 10492
		Default,
		// Token: 0x040028FD RID: 10493
		RandomStart,
		// Token: 0x040028FE RID: 10494
		SpaceBasedStart
	}

	// Token: 0x020003F4 RID: 1012
	[Serializable]
	public class SpaceBasedStart
	{
		// Token: 0x040028FF RID: 10495
		public SpaceParent space;

		// Token: 0x04002900 RID: 10496
		public Transform worldStart;
	}

	// Token: 0x020003F5 RID: 1013
	private class SpaceRandomStart
	{
		// Token: 0x04002901 RID: 10497
		public Transform hTransform;

		// Token: 0x04002902 RID: 10498
		public RoomParent hRoomParent;
	}

	// Token: 0x020003F6 RID: 1014
	public class SPACESTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001EDB RID: 7899 RVA: 0x000F087B File Offset: 0x000EEA7B
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nLastRoomID = hBinaryReader.ReadInt32();
			this.vLastPos = hBinaryReader.ReadVector3();
			this.qLastRot = hBinaryReader.ReadQuaternion();
		}

		// Token: 0x06001EDC RID: 7900 RVA: 0x000F08A1 File Offset: 0x000EEAA1
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nLastRoomID);
			hBinaryWriter.Write(this.vLastPos);
			hBinaryWriter.Write(this.qLastRot);
		}

		// Token: 0x04002903 RID: 10499
		public int nLastRoomID = -1;

		// Token: 0x04002904 RID: 10500
		public Vector3 vLastPos = Vector3.zero;

		// Token: 0x04002905 RID: 10501
		public Quaternion qLastRot = Quaternion.identity;
	}
}
