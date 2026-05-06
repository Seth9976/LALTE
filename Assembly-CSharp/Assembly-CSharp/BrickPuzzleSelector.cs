using System;
using System.Collections.Generic;
using UnityEngine;

// Token: 0x0200015B RID: 347
public class BrickPuzzleSelector : MonoBehaviour
{
	// Token: 0x0600111B RID: 4379 RVA: 0x0008BE98 File Offset: 0x0008A098
	public void Init(BrickViewInScenePuzzle hScript)
	{
		this.m_hTransform = base.transform;
		this.m_hPuzzleScript = hScript;
		if (this.arrowHidePreset != null && this.arrowShowPreset != null)
		{
			if (this.arrowUp != null)
			{
				this.m_hSelectorArrows.Add(new BrickPuzzleSelector.SelectorArrow
				{
					hGameObject = this.arrowUp,
					hRenderer = this.arrowUp.GetComponent<Renderer>()
				});
			}
			if (this.arrowDown != null)
			{
				this.m_hSelectorArrows.Add(new BrickPuzzleSelector.SelectorArrow
				{
					hGameObject = this.arrowDown,
					hRenderer = this.arrowDown.GetComponent<Renderer>()
				});
			}
			if (this.arrowLeft != null)
			{
				this.m_hSelectorArrows.Add(new BrickPuzzleSelector.SelectorArrow
				{
					hGameObject = this.arrowLeft,
					hRenderer = this.arrowLeft.GetComponent<Renderer>()
				});
			}
			if (this.arrowRight != null)
			{
				this.m_hSelectorArrows.Add(new BrickPuzzleSelector.SelectorArrow
				{
					hGameObject = this.arrowRight,
					hRenderer = this.arrowRight.GetComponent<Renderer>()
				});
			}
		}
		base.gameObject.SetActive(false);
		this.m_hPuzzleScript.ApplyGridPosToTransform(this.gridIndex, this.m_hTransform);
		this.m_vSelectorGridPos = this.m_hTransform.localPosition;
	}

	// Token: 0x0600111C RID: 4380 RVA: 0x0008BFFA File Offset: 0x0008A1FA
	public void OnReset()
	{
		base.gameObject.SetActive(false);
		this.m_bIsSelectorVisible = false;
		this.m_nLastSelectorDirection = -1;
	}

