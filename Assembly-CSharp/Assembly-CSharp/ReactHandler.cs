using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

// Token: 0x02000175 RID: 373
public class ReactHandler
{
	// Token: 0x060012A0 RID: 4768 RVA: 0x0009ED19 File Offset: 0x0009CF19
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public void PlayStation_SetPlayOnController(bool bValue)
	{
	}

	// Token: 0x060012A1 RID: 4769 RVA: 0x0009ED1B File Offset: 0x0009CF1B
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public void PlayStation_BeginControllerAudio()
	{
	}

	// Token: 0x060012A2 RID: 4770 RVA: 0x0009ED1D File Offset: 0x0009CF1D
	[Conditional("UNITY_PS4")]
	[Conditional("UNITY_PS5")]
	[Conditional("UNITY_EDITOR")]
	public void PlayStation_EndControllerAudio()
	{
	}

	// Token: 0x060012A3 RID: 4771 RVA: 0x0009ED20 File Offset: 0x0009CF20
	public void Init(bool bAutoApplyRenderParams)
	{
		FuzzyLogic levelLogic = SGFW.GameLogic.LevelLogic;
		if (bAutoApplyRenderParams)
		{
			FuzzyLogic fuzzyLogic = levelLogic;
			fuzzyLogic.OnApplyRenderParamsCallback = (FuzzyLogic.ApplyRenderParamsCallback)Delegate.Remove(fuzzyLogic.OnApplyRenderParamsCallback, new FuzzyLogic.ApplyRenderParamsCallback(this.ApplyRenderParams));
			FuzzyLogic fuzzyLogic2 = levelLogic;
			fuzzyLogic2.OnApplyRenderParamsCallback = (FuzzyLogic.ApplyRenderParamsCallback)Delegate.Combine(fuzzyLogic2.OnApplyRenderParamsCallback, new FuzzyLogic.ApplyRenderParamsCallback(this.ApplyRenderParams));
		}
	}

	// Token: 0x060012A4 RID: 4772 RVA: 0x0009ED80 File Offset: 0x0009CF80
	public void ClearAll()
	{
		this.m_fTimeSinceReactsFinished = float.MaxValue;
		for (int i = 0; i < this.m_hActiveReactObjects.Count; i++)
		{
			ReactHandler.ReactObject reactObject = this.m_hActiveReactObjects[i];
			if (reactObject.hTargetAppliedValues != null)
			{
				global::UnityEngine.Object.DestroyImmediate(reactObject.hTargetAppliedValues);
				reactObject.hTargetAppliedValues = null;
			}
			reactObject.ResetToInitial(true);
			ReactHandler.l_hReactObjectPool.Remove(reactObject);
		}
		this.m_hActiveReactObjects.Clear();
	}

	// Token: 0x060012A5 RID: 4773 RVA: 0x0009EDF8 File Offset: 0x0009CFF8
	public void ClearEvents(GameObject hGameObject)
	{
		int i = 0;
		while (i < this.m_hActiveReactObjects.Count)
		{
			ReactHandler.ReactObject reactObject = this.m_hActiveReactObjects[i];
			if (!(reactObject.hTargetObject != hGameObject))
			{
				for (int j = 0; j < reactObject.hQueue.Count; j++)
				{
					ReactHandler.l_hReactEventPool.Remove(reactObject.hQueue[j]);
				}
				reactObject.hQueue.Clear();
				if (reactObject.hTargetAppliedValues != null)
				{
					global::UnityEngine.Object.DestroyImmediate(reactObject.hTargetAppliedValues);
					reactObject.hTargetAppliedValues = null;
					return;
				}
				break;
			}
			else
			{
				i++;
			}
		}
	}

	// Token: 0x060012A6 RID: 4774 RVA: 0x0009EE94 File Offset: 0x0009D094
	public void RestoreObjectState(GameObject hGameObject, ReactAppliedValues.REACTOBJECTSTATE hReactObjectState)
	{
		ReactHandler.ReactObject reactObject = null;
		for (int i = 0; i < this.m_hActiveReactObjects.Count; i++)
		{
			if (this.m_hActiveReactObjects[i].hTargetObject == hGameObject)
			{
				reactObject = this.m_hActiveReactObjects[i];
				break;
			}
		}
		if (reactObject == null)
		{
			reactObject = ReactHandler.l_hReactObjectPool.AddInstance();
			reactObject.hTargetObject = hGameObject;
			reactObject.hTargetTransform = hGameObject.transform;
			reactObject.hTargetRoom = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(reactObject.hTargetTransform);
			reactObject.vInitialScale = reactObject.hTargetTransform.localScale;
			reactObject.vInitialPosition = reactObject.hTargetTransform.localPosition;
			reactObject.qInitialRotation = reactObject.hTargetTransform.localRotation;
			reactObject.hMaterialModifier.AddRenderers(hGameObject.GetComponentsInChildren<Renderer>(true));
			this.m_hActiveReactObjects.Add(reactObject);
		}
		reactObject.hTargetAppliedValues = hGameObject.GetOrAddComponent<ReactAppliedValues>();
		reactObject.hTargetAppliedValues.CopyFrom(hReactObjectState);
		reactObject.ResetToInitial(false);
	}

