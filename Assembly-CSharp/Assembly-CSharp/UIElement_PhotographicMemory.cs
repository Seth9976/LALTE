using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x0200019B RID: 411
public class UIElement_PhotographicMemory : UIElement
{
	// Token: 0x060014F9 RID: 5369 RVA: 0x000B14EE File Offset: 0x000AF6EE
	public ContemplateConfig GetConfig()
	{
		return this.contemplateConfig;
	}

	// Token: 0x060014FA RID: 5370 RVA: 0x000B14F8 File Offset: 0x000AF6F8
	public void SetContemplateLogic(ContemplateLogic hContemplateLogic)
	{
		this.m_hContemplateLogic = hContemplateLogic;
		int memoryTypeCount = hContemplateLogic.GetMemoryTypeCount();
		this.ReleaseMemoryContainerStrings();
		ContemplateConfig config = this.GetConfig();
		this.m_hMemoryContainer = new UIElement_PhotographicMemory.MemoryTypeContentContainer[memoryTypeCount];
		int i = 0;
		int num = this.m_hMemoryContainer.Length;
		while (i < num)
		{
			UIElement_PhotographicMemory.MemoryTypeContentContainer memoryTypeContentContainer = (this.m_hMemoryContainer[i] = new UIElement_PhotographicMemory.MemoryTypeContentContainer());
			ContemplateLogic.MemoryType memoryType;
			if (this.m_hContemplateLogic.GetMemoryType(i, out memoryType))
			{
				memoryTypeContentContainer.SetMemoryType(memoryType);
				memoryTypeContentContainer.CacheMemoryInfo(config);
			}
			i++;
		}
	}

	// Token: 0x060014FB RID: 5371 RVA: 0x000B1576 File Offset: 0x000AF776
	private static void EnsureMenuOptionListCount(List<UIElement_PhotographicMemory.MenuOption> hMenuOptions, int nCount)
	{
		while (hMenuOptions.Count > nCount)
		{
			hMenuOptions.PopAtIndex(hMenuOptions.Count - 1).ReleaseGlyphString();
		}
		while (hMenuOptions.Count < nCount)
		{
			hMenuOptions.Add(new UIElement_PhotographicMemory.MenuOption());
		}
	}

	// Token: 0x060014FC RID: 5372 RVA: 0x000B15AC File Offset: 0x000AF7AC
	private void EnsureCorrectViewableListSize()
	{
		ContemplateConfig config = this.GetConfig();
		UIElement_PhotographicMemory.EnsureMenuOptionListCount(this.m_hActiveMemoryOptions, config.memoriesMemoryCount);
		UIElement_PhotographicMemory.EnsureMenuOptionListCount(this.m_hPreActiveMemoryOptions, config.memoriesAdditionalFaded);
		UIElement_PhotographicMemory.EnsureMenuOptionListCount(this.m_hPostActiveMemoryOptions, config.memoriesAdditionalFaded);
	}