	// Token: 0x0600111D RID: 4381 RVA: 0x0008C018 File Offset: 0x0008A218
	public void OnUpdate(float fDeltaTime)
	{
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(true);
			this.m_bIsSelectorVisible = false;
			for (int i = 0; i < this.m_hSelectorArrows.Count; i++)
			{
				this.m_hPuzzleScript.GetReactHandler().RequestEvents(this.m_hSelectorArrows[i].hGameObject, this.arrowHidePreset, this.arrowHidePreset.GetTotalDuration(), false, false, true, false);
			}
			this.m_hPuzzleScript.GetReactHandler().UpdateEvents(0f);
		}
		int selectedGridIndex = this.m_hPuzzleScript.GetSelectedGridIndex();
		BrickViewInScenePuzzle.STATE currentState = this.m_hPuzzleScript.GetCurrentState();
		this.m_hPuzzleScript.GetVisualBrickRelativePos(this.gridIndex, ref this.m_vSelectorOffset);
		this.m_vSelectorOffset.y = this.m_vSelectorOffset.y + this.m_hPuzzleScript.selectorDepthOffset;
		this.m_hTransform.localPosition = this.m_vSelectorGridPos + this.m_vSelectorOffset;
		bool flag = true;
		for (int j = 0; j < this.m_hSelectorArrows.Count; j++)
		{
			if (!this.m_hPuzzleScript.GetReactHandler().IsEventsFinished(this.m_hSelectorArrows[j].hGameObject))
			{
				flag = false;
			}
		}
		if (flag)
		{
			BrickViewInScenePuzzle.LOOKDIR currentDirection = this.m_hPuzzleScript.GetCurrentDirection();
			if (this.m_bIsSelectorVisible && this.m_nLastSelectorDirection != (int)currentDirection)
			{
				this.m_bIsSelectorVisible = false;
				for (int k = 0; k < this.m_hSelectorArrows.Count; k++)
				{
					this.m_hPuzzleScript.GetReactHandler().RequestEvents(this.m_hSelectorArrows[k].hGameObject, this.arrowHidePreset, 0f, false, false, false, false);
				}
				return;
			}
			if (this.m_bIsSelectorVisible != (this.gridIndex == selectedGridIndex && currentState == BrickViewInScenePuzzle.STATE.Idle))
			{
				if (this.m_bIsSelectorVisible)
				{
					this.m_bIsSelectorVisible = false;
					if (currentState == BrickViewInScenePuzzle.STATE.Move)
					{
						for (int l = 0; l < this.m_hSelectorArrows.Count; l++)
						{
							this.m_hPuzzleScript.GetReactHandler().RequestEvents(this.m_hSelectorArrows[l].hGameObject, this.arrowMovePreset, 0f, false, false, false, false);
						}
						return;
					}
					for (int m = 0; m < this.m_hSelectorArrows.Count; m++)
					{
						this.m_hPuzzleScript.GetReactHandler().RequestEvents(this.m_hSelectorArrows[m].hGameObject, this.arrowHidePreset, 0f, false, false, false, false);
					}
					return;
				}
				else
				{
					this.m_bIsSelectorVisible = true;
					this.m_nLastSelectorDirection = (int)currentDirection;
					for (int n = 0; n < this.m_hSelectorArrows.Count; n++)
					{
						this.m_hSelectorArrows[n].hRenderer.enabled = n == this.m_nLastSelectorDirection && this.m_hPuzzleScript.IsBrickMovePossible();
						this.m_hPuzzleScript.GetReactHandler().RequestEvents(this.m_hSelectorArrows[n].hGameObject, this.arrowShowPreset, 0f, false, false, false, false);
					}
				}
			}
		}
	}

	// Token: 0x040013CE RID: 5070
	[HideInInspector]
	public int gridIndex;

	// Token: 0x040013CF RID: 5071
	[Space(10f)]
	public GameObject arrowUp;

	// Token: 0x040013D0 RID: 5072
	public GameObject arrowDown;

	// Token: 0x040013D1 RID: 5073
	public GameObject arrowLeft;

	// Token: 0x040013D2 RID: 5074
	public GameObject arrowRight;

	// Token: 0x040013D3 RID: 5075
	[Space(10f)]
	public ReactPreset arrowShowPreset;

	// Token: 0x040013D4 RID: 5076
	public ReactPreset arrowHidePreset;

	// Token: 0x040013D5 RID: 5077
	public ReactPreset arrowMovePreset;

	// Token: 0x040013D6 RID: 5078
	private Transform m_hTransform;

	// Token: 0x040013D7 RID: 5079
	private bool m_bIsSelectorVisible;

	// Token: 0x040013D8 RID: 5080
	private int m_nLastSelectorDirection = -1;

	// Token: 0x040013D9 RID: 5081
	private Vector3 m_vSelectorOffset = Vector3.zero;

	// Token: 0x040013DA RID: 5082
	private Vector3 m_vSelectorGridPos = Vector3.zero;

	// Token: 0x040013DB RID: 5083
	private List<BrickPuzzleSelector.SelectorArrow> m_hSelectorArrows = new List<BrickPuzzleSelector.SelectorArrow>(4);

	// Token: 0x040013DC RID: 5084
	private BrickViewInScenePuzzle m_hPuzzleScript;

	// Token: 0x020003ED RID: 1005
	private class SelectorArrow
	{
		// Token: 0x040028DB RID: 10459
		public Renderer hRenderer;

		// Token: 0x040028DC RID: 10460
		public GameObject hGameObject;
	}
}