	// Token: 0x060012A7 RID: 4775 RVA: 0x0009EF88 File Offset: 0x0009D188
	public void SnapEventsToTransform(Transform hTransform, ReactPreset hPreset)
	{
		for (int i = 0; i < hPreset.hReactEvents.Count; i++)
		{
			hPreset.hReactEvents[i].hReact.SnapToExternalTransform(hTransform);
		}
	}

	// Token: 0x060012A8 RID: 4776 RVA: 0x0009EFC4 File Offset: 0x0009D1C4
	public void RequestEvents(GameObject hGameObject, ReactPreset hPreset, float fTimeOffset, bool bLoop, bool bAutoConsume, bool bSilent = false, bool bNonBlocking = false)
	{
		if (hGameObject == null || hPreset == null)
		{
			return;
		}
		this.m_fTimeSinceReactsFinished = 0f;
		ReactHandler.ReactObject reactObject = null;
		for (int i = 0; i < this.m_hActiveReactObjects.Count; i++)
		{
			if (this.m_hActiveReactObjects[i].hTargetObject == hGameObject)
			{
				reactObject = this.m_hActiveReactObjects[i];
				break;
			}
		}
		if (reactObject == null)
		{
			reactObject = ReactHandler.l_hReactObjectPool.AddInstance();
			reactObject.hTargetObject = hGameObject;
			reactObject.hTargetTransform = hGameObject.transform;
			reactObject.hTargetRoom = SGFW.GameUtils.GameObjectHelpers.GetComponentInParent<RoomParent>(reactObject.hTargetTransform);
			reactObject.hUIElement = reactObject.hTargetObject.GetComponent<UIElement>();
			reactObject.vInitialScale = reactObject.hTargetTransform.localScale;
			reactObject.vInitialPosition = reactObject.hTargetTransform.localPosition;
			reactObject.qInitialRotation = reactObject.hTargetTransform.localRotation;
			if (reactObject.hUIElement != null)
			{
				reactObject.vUIAdditiveScale = Vector3.one;
				reactObject.vUIAdditivePosition = Vector3.zero;
				reactObject.vUIAdditiveRotation = Vector3.zero;
			}
			else
			{
				reactObject.hMaterialModifier.AddRenderers(hGameObject.GetComponentsInChildren<Renderer>(true));
				reactObject.hTargetAppliedValues = hGameObject.GetComponent<ReactAppliedValues>();
				if (reactObject.hTargetAppliedValues == null)
				{
					reactObject.hTargetAppliedValues = hGameObject.AddComponent<ReactAppliedValues>();
					reactObject.hTargetAppliedValues.vInitialLocalPos = reactObject.hTargetTransform.localPosition;
					reactObject.hTargetAppliedValues.qInitialLocalRot = reactObject.hTargetTransform.localRotation;
					reactObject.hTargetAppliedValues.vAppliedScale = reactObject.vInitialScale;
					reactObject.hTargetAppliedValues.vAppliedPos = reactObject.vInitialPosition;
					reactObject.hTargetAppliedValues.qAppliedRot = reactObject.qInitialRotation;
				}
				else
				{
					reactObject.ResetToInitial(false);
				}
			}
			this.m_hActiveReactObjects.Add(reactObject);
		}
		for (int j = 0; j < hPreset.hReactEvents.Count; j++)
		{
			ReactPreset.ReactEvent reactEvent = hPreset.hReactEvents[j];
			reactObject.hQueue.Add(ReactHandler.ReactEvent.Create(hGameObject, reactEvent.hReact, fTimeOffset, bLoop, bAutoConsume, bNonBlocking));
			if (!bSilent && reactEvent.hSound.CanPlay())
			{
				reactEvent.hSound.PlayOnce(SGGameAudio.CHANNEL.ID.Unaffected, null, reactEvent.hReact.delay, 1f, null, 0f, 0f);
			}
		}
	}