	// Token: 0x060014FD RID: 5373 RVA: 0x000B15F4 File Offset: 0x000AF7F4
	public void MenuLeft()
	{
		if (this.m_nMemoryTypeMenuIndex == -1)
		{
			return;
		}
		if (this.m_nCurrentSubMenu == UIElement_PhotographicMemory.SubMenu.MemoryType)
		{
			return;
		}
		this.m_nCurrentSubMenu = UIElement_PhotographicMemory.SubMenu.MemoryType;
		UIElement_PhotographicMemory.MemoryTypeContentContainer activeMemoryContainer = this.GetActiveMemoryContainer();
		PhotographicMemoryItem photographicMemoryItem;
		if (activeMemoryContainer != null && (this.GetConfig().removeNewMarkerMode & ContemplateConfig.RemoveNewMarkerMode.Deselect) != (ContemplateConfig.RemoveNewMarkerMode)0 && activeMemoryContainer.GetSelected(out photographicMemoryItem))
		{
			photographicMemoryItem.SetFlag(PhotographicMemoryItem.StateFlags.New, false);
		}
		if (FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
		{
			FuzzyGameState.LoreleiState.l_hLoreleiInstance.ResetInteractCustomInputRepeatTime();
		}
	}

	// Token: 0x060014FE RID: 5374 RVA: 0x000B1660 File Offset: 0x000AF860
	public void MenuRight()
	{
		if (this.m_nMemoryTypeMenuIndex == -1)
		{
			return;
		}
		if (this.m_nCurrentSubMenu == UIElement_PhotographicMemory.SubMenu.Memory)
		{
			return;
		}
		UIElement_PhotographicMemory.MemoryTypeContentContainer activeMemoryContainer = this.GetActiveMemoryContainer();
		if (activeMemoryContainer == null)
		{
			return;
		}
		bool flag = !activeMemoryContainer.HasRememberedItem();
		if (this.GetConfig().canSelectUnretrievedMemory)
		{
			flag = false;
		}
		if (flag)
		{
			return;
		}
		this.m_nCurrentSubMenu = UIElement_PhotographicMemory.SubMenu.Memory;
		if (FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
		{
			FuzzyGameState.LoreleiState.l_hLoreleiInstance.SetInteractCustomInputRepeatTime(0.4f, 0.1f);
		}
	}

	// Token: 0x060014FF RID: 5375 RVA: 0x000B16D4 File Offset: 0x000AF8D4
	public void OnShow(bool bClear)
	{
		this.m_fTime = 0f;
		this.m_fTimeSinceMemoryTypeChange = 5f;
		if (bClear)
		{
			ContemplateConfig config = this.GetConfig();
			this.m_nMemoryTypeMenuIndex = -1;
			this.m_nCurrentSubMenu = UIElement_PhotographicMemory.SubMenu.MemoryType;
			this.m_fSubMenuAlphaInterpolationTimer = 0f;
			int i = 0;
			int num = this.m_hMemoryContainer.Length;
			while (i < num)
			{
				UIElement_PhotographicMemory.MemoryTypeContentContainer memoryTypeContentContainer = this.m_hMemoryContainer[i];
				if (memoryTypeContentContainer != null)
				{
					memoryTypeContentContainer.CacheMemoryInfo(config);
					int defaultSelectedMemoryIndex = memoryTypeContentContainer.GetDefaultSelectedMemoryIndex();
					memoryTypeContentContainer.Clear(defaultSelectedMemoryIndex, config);
				}
				i++;
			}
		}
	}

	// Token: 0x06001500 RID: 5376 RVA: 0x000B1754 File Offset: 0x000AF954
	private static void ReleaseMenuOptionStrings(List<UIElement_PhotographicMemory.MenuOption> hMenuOptions)
	{
		int i = 0;
		int count = hMenuOptions.Count;
		while (i < count)
		{
			hMenuOptions[i].ReleaseGlyphString();
			i++;
		}
	}

	// Token: 0x06001501 RID: 5377 RVA: 0x000B1780 File Offset: 0x000AF980
	public void OnDisable()
	{
		if (FuzzyGameState.LoreleiState.l_hLoreleiInstance != null)
		{
			FuzzyGameState.LoreleiState.l_hLoreleiInstance.ResetInteractCustomInputRepeatTime();
		}
		this.ReleaseMemoryContainerStrings();
		UIElement_PhotographicMemory.ReleaseMenuOptionStrings(this.m_hActiveMemoryOptions);
		UIElement_PhotographicMemory.ReleaseMenuOptionStrings(this.m_hPreActiveMemoryOptions);
		UIElement_PhotographicMemory.ReleaseMenuOptionStrings(this.m_hPostActiveMemoryOptions);
	}

	// Token: 0x06001502 RID: 5378 RVA: 0x000B17C0 File Offset: 0x000AF9C0
	private bool StepAndWrapMemoryType(ref int nIndex, int nNumTypes, int nDir)
	{
		if (nDir > 0)
		{
			nIndex++;
			if (nIndex >= nNumTypes)
			{
				nIndex = -1;
			}
		}
		else if (nDir < 0)
		{
			nIndex--;
			if (nIndex < -1)
			{
				nIndex = nNumTypes - 1;
			}
		}
		return nIndex == -1 || this.m_hMemoryContainer[nIndex].HasRememberedItem();
	}

	// Token: 0x06001503 RID: 5379 RVA: 0x000B1800 File Offset: 0x000AFA00
	private int FindNextValidMemoryType(int nSearchIndexStart, int nNumTypes, int nDir)
	{
		if (nDir > 0)
		{
			for (int i = nSearchIndexStart; i < nNumTypes; i++)
			{
				if (this.m_hMemoryContainer[i].HasRememberedItem())
				{
					return i;
				}
			}
			return -2;
		}
		for (int j = nSearchIndexStart; j >= 0; j--)
		{
			if (this.m_hMemoryContainer[j].HasRememberedItem())
			{
				return j;
			}
		}
		return -1;
	}

	// Token: 0x06001504 RID: 5380 RVA: 0x000B1854 File Offset: 0x000AFA54
	private void StepMenu(int nDir, UIElement_PhotographicMemory.SubMenu nSubMenu, bool bScrollTest = false)
	{
		ContemplateConfig config = this.GetConfig();
		bool canSelectEmptyMemoryTypes = config.canSelectEmptyMemoryTypes;
		if (nSubMenu == UIElement_PhotographicMemory.SubMenu.MemoryType)
		{
			int num = this.m_hMemoryContainer.Length;
			int nMemoryTypeMenuIndex = this.m_nMemoryTypeMenuIndex;
			if (config.wrapMemoryTypeSelection)
			{
				if (!canSelectEmptyMemoryTypes)
				{
					while (!this.StepAndWrapMemoryType(ref this.m_nMemoryTypeMenuIndex, num, nDir))
					{
					}
				}
				else
				{
					this.StepAndWrapMemoryType(ref this.m_nMemoryTypeMenuIndex, num, nDir);
				}
			}
			else if (!canSelectEmptyMemoryTypes)
			{
				int num2 = this.FindNextValidMemoryType(this.m_nMemoryTypeMenuIndex + nDir, num, nDir);
				if (num2 != -2)
				{
					this.m_nMemoryTypeMenuIndex = num2;
				}
			}
			else
			{
				this.m_nMemoryTypeMenuIndex = Mathf.Clamp(this.m_nMemoryTypeMenuIndex + nDir, -1, num - 1);
			}
			if (nMemoryTypeMenuIndex != this.m_nMemoryTypeMenuIndex)
			{
				this.m_fTimeSinceMemoryTypeChange = 0f;
				if (config.resetSelectionOnTypeChange)
				{
					UIElement_PhotographicMemory.MemoryTypeContentContainer activeMemoryContainer = this.GetActiveMemoryContainer();
					if (activeMemoryContainer != null)
					{
						int defaultSelectedMemoryIndex = activeMemoryContainer.GetDefaultSelectedMemoryIndex();
						activeMemoryContainer.Clear(defaultSelectedMemoryIndex, config);
					}
				}
			}
			this.m_fScrollUpTime = (this.ShowScrollUp() ? config.scrollImageFadeTime : 0f);
			this.m_fScrollDownTime = (this.ShowScrollDown() ? config.scrollImageFadeTime : 0f);
			return;
		}
		if (nSubMenu != UIElement_PhotographicMemory.SubMenu.Memory)
		{
			return;
		}
		if (this.m_nMemoryTypeMenuIndex < 0)
		{
			return;
		}
		UIElement_PhotographicMemory.MemoryTypeContentContainer memoryTypeContentContainer = this.m_hMemoryContainer[this.m_nMemoryTypeMenuIndex];
		int memoryCount = memoryTypeContentContainer.GetMemoryCount();
		bool flag = memoryCount > config.memoriesMemoryCount;
		bool canSelectUnretrievedMemory = config.canSelectUnretrievedMemory;
		if (!flag)
		{
			if (config.AreUnretrievedMemoriesVisible() && !canSelectUnretrievedMemory)
			{
				int num3;
				if (memoryTypeContentContainer.GetNextSelectableIndex(memoryTypeContentContainer.m_nSelectedIndex + nDir, nDir, out num3) && (config.memoriesWrapMode != ContemplateConfig.WrapMode.None || (num3 >= 0 && num3 < memoryCount)))
				{
					memoryTypeContentContainer.m_nSelectedIndex = num3;
				}
			}
			else
			{
				memoryTypeContentContainer.m_nSelectedIndex += nDir;
			}
			if (config.memoriesWrapMode != ContemplateConfig.WrapMode.None)
			{
				memoryTypeContentContainer.m_nSelectedIndex = (memoryTypeContentContainer.m_nSelectedIndex + memoryCount) % memoryCount;
			}
			else
			{
				memoryTypeContentContainer.m_nSelectedIndex = Mathf.Clamp(memoryTypeContentContainer.m_nSelectedIndex, 0, memoryCount - 1);
			}
			memoryTypeContentContainer.m_nNextTopShowIndex = 0;
			return;
		}
		int num4 = memoryTypeContentContainer.m_nSelectedIndex;
		if (config.AreUnretrievedMemoriesVisible() && !canSelectUnretrievedMemory)
		{
			int num5;
			if (memoryTypeContentContainer.GetNextSelectableIndex(memoryTypeContentContainer.m_nSelectedIndex + nDir, nDir, out num5) && (config.memoriesWrapMode != ContemplateConfig.WrapMode.None || (num5 >= 0 && num5 < memoryCount)))
			{
				num4 = num5;
			}
		}
		else
		{
			num4 = memoryTypeContentContainer.m_nSelectedIndex + nDir;
		}
		if (config.memoriesWrapMode == ContemplateConfig.WrapMode.None)
		{
			num4 = Mathf.Clamp(num4, 0, memoryCount - 1);
		}
		int num6 = (num4 + memoryCount) % memoryCount;
		if (!bScrollTest && memoryTypeContentContainer.m_nSelectedIndex != num6)
		{
			PhotographicMemoryItem memoryByIndex = memoryTypeContentContainer.GetMemoryByIndex(memoryTypeContentContainer.m_nSelectedIndex);
			if (memoryByIndex != null && (config.removeNewMarkerMode & ContemplateConfig.RemoveNewMarkerMode.Deselect) != (ContemplateConfig.RemoveNewMarkerMode)0)
			{
				memoryByIndex.SetFlag(PhotographicMemoryItem.StateFlags.New, false);
			}
		}
		while (memoryTypeContentContainer.m_nSelectedIndex != num6)
		{
			int topShownIndexRelativeSelectedIndex = memoryTypeContentContainer.GetTopShownIndexRelativeSelectedIndex();
			int num7 = memoryTypeContentContainer.m_nSelectedIndex - topShownIndexRelativeSelectedIndex;
			memoryTypeContentContainer.m_nSelectedIndex += nDir;
			if (flag)
			{
				int num8 = config.memoriesMemoryScrollStart;
				if (config.memoriesWrapMode == ContemplateConfig.WrapMode.Visual)
				{
					int topShownIndexRelativeSelectedIndex2 = memoryTypeContentContainer.GetTopShownIndexRelativeSelectedIndex();
					int num9 = memoryTypeContentContainer.m_nSelectedIndex - topShownIndexRelativeSelectedIndex2;
					if (nDir < 0)
					{
						int num10 = num8 - 1;
						if (num7 < num10)
						{
							memoryTypeContentContainer.m_nNextTopShowIndex = memoryTypeContentContainer.m_nSelectedIndex - num7;
						}
						else if (num9 < num10)
						{
							memoryTypeContentContainer.m_nNextTopShowIndex = memoryTypeContentContainer.m_nSelectedIndex - num10;
						}
					}
					if (nDir > 0 && num9 >= config.memoriesMemoryCount - num8)
					{
						memoryTypeContentContainer.m_nNextTopShowIndex = memoryTypeContentContainer.m_nSelectedIndex - (config.memoriesMemoryCount - num8);
					}
					memoryTypeContentContainer.m_nNextTopShowIndex = (memoryTypeContentContainer.m_nNextTopShowIndex + memoryCount) % memoryCount;
					memoryTypeContentContainer.m_nSelectedIndex = (memoryTypeContentContainer.m_nSelectedIndex + memoryCount) % memoryCount;
				}
				else
				{
					int memoriesMemoryCount = config.memoriesMemoryCount;
					if (config.compensateAdditionalFadeInScroll)
					{
						int memoriesAdditionalFaded = config.memoriesAdditionalFaded;
						num8 -= Mathf.Clamp(memoryCount + memoriesAdditionalFaded - (memoriesMemoryCount + memoriesAdditionalFaded), 0, memoriesAdditionalFaded);
					}
					int num11 = memoryTypeContentContainer.m_nSelectedIndex - memoryTypeContentContainer.m_nNextTopShowIndex;
					if (nDir < 0)
					{
						if (num11 < num8 - 1)
						{
							memoryTypeContentContainer.m_nNextTopShowIndex = memoryTypeContentContainer.m_nSelectedIndex - (num8 - 1);
						}
					}
					else if (num11 >= memoriesMemoryCount - num8)
					{
						memoryTypeContentContainer.m_nNextTopShowIndex = memoryTypeContentContainer.m_nSelectedIndex - (memoriesMemoryCount - num8);
					}
					if (config.memoriesWrapMode == ContemplateConfig.WrapMode.OnlySelection)
					{
						if (memoryTypeContentContainer.m_nSelectedIndex < 0)
						{
							memoryTypeContentContainer.m_nNextTopShowIndex = memoryCount - config.memoriesMemoryCount;
						}
						else if (memoryTypeContentContainer.m_nSelectedIndex >= memoryCount)
						{
							memoryTypeContentContainer.m_nNextTopShowIndex = 0;
						}
						memoryTypeContentContainer.m_nSelectedIndex = (memoryTypeContentContainer.m_nSelectedIndex + memoryCount) % memoryCount;
					}
					memoryTypeContentContainer.m_nNextTopShowIndex = Mathf.Clamp(memoryTypeContentContainer.m_nNextTopShowIndex, 0, memoryCount - config.memoriesMemoryCount);
				}
			}
			else
			{
				if (config.memoriesWrapMode != ContemplateConfig.WrapMode.None)
				{
					memoryTypeContentContainer.m_nSelectedIndex = (memoryTypeContentContainer.m_nSelectedIndex + memoryCount) % memoryCount;
				}
				memoryTypeContentContainer.m_nNextTopShowIndex = 0;
			}
		}
	}

	// Token: 0x06001505 RID: 5381 RVA: 0x000B1CE4 File Offset: 0x000AFEE4
	private bool ShowScrollUp()
	{
		if (this.m_nMemoryTypeMenuIndex < 0)
		{
			return false;
		}
		UIElement_PhotographicMemory.MemoryTypeContentContainer memoryTypeContentContainer = this.m_hMemoryContainer[this.m_nMemoryTypeMenuIndex];
		if (memoryTypeContentContainer.GetMemoryCount() <= this.GetConfig().memoriesMemoryCount)
		{
			return false;
		}
		int nSelectedIndex = memoryTypeContentContainer.m_nSelectedIndex;
		int nNextTopShowIndex = memoryTypeContentContainer.m_nNextTopShowIndex;
		int num = -1;
		while (num != memoryTypeContentContainer.m_nSelectedIndex)
		{
			num = memoryTypeContentContainer.m_nSelectedIndex;
			this.StepMenu(-1, UIElement_PhotographicMemory.SubMenu.Memory, true);
		}
		bool flag = nNextTopShowIndex != memoryTypeContentContainer.m_nNextTopShowIndex;
		memoryTypeContentContainer.m_nSelectedIndex = nSelectedIndex;
		memoryTypeContentContainer.m_nNextTopShowIndex = nNextTopShowIndex;
		return flag;
	}

	// Token: 0x06001506 RID: 5382 RVA: 0x000B1D64 File Offset: 0x000AFF64
	private bool ShowScrollDown()
	{
		if (this.m_nMemoryTypeMenuIndex < 0)
		{
			return false;
		}
		UIElement_PhotographicMemory.MemoryTypeContentContainer memoryTypeContentContainer = this.m_hMemoryContainer[this.m_nMemoryTypeMenuIndex];
		if (memoryTypeContentContainer.GetMemoryCount() <= this.GetConfig().memoriesMemoryCount)
		{
			return false;
		}
		int nSelectedIndex = memoryTypeContentContainer.m_nSelectedIndex;
		int nNextTopShowIndex = memoryTypeContentContainer.m_nNextTopShowIndex;
		int num = -1;
		while (num != memoryTypeContentContainer.m_nSelectedIndex)
		{
			num = memoryTypeContentContainer.m_nSelectedIndex;
			this.StepMenu(1, UIElement_PhotographicMemory.SubMenu.Memory, true);
		}
		bool flag = nNextTopShowIndex != memoryTypeContentContainer.m_nNextTopShowIndex;
		memoryTypeContentContainer.m_nSelectedIndex = nSelectedIndex;
		memoryTypeContentContainer.m_nNextTopShowIndex = nNextTopShowIndex;
		return flag;
	}

	// Token: 0x06001507 RID: 5383 RVA: 0x000B1DE4 File Offset: 0x000AFFE4
	public void MenuUp()
	{
		this.StepMenu(-1, this.m_nCurrentSubMenu, false);
	}

	// Token: 0x06001508 RID: 5384 RVA: 0x000B1DF4 File Offset: 0x000AFFF4
	public void MenuDown()
	{
		this.StepMenu(1, this.m_nCurrentSubMenu, false);
	}

	// Token: 0x06001509 RID: 5385 RVA: 0x000B1E04 File Offset: 0x000B0004
	public UIElement_PhotographicMemory.MemoryAction OnUpdate(float fDeltaTime, bool bInteractButtonDown, out global::UnityEngine.Object hReference)
	{
		ContemplateConfig config = this.GetConfig();
		hReference = null;
		this.m_fTime += fDeltaTime;
		if (this.ShowScrollDown())
		{
			this.m_fScrollDownTime += fDeltaTime;
		}
		else
		{
			this.m_fScrollDownTime -= fDeltaTime;
		}
		if (this.ShowScrollUp())
		{
			this.m_fScrollUpTime += fDeltaTime;
		}
		else
		{
			this.m_fScrollUpTime -= fDeltaTime;
		}
		this.m_fScrollDownTime = Mathf.Clamp(this.m_fScrollDownTime, 0f, config.scrollImageFadeTime);
		this.m_fScrollUpTime = Mathf.Clamp(this.m_fScrollUpTime, 0f, config.scrollImageFadeTime);
		if (bInteractButtonDown && this.m_nCurrentSubMenu == UIElement_PhotographicMemory.SubMenu.MemoryType && this.m_nMemoryTypeMenuIndex == -1)
		{
			return UIElement_PhotographicMemory.MemoryAction.Back;
		}
		UIElement_PhotographicMemory.MemoryAction memoryAction = UIElement_PhotographicMemory.MemoryAction.None;
		this.m_fTimeSinceMemoryTypeChange += fDeltaTime;
		float num = Mathf.Max(1E-05f, config.inactiveMenuScalerFadeTime);
		float num2 = ((this.m_nCurrentSubMenu == UIElement_PhotographicMemory.SubMenu.MemoryType) ? (-fDeltaTime) : fDeltaTime);
		this.m_fSubMenuAlphaInterpolationTimer = Mathf.Clamp(this.m_fSubMenuAlphaInterpolationTimer + num2, 0f, num);
		if (this.m_hMemoryContainer != null)
		{
			int i = 0;
			int num3 = this.m_hMemoryContainer.Length;
			while (i < num3)
			{
				UIElement_PhotographicMemory.MemoryTypeContentContainer memoryTypeContentContainer = this.m_hMemoryContainer[i];
				if (memoryTypeContentContainer != null)
				{
					memoryTypeContentContainer.Update(fDeltaTime, config);
					if (bInteractButtonDown && this.m_nMemoryTypeMenuIndex == i && this.m_nCurrentSubMenu == UIElement_PhotographicMemory.SubMenu.Memory)
					{
						bInteractButtonDown = false;
						PhotographicMemoryItem photographicMemoryItem;
						if (memoryTypeContentContainer.GetSelected(out photographicMemoryItem))
						{
							if (UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(photographicMemoryItem))
							{
								hReference = photographicMemoryItem.reference;
								DocumentAsset documentAsset;
								GameObject gameObject;
								AdventureGameScenario adventureGameScenario;
								FuzzyMap fuzzyMap;
								if (SGHelpers.TryCastObject<DocumentAsset>(hReference, out documentAsset))
								{
									memoryAction = UIElement_PhotographicMemory.MemoryAction.ShowDocument;
								}
								else if (SGHelpers.TryCastObject<GameObject>(hReference, out gameObject))
								{
									Interact interact;
									if (gameObject.TryGetComponent<Interact>(out interact))
									{
										memoryAction = UIElement_PhotographicMemory.MemoryAction.ShowInteract;
									}
								}
								else if (SGHelpers.TryCastObject<AdventureGameScenario>(hReference, out adventureGameScenario))
								{
									memoryAction = UIElement_PhotographicMemory.MemoryAction.ShowAdventureMemory;
								}
								else if (SGHelpers.TryCastObject<FuzzyMap>(hReference, out fuzzyMap))
								{
									memoryAction = UIElement_PhotographicMemory.MemoryAction.ShowMapMemory;
								}
								if ((config.removeNewMarkerMode & ContemplateConfig.RemoveNewMarkerMode.OnShow) != (ContemplateConfig.RemoveNewMarkerMode)0)
								{
									photographicMemoryItem.SetFlag(PhotographicMemoryItem.StateFlags.New, false);
								}
							}
							else if (config.memoriesUnretrievedTransition != null)
							{
								SGFW.GameLogic.LevelLogic.SetGameViewTransition(config.memoriesUnretrievedTransition, FuzzyTransition.TransitionType.Interact, 0f);
							}
						}
					}
				}
				i++;
			}
		}
		return memoryAction;
	}

	// Token: 0x0600150A RID: 5386 RVA: 0x000B201C File Offset: 0x000B021C
	private void ReleaseMemoryContainerStrings()
	{
		int i = 0;
		int num = this.m_hMemoryContainer.Length;
		while (i < num)
		{
			this.m_hMemoryContainer[i].ReleaseStrings();
			i++;
		}
	}

	// Token: 0x0600150B RID: 5387 RVA: 0x000B204C File Offset: 0x000B024C
	private void Refresh()
	{
		ContemplateConfig config = this.GetConfig();
		UIElement.ViewResolutionInfo viewResolutionInfo = UIElement.GetViewResolutionInfo(true, base.GetParentView());
		this.m_fViewWidth = viewResolutionInfo.m_fWidth;
		this.m_fViewHeight = viewResolutionInfo.m_fHeight;
		this.m_fViewLeftSideOffset = -(this.m_fViewWidth * 0.5f);
		this.m_fViewfRightSideOffset = this.m_fViewWidth * 0.5f;
		this.m_fMemoryTypeSelectionWidth = config.memoriesSplitterOffset - this.m_fViewLeftSideOffset;
		this.m_fMemorySelectionWidth = this.m_fViewfRightSideOffset - config.memoriesSplitterOffset;
		this.m_fMemoryTypeSelectionCenterOffset = this.m_fViewLeftSideOffset + this.m_fMemoryTypeSelectionWidth * 0.5f;
		this.m_fMemorySelectionCenterOffset = this.m_fViewfRightSideOffset - this.m_fMemorySelectionWidth * 0.5f;
		this.EnsureCorrectViewableListSize();
		this.Refresh_MemoryTypes();
		this.Refresh_MemoryList();
	}

	// Token: 0x0600150C RID: 5388 RVA: 0x000B2114 File Offset: 0x000B0314
	private void Refresh_MemoryTypes()
	{
		ContemplateConfig config = this.GetConfig();
		float num = 0f;
		Vector3 vector = config.memoriesTypeCloseImageSize;
		vector.z = 1f;
		num += vector.y;
		num += config.memoriesTypeCloseSpacing;
		string memoryTypeLockedText = config.GetMemoryTypeLockedText();
		int i = 0;
		int num2 = this.m_hMemoryContainer.Length;
		while (i < num2)
		{
			UIElement_PhotographicMemory.MemoryTypeContentContainer memoryTypeContentContainer = this.m_hMemoryContainer[i];
			UIElement_PhotographicMemory.MenuOption hMenuOption = memoryTypeContentContainer.m_hMenuOption;
			if (i > 0)
			{
				num += config.memoriesTypeSpacing;
			}
			if (!string.IsNullOrEmpty(config.newMemoryIndicator) && memoryTypeContentContainer.HasNewMemory())
			{
				hMenuOption.UpdateText(config.newMemoryIndicator, memoryTypeContentContainer.GetMemoryTypeName(), ref num, config.memoriesTypePreset, this.m_fMemoryTypeSelectionWidth, this.m_nFontScaling, this.autoScaleContent);
			}
			else
			{
				string text = memoryTypeContentContainer.GetMemoryTypeName();
				if (config.useLockedMemoryTypeText && !memoryTypeContentContainer.HasRememberedItem())
				{
					text = memoryTypeLockedText;
				}
				hMenuOption.UpdateText(text, ref num, config.memoriesTypePreset, this.m_fMemoryTypeSelectionWidth, this.m_nFontScaling, this.autoScaleContent);
			}
			i++;
		}
		this.m_vCloseMemoriesOffset = new Vector3(config.memoriesSplitterOffset - (config.memoriesTypePreset.textRectMarginRight + vector.x * 0.5f), num * 0.5f - vector.y * 0.5f, 0f);
		this.m_mCloseWorldTransform = base.GetWorldTransform_TranslateScale(this.m_vCloseMemoriesOffset, vector);
		Vector3 vector2 = config.memoriesTypeSelectorSize;
		if (this.m_nMemoryTypeMenuIndex == -1)
		{
			Vector3 vector3 = new Vector3(config.memoriesSplitterOffset - vector2.x * 0.5f, num * 0.5f - vector.y * 0.5f, 0f);
			this.m_mMarkerWorldTransform = base.GetWorldTransform_TranslateScale(vector3, vector2);
		}
		Vector3 vector4 = new Vector3(this.m_fMemoryTypeSelectionCenterOffset, num * 0.5f, 0f);
		vector4.x = Mathf.Floor(vector4.x);
		vector4.y = Mathf.Floor(vector4.y);
		vector4.z = Mathf.Floor(vector4.z);
		this.m_vFirstMemoryTypeOffset = vector4;
		this.m_vFirstMemoryTypeOffset.y = this.m_vFirstMemoryTypeOffset.y - vector.y;
		this.m_vFirstMemoryTypeOffset.y = this.m_vFirstMemoryTypeOffset.y - config.memoriesTypeCloseSpacing;
		Matrix4x4 worldTransform_Translate = base.GetWorldTransform_Translate(vector4);
		int j = 0;
		int num3 = this.m_hMemoryContainer.Length;
		while (j < num3)
		{
			UIElement_PhotographicMemory.MenuOption hMenuOption2 = this.m_hMemoryContainer[j].m_hMenuOption;
			hMenuOption2.SetWorldTransform(ref worldTransform_Translate);
			if (j == this.m_nMemoryTypeMenuIndex)
			{
				Vector3 zero = Vector3.zero;
				zero.x = this.m_fMemoryTypeSelectionWidth * 0.5f - vector2.x * 0.5f;
				zero.y = hMenuOption2.m_hDrawString.m_vOffset.y - (float)config.memoriesTypePreset.fontSize * 0.75f + config.GetMemoryMarkerOffsetY(true) - 1f;
				this.m_mMarkerWorldTransform = hMenuOption2.m_mWorldTransform * Matrix4x4.TRS(zero * this.m_fResolutionScaler, Quaternion.identity, vector2 * this.m_fResolutionScaler);
			}
			j++;
		}
	}

	// Token: 0x0600150D RID: 5389 RVA: 0x000B2444 File Offset: 0x000B0644
	private UIElement_PhotographicMemory.MemoryTypeContentContainer GetActiveMemoryContainer()
	{
		if (this.m_nMemoryTypeMenuIndex == -1 || this.m_hMemoryContainer == null)
		{
			return null;
		}
		return this.m_hMemoryContainer[this.m_nMemoryTypeMenuIndex];
	}

	// Token: 0x0600150E RID: 5390 RVA: 0x000B2468 File Offset: 0x000B0668
	private void Refresh_MemoryList(ContemplateConfig hConfig, UIElement_PhotographicMemory.MemoryTypeContentContainer hActiveContainer, List<UIElement_PhotographicMemory.MenuOption> hMenuOptions, ref float fOffset, int nMemoryOffset = 0)
	{
		bool flag = false;
		string text = "SGT_MEMORY_UNRETRIEVED";
		bool flag2 = SGFW.TextHandler.GetText(text).IndexOf("[Param1]") != -1;
		int memoryCount = hActiveContainer.GetMemoryCount();
		int i = 0;
		int count = hMenuOptions.Count;
		while (i < count)
		{
			UIElement_PhotographicMemory.MenuOption menuOption = hMenuOptions[i];
			int num = i + hActiveContainer.m_nNextTopShowIndex + nMemoryOffset;
			if (hConfig.memoriesWrapMode == ContemplateConfig.WrapMode.Visual && memoryCount >= hConfig.memoriesMemoryCount)
			{
				num = (num + memoryCount) % memoryCount;
			}
			PhotographicMemoryItem memoryByIndex = hActiveContainer.GetMemoryByIndex(num);
			if (memoryByIndex != null)
			{
				TextPreset textPreset = hConfig.memoriesMemoryPreset;
				if (flag)
				{
					fOffset += hConfig.memoriesMemorySpacing;
				}
				flag = true;
				bool flag3 = UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(memoryByIndex);
				string text2 = (flag3 ? memoryByIndex.GetName() : text);
				if (!flag3)
				{
					string text3;
					if (hConfig.showCustomUnretrievedMemoryText && memoryByIndex.GetNotRememberedText(out text3))
					{
						text2 = text3;
					}
					if (hConfig.memoriesUnretrievedMemoryPreset != null)
					{
						textPreset = hConfig.memoriesUnretrievedMemoryPreset;
					}
				}
				if (flag2)
				{
					menuOption.SetIndex(num);
					SGTextProcessing.SetStringParamValue(0, UIElement_PhotographicMemory.NumberToString.GetNumber(num + 1));
				}
				else
				{
					menuOption.SetIndex(-1);
				}
				List<string> l_hStringList = SGHelpers.SharedLists.l_hStringList;
				l_hStringList.Clear();
				if (!string.IsNullOrEmpty(hConfig.newMemoryIndicator) && memoryByIndex.IsNew())
				{
					l_hStringList.Add(hConfig.newMemoryIndicator);
				}
				l_hStringList.Add(text2);
				if (flag3)
				{
					FuzzyMap fuzzyMap = memoryByIndex.reference as FuzzyMap;
					if (fuzzyMap != null)
					{
						RoomParent l_hCurrentLoreleiRoom = FuzzyGameState.LoreleiState.l_hCurrentLoreleiRoom;
						FuzzyMap fuzzyMap2 = null;
						FuzzyMap.Room room = null;
						if (l_hCurrentLoreleiRoom != null)
						{
							int count2 = l_hCurrentLoreleiRoom.mapZones.Count;
							if (count2 > 0)
							{
								Vector3 vector = l_hCurrentLoreleiRoom.transform.InverseTransformPoint(FuzzyGameState.LoreleiState.l_vCenterPosition);
								for (int j = 0; j < count2; j++)
								{
									FuzzyMap fuzzyMap3;
									FuzzyMap.Room room2;
									if (l_hCurrentLoreleiRoom.mapZones[j].bounds.Contains(vector) && l_hCurrentLoreleiRoom.mapZones[j].mapRoom.GetMapAndRoomInstance(out fuzzyMap3, out room2))
									{
										fuzzyMap2 = fuzzyMap3;
										room = room2;
									}
								}
							}
						}
						if (fuzzyMap2 == null)
						{
							FuzzyMap fuzzyMap4;
							FuzzyMap.Room room3;
							if (l_hCurrentLoreleiRoom.mapLink.GetMapAndRoomInstance(out fuzzyMap4, out room3))
							{
								fuzzyMap2 = fuzzyMap4;
								room = room3;
							}
							if (l_hCurrentLoreleiRoom != null && l_hCurrentLoreleiRoom.useMapLinkFromRoom != null && l_hCurrentLoreleiRoom.useMapLinkFromRoom.mapLink.GetMapAndRoomInstance(out fuzzyMap4, out room3))
							{
								fuzzyMap2 = fuzzyMap4;
								room = room3;
							}
						}
						if (fuzzyMap2 == fuzzyMap)
						{
							FuzzyMapLogic instance = FuzzyMapLogic.Instance;
							bool flag4 = room.showUnvisitedOnMap;
							if (instance != null && !instance.AllowShowCurrentRoom())
							{
								flag4 = false;
							}
							if (flag4)
							{
								l_hStringList.Add(SGSpecialGlyph.NonBreakableSpaceString);
								l_hStringList.Add("{MAP_GEOTAG}");
							}
						}
					}
				}
				menuOption.UpdateText(l_hStringList, ref fOffset, textPreset, this.m_fMemorySelectionWidth, this.m_nFontScaling, this.autoScaleContent);
				l_hStringList.Clear();
			}
			else
			{
				menuOption.ReleaseGlyphString();
			}
			i++;
		}
	}

	// Token: 0x0600150F RID: 5391 RVA: 0x000B274C File Offset: 0x000B094C
	private void Refresh_MemoryList()
	{
		ContemplateConfig config = this.GetConfig();
		UIElement_PhotographicMemory.MemoryTypeContentContainer activeMemoryContainer = this.GetActiveMemoryContainer();
		if (activeMemoryContainer == null || activeMemoryContainer.GetMemoryCount() == 0)
		{
			UIElement_PhotographicMemory.ReleaseMenuOptionStrings(this.m_hActiveMemoryOptions);
			UIElement_PhotographicMemory.ReleaseMenuOptionStrings(this.m_hPreActiveMemoryOptions);
			UIElement_PhotographicMemory.ReleaseMenuOptionStrings(this.m_hPostActiveMemoryOptions);
			return;
		}
		float num = 0f;
		this.Refresh_MemoryList(config, activeMemoryContainer, this.m_hActiveMemoryOptions, ref num, 0);
		Vector3 vector = new Vector3(this.m_fMemorySelectionCenterOffset, num * 0.5f, 0f);
		ContemplateConfig.MemoryMenuAnchor memoriesAnchor = config.memoriesAnchor;
		if (memoriesAnchor != ContemplateConfig.MemoryMenuAnchor.CloseButtonExpandDown)
		{
			if (memoriesAnchor == ContemplateConfig.MemoryMenuAnchor.FirstTypeAlignedExpandDown)
			{
				if (this.m_hMemoryContainer != null && this.m_hMemoryContainer.Length != 0 && this.m_hActiveMemoryOptions.Count > 0)
				{
					UIElement_PhotographicMemory.MenuOption menuOption = this.m_hActiveMemoryOptions[0];
					UIElement_PhotographicMemory.MenuOption hMenuOption = this.m_hMemoryContainer[0].m_hMenuOption;
					Vector3 vFirstMemoryTypeOffset = this.m_vFirstMemoryTypeOffset;
					vFirstMemoryTypeOffset.x = vector.x;
					vFirstMemoryTypeOffset.y -= hMenuOption.GetHeightDynamic() * 0.5f;
					vFirstMemoryTypeOffset.y += menuOption.GetHeightDynamic() * 0.5f;
					vector = vFirstMemoryTypeOffset;
				}
			}
		}
		else
		{
			Vector3 vCloseMemoriesOffset = this.m_vCloseMemoriesOffset;
			vCloseMemoriesOffset.x = vector.x;
			vCloseMemoriesOffset.y += config.memoriesTypeCloseImageSize.y * 0.5f;
			vector = vCloseMemoriesOffset;
		}
		vector.y = Mathf.Floor(vector.y);
		Matrix4x4 matrix4x = base.GetWorldTransform_Translate(vector);
		int i = 0;
		int count = this.m_hActiveMemoryOptions.Count;
		while (i < count)
		{
			this.m_hActiveMemoryOptions[i].SetWorldTransform(ref matrix4x);
			i++;
		}
		if (config.memoriesWrapMode != ContemplateConfig.WrapMode.Visual)
		{
			float num2 = 0f;
			this.Refresh_MemoryList(config, activeMemoryContainer, this.m_hPreActiveMemoryOptions, ref num2, -this.m_hPreActiveMemoryOptions.Count);
			float num3 = 0f;
			this.Refresh_MemoryList(config, activeMemoryContainer, this.m_hPostActiveMemoryOptions, ref num3, config.memoriesMemoryCount);
			float y = vector.y;
			vector = new Vector3(this.m_fMemorySelectionCenterOffset, y + num2 + config.memoriesMemorySpacing, 0f);
			matrix4x = base.GetWorldTransform_Translate(vector);
			int j = 0;
			int count2 = this.m_hPreActiveMemoryOptions.Count;
			while (j < count2)
			{
				this.m_hPreActiveMemoryOptions[j].SetWorldTransform(ref matrix4x);
				j++;
			}
			vector = new Vector3(this.m_fMemorySelectionCenterOffset, y - (num + config.memoriesMemorySpacing), 0f);
			vector.y = Mathf.Round(vector.y);
			matrix4x = base.GetWorldTransform_Translate(vector);
			int k = 0;
			int count3 = this.m_hPostActiveMemoryOptions.Count;
			while (k < count3)
			{
				this.m_hPostActiveMemoryOptions[k].SetWorldTransform(ref matrix4x);
				k++;
			}
			return;
		}
		UIElement_PhotographicMemory.ReleaseMenuOptionStrings(this.m_hPreActiveMemoryOptions);
		UIElement_PhotographicMemory.ReleaseMenuOptionStrings(this.m_hPostActiveMemoryOptions);
	}

	// Token: 0x06001510 RID: 5392 RVA: 0x000B2A14 File Offset: 0x000B0C14
	private void DrawBackground(CommandBuffer hCommandBuffer, ContemplateConfig hConfig)
	{
		UIElement.DrawPropertyAsImageMesh(hCommandBuffer, ref this.m_mLocalToWorldMatrix, hConfig.memoriesBackgroundMaterial, hConfig.memoriesTypeSelectionBG, this.m_fResolutionScaler * this.m_fMemoryTypeSelectionCenterOffset, this.m_fResolutionScaler * this.m_fMemoryTypeSelectionWidth, this.m_fResolutionScaler * this.m_fViewHeight);
		UIElement.DrawPropertyAsImageMesh(hCommandBuffer, ref this.m_mLocalToWorldMatrix, hConfig.memoriesBackgroundMaterial, hConfig.memoriesMemorySelectionBG, this.m_fResolutionScaler * this.m_fMemorySelectionCenterOffset, this.m_fResolutionScaler * this.m_fMemorySelectionWidth, this.m_fResolutionScaler * this.m_fViewHeight);
		UIElement.DrawPropertyAsImageMesh(hCommandBuffer, ref this.m_mLocalToWorldMatrix, hConfig.memoriesSplitterMaterial, hConfig.memoriesSplitterProperty, this.m_fResolutionScaler * hConfig.memoriesSplitterOffset, this.m_fResolutionScaler * hConfig.memoriesSplitterWidth, this.m_fResolutionScaler * this.m_fViewHeight, hConfig.memoriesSplitterAlphaScaler);
	}

	// Token: 0x06001511 RID: 5393 RVA: 0x000B2AE4 File Offset: 0x000B0CE4
	private void DrawMemoryTypeSelection(CommandBuffer hCommandBuffer, ContemplateConfig hConfig)
	{
		float num = this.m_fBaseAlpha * this.m_fAlphaScaler;
		float num2 = Mathf.Max(1E-05f, hConfig.inactiveMenuScalerFadeTime);
		float num3 = Mathf.Clamp01(this.m_fSubMenuAlphaInterpolationTimer / num2);
		float num4 = Mathf.Lerp(1f, hConfig.inactiveMenuScaler, num3);
		TextPreset memoriesTypePreset = hConfig.memoriesTypePreset;
		float num5 = Mathf.Clamp01(this.m_fTimeSinceMemoryTypeChange / Mathf.Max(hConfig.memoriesMemorySelectedFadeTime, 0.0001f));
		if (hConfig.memoriesTyprCloseProperty != null && hConfig.memoriesTypeCloseMaterial != null)
		{
			MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
			float num6 = ((-1 == this.m_nMemoryTypeMenuIndex) ? 1f : 0f);
			hConfig.memoriesTyprCloseProperty.ApplyToBlock(shared, hConfig.memoriesTypeCloseMaterial);
			Color color;
			Color color2;
			Color color3;
			float num7;
			memoriesTypePreset.GetSelectedColorInterpolated(out color, out color2, out color3, out num7, (1f - num3) * num5 * num6);
			shared.SetFloat(SGShaderParam.AlphaScaler, num * num4 * num7);
			shared.SetColor(SGShaderParam.EmissiveColor, color2);
			shared.SetColor(SGShaderParam.EmissiveColor2, color3);
			UIElement.DrawPropertyBlockWithImageMesh(hCommandBuffer, this.m_mCloseWorldTransform, hConfig.memoriesTypeCloseMaterial, shared);
		}
		int i = 0;
		int num8 = this.m_hMemoryContainer.Length;
		while (i < num8)
		{
			UIElement_PhotographicMemory.MemoryTypeContentContainer memoryTypeContentContainer = this.m_hMemoryContainer[i];
			UIElement_PhotographicMemory.MenuOption hMenuOption = memoryTypeContentContainer.m_hMenuOption;
			float num9 = ((i == this.m_nMemoryTypeMenuIndex) ? 1f : 0f);
			Color color;
			Color color4;
			Color color5;
			float num10;
			memoriesTypePreset.GetSelectedColorInterpolated(out color, out color4, out color5, out num10, (1f - num3) * num5 * num9);
			if (!memoryTypeContentContainer.HasRememberedItem())
			{
				num10 *= hConfig.memoriesTypeUnavailableAlphaScaler;
			}
			hMenuOption.m_hDrawString.SetEmissiveColors(color4, color5);
			hMenuOption.DrawInCommandBuffer(num * num4 * num10, hCommandBuffer, hConfig, this.m_fResolutionScaler);
			if (memoryTypeContentContainer.HasNewMemory())
			{
				MaterialPropertyBlock shared2 = SGHelpers.Rendering.TempMaterialBlock.GetShared();
				shared2.SetColor(SGShaderParam.EmissiveColor, color4);
				shared2.SetColor(SGShaderParam.EmissiveColor2, color5);
				this.DrawNewMemoryIconMarker(hCommandBuffer, hMenuOption, shared2, num * num4 * num10, true);
			}
			i++;
		}
		UIElement.DrawPropertyAsImageMesh(hCommandBuffer, this.m_mMarkerWorldTransform, hConfig.memoriesTypeSelectorMaterial, hConfig.memoriesTypeSelectorProperty, num * num4);
	}

	// Token: 0x06001512 RID: 5394 RVA: 0x000B2CFC File Offset: 0x000B0EFC
	private void DrawNewMemoryIconMarker(CommandBuffer hCommandBuffer, UIElement_PhotographicMemory.MenuOption hMenuOption, MaterialPropertyBlock hPropertyBlock, float fAlphaScaler, bool bIsMemoryType)
	{
		ContemplateConfig config = this.GetConfig();
		if (config.newMemoryIconMaterialProperty != null)
		{
			Vector3 zero = Vector3.zero;
			Vector3 zero2 = Vector3.zero;
			Vector3 zero3 = Vector3.zero;
			if (config.newMemoryAnimation.animationLength > 0f)
			{
				float num = Mathf.Repeat(this.m_fTime, config.newMemoryAnimation.animationLength) / config.newMemoryAnimation.animationLength;
				config.newMemoryAnimation.animation.GetTransformAdditive(num, ref zero, ref zero2, ref zero3);
				float num2 = config.newMemoryAnimation.alphaScaler.Evaluate(num);
				fAlphaScaler *= num2;
			}
			config.newMemoryIconMaterialProperty.ApplyToBlock(hPropertyBlock, null);
			hPropertyBlock.SetFloat(SGShaderParam.AlphaScaler, fAlphaScaler);
			TextPreset textPreset = (bIsMemoryType ? config.memoriesTypePreset : config.memoriesMemoryPreset);
			Vector3 vector = new Vector3(config.newMemoryIconSizeMemoryType.x, config.newMemoryIconSizeMemoryType.y, 1f);
			Vector3 vector2;
			if (bIsMemoryType)
			{
				vector2.x = this.m_fMemoryTypeSelectionWidth * 0.5f - textPreset.textRectMarginRight + vector.x * 0.5f + config.newMemoryIconOffsetMemoryType;
			}
			else
			{
				vector2.x = -(this.m_fMemorySelectionWidth * 0.5f) + textPreset.textRectMarginLeft - vector.x * 0.5f - config.newMemoryIconOffset;
			}
			vector2.y = hMenuOption.m_hDrawString.m_vOffset.y - (float)textPreset.fontSize * 0.75f + config.GetMemoryMarkerOffsetY(bIsMemoryType);
			vector2.z = 0f;
			vector2 += zero;
			Quaternion quaternion = Quaternion.Euler(zero2);
			vector += Vector3.Scale(vector, zero3);
			Matrix4x4 matrix4x = hMenuOption.m_mWorldTransform * Matrix4x4.TRS(vector2 * this.m_fResolutionScaler, quaternion, vector * this.m_fResolutionScaler);
			UIElement.DrawPropertyBlockWithImageMesh(hCommandBuffer, matrix4x, config.newMemoryIconMaterial, hPropertyBlock);
		}
	}

	// Token: 0x06001513 RID: 5395 RVA: 0x000B2EF0 File Offset: 0x000B10F0
	private void DrawMemoryMenuOptions(List<UIElement_PhotographicMemory.MenuOption> hMenuOptions, UIElement_PhotographicMemory.MemoryTypeContentContainer hActiveContainer, CommandBuffer hCommandBuffer, ContemplateConfig hConfig, int nMemoryOffset = 0, UIElement_PhotographicMemory.FadeMode nFadeMode = UIElement_PhotographicMemory.FadeMode.Auto)
	{
		float num = this.m_fBaseAlpha * this.m_fAlphaScaler * Mathf.Clamp01(this.m_fTimeSinceMemoryTypeChange / 0.1f);
		float num2 = Mathf.Max(1E-05f, hConfig.inactiveMenuScalerFadeTime);
		float num3 = Mathf.Clamp01(this.m_fSubMenuAlphaInterpolationTimer / num2);
		float num4 = Mathf.Lerp(hConfig.inactiveMenuScaler, 1f, num3);
		int memoryCount = hActiveContainer.GetMemoryCount();
		int i = 0;
		int count = hMenuOptions.Count;
		while (i < count)
		{
			float num5 = 1f;
			UIElement_PhotographicMemory.MenuOption menuOption = hMenuOptions[i];
			if (menuOption.m_hDrawString.HasStringInstance())
			{
				int num6 = i + hActiveContainer.m_nNextTopShowIndex + nMemoryOffset;
				if (memoryCount > hConfig.memoriesMemoryCount)
				{
					int num7 = hConfig.memoriesMemoryScrollStart - 1;
					if (hConfig.memoriesWrapMode == ContemplateConfig.WrapMode.Visual)
					{
						num6 = (num6 + memoryCount) % memoryCount;
						float num8 = -1f;
						int num9 = 0;
						int num10 = num7;
						int num11 = hConfig.memoriesMemoryCount - num7;
						int num12 = hConfig.memoriesMemoryCount - 1;
						if (i < num10)
						{
							num8 = Mathf.InverseLerp((float)num9, (float)num10, (float)i);
						}
						else if (i >= num11)
						{
							num8 = Mathf.InverseLerp((float)num12, (float)num11, (float)i);
						}
						if (num8 >= 0f)
						{
							num5 = Mathf.Lerp(hConfig.memoriesMemoryScrollFadeRange.min, hConfig.memoriesMemoryScrollFadeRange.max, num8);
						}
					}
					else
					{
						float num13 = -1f;
						switch (nFadeMode)
						{
						case UIElement_PhotographicMemory.FadeMode.Auto:
							if (this.m_hPreActiveMemoryOptions.Count + this.m_hPostActiveMemoryOptions.Count == 0)
							{
								int num14 = 0;
								int num15 = num7;
								int num16 = hConfig.memoriesMemoryCount - num7;
								int num17 = hConfig.memoriesMemoryCount - 1;
								int num18 = Mathf.Min(0, hActiveContainer.m_nNextTopShowIndex - num7);
								num14 += num18;
								num15 += num18;
								int num19 = Mathf.Max(0, hConfig.memoriesMemoryCount - (memoryCount - hActiveContainer.m_nNextTopShowIndex) + num7);
								num16 += num19;
								num17 += num19;
								if (i < num15)
								{
									num13 = Mathf.InverseLerp((float)num14, (float)num15, (float)i);
								}
								else if (i >= num16)
								{
									num13 = Mathf.InverseLerp((float)num17, (float)num16, (float)i);
								}
							}
							break;
						case UIElement_PhotographicMemory.FadeMode.IndexBasedIn:
							num13 = Mathf.InverseLerp(0f, (float)(count - 1), (float)i);
							break;
						case UIElement_PhotographicMemory.FadeMode.IndexBasedOut:
							num13 = Mathf.InverseLerp((float)(count - 1), 0f, (float)i);
							break;
						}
						if (num13 >= 0f)
						{
							num5 = Mathf.Lerp(hConfig.memoriesMemoryScrollFadeRange.min, hConfig.memoriesMemoryScrollFadeRange.max, num13);
						}
					}
				}
				PhotographicMemoryItem memoryByIndex = hActiveContainer.GetMemoryByIndex(num6);
				TextPreset textPreset = hConfig.memoriesMemoryPreset;
				if (!UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(memoryByIndex) && hConfig.memoriesUnretrievedMemoryPreset != null)
				{
					textPreset = hConfig.memoriesUnretrievedMemoryPreset;
				}
				Color color;
				Color color2;
				Color color3;
				float num20;
				textPreset.GetSelectedColorInterpolated(out color, out color2, out color3, out num20, num * num3 * hActiveContainer.GetSelectionInterpolation(num6, hConfig));
				menuOption.m_hDrawString.SetEmissiveColors(color2, color3);
				if (memoryByIndex != null && !UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(memoryByIndex))
				{
					num20 *= hConfig.memoriesUnretrievedMemoryAlphaScaler;
				}
				float num21 = num20 * num * num4 * num5;
				menuOption.DrawInCommandBuffer(num21, hCommandBuffer, hConfig, this.m_fResolutionScaler);
				if (memoryByIndex != null && memoryByIndex.IsNew())
				{
					MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
					shared.SetColor(SGShaderParam.EmissiveColor, color2);
					shared.SetColor(SGShaderParam.EmissiveColor2, color3);
					this.DrawNewMemoryIconMarker(hCommandBuffer, menuOption, shared, num21, false);
				}
			}
			i++;
		}
	}

	// Token: 0x06001514 RID: 5396 RVA: 0x000B3260 File Offset: 0x000B1460
	private void DrawMemorySelection(CommandBuffer hCommandBuffer, ContemplateConfig hConfig)
	{
		if (this.m_nMemoryTypeMenuIndex >= 0)
		{
			UIElement_PhotographicMemory.MemoryTypeContentContainer activeMemoryContainer = this.GetActiveMemoryContainer();
			this.DrawMemoryMenuOptions(this.m_hActiveMemoryOptions, activeMemoryContainer, hCommandBuffer, hConfig, 0, UIElement_PhotographicMemory.FadeMode.Auto);
			if (hConfig.memoriesWrapMode != ContemplateConfig.WrapMode.Visual)
			{
				this.DrawMemoryMenuOptions(this.m_hPreActiveMemoryOptions, activeMemoryContainer, hCommandBuffer, hConfig, -this.m_hPreActiveMemoryOptions.Count, UIElement_PhotographicMemory.FadeMode.IndexBasedIn);
				this.DrawMemoryMenuOptions(this.m_hPostActiveMemoryOptions, activeMemoryContainer, hCommandBuffer, hConfig, hConfig.memoriesMemoryCount, UIElement_PhotographicMemory.FadeMode.IndexBasedOut);
			}
			if (hConfig.scrollImage != null)
			{
				float num = Mathf.Max(1E-05f, hConfig.inactiveMenuScalerFadeTime);
				float num2 = Mathf.Clamp01(this.m_fSubMenuAlphaInterpolationTimer / num);
				float num3 = Mathf.Clamp01(this.m_fTimeSinceMemoryTypeChange / Mathf.Max(hConfig.memoriesMemorySelectedFadeTime, 0.0001f));
				float num4 = this.m_fBaseAlpha * this.m_fAlphaScaler;
				Color color;
				Color color2;
				Color color3;
				float num5;
				hConfig.memoriesTypePreset.GetSelectedColorInterpolated(out color, out color2, out color3, out num5, num2 * num3);
				num4 *= num5;
				float num6 = hConfig.scrollImageFade.ExtEvaluateNormalized(hConfig.scrollImageFadeTime, this.m_fScrollUpTime) * num4;
				float num7 = hConfig.scrollImageFade.ExtEvaluateNormalized(hConfig.scrollImageFadeTime, this.m_fScrollDownTime) * num4;
				float num8 = 0f;
				if (hConfig.scrollImageAnimationTime > 0f)
				{
					num8 = Mathf.Repeat(this.m_fTimeSinceMemoryTypeChange, hConfig.scrollImageAnimationTime) / hConfig.scrollImageAnimationTime;
				}
				float num9 = hConfig.scrollImageOffsetY + hConfig.scrollImageAnimation.Evaluate(num8);
				float num10 = hConfig.scrollImageAnimationAlpha.Evaluate(num8);
				if (num6 > 0f)
				{
					this.DrawBackground(hCommandBuffer, num6, hConfig.scrollImageOffsetX, hConfig.scrollImageOffsetY);
				}
				if (num7 > 0f)
				{
					this.DrawBackground(hCommandBuffer, num7, hConfig.scrollImageOffsetX, -hConfig.scrollImageOffsetY);
				}
				Vector3 vector = new Vector3(64f, 64f, 1f);
				vector.x = hConfig.scrollImageSize.x;
				vector.y = hConfig.scrollImageSize.y;
				MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
				hConfig.scrollImage.ApplyToBlock(shared, null);
				shared.SetColor(SGShaderParam.EmissiveColor, color2);
				shared.SetColor(SGShaderParam.EmissiveColor2, color3);
				if (num6 > 0f)
				{
					Matrix4x4 worldTransform_NoRounding = base.GetWorldTransform_NoRounding(new Vector3(hConfig.scrollImageOffsetX, num9, 0f), Quaternion.identity, vector);
					shared.SetFloat(SGShaderParam.AlphaScaler, num6 * num10);
					UIElement.DrawPropertyBlockWithImageMesh(hCommandBuffer, worldTransform_NoRounding, hConfig.memoriesTypeCloseMaterial, shared);
				}
				if (num7 > 0f)
				{
					Matrix4x4 worldTransform_NoRounding2 = base.GetWorldTransform_NoRounding(new Vector3(hConfig.scrollImageOffsetX, -num9, 0f), Quaternion.Euler(0f, 0f, 180f), vector);
					shared.SetFloat(SGShaderParam.AlphaScaler, num7 * num10);
					UIElement.DrawPropertyBlockWithImageMesh(hCommandBuffer, worldTransform_NoRounding2, hConfig.memoriesTypeCloseMaterial, shared);
				}
			}
		}
	}

	// Token: 0x06001515 RID: 5397 RVA: 0x000B3520 File Offset: 0x000B1720
	private void DrawBackground(CommandBuffer hCommandBuffer, float fAlpha, float fOffsetX, float fOffsetY)
	{
		ContemplateConfig config = this.GetConfig();
		fOffsetX -= config.scrollImageSize.x * 0.5f;
		float num = fOffsetX - config.scrollBGFadeDistance;
		float num2 = this.m_fViewWidth - num;
		Vector3 zero = Vector3.zero;
		Vector3 vector = new Vector3(num2, config.scrollBGHeight, 1f);
		Vector3 vector2 = new Vector3(num, fOffsetY);
		Vector3 vector3 = new Vector3(this.m_fViewWidth, fOffsetY);
		zero.x = Mathf.Lerp(vector2.x, vector3.x, 0.5f);
		zero.y = fOffsetY;
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		shared.SetVector("_RectWidthHeight", vector * this.m_fResolutionScaler);
		shared.SetFloat(SGShaderParam.AlphaScaler, fAlpha);
		shared.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
		Vector4 vector4;
		float num3;
		SGHelpers.Rendering.Utils.CalculateFadePlane(vector3 * this.m_fResolutionScaler, Vector3.left, config.scrollBGFadeDistance * this.m_fResolutionScaler, this.m_mLocalToWorldMatrix, out vector4, out num3);
		Vector4 vector5;
		float num4;
		SGHelpers.Rendering.Utils.CalculateFadePlane(vector2 * this.m_fResolutionScaler, Vector3.right, config.scrollBGFadeDistance * this.m_fResolutionScaler, this.m_mLocalToWorldMatrix, out vector5, out num4);
		shared.SetVector(SGGlyphString.ShaderParams.FadePlane0, vector5);
		shared.SetVector(SGGlyphString.ShaderParams.FadePlane1, vector4);
		shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance0, num4);
		shared.SetFloat(SGGlyphString.ShaderParams.FadePlaneDistance1, 0f);
		Matrix4x4 worldTransform_TranslateScale = base.GetWorldTransform_TranslateScale(zero, vector);
		hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMesh(), worldTransform_TranslateScale, SGFW.TextHandler.GetRectMaterial(), 0, 0, shared);
	}

