using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000F9 RID: 249
public class ElevatorLogic : MonoBehaviour
{
	// Token: 0x06000C0D RID: 3085 RVA: 0x00056AE8 File Offset: 0x00054CE8
	public void LoadState(SaveHandler.SAVESLOT hLoadData)
	{
		SaveHandler.OBJECTSTATE objectstate;
		if (hLoadData.hObjectStates.TryGetValue(this, out objectstate))
		{
			ElevatorLogic.ELEVATORLOGICSTATE elevatorlogicstate = (ElevatorLogic.ELEVATORLOGICSTATE)objectstate;
			this.m_nCurrentFloorIndex = (this.m_nRequestedFloorIndex = elevatorlogicstate.nCurrentFloorIndex);
			this.OnReset(true);
		}
	}

	// Token: 0x06000C0E RID: 3086 RVA: 0x00056B28 File Offset: 0x00054D28
	public void SaveState(SaveHandler.SAVESLOT hSaveData)
	{
		ElevatorLogic.ELEVATORLOGICSTATE elevatorlogicstate = new ElevatorLogic.ELEVATORLOGICSTATE();
		elevatorlogicstate.nCurrentFloorIndex = this.m_nRequestedFloorIndex;
		hSaveData.hObjectStates.Add(this, elevatorlogicstate);
	}