	// Token: 0x060012A9 RID: 4777 RVA: 0x0009F20B File Offset: 0x0009D40B
	public float GetTimeSinceReactsFinished()
	{
		return this.m_fTimeSinceReactsFinished;
	}

	// Token: 0x060012AA RID: 4778 RVA: 0x0009F214 File Offset: 0x0009D414
	public bool IsEventsFinished(GameObject hGameObject)
	{
		for (int i = 0; i < this.m_hActiveReactObjects.Count; i++)
		{
			ReactHandler.ReactObject reactObject = this.m_hActiveReactObjects[i];
			if (!(reactObject.hTargetObject != hGameObject))
			{
				for (int j = reactObject.hQueue.Count - 1; j >= 0; j--)
				{
					ReactHandler.ReactEvent reactEvent = reactObject.hQueue[j];
					if (!reactEvent.hReact.IsFinished() && !reactEvent.bLoop)
					{
						return false;
					}
				}
			}
		}
		return true;
	}

	// Token: 0x060012AB RID: 4779 RVA: 0x0009F290 File Offset: 0x0009D490
	public bool UpdateEvents(float fDeltaTime)
	{
		bool flag = true;
		for (int i = 0; i < this.m_hActiveReactObjects.Count; i++)
		{
			ReactHandler.ReactObject reactObject = this.m_hActiveReactObjects[i];
			reactObject.ResetToInitial(false);
			for (int j = reactObject.hQueue.Count - 1; j >= 0; j--)
			{
				ReactHandler.ReactEvent reactEvent = reactObject.hQueue[j];
				reactEvent.hReact.ApplyIncrement(fDeltaTime, reactEvent.bLoop);
				if (reactObject.hUIElement != null)
				{
					reactEvent.hReact.ApplyAdditive(ref reactObject.vUIAdditivePosition, ref reactObject.vUIAdditiveRotation, ref reactObject.vUIAdditiveScale);
				}
				else
				{
					reactEvent.hReact.ApplyToTransform();
				}
				if (reactEvent.hReact.GetAdditiveMaterialValues(ref reactObject.hModifierData))
				{
					reactObject.bApplyAdditiveMaterialValues = true;
				}
				if (reactEvent.hReact.IsFinished() && (reactEvent.bConsume || reactObject.ResolveEvent(reactEvent)))
				{
					ReactHandler.l_hReactEventPool.Remove(reactEvent);
					reactObject.hQueue.RemoveAt(j);
				}
				else if (!reactEvent.hReact.IsFinished() && !reactEvent.bLoop && !reactEvent.bNonBlocking)
				{
					flag = false;
				}
			}
			if (reactObject.hUIElement != null)
			{
				reactObject.hUIElement.SetAnimationOffset(reactObject.vUIAdditivePosition);
				reactObject.hUIElement.SetRotation(Quaternion.Euler(reactObject.vUIAdditiveRotation));
				reactObject.hUIElement.SetScaler(reactObject.vUIAdditiveScale);
				if (reactObject.bApplyAdditiveMaterialValues)
				{
					reactObject.bApplyAdditiveMaterialValues = false;
					reactObject.hUIElement.SetAdditiveAmbience(reactObject.hModifierData.fAdditiveAmbience);
					reactObject.hUIElement.SetAdditiveAlpha(reactObject.hModifierData.fAdditiveAlphaScaler);
				}
			}
		}
		if (flag)
		{
			this.m_fTimeSinceReactsFinished += fDeltaTime;
		}
		else
		{
			this.m_fTimeSinceReactsFinished = 0f;
		}
		return flag;
	}

	// Token: 0x060012AC RID: 4780 RVA: 0x0009F468 File Offset: 0x0009D668
	public void ApplyRenderParams(List<Transform> hActiveObjectTransforms, List<RoomParent> hVisibleRoomParents)
	{
		List<long> list;
		using (new SGScopedTempList<long>(out list))
		{
			for (int i = 0; i < this.m_hActiveReactObjects.Count; i++)
			{
				ReactHandler.ReactObject reactObject = this.m_hActiveReactObjects[i];
				if (reactObject.bApplyAdditiveMaterialValues && hVisibleRoomParents.Contains(reactObject.hTargetRoom))
				{
					bool flag = hActiveObjectTransforms.Contains(reactObject.hTargetTransform);
					reactObject.hMaterialModifier.Apply(flag, ref reactObject.hModifierData, ref list);
				}
			}
		}
	}