	// Token: 0x06001516 RID: 5398 RVA: 0x000B36B8 File Offset: 0x000B18B8
	protected override void DrawInCommandBuffer_Internal(CommandBuffer hCommandBuffer)
	{
		this.Refresh();
		ContemplateConfig config = this.GetConfig();
		this.DrawBackground(hCommandBuffer, config);
		this.DrawMemoryTypeSelection(hCommandBuffer, config);
		this.DrawMemorySelection(hCommandBuffer, config);
	}

	// Token: 0x0400191E RID: 6430
	public ContemplateConfig contemplateConfig;

	// Token: 0x0400191F RID: 6431
	private ContemplateLogic m_hContemplateLogic;

	// Token: 0x04001920 RID: 6432
	private float m_fTimeSinceMemoryTypeChange = 1f;

	// Token: 0x04001921 RID: 6433
	private float m_fSubMenuAlphaInterpolationTimer = 1f;

	// Token: 0x04001922 RID: 6434
	private float m_fTime;

	// Token: 0x04001923 RID: 6435
	private float m_fScrollUpTime;

	// Token: 0x04001924 RID: 6436
	private float m_fScrollDownTime;

	// Token: 0x04001925 RID: 6437
	private SGGlyphCache.FontScaling m_nFontScaling = SGGlyphCache.FontScaling.GameViewResolution;