	// Token: 0x06000C0F RID: 3087 RVA: 0x00056B54 File Offset: 0x00054D54
	public void Init()
	{
		this.m_fElevatorSlowDownDistance = 0f;
		if (this.config.moveLoopSound.CanPlay())
		{
			this.m_hInsideElevatorMoveLoop.CopyFrom(this.config.moveLoopSound);
			this.m_hInsideElevatorMoveLoop.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.SFX, false);
			this.m_hInsideElevatorMoveLoop.SetCustomFalloff(this.config.moveLoopFalloffCurve, this.config.moveLoopFalloffMinDist, this.config.moveLoopFalloffMaxDist);
		}
		if (this.config.moveLoopNotInsideSound.CanPlay())
		{
			this.m_hCallOnElevatorMoveLoop.CopyFrom(this.config.moveLoopNotInsideSound);
			this.m_hCallOnElevatorMoveLoop.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.SFX, false);
			this.m_hCallOnElevatorMoveLoop.SetCustomFalloff(this.config.moveLoopFalloffCurve, this.config.moveLoopFalloffMinDist, this.config.moveLoopFalloffMaxDist);
		}
		if (this.config.slowDownDuration > 0f)
		{
			float num = 0f;
			this.m_hElevatorSlowDownDistToTime = new AnimationCurve();
			this.m_hElevatorSlowDownTimeToDist = new AnimationCurve();
			while (num <= this.config.slowDownDuration)
			{
				num += 0.016666668f;
				float num2 = this.config.velocity * Mathf.Clamp01(num / this.config.slowDownDuration);
				this.m_fElevatorSlowDownDistance += num2 * 0.016666668f;
				this.m_hElevatorSlowDownDistToTime.AddKey(this.m_fElevatorSlowDownDistance, num);
				this.m_hElevatorSlowDownTimeToDist.AddKey(num, this.m_fElevatorSlowDownDistance);
			}
		}
		for (int i = 0; i < this.floorElevators.Count; i++)
		{
			Elevator elevator = this.floorElevators[i];
			if (elevator != null)
			{
				elevator.Init(i, this.floorElevators.Count, this.config);
				this.m_hElevatorLookup.Add(elevator.GetRoom(), elevator);
			}
		}
		this.OnReset(false);
	}

	// Token: 0x06000C10 RID: 3088 RVA: 0x00056D30 File Offset: 0x00054F30
	public void OnReset(bool bLoadState = false)
	{
		if (!bLoadState)
		{
			this.m_nCurrentFloorIndex = (this.m_nRequestedFloorIndex = Mathf.Clamp(this.config.initialFloor, 0, this.floorElevators.Count - 1));
			if (this.floorElevators[this.m_nCurrentFloorIndex] == null)
			{
				Debug.LogError("ELEVATOR - Initial floor is missing a reference.");
			}
		}
		this.m_fStateTime = 0f;
		this.m_nState = ElevatorLogic.ElevatorState.Idle;
		this.m_bLoreleiIsInside = false;
		this.m_bElevatorIsMoving = false;
		this.m_fElevatorCurrentPosition = (float)this.m_nCurrentFloorIndex * this.config.distanceBetweenFloors;
		for (int i = 0; i < this.floorElevators.Count; i++)
		{
			Elevator elevator = this.floorElevators[i];
			if (elevator != null)
			{
				elevator.OnReset(this.m_fElevatorCurrentPosition, this.config.distanceBetweenFloors);
			}
		}
		this.m_hInsideElevatorMoveLoop.Stop(false, 0f, false);
		this.m_hCallOnElevatorMoveLoop.Stop(false, 0f, false);
		this.GotoState(ElevatorLogic.ElevatorState.Idle, true);
	}

	// Token: 0x06000C11 RID: 3089 RVA: 0x00056E38 File Offset: 0x00055038
	public bool IsElevatorInMotion()
	{
		bool flag = this.m_nCurrentFloorIndex != this.m_nRequestedFloorIndex;
		if (this.m_nState != ElevatorLogic.ElevatorState.Idle)
		{
			flag = true;
		}
		return flag;
	}

	// Token: 0x06000C12 RID: 3090 RVA: 0x00056E63 File Offset: 0x00055063
	public bool IsLoreleiInside()
	{
		return this.m_bLoreleiIsInside;
	}

	// Token: 0x06000C13 RID: 3091 RVA: 0x00056E6B File Offset: 0x0005506B
	public bool IsLoreleiHidden()
	{
		return this.m_bLoreleiIsInside && this.m_nState > ElevatorLogic.ElevatorState.CloseDoors && this.m_nState < ElevatorLogic.ElevatorState.OpenDoors;
	}

	// Token: 0x06000C14 RID: 3092 RVA: 0x00056E8C File Offset: 0x0005508C
	public void CallElevator(int nFloorIndex, bool bLoreleiIsInside = true)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (nFloorIndex == this.m_nCurrentFloorIndex)
		{
			return;
		}
		int i = 0;
		while (i < this.floorElevators.Count)
		{
			if (i == nFloorIndex)
			{
				Elevator elevator = this.floorElevators[i];
				if (elevator != null)
				{
					if (bLoreleiIsInside)
					{
						this.m_bLoreleiIsInside = true;
						levelLogic.GetLorelei().SetInitialTransform(levelLogic.GetLorelei().GetTransform().localPosition, levelLogic.GetLorelei().GetTransform().localRotation, false, false, false);
						levelLogic.ChangeLoreleiRoom(levelLogic.GetLorelei().GetCurrentRoom(), true);
					}
					this.CallElevator(elevator.GetRoom());
					return;
				}
				Debug.Log("ELEVATOR - Destination floor is missing a reference.");
				return;
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x06000C15 RID: 3093 RVA: 0x00056F48 File Offset: 0x00055148
	public void CallElevator(RoomParent hRoom)
	{
		if (this.IsElevatorInMotion())
		{
			return;
		}
		Elevator elevator;
		if (this.m_hElevatorLookup.TryGetValue(hRoom, out elevator) && this.m_nCurrentFloorIndex != elevator.GetFloorIndex())
		{
			this.m_nRequestedFloorIndex = elevator.GetFloorIndex();
			this.GotoState(ElevatorLogic.ElevatorState.CloseDoors, false);
		}
	}

	// Token: 0x06000C16 RID: 3094 RVA: 0x00056F90 File Offset: 0x00055190
	private void GotoState(ElevatorLogic.ElevatorState nState, bool bReset = false)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		int num = (int)((this.m_fElevatorCurrentPosition + this.config.distanceBetweenFloors * 0.5f) / this.config.distanceBetweenFloors);
		Elevator elevator = this.floorElevators[num];
		if (elevator == null)
		{
			return;
		}
		float num2 = 0f;
		bool flag = !bReset && !levelLogic.IsInPassiveLoop() && elevator.GetRoom() == FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom;
		switch (nState)
		{
		case ElevatorLogic.ElevatorState.CloseDoors:
		{
			elevator.SetWallCollider(true);
			bool flag2 = !bReset && elevator.GetRoom() == FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom;
			Elevator.GetReactHandler().RequestEvents(elevator.shaftDoorLeft, this.config.closeShaftDoorLeft, 0f, false, false, !flag2, false);
			Elevator.GetReactHandler().RequestEvents(elevator.shaftDoorRight, this.config.closeShaftDoorRight, 0f, false, false, !flag2, false);
			Elevator.GetReactHandler().RequestEvents(elevator.innerDoorLeft, this.config.closeInnerDoorLeft, 0f, false, false, !flag2, false);
			Elevator.GetReactHandler().RequestEvents(elevator.innerDoorRight, this.config.closeInnerDoorRight, 0f, false, false, !flag2, false);
			break;
		}
		case ElevatorLogic.ElevatorState.Start:
			if (flag)
			{
				this.config.startSound.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(elevator.transform.position), 0f, 1f, null, 0f, 0f);
				if (this.m_nRequestedFloorIndex > this.m_nCurrentFloorIndex)
				{
					if (this.config.beginMoveUpTransition != null)
					{
						levelLogic.SetGameViewTransition(this.config.beginMoveUpTransition, FuzzyTransition.TransitionType.Generic, 0f);
					}
					if (this.config.beginMoveUpCameraShake != null)
					{
						levelLogic.TriggerCameraShake(CameraShakePreset.Layer.Gameplay, CameraShakePreset.Target.MainCamera, this.config.beginMoveUpCameraShake, 0f);
					}
				}
				else if (this.config.beginMoveDownTransition != null)
				{
					levelLogic.SetGameViewTransition(this.config.beginMoveDownTransition, FuzzyTransition.TransitionType.Generic, 0f);
					if (this.config.beginMoveDownCameraShake != null)
					{
						levelLogic.TriggerCameraShake(CameraShakePreset.Layer.Gameplay, CameraShakePreset.Target.MainCamera, this.config.beginMoveDownCameraShake, 0f);
					}
				}
			}
			break;
		case ElevatorLogic.ElevatorState.Moving:
			Elevator.GetReactHandler().ClearAll();
			break;
		case ElevatorLogic.ElevatorState.Stop:
			if (this.m_fElevatorSlowDownDistance > 0f)
			{
				float num3 = (float)this.m_nRequestedFloorIndex * this.config.distanceBetweenFloors;
				float num4 = this.m_fElevatorSlowDownDistance;
				if (this.m_nRequestedFloorIndex > this.m_nCurrentFloorIndex)
				{
					num4 -= this.m_fElevatorCurrentPosition - (num3 - this.m_fElevatorSlowDownDistance);
				}
				else
				{
					num4 -= num3 + this.m_fElevatorSlowDownDistance - this.m_fElevatorCurrentPosition;
				}
				num2 = this.config.slowDownDuration - this.m_hElevatorSlowDownDistToTime.Evaluate(num4);
			}
			if (flag)
			{
				this.config.slowDownSound.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(elevator.transform.position), 0f, 1f, null, 0f, 0f);
				if (this.config.slowDownCameraShake != null)
				{
					levelLogic.TriggerCameraShake(CameraShakePreset.Layer.Gameplay, CameraShakePreset.Target.MainCamera, this.config.slowDownCameraShake, 0f);
				}
			}
			break;
		case ElevatorLogic.ElevatorState.OpenDoors:
			Elevator.GetReactHandler().RequestEvents(elevator.shaftDoorLeft, this.config.openShaftDoorLeft, 0f, false, false, !flag, false);
			Elevator.GetReactHandler().RequestEvents(elevator.shaftDoorRight, this.config.openShaftDoorRight, 0f, false, false, !flag, false);
			Elevator.GetReactHandler().RequestEvents(elevator.innerDoorLeft, this.config.openInnerDoorLeft, 0f, false, false, !flag, false);
			Elevator.GetReactHandler().RequestEvents(elevator.innerDoorRight, this.config.openInnerDoorRight, 0f, false, false, !flag, false);
			break;
		case ElevatorLogic.ElevatorState.Idle:
			if (bReset)
			{
				Elevator.GetReactHandler().RequestEvents(elevator.shaftDoorLeft, this.config.openShaftDoorLeft, this.config.openShaftDoorLeft.GetTotalDuration(), false, false, !flag, false);
				Elevator.GetReactHandler().RequestEvents(elevator.shaftDoorRight, this.config.openShaftDoorRight, this.config.openShaftDoorRight.GetTotalDuration(), false, false, !flag, false);
				Elevator.GetReactHandler().RequestEvents(elevator.innerDoorLeft, this.config.openInnerDoorLeft, this.config.openInnerDoorLeft.GetTotalDuration(), false, false, !flag, false);
				Elevator.GetReactHandler().RequestEvents(elevator.innerDoorRight, this.config.openInnerDoorRight, this.config.openInnerDoorRight.GetTotalDuration(), false, false, !flag, false);
			}
			this.m_bLoreleiIsInside = false;
			elevator.SetWallCollider(false);
			if (flag)
			{
				this.config.readySound.PlayOnce(SGGameAudio.CHANNEL.ID.SFX, new Vector3?(elevator.transform.position), 0f, 1f, null, 0f, 0f);
			}
			break;
		}
		this.m_nState = nState;
		this.m_fStateTime = num2;
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x000574C8 File Offset: 0x000556C8
	public void OnUpdate(float fDeltaTime)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		this.m_fStateTime += fDeltaTime;
		Elevator.UpdateReactEvents(fDeltaTime);
		switch (this.m_nState)
		{
		case ElevatorLogic.ElevatorState.CloseDoors:
		{
			Elevator elevator = this.floorElevators[this.m_nCurrentFloorIndex];
			if (Elevator.IsReactEventsFinished() || FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != elevator.GetRoom())
			{
				this.GotoState(ElevatorLogic.ElevatorState.Start, false);
			}
			break;
		}
		case ElevatorLogic.ElevatorState.Start:
			this.GotoState(ElevatorLogic.ElevatorState.Moving, false);
			break;
		case ElevatorLogic.ElevatorState.Moving:
		{
			Elevator elevator2 = this.floorElevators[this.m_nRequestedFloorIndex];
			float num = (float)this.m_nRequestedFloorIndex * this.config.distanceBetweenFloors;
			if (this.m_nRequestedFloorIndex > this.m_nCurrentFloorIndex)
			{
				float num2 = this.config.velocity * Mathf.Clamp01(this.m_fStateTime / Mathf.Max(this.config.accelerateDuration, Mathf.Epsilon));
				this.m_fElevatorCurrentPosition += fDeltaTime * num2;
				if (this.m_fElevatorCurrentPosition > num - this.m_fElevatorSlowDownDistance)
				{
					this.GotoState(ElevatorLogic.ElevatorState.Stop, false);
				}
				else if (this.m_bLoreleiIsInside)
				{
					int num3 = (int)((this.m_fElevatorCurrentPosition + this.config.distanceBetweenFloors * 0.5f) / this.config.distanceBetweenFloors);
					Elevator elevator3 = this.floorElevators[num3];
					if (elevator3 != null && FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != elevator3.GetRoom())
					{
						elevator3.TeleportLorelei();
						if (this.config.changeFloorUpTransition != null)
						{
							levelLogic.SetGameViewTransition(this.config.changeFloorUpTransition, FuzzyTransition.TransitionType.Generic, 0f);
						}
						if (this.config.changeFloorUpCameraShake != null)
						{
							levelLogic.TriggerCameraShake(CameraShakePreset.Layer.Gameplay, CameraShakePreset.Target.MainCamera, this.config.changeFloorUpCameraShake, 0f);
						}
					}
				}
			}
			else
			{
				float num4 = this.config.velocity * Mathf.Clamp01(this.m_fStateTime / Mathf.Max(this.config.accelerateDuration, Mathf.Epsilon));
				this.m_fElevatorCurrentPosition -= fDeltaTime * num4;
				if (this.m_fElevatorCurrentPosition < num + this.m_fElevatorSlowDownDistance)
				{
					this.GotoState(ElevatorLogic.ElevatorState.Stop, false);
				}
				else if (this.m_bLoreleiIsInside)
				{
					int num5 = (int)((this.m_fElevatorCurrentPosition + this.config.distanceBetweenFloors * 0.5f) / this.config.distanceBetweenFloors);
					Elevator elevator4 = this.floorElevators[num5];
					if (elevator4 != null && FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom != elevator4.GetRoom())
					{
						elevator4.TeleportLorelei();
						if (this.config.changeFloorDownTransition != null)
						{
							levelLogic.SetGameViewTransition(this.config.changeFloorDownTransition, FuzzyTransition.TransitionType.Generic, 0f);
						}
						if (this.config.changeFloorDownCameraShake != null)
						{
							levelLogic.TriggerCameraShake(CameraShakePreset.Layer.Gameplay, CameraShakePreset.Target.MainCamera, this.config.changeFloorDownCameraShake, 0f);
						}
					}
				}
			}
			break;
		}
		case ElevatorLogic.ElevatorState.Stop:
		{
			float num6 = (float)this.m_nRequestedFloorIndex * this.config.distanceBetweenFloors;
			if (this.m_fStateTime >= this.config.slowDownDuration)
			{
				this.m_nCurrentFloorIndex = this.m_nRequestedFloorIndex;
				this.m_fElevatorCurrentPosition = num6;
				this.GotoState(ElevatorLogic.ElevatorState.OpenDoors, false);
			}
			else if (this.m_nRequestedFloorIndex > this.m_nCurrentFloorIndex)
			{
				this.m_fElevatorCurrentPosition = num6 - this.m_hElevatorSlowDownTimeToDist.Evaluate(this.config.slowDownDuration - this.m_fStateTime);
			}
			else
			{
				this.m_fElevatorCurrentPosition = num6 + this.m_hElevatorSlowDownTimeToDist.Evaluate(this.config.slowDownDuration - this.m_fStateTime);
			}
			break;
		}
		case ElevatorLogic.ElevatorState.OpenDoors:
		{
			Elevator elevator5 = this.floorElevators[this.m_nCurrentFloorIndex];
			if (Elevator.IsReactEventsFinished())
			{
				this.GotoState(ElevatorLogic.ElevatorState.Idle, false);
			}
			break;
		}
		}
		for (int i = 0; i < this.floorElevators.Count; i++)
		{
			Elevator elevator6 = this.floorElevators[i];
			if (elevator6 != null)
			{
				elevator6.UpdatePosition(this.m_fElevatorCurrentPosition, this.config.distanceBetweenFloors);
			}
		}
		if (this.m_nState == ElevatorLogic.ElevatorState.Moving || this.m_nState == ElevatorLogic.ElevatorState.Stop)
		{
			this.m_bElevatorIsMoving = true;
			if (this.m_bLoreleiIsInside)
			{
				if (!this.m_hInsideElevatorMoveLoop.IsPlaying())
				{
					this.m_hInsideElevatorMoveLoop.PlayDedicated(0f, 0f);
				}
				int num7 = (int)((this.m_fElevatorCurrentPosition + this.config.distanceBetweenFloors * 0.5f) / this.config.distanceBetweenFloors);
				Elevator elevator7 = this.floorElevators[num7];
				if (elevator7 != null && elevator7.cart != null)
				{
					this.m_hInsideElevatorMoveLoop.SetPosition(new Vector3?(elevator7.cart.transform.position), 1f);
					return;
				}
			}
			else
			{
				if (!this.m_hCallOnElevatorMoveLoop.IsPlaying())
				{
					this.m_hCallOnElevatorMoveLoop.PlayDedicated(0f, 0f);
				}
				Elevator elevator8;
				if (this.m_hElevatorLookup.TryGetValue(FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom, out elevator8) && elevator8.cart != null)
				{
					this.m_hCallOnElevatorMoveLoop.SetPosition(new Vector3?(elevator8.cart.transform.position), 1f);
					return;
				}
			}
		}
		else if (this.m_bElevatorIsMoving)
		{
			this.m_bElevatorIsMoving = false;
			this.m_hInsideElevatorMoveLoop.Stop(false, 0f, false);
			this.m_hCallOnElevatorMoveLoop.Stop(false, 0f, false);
		}
	}

	// Token: 0x04000D28 RID: 3368
	[InlineEditableScriptableObject]
	public ElevatorConfig config;

	// Token: 0x04000D29 RID: 3369
	[Space(10f)]
	public List<Elevator> floorElevators = new List<Elevator>();

	// Token: 0x04000D2A RID: 3370
	private int m_nCurrentFloorIndex;

	// Token: 0x04000D2B RID: 3371
	private int m_nRequestedFloorIndex;

	// Token: 0x04000D2C RID: 3372
	private float m_fStateTime;

	// Token: 0x04000D2D RID: 3373
	private ElevatorLogic.ElevatorState m_nState = ElevatorLogic.ElevatorState.Idle;

	// Token: 0x04000D2E RID: 3374
	private bool m_bLoreleiIsInside;

	// Token: 0x04000D2F RID: 3375
	private bool m_bElevatorIsMoving;

	// Token: 0x04000D30 RID: 3376
	private float m_fElevatorCurrentPosition;

	// Token: 0x04000D31 RID: 3377
	private SGScriptAudio m_hInsideElevatorMoveLoop = new SGScriptAudio();

	// Token: 0x04000D32 RID: 3378
	private SGScriptAudio m_hCallOnElevatorMoveLoop = new SGScriptAudio();

	// Token: 0x04000D33 RID: 3379
	private float m_fElevatorSlowDownDistance;

	// Token: 0x04000D34 RID: 3380
	private AnimationCurve m_hElevatorSlowDownDistToTime;

	// Token: 0x04000D35 RID: 3381
	private AnimationCurve m_hElevatorSlowDownTimeToDist;

	// Token: 0x04000D36 RID: 3382
	private Dictionary<RoomParent, Elevator> m_hElevatorLookup = new Dictionary<RoomParent, Elevator>();

	// Token: 0x02000320 RID: 800
	private enum ElevatorState
	{
		// Token: 0x04002595 RID: 9621
		CloseDoors,
		// Token: 0x04002596 RID: 9622
		Start,
		// Token: 0x04002597 RID: 9623
		Moving,
		// Token: 0x04002598 RID: 9624
		Stop,
		// Token: 0x04002599 RID: 9625
		OpenDoors,
		// Token: 0x0400259A RID: 9626
		Idle
	}

	// Token: 0x02000321 RID: 801
	public class ELEVATORLOGICSTATE : SaveHandler.OBJECTSTATE
	{
		// Token: 0x06001D7A RID: 7546 RVA: 0x000EC0B7 File Offset: 0x000EA2B7
		protected override void Serialize_Internal(BinaryReader hBinaryReader, SaveGameObjectLookup hObjectLookup, int nDataVersion)
		{
			this.nCurrentFloorIndex = hBinaryReader.ReadInt32();
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x000EC0C5 File Offset: 0x000EA2C5
		protected override void Serialize_Internal(BinaryWriter hBinaryWriter, SaveGameObjectLookup hObjectLookup)
		{
			hBinaryWriter.Write(this.nCurrentFloorIndex);
		}

		// Token: 0x0400259B RID: 9627
		public int nCurrentFloorIndex;
	}
}