	// Token: 0x04001673 RID: 5747
	protected static SGPooledList<ReactHandler.ReactEvent> l_hReactEventPool = new SGPooledList<ReactHandler.ReactEvent>(new SGObjectPool<ReactHandler.ReactEvent>(64, new SGObjectPool<ReactHandler.ReactEvent>.ResetFunction(ReactHandler.ReactEvent.ReturnToPool)));

	// Token: 0x04001674 RID: 5748
	protected static SGPooledList<ReactHandler.ReactObject> l_hReactObjectPool = new SGPooledList<ReactHandler.ReactObject>(new SGObjectPool<ReactHandler.ReactObject>(32, new SGObjectPool<ReactHandler.ReactObject>.ResetFunction(ReactHandler.ReactObject.ReturnToPool)));

	// Token: 0x04001675 RID: 5749
	protected float m_fTimeSinceReactsFinished = float.MaxValue;

	// Token: 0x04001676 RID: 5750
	protected List<ReactHandler.ReactObject> m_hActiveReactObjects = new List<ReactHandler.ReactObject>();

	// Token: 0x02000418 RID: 1048
	protected class ReactEvent
	{
		// Token: 0x06001F32 RID: 7986 RVA: 0x000F2B01 File Offset: 0x000F0D01
		public static void ReturnToPool(ReactHandler.ReactEvent hEvent)
		{
			hEvent.hReact.OnReturnToPool();
			hEvent.bLoop = false;
			hEvent.bConsume = false;
			hEvent.bNonBlocking = false;
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x000F2B24 File Offset: 0x000F0D24
		public static ReactHandler.ReactEvent Create(GameObject hTarget, React hReactTemplate, float fTimeOffset, bool bLoop, bool bConsume, bool bNonBlocking)
		{
			ReactHandler.ReactEvent reactEvent = ReactHandler.l_hReactEventPool.AddInstance();
			reactEvent.hReact.Init(hTarget.transform, hReactTemplate);
			if (fTimeOffset > 0f)
			{
				reactEvent.hReact.ApplyIncrement(fTimeOffset, false);
			}
			reactEvent.bLoop = bLoop;
			reactEvent.bConsume = bConsume;
			reactEvent.bNonBlocking = bNonBlocking;
			return reactEvent;
		}

		// Token: 0x040029FD RID: 10749
		public React hReact = new React();

		// Token: 0x040029FE RID: 10750
		public bool bLoop;

		// Token: 0x040029FF RID: 10751
		public bool bConsume;

		// Token: 0x04002A00 RID: 10752
		public bool bNonBlocking;
	}

	// Token: 0x02000419 RID: 1049
	protected class ReactObject
	{
		// Token: 0x06001F35 RID: 7989 RVA: 0x000F2B90 File Offset: 0x000F0D90
		public static void ReturnToPool(ReactHandler.ReactObject hObject)
		{
			hObject.hTargetRoom = null;
			hObject.hTargetObject = null;
			hObject.hTargetTransform = null;
			hObject.hTargetAppliedValues = null;
			hObject.hUIElement = null;
			for (int i = 0; i < hObject.hQueue.Count; i++)
			{
				ReactHandler.l_hReactEventPool.Remove(hObject.hQueue[i]);
			}
			hObject.hQueue.Clear();
			hObject.hModifierData.fAdditiveAmbience = 0f;
			hObject.hModifierData.fAdditiveAlphaScaler = 0f;
			hObject.hModifierData.fAdditiveColorTarget = 0f;
			hObject.hModifierData.nApplyMask = ReactMaterialModifier.Feature.None;
			hObject.bApplyAdditiveMaterialValues = false;
			hObject.hMaterialModifier.Clear();
		}