	// Token: 0x04001926 RID: 6438
	private UIElement_PhotographicMemory.SubMenu m_nCurrentSubMenu;

	// Token: 0x04001927 RID: 6439
	private int m_nMemoryTypeMenuIndex;

	// Token: 0x04001928 RID: 6440
	private UIElement_PhotographicMemory.MemoryTypeContentContainer[] m_hMemoryContainer = new UIElement_PhotographicMemory.MemoryTypeContentContainer[0];

	// Token: 0x04001929 RID: 6441
	private List<UIElement_PhotographicMemory.MenuOption> m_hActiveMemoryOptions = new List<UIElement_PhotographicMemory.MenuOption>(16);

	// Token: 0x0400192A RID: 6442
	private List<UIElement_PhotographicMemory.MenuOption> m_hPreActiveMemoryOptions = new List<UIElement_PhotographicMemory.MenuOption>(16);

	// Token: 0x0400192B RID: 6443
	private List<UIElement_PhotographicMemory.MenuOption> m_hPostActiveMemoryOptions = new List<UIElement_PhotographicMemory.MenuOption>(16);

	// Token: 0x0400192C RID: 6444
	private float m_fViewWidth;

	// Token: 0x0400192D RID: 6445
	private float m_fViewHeight;

	// Token: 0x0400192E RID: 6446
	private float m_fViewLeftSideOffset;

