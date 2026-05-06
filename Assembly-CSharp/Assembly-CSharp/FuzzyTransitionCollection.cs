using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x02000083 RID: 131
public class FuzzyTransitionCollection
{
	// Token: 0x06000612 RID: 1554 RVA: 0x000283DC File Offset: 0x000265DC
	private FuzzyTransition InstanciateNew()
	{
		FuzzyTransition fuzzyTransition = new FuzzyTransition(this.m_nTarget);
		fuzzyTransition.OnBegin = (Action<TransitionSettings.RunningInstance>)Delegate.Combine(fuzzyTransition.OnBegin, new Action<TransitionSettings.RunningInstance>(this.m_hFuzzyLogic.OnTransitionBegin));
		fuzzyTransition.OnDelayedTrigger = (Action<TransitionSettings.RunningInstance>)Delegate.Combine(fuzzyTransition.OnDelayedTrigger, new Action<TransitionSettings.RunningInstance>(this.m_hFuzzyLogic.OnTransitionDelayedTrigger));
		fuzzyTransition.OnFinished = (Action<TransitionSettings.RunningInstance>)Delegate.Combine(fuzzyTransition.OnFinished, new Action<TransitionSettings.RunningInstance>(this.m_hFuzzyLogic.OnTransitionFinished));
		return fuzzyTransition;
	}

	// Token: 0x06000613 RID: 1555 RVA: 0x0002846C File Offset: 0x0002666C
	public FuzzyTransitionCollection(FuzzyTransition.Target nTarget, FuzzyLogic hFuzzyLogic)
	{
		this.m_nTarget = nTarget;
		this.m_hFuzzyLogic = hFuzzyLogic;
		int i = 0;
		int capacity = this.m_hRunningTransitions.Capacity;
		while (i < capacity)
		{
			this.m_hRunningTransitions.Add(this.InstanciateNew());
			i++;
		}
	}