		// Token: 0x06001F36 RID: 7990 RVA: 0x000F2C48 File Offset: 0x000F0E48
		public void ResetToInitial(bool bClearMaterialModifier = false)
		{
			if (this.hUIElement != null)
			{
				this.vUIAdditiveScale = Vector3.one;
				this.vUIAdditivePosition = Vector3.zero;
				this.vUIAdditiveRotation = Vector3.zero;
				this.hUIElement.SetAnimationOffset(Vector2.zero);
				this.hUIElement.SetScalerUniform(1f);
				this.hUIElement.SetRotation(Quaternion.identity);
				if (bClearMaterialModifier)
				{
					this.hUIElement.SetAdditiveAlpha(0f);
					this.hUIElement.SetAdditiveAmbience(0f);
				}
			}
			else
			{
				this.hTargetObject.transform.localScale = this.vInitialScale;
				this.hTargetObject.transform.localPosition = this.vInitialPosition;
				this.hTargetObject.transform.localRotation = this.qInitialRotation;
			}
			this.hModifierData.fAdditiveAmbience = 0f;
			this.hModifierData.fAdditiveAlphaScaler = 0f;
			this.hModifierData.fAdditiveColorTarget = 0f;
			this.hModifierData.nApplyMask = ReactMaterialModifier.Feature.None;
			this.bApplyAdditiveMaterialValues = false;
			if (bClearMaterialModifier)
			{
				this.hMaterialModifier.Clear();
			}
			if (this.hTargetAppliedValues != null)
			{
				this.hTargetObject.transform.localScale = this.hTargetAppliedValues.vAppliedScale;
				this.hTargetObject.transform.localPosition = this.hTargetAppliedValues.vAppliedPos;
				this.hTargetObject.transform.localRotation = this.hTargetAppliedValues.qAppliedRot;
				this.hModifierData.fAdditiveAmbience = this.hTargetAppliedValues.fTotalAmbience;
				this.hModifierData.fAdditiveAlphaScaler = this.hTargetAppliedValues.fTotalAlphaScaler;
				this.hModifierData.fAdditiveColorTarget = this.hTargetAppliedValues.fTotalColorTarget;
				if (this.hModifierData.fAdditiveAmbience != 0f)
				{
					this.hModifierData.nApplyMask = this.hModifierData.nApplyMask | ReactMaterialModifier.Feature.Ambience;
				}
				if (this.hModifierData.fAdditiveAlphaScaler != 0f)
				{
					this.hModifierData.nApplyMask = this.hModifierData.nApplyMask | ReactMaterialModifier.Feature.AlphaScaler;
				}
				if (this.hModifierData.fAdditiveColorTarget != 0f)
				{
					this.hModifierData.nApplyMask = this.hModifierData.nApplyMask | ReactMaterialModifier.Feature.ColorTarget;
				}
				this.bApplyAdditiveMaterialValues = this.hModifierData.nApplyMask > ReactMaterialModifier.Feature.None;
			}
		}

		// Token: 0x06001F37 RID: 7991 RVA: 0x000F2E8C File Offset: 0x000F108C
		public bool ResolveEvent(ReactHandler.ReactEvent hReactEvent)
		{
			if (this.hTargetAppliedValues != null && hReactEvent.hReact.IsFinished() && !hReactEvent.bLoop)
			{
				hReactEvent.hReact.ApplyAdditive(ref this.hTargetAppliedValues.vAppliedPos, ref this.hTargetAppliedValues.qAppliedRot, ref this.hTargetAppliedValues.vAppliedScale);
				if (this.bApplyAdditiveMaterialValues)
				{
					hReactEvent.hReact.GetAdditiveMaterialValues(ref this.hTargetAppliedValues.fTotalAmbience, ref this.hTargetAppliedValues.fTotalAlphaScaler, ref this.hTargetAppliedValues.fTotalColorTarget);
				}
				return true;
			}
			return false;
		}

		// Token: 0x04002A01 RID: 10753
		public RoomParent hTargetRoom;

		// Token: 0x04002A02 RID: 10754
		public GameObject hTargetObject;

		// Token: 0x04002A03 RID: 10755
		public Transform hTargetTransform;

		// Token: 0x04002A04 RID: 10756
		public ReactAppliedValues hTargetAppliedValues;

		// Token: 0x04002A05 RID: 10757
		public UIElement hUIElement;

		// Token: 0x04002A06 RID: 10758
		public Vector3 vUIAdditiveScale = Vector3.one;

		// Token: 0x04002A07 RID: 10759
		public Vector3 vUIAdditivePosition = Vector3.zero;

		// Token: 0x04002A08 RID: 10760
		public Vector3 vUIAdditiveRotation = Vector3.zero;

		// Token: 0x04002A09 RID: 10761
		public Vector3 vInitialScale = Vector3.one;

		// Token: 0x04002A0A RID: 10762
		public Vector3 vInitialPosition = Vector3.zero;

		// Token: 0x04002A0B RID: 10763
		public Quaternion qInitialRotation = Quaternion.identity;

		// Token: 0x04002A0C RID: 10764
		public List<ReactHandler.ReactEvent> hQueue = new List<ReactHandler.ReactEvent>(8);

		// Token: 0x04002A0D RID: 10765
		public bool bApplyAdditiveMaterialValues;

		// Token: 0x04002A0E RID: 10766
		public ReactMaterialModifier.ReactModifierData hModifierData;

		// Token: 0x04002A0F RID: 10767
		public ReactMaterialModifier hMaterialModifier = new ReactMaterialModifier();
	}
}