	// Token: 0x0400192F RID: 6447
	private float m_fViewfRightSideOffset;

	// Token: 0x04001930 RID: 6448
	private float m_fMemoryTypeSelectionWidth;

	// Token: 0x04001931 RID: 6449
	private float m_fMemoryTypeSelectionCenterOffset;

	// Token: 0x04001932 RID: 6450
	private float m_fMemorySelectionWidth;

	// Token: 0x04001933 RID: 6451
	private float m_fMemorySelectionCenterOffset;

	// Token: 0x04001934 RID: 6452
	private Matrix4x4 m_mCloseWorldTransform = Matrix4x4.identity;

	// Token: 0x04001935 RID: 6453
	private Matrix4x4 m_mMarkerWorldTransform = Matrix4x4.identity;

	// Token: 0x04001936 RID: 6454
	private Vector3 m_vCloseMemoriesOffset = Vector3.zero;

	// Token: 0x04001937 RID: 6455
	private Vector3 m_vFirstMemoryTypeOffset = Vector3.zero;

	// Token: 0x02000457 RID: 1111
	public enum MemoryAction
	{
		// Token: 0x04002B9B RID: 11163
		None,
		// Token: 0x04002B9C RID: 11164
		Back,
		// Token: 0x04002B9D RID: 11165
		ShowInteract,
		// Token: 0x04002B9E RID: 11166
		ShowDocument,
		// Token: 0x04002B9F RID: 11167
		ShowAdventureMemory,
		// Token: 0x04002BA0 RID: 11168
		ShowMapMemory
	}