	// Token: 0x06000614 RID: 1556 RVA: 0x000284C4 File Offset: 0x000266C4
	public bool HasFirstFrameRunningTransition(FuzzyTransition.TransitionType nTransitionType)
	{
		int i = 0;
		int count = this.m_hRunningTransitions.Count;
		while (i < count)
		{
			FuzzyTransition fuzzyTransition = this.m_hRunningTransitions[i];
			if (fuzzyTransition.m_nTransitionType == nTransitionType && fuzzyTransition.IsTransitionRunning())
			{
				return fuzzyTransition.GetTransitionTime() == 0f;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06000615 RID: 1557 RVA: 0x00028518 File Offset: 0x00026718
	public bool HasRunningTransition(FuzzyTransition.TransitionType nTransitionType)
	{
		int i = 0;
		int count = this.m_hRunningTransitions.Count;
		while (i < count)
		{
			FuzzyTransition fuzzyTransition = this.m_hRunningTransitions[i];
			if (fuzzyTransition.m_nTransitionType == nTransitionType && fuzzyTransition.IsTransitionRunning())
			{
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06000616 RID: 1558 RVA: 0x00028560 File Offset: 0x00026760
	public bool HasRunningTransition()
	{
		int i = 0;
		int count = this.m_hRunningTransitions.Count;
		while (i < count)
		{
			if (this.m_hRunningTransitions[i].IsTransitionRunning())
			{
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x06000617 RID: 1559 RVA: 0x0002859C File Offset: 0x0002679C
	private void StopAllNonAdditive()
	{
		int i = 0;
		int count = this.m_hRunningTransitions.Count;
		while (i < count)
		{
			FuzzyTransition fuzzyTransition = this.m_hRunningTransitions[i];
			if (!fuzzyTransition.IsAdditive() && fuzzyTransition.IsTransitionRunning())
			{
				fuzzyTransition.Clear(false);
			}
			i++;
		}
	}

	// Token: 0x06000618 RID: 1560 RVA: 0x000285E8 File Offset: 0x000267E8
	public void StopAllTransitionsOfType(FuzzyTransition.TransitionType nTransitionType, bool bStopAudio = false)
	{
		int i = 0;
		int count = this.m_hRunningTransitions.Count;
		while (i < count)
		{
			FuzzyTransition fuzzyTransition = this.m_hRunningTransitions[i];
			if (fuzzyTransition.m_nTransitionType == nTransitionType && fuzzyTransition.IsTransitionRunning())
			{
				fuzzyTransition.Clear(bStopAudio);
			}
			i++;
		}
	}

	// Token: 0x06000619 RID: 1561 RVA: 0x00028634 File Offset: 0x00026834
	public bool StartTransition(TransitionSettings hTransitionSettings, FuzzyTransition.TransitionType nTransitionType, TransitionSettings.RunningInstance.RunFlags nRunFlags, float fTime)
	{
		if (hTransitionSettings == null || (!hTransitionSettings.isAdditiveTransition && nTransitionType != FuzzyTransition.TransitionType.Menu))
		{
			this.StopAllNonAdditive();
		}
		if (nTransitionType == FuzzyTransition.TransitionType.Menu)
		{
			this.StopAllTransitionsOfType(nTransitionType, false);
		}
		this.StopAllTransitionsOfType(FuzzyTransition.TransitionType.OnRoomEnter, false);
		int num = -1;
		for (int i = this.m_hRunningTransitions.Count - 1; i >= 0; i--)
		{
			if (!this.m_hRunningTransitions[i].IsTransitionRunning() && !this.m_hRunningTransitions[i].HasAudioPlaying())
			{
				num = i;
				break;
			}
		}
		if (num == -1)
		{
			num = this.m_hRunningTransitions.Count;
			this.m_hRunningTransitions.Add(this.InstanciateNew());
		}
		FuzzyTransition fuzzyTransition = this.m_hRunningTransitions[num];
		this.m_hRunningTransitions.RemoveAt(num);
		this.m_hRunningTransitions.Add(fuzzyTransition);
		if (this.m_nTarget == FuzzyTransition.Target.MiniView)
		{
			nRunFlags |= TransitionSettings.RunningInstance.RunFlags.TargetsMiniView;
		}
		fuzzyTransition.m_nTransitionType = nTransitionType;
		fuzzyTransition.Begin(hTransitionSettings, nRunFlags, fTime);
		if (hTransitionSettings != null)
		{
			TransitionSettings.SnapshotFilter snapshotFilter = TransitionSettings.SnapshotFilter.None;
			if (nTransitionType != FuzzyTransition.TransitionType.Menu)
			{
				if (hTransitionSettings.ModifiesBloom())
				{
					snapshotFilter |= TransitionSettings.SnapshotFilter.BloomOverride;
				}
				if (hTransitionSettings.ModifiesTransitionPlane())
				{
					snapshotFilter |= TransitionSettings.SnapshotFilter.TransitionPlane;
				}
			}
			if (snapshotFilter != TransitionSettings.SnapshotFilter.None)
			{
				int j = 0;
				int num2 = this.m_hRunningTransitions.Count - 1;
				while (j < num2)
				{
					FuzzyTransition fuzzyTransition2 = this.m_hRunningTransitions[j];
					fuzzyTransition2.SetSnapshotBlockingFilter(fuzzyTransition2.GetSnapshotBlockingFilter() | snapshotFilter);
					j++;
				}
			}
			if (nTransitionType == FuzzyTransition.TransitionType.Menu)
			{
				this.m_hRunningTransitions.RemoveAt(this.m_hRunningTransitions.Count - 1);
				this.m_hRunningTransitions.Insert(0, fuzzyTransition);
			}
		}
		return true;
	}

	// Token: 0x0600061A RID: 1562 RVA: 0x000287AC File Offset: 0x000269AC
	public void Clear()
	{
		int i = 0;
		int count = this.m_hRunningTransitions.Count;
		while (i < count)
		{
			this.m_hRunningTransitions[i].Clear(false);
			i++;
		}
	}

	// Token: 0x0600061B RID: 1563 RVA: 0x000287E4 File Offset: 0x000269E4
	public void Update(float fDeltaTime, bool bMenuTransitionsOnly)
	{
		if (bMenuTransitionsOnly)
		{
			int i = 0;
			int count = this.m_hRunningTransitions.Count;
			while (i < count)
			{
				FuzzyTransition fuzzyTransition = this.m_hRunningTransitions[i];
				if (fuzzyTransition.m_nTransitionType == FuzzyTransition.TransitionType.Menu)
				{
					fuzzyTransition.UpdateState(fDeltaTime);
				}
				i++;
			}
			return;
		}
		int j = 0;
		int count2 = this.m_hRunningTransitions.Count;
		while (j < count2)
		{
			this.m_hRunningTransitions[j].UpdateState(fDeltaTime);
			j++;
		}
	}

	// Token: 0x0600061C RID: 1564 RVA: 0x00028858 File Offset: 0x00026A58
	public FuzzyTransition GetTransition(int nIndex)
	{
		return this.m_hRunningTransitions[nIndex];
	}

	// Token: 0x0600061D RID: 1565 RVA: 0x00028866 File Offset: 0x00026A66
	public int GetNumTransitions()
	{
		return this.m_hRunningTransitions.Count;
	}

	// Token: 0x0600061E RID: 1566 RVA: 0x00028874 File Offset: 0x00026A74
	public void GetSnapshot(TransitionSettings.SnapshotFilter nFilter, ref TransitionSettings.Snapshot hSnapshot)
	{
		hSnapshot.Clear();
		bool flag = UIElement_MenuSystem.UseMenuSystemOverrides();
		bool flag2 = false;
		int i = 0;
		int count = this.m_hRunningTransitions.Count;
		while (i < count)
		{
			FuzzyTransition fuzzyTransition = this.m_hRunningTransitions[i];
			if (fuzzyTransition.IsTransitionRunning() && (!flag || fuzzyTransition.m_nTransitionType == FuzzyTransition.TransitionType.Menu))
			{
				if (flag2)
				{
					fuzzyTransition.GetSnapshot(nFilter, ref FuzzyTransitionCollection.l_hTempSnapshot);
					if (FuzzyTransitionCollection.l_hTempSnapshot.m_bloomOverride.m_bHasValues)
					{
						hSnapshot.m_bloomOverride = FuzzyTransitionCollection.l_hTempSnapshot.m_bloomOverride;
					}
					if (FuzzyTransitionCollection.l_hTempSnapshot.m_transitionPlane.m_bHasValues)
					{
						hSnapshot.m_transitionPlane = FuzzyTransitionCollection.l_hTempSnapshot.m_transitionPlane;
					}
					hSnapshot.m_renderSettingsOverride.m_nFrameRate = Mathf.Max(hSnapshot.m_renderSettingsOverride.m_nFrameRate, FuzzyTransitionCollection.l_hTempSnapshot.m_renderSettingsOverride.m_nFrameRate);
					hSnapshot.AddAdditiveValues(FuzzyTransitionCollection.l_hTempSnapshot);
				}
				else
				{
					flag2 = true;
					fuzzyTransition.GetSnapshot(nFilter, ref hSnapshot);
				}
			}
			i++;
		}
	}

	// Token: 0x0400074B RID: 1867
	private List<FuzzyTransition> m_hRunningTransitions = new List<FuzzyTransition>(8);

	// Token: 0x0400074C RID: 1868
	private FuzzyTransition.Target m_nTarget;

	// Token: 0x0400074D RID: 1869
	private FuzzyLogic m_hFuzzyLogic;

	// Token: 0x0400074E RID: 1870
	private static TransitionSettings.Snapshot l_hTempSnapshot = new TransitionSettings.Snapshot();
}