	// Token: 0x02000458 RID: 1112
	public enum SubMenu
	{
		// Token: 0x04002BA2 RID: 11170
		MemoryType,
		// Token: 0x04002BA3 RID: 11171
		Memory
	}

	// Token: 0x02000459 RID: 1113
	private static class NumberToString
	{
		// Token: 0x0600200A RID: 8202 RVA: 0x000F7854 File Offset: 0x000F5A54
		public static string GetNumber(int nNumber)
		{
			int num = nNumber + 1;
			if (UIElement_PhotographicMemory.NumberToString.l_hStrings.Length < num)
			{
				int num2 = UIElement_PhotographicMemory.NumberToString.l_hStrings.Length;
				Array.Resize<string>(ref UIElement_PhotographicMemory.NumberToString.l_hStrings, num);
				int i = num2;
				int num3 = UIElement_PhotographicMemory.NumberToString.l_hStrings.Length;
				while (i < num3)
				{
					UIElement_PhotographicMemory.NumberToString.l_hStrings[i] = i.ToString();
					i++;
				}
			}
			return UIElement_PhotographicMemory.NumberToString.l_hStrings[nNumber];
		}

		// Token: 0x04002BA4 RID: 11172
		private static string[] l_hStrings = new string[]
		{
			"0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
			"10", "11", "12", "13", "14", "15", "16", "17", "18", "19",
			"20", "21", "22", "23", "24", "25", "26", "27", "28", "29",
			"30", "31", "32", "33", "34", "35", "36", "37", "38", "39",
			"40", "41", "42", "43", "44", "45", "46", "47", "48", "49"
		};
	}

	// Token: 0x0200045A RID: 1114
	private class MemoryTypeContentContainer
	{
		// Token: 0x0600200C RID: 8204 RVA: 0x000F7A7E File Offset: 0x000F5C7E
		public void ReleaseStrings()
		{
			this.m_hMenuOption.ReleaseGlyphString();
		}

		// Token: 0x0600200D RID: 8205 RVA: 0x000F7A8B File Offset: 0x000F5C8B
		public void SetMemoryType(ContemplateLogic.MemoryType hMemoryType)
		{
			this.m_hMemoryType = hMemoryType;
			this.m_hActiveItemIndices.Capacity = Mathf.Max(this.m_hActiveItemIndices.Capacity, this.m_hMemoryType.memories.Count);
		}

		// Token: 0x0600200E RID: 8206 RVA: 0x000F7AC0 File Offset: 0x000F5CC0
		public bool HasNewMemory()
		{
			int i = 0;
			int memoryCount = this.GetMemoryCount();
			while (i < memoryCount)
			{
				PhotographicMemoryItem memoryByIndex = this.GetMemoryByIndex(i);
				if (memoryByIndex != null && memoryByIndex.IsNew())
				{
					return true;
				}
				i++;
			}
			return false;
		}

		// Token: 0x0600200F RID: 8207 RVA: 0x000F7AF8 File Offset: 0x000F5CF8
		public void CacheMemoryInfo(ContemplateConfig hConfig)
		{
			this.m_nRememberedState = UIElement_PhotographicMemory.MemoryTypeContentContainer.RememberedState.Unknown;
			this.HasRememberedItem();
			this.m_hActiveItemIndices.Clear();
			if (hConfig.unretrievedMemoriesVisualMode == ContemplateConfig.UnretrievedVisualMode.ShowGrouped)
			{
				int i = 0;
				int count = this.m_hMemoryType.memories.Count;
				while (i < count)
				{
					if (UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(this.m_hMemoryType.memories[i]))
					{
						this.m_hActiveItemIndices.Add(i);
					}
					i++;
				}
				int j = 0;
				int count2 = this.m_hMemoryType.memories.Count;
				while (j < count2)
				{
					if (!UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(this.m_hMemoryType.memories[j]))
					{
						this.m_hActiveItemIndices.Add(j);
					}
					j++;
				}
				return;
			}
			int k = 0;
			int count3 = this.m_hMemoryType.memories.Count;
			while (k < count3)
			{
				if (UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(this.m_hMemoryType.memories[k]) || hConfig.AreUnretrievedMemoriesVisible())
				{
					this.m_hActiveItemIndices.Add(k);
				}
				k++;
			}
		}

		// Token: 0x06002010 RID: 8208 RVA: 0x000F7BFE File Offset: 0x000F5DFE
		public string GetMemoryTypeName()
		{
			return this.m_hMemoryType.GetName();
		}

		// Token: 0x06002011 RID: 8209 RVA: 0x000F7C0C File Offset: 0x000F5E0C
		public int GetTopShownIndexRelativeSelectedIndex()
		{
			int i = this.m_nNextTopShowIndex;
			int memoryCount = this.GetMemoryCount();
			while (i > this.m_nSelectedIndex)
			{
				i -= memoryCount;
			}
			return i;
		}

		// Token: 0x06002012 RID: 8210 RVA: 0x000F7C37 File Offset: 0x000F5E37
		public int GetMemoryCount()
		{
			return this.m_hActiveItemIndices.Count;
		}

		// Token: 0x06002013 RID: 8211 RVA: 0x000F7C44 File Offset: 0x000F5E44
		public PhotographicMemoryItem GetMemoryByIndex(int nIndex)
		{
			if (nIndex < this.m_hActiveItemIndices.Count && nIndex >= 0)
			{
				nIndex = this.m_hActiveItemIndices[nIndex];
				if (nIndex < this.m_hMemoryType.memories.Count)
				{
					return this.m_hMemoryType.memories[nIndex];
				}
			}
			return null;
		}

		// Token: 0x06002014 RID: 8212 RVA: 0x000F7C97 File Offset: 0x000F5E97
		public bool GetSelected(out PhotographicMemoryItem hSelected)
		{
			hSelected = this.GetMemoryByIndex(this.m_nSelectedIndex);
			return hSelected != null;
		}

		// Token: 0x06002015 RID: 8213 RVA: 0x000F7CAC File Offset: 0x000F5EAC
		public bool HasRememberedItem()
		{
			if (this.m_nRememberedState == UIElement_PhotographicMemory.MemoryTypeContentContainer.RememberedState.Unknown)
			{
				this.m_nRememberedState = UIElement_PhotographicMemory.MemoryTypeContentContainer.RememberedState.No;
				int i = 0;
				int count = this.m_hMemoryType.memories.Count;
				while (i < count)
				{
					PhotographicMemoryItem photographicMemoryItem = this.m_hMemoryType.memories[i];
					if (photographicMemoryItem != null && UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(photographicMemoryItem))
					{
						this.m_nRememberedState = UIElement_PhotographicMemory.MemoryTypeContentContainer.RememberedState.Yes;
						break;
					}
					i++;
				}
			}
			return this.m_nRememberedState == UIElement_PhotographicMemory.MemoryTypeContentContainer.RememberedState.Yes;
		}

		// Token: 0x06002016 RID: 8214 RVA: 0x000F7D15 File Offset: 0x000F5F15
		public static bool IsRemembered(PhotographicMemoryItem hItem)
		{
			return hItem.IsRemembered();
		}

		// Token: 0x06002017 RID: 8215 RVA: 0x000F7D20 File Offset: 0x000F5F20
		public int GetDefaultSelectedMemoryIndex()
		{
			int num;
			if (this.GetNextSelectableIndex(0, 1, out num))
			{
				return num;
			}
			return 0;
		}

		// Token: 0x06002018 RID: 8216 RVA: 0x000F7D3C File Offset: 0x000F5F3C
		public bool CanMoveInDir(int nSearchStart, bool bUp)
		{
			if (bUp)
			{
				int i = 0;
				int count = this.m_hActiveItemIndices.Count;
				while (i < count)
				{
					int num = nSearchStart - i;
					if (num < 0)
					{
						return false;
					}
					PhotographicMemoryItem memoryByIndex = this.GetMemoryByIndex(num);
					if (memoryByIndex != null && UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(memoryByIndex))
					{
						return true;
					}
					i++;
				}
			}
			else
			{
				int j = 0;
				int count2 = this.m_hActiveItemIndices.Count;
				while (j < count2)
				{
					int num2 = nSearchStart + j;
					if (num2 >= this.m_hActiveItemIndices.Count)
					{
						return false;
					}
					PhotographicMemoryItem memoryByIndex2 = this.GetMemoryByIndex(num2);
					if (memoryByIndex2 != null && UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(memoryByIndex2))
					{
						return true;
					}
					j++;
				}
			}
			return false;
		}

		// Token: 0x06002019 RID: 8217 RVA: 0x000F7DD4 File Offset: 0x000F5FD4
		public bool GetNextSelectableIndex(int nSearchStart, int nSearchDir, out int nUnClampedIndex)
		{
			nUnClampedIndex = 0;
			if (nSearchDir < 0)
			{
				int i = 0;
				int count = this.m_hActiveItemIndices.Count;
				while (i < count)
				{
					int num = nSearchStart - i;
					if (num < 0)
					{
						num += count;
					}
					PhotographicMemoryItem memoryByIndex = this.GetMemoryByIndex(num);
					if (memoryByIndex != null && UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(memoryByIndex))
					{
						nUnClampedIndex = nSearchStart - i;
						return true;
					}
					i++;
				}
			}
			else
			{
				int j = 0;
				int count2 = this.m_hActiveItemIndices.Count;
				while (j < count2)
				{
					int num2 = (nSearchStart + j) % count2;
					PhotographicMemoryItem memoryByIndex2 = this.GetMemoryByIndex(num2);
					if (memoryByIndex2 != null && UIElement_PhotographicMemory.MemoryTypeContentContainer.IsRemembered(memoryByIndex2))
					{
						nUnClampedIndex = nSearchStart + j;
						return true;
					}
					j++;
				}
			}
			return false;
		}

		// Token: 0x0600201A RID: 8218 RVA: 0x000F7E6F File Offset: 0x000F606F
		public void SyncRenderDataSize()
		{
			if (this.m_hRenderData.Length < this.m_hActiveItemIndices.Count)
			{
				this.m_hRenderData = new UIElement_PhotographicMemory.MemoryTypeContentContainer.RenderData[this.m_hActiveItemIndices.Count];
			}
		}

		// Token: 0x0600201B RID: 8219 RVA: 0x000F7E9C File Offset: 0x000F609C
		public float GetSelectionInterpolation(int nIndex, ContemplateConfig hContemplateConfig)
		{
			if (nIndex >= 0 && nIndex < this.m_hRenderData.Length)
			{
				float num = Mathf.Max(hContemplateConfig.memoriesMemorySelectedFadeTime, 0.0001f);
				return Mathf.Clamp01(this.m_hRenderData[nIndex].m_fSelectionTime / num);
			}
			return 0f;
		}

		// Token: 0x0600201C RID: 8220 RVA: 0x000F7EE8 File Offset: 0x000F60E8
		public void Update(float fDeltaTime, ContemplateConfig hContemplateConfig)
		{
			this.SyncRenderDataSize();
			int i = 0;
			int num = this.m_hRenderData.Length;
			while (i < num)
			{
				if (hContemplateConfig.memoriesMemoryOnlyFadeIn)
				{
					if (i == this.m_nSelectedIndex)
					{
						this.m_hRenderData[i].m_fSelectionTime = Mathf.Clamp(this.m_hRenderData[i].m_fSelectionTime + fDeltaTime, 0f, hContemplateConfig.memoriesMemorySelectedFadeTime);
					}
					else
					{
						this.m_hRenderData[i].m_fSelectionTime = 0f;
					}
				}
				else
				{
					float num2 = ((i == this.m_nSelectedIndex) ? 1f : (-1f));
					this.m_hRenderData[i].m_fSelectionTime = Mathf.Clamp(this.m_hRenderData[i].m_fSelectionTime + num2 * fDeltaTime, 0f, hContemplateConfig.memoriesMemorySelectedFadeTime);
				}
				i++;
			}
		}

		// Token: 0x0600201D RID: 8221 RVA: 0x000F7FC4 File Offset: 0x000F61C4
		public void Clear(int nDefaultSelectedIndex, ContemplateConfig hContemplateConfig)
		{
			if (nDefaultSelectedIndex >= 0)
			{
				this.m_nSelectedIndex = Mathf.Clamp(nDefaultSelectedIndex, 0, this.m_hActiveItemIndices.Count - 1);
				if (this.m_hActiveItemIndices.Count == 0)
				{
					this.m_nSelectedIndex = 0;
				}
				if (this.m_hActiveItemIndices.Count <= hContemplateConfig.memoriesMemoryCount)
				{
					this.m_nNextTopShowIndex = 0;
				}
				else if (hContemplateConfig.memoriesWrapMode == ContemplateConfig.WrapMode.Visual)
				{
					this.m_nNextTopShowIndex = this.m_nSelectedIndex - (hContemplateConfig.memoriesMemoryScrollStart - 1);
					this.m_nNextTopShowIndex = (this.m_nNextTopShowIndex + this.m_hActiveItemIndices.Count) % this.m_hActiveItemIndices.Count;
				}
				else
				{
					this.m_nNextTopShowIndex = Mathf.Max(0, Mathf.Min(this.m_nSelectedIndex + hContemplateConfig.memoriesMemoryScrollStart, this.m_hActiveItemIndices.Count) - hContemplateConfig.memoriesMemoryCount);
				}
			}
			this.SyncRenderDataSize();
			int i = 0;
			int num = this.m_hRenderData.Length;
			while (i < num)
			{
				this.m_hRenderData[i].m_fSelectionTime = ((i == this.m_nSelectedIndex) ? hContemplateConfig.memoriesMemorySelectedFadeTime : 0f);
				i++;
			}
		}

		// Token: 0x04002BA5 RID: 11173
		public int m_nNextTopShowIndex;

		// Token: 0x04002BA6 RID: 11174
		public int m_nSelectedIndex;

		// Token: 0x04002BA7 RID: 11175
		public UIElement_PhotographicMemory.MenuOption m_hMenuOption = new UIElement_PhotographicMemory.MenuOption();

		// Token: 0x04002BA8 RID: 11176
		public ContemplateLogic.MemoryType m_hMemoryType = new ContemplateLogic.MemoryType
		{
			memoryTypeName = "Invalid"
		};

		// Token: 0x04002BA9 RID: 11177
		private List<int> m_hActiveItemIndices = new List<int>();

		// Token: 0x04002BAA RID: 11178
		public UIElement_PhotographicMemory.MemoryTypeContentContainer.RenderData[] m_hRenderData = new UIElement_PhotographicMemory.MemoryTypeContentContainer.RenderData[0];

		// Token: 0x04002BAB RID: 11179
		private UIElement_PhotographicMemory.MemoryTypeContentContainer.RememberedState m_nRememberedState = UIElement_PhotographicMemory.MemoryTypeContentContainer.RememberedState.Unknown;

		// Token: 0x02000531 RID: 1329
		public struct RenderData
		{
			// Token: 0x04002FF7 RID: 12279
			public float m_fSelectionTime;
		}

		// Token: 0x02000532 RID: 1330
		private enum RememberedState
		{
			// Token: 0x04002FF9 RID: 12281
			Unknown = -1,
			// Token: 0x04002FFA RID: 12282
			No,
			// Token: 0x04002FFB RID: 12283
			Yes
		}
	}

	// Token: 0x0200045B RID: 1115
	private class MenuOption
	{
		// Token: 0x0600201F RID: 8223 RVA: 0x000F812A File Offset: 0x000F632A
		public void SetIndex(int nIndex)
		{
			if (this.m_nLastIndex != nIndex)
			{
				this.m_hDrawString.ReleaseString();
			}
			this.m_nLastIndex = nIndex;
		}

		// Token: 0x06002020 RID: 8224 RVA: 0x000F8147 File Offset: 0x000F6347
		public float GetHeightDynamic()
		{
			return this.m_hDrawString.GetTextHeightDynamic();
		}

		// Token: 0x06002021 RID: 8225 RVA: 0x000F8154 File Offset: 0x000F6354
		public void UpdateText(string sText, ref float fOffset, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bUseDynamicScaling)
		{
			this.m_hDrawString.UpdateString(sText, ref fOffset, hTextPreset, fTextRectWidth, nFontScaling, bUseDynamicScaling);
		}

		// Token: 0x06002022 RID: 8226 RVA: 0x000F816C File Offset: 0x000F636C
		public void UpdateText(string sTextA, string sTextB, ref float fOffset, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bUseDynamicScaling)
		{
			SGHelpers.SharedLists.l_hStringList.Clear();
			SGHelpers.SharedLists.l_hStringList.Add(sTextA);
			SGHelpers.SharedLists.l_hStringList.Add(sTextB);
			this.m_hDrawString.UpdateString(SGHelpers.SharedLists.l_hStringList, ref fOffset, hTextPreset, fTextRectWidth, nFontScaling, bUseDynamicScaling);
			SGHelpers.SharedLists.l_hStringList.Clear();
		}

		// Token: 0x06002023 RID: 8227 RVA: 0x000F81BC File Offset: 0x000F63BC
		public void UpdateText(List<string> hStrings, ref float fOffset, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bUseDynamicScaling)
		{
			this.m_hDrawString.UpdateString(hStrings, ref fOffset, hTextPreset, fTextRectWidth, nFontScaling, bUseDynamicScaling);
		}

		// Token: 0x06002024 RID: 8228 RVA: 0x000F81D2 File Offset: 0x000F63D2
		public SGGlyphString GetGlyphStringInstance()
		{
			if (this.m_hDrawString != null)
			{
				return this.m_hDrawString.GetGlyphStringInstance();
			}
			return null;
		}

		// Token: 0x06002025 RID: 8229 RVA: 0x000F81E9 File Offset: 0x000F63E9
		public void ReleaseGlyphString()
		{
			this.m_hDrawString.ReleaseString();
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x000F81F6 File Offset: 0x000F63F6
		public void SetWorldTransform(ref Matrix4x4 mWorldTransform)
		{
			this.m_mWorldTransform = mWorldTransform;
		}

		// Token: 0x06002027 RID: 8231 RVA: 0x000F8204 File Offset: 0x000F6404
		public void SetOffsetX(float fOffsetX)
		{
			this.m_hDrawString.SetOffsetX(fOffsetX);
		}

		// Token: 0x06002028 RID: 8232 RVA: 0x000F8212 File Offset: 0x000F6412
		public void DrawInCommandBuffer(float fAlphaScaler, CommandBuffer hCommandBuffer, ContemplateConfig hConfig, float fDynamicToScreenScaler)
		{
			if (this.m_hDrawString.HasStringInstance())
			{
				this.m_hDrawString.UpdateWorldTransform(ref this.m_mWorldTransform, fDynamicToScreenScaler);
				this.m_hDrawString.SetAlpha(fAlphaScaler);
				this.m_hDrawString.DrawInCommandBuffer(hCommandBuffer);
			}
		}

		// Token: 0x04002BAC RID: 11180
		public SGGlyphString.DynamicDrawString m_hDrawString = new SGGlyphString.DynamicDrawString();

		// Token: 0x04002BAD RID: 11181
		public Matrix4x4 m_mWorldTransform = Matrix4x4.identity;

		// Token: 0x04002BAE RID: 11182
		private int m_nLastIndex = -1;
	}

	// Token: 0x0200045C RID: 1116
	private enum FadeMode
	{
		// Token: 0x04002BB0 RID: 11184
		None = -1,
		// Token: 0x04002BB1 RID: 11185
		Auto,
		// Token: 0x04002BB2 RID: 11186
		IndexBasedIn,
		// Token: 0x04002BB3 RID: 11187
		IndexBasedOut
	}
}
