using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x02000197 RID: 407
[CreateAssetMenu(fileName = "New Ingame Menu Page", menuName = "Perspective Asset/Ingame Menu Page", order = -500)]
public class UIElement_MenuSystem_MenuPage : ScriptableObject
{
	// Token: 0x060014AD RID: 5293 RVA: 0x000AE96C File Offset: 0x000ACB6C
	public static bool IsMenuOptionTypeMultiSelect(UIElement_MenuSystem_MenuPage.MenuOptionType nOptionType)
	{
		return nOptionType == UIElement_MenuSystem_MenuPage.MenuOptionType.MultiOption || (nOptionType >= UIElement_MenuSystem_MenuPage.MenuOptionType.SettingVibration && nOptionType <= UIElement_MenuSystem_MenuPage.MenuOptionType.SettingLanguage) || nOptionType == UIElement_MenuSystem_MenuPage.MenuOptionType.GameplayFlagToggle || nOptionType == UIElement_MenuSystem_MenuPage.MenuOptionType.SettingAudioCaptions;
	}

	// Token: 0x060014AE RID: 5294 RVA: 0x000AE994 File Offset: 0x000ACB94
	private UIElement_MenuSystem_Config GetMenuConfig()
	{
		if (!(this.menuConfigOverride != null))
		{
			return this.m_hMenuParent.menuConfig;
		}
		return this.menuConfigOverride;
	}

	// Token: 0x060014AF RID: 5295 RVA: 0x000AE9B8 File Offset: 0x000ACBB8
	private void SyncMenuOptionsFromSettings()
	{
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			UIElement_MenuSystem_MenuPage.MenuOption menuOption = this.menuOptions[i];
			if (menuOption.IsMultiEntry())
			{
				if (menuOption.menuAction == UIElement_MenuSystem_MenuPage.MenuOptionType.SettingResolution)
				{
					UIElement_MenuSystem_AutoFillOptions.ReInitResolutions();
				}
				List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> multiOptions = menuOption.GetMultiOptions();
				int j = 0;
				int count2 = multiOptions.Count;
				while (j < count2)
				{
					bool flag = false;
					UIElement_MenuSystem_MenuPage.MultiOptionEntry multiOptionEntry = multiOptions[j];
					switch (multiOptionEntry.m_nInternalMultiOptionType)
					{
					case UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Vibration_Autofill:
					{
						CommonSettingsComponent commonSettingsComponent;
						if (SGFW.GameProfile.GetSaveComponent<CommonSettingsComponent>(out commonSettingsComponent))
						{
							flag = commonSettingsComponent.Vibration == (CommonSettingsComponent.VibrationSetting)multiOptionEntry.m_nUserData0;
						}
						break;
					}
					case UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Resolution_Autofill:
						flag = multiOptionEntry.m_nUserData0 == Screen.width && multiOptionEntry.m_nUserData1 == Screen.height;
						break;
					case UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Language_Autofill:
						flag = multiOptionEntry.m_nUserData0 == (int)SGTextHandler.GetCurrentLanguage();
						break;
					case UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.On:
					case UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Off:
					{
						UIElement_MenuSystem_MenuPage.MenuOptionType menuAction = menuOption.menuAction;
						if (menuAction != UIElement_MenuSystem_MenuPage.MenuOptionType.SettingFullScreen)
						{
							CommonSettingsComponent commonSettingsComponent2;
							if (menuAction != UIElement_MenuSystem_MenuPage.MenuOptionType.SettingAudioCaptions)
							{
								if (menuAction == UIElement_MenuSystem_MenuPage.MenuOptionType.GameplayFlagToggle)
								{
									int num = (InteractHandler.Instance.HasFlag(menuOption.menuOptionUserString) ? 1 : 0);
									flag = multiOptionEntry.m_nUserData0 == num;
								}
							}
							else if (SGFW.GameProfile.GetSaveComponent<CommonSettingsComponent>(out commonSettingsComponent2))
							{
								int num2 = (commonSettingsComponent2.AudioCaptions ? 1 : 0);
								flag = multiOptionEntry.m_nUserData0 == num2;
							}
						}
						else
						{
							int num3 = (Screen.fullScreen ? 1 : 0);
							flag = multiOptionEntry.m_nUserData0 == num3;
						}
						break;
					}
					}
					if (flag || (multiOptionEntry.m_nInternalMultiOptionType == UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Resolution_Autofill && j == 0))
					{
						menuOption.m_hMultiOptionNavigator.SetNumOptions(multiOptions.Count, 0);
						menuOption.m_hMultiOptionNavigator.SetSelectedIndex(j);
						if (flag)
						{
							break;
						}
					}
					j++;
				}
			}
			i++;
		}
	}

	// Token: 0x060014B0 RID: 5296 RVA: 0x000AEB90 File Offset: 0x000ACD90
	public void GetActiveMultiOptions(List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> hEntries)
	{
		hEntries.Clear();
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			UIElement_MenuSystem_MenuPage.MenuOption menuOption = this.menuOptions[i];
			if (menuOption.IsEnabled() && menuOption.IsMultiEntry())
			{
				int selectedIndex = menuOption.m_hMultiOptionNavigator.GetSelectedIndex();
				List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> multiOptions = menuOption.GetMultiOptions();
				if (selectedIndex >= 0 && selectedIndex < multiOptions.Count)
				{
					multiOptions[selectedIndex].m_hTempParent = menuOption;
					hEntries.Add(multiOptions[selectedIndex]);
				}
			}
			i++;
		}
	}

	// Token: 0x060014B1 RID: 5297 RVA: 0x000AEC18 File Offset: 0x000ACE18
	public void CollectGotoPages(List<UIElement_MenuSystem_MenuPage> hMenuPages)
	{
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			UIElement_MenuSystem_MenuPage.MenuOption menuOption = this.menuOptions[i];
			if (menuOption.menuAction == UIElement_MenuSystem_MenuPage.MenuOptionType.GoToMenuPage && menuOption.gotoPage != null)
			{
				hMenuPages.AddUnique(menuOption.gotoPage);
			}
			i++;
		}
	}

	// Token: 0x060014B2 RID: 5298 RVA: 0x000AEC70 File Offset: 0x000ACE70
	private int GetNumSelectableOptions()
	{
		int num = 0;
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			if (this.menuOptions[i].IsSelectable())
			{
				num++;
			}
			i++;
		}
		return num;
	}

	// Token: 0x060014B3 RID: 5299 RVA: 0x000AECB0 File Offset: 0x000ACEB0
	private UIElement_MenuSystem_MenuPage.MenuOption GetSelectableOptionFromIndex(int nIndex)
	{
		int num = 0;
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			if (this.menuOptions[i].IsSelectable())
			{
				if (nIndex == num)
				{
					return this.menuOptions[i];
				}
				num++;
			}
			i++;
		}
		return null;
	}

	// Token: 0x060014B4 RID: 5300 RVA: 0x000AED00 File Offset: 0x000ACF00
	public void RuntimeInit(UIElement_MenuSystem hMenuParent)
	{
		if (this.m_hMenuParent == null)
		{
			this.m_hMenuParent = hMenuParent;
			this.m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Wrap);
			this.m_hMenuNavigator.SetNumOptions(0, this.GetNumSelectableOptions());
			int i = 0;
			int count = this.menuOptions.Count;
			while (i < count)
			{
				this.menuOptions[i].RuntimeInit();
				i++;
			}
		}
	}

	// Token: 0x060014B5 RID: 5301 RVA: 0x000AED69 File Offset: 0x000ACF69
	public void ResetMenuSystem(UIElement_MenuSystem hMenuParent)
	{
		this.m_hMenuParent = hMenuParent;
		this.m_hMenuNavigator.SetSelectedIndex(0);
		this.m_fSelectionTime = 0f;
	}

	// Token: 0x060014B6 RID: 5302 RVA: 0x000AED8C File Offset: 0x000ACF8C
	private bool ExecuteActionIfAvailable(UIElement_MenuSystem_MenuPage.MenuOptionType nAction)
	{
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			if (this.menuOptions[i].IsEnabled() && this.menuOptions[i].menuAction == nAction)
			{
				this.m_hMenuParent.ExecuteMenuOption(this, this.menuOptions[i]);
				return true;
			}
			i++;
		}
		return false;
	}

	// Token: 0x060014B7 RID: 5303 RVA: 0x000AEDF4 File Offset: 0x000ACFF4
	public void OnUpdate(float fDeltaTime, bool bIgnoreInput)
	{
		UIElement_MenuSystem_Config menuConfig = this.GetMenuConfig();
		this.m_fSelectionTime += fDeltaTime;
		if (!bIgnoreInput && this.m_hMenuNavigator.Update(fDeltaTime))
		{
			this.m_fSelectionTime = 0f;
			this.m_hMenuParent.OnChangeMenuSelectionFeedback();
		}
		bool flag = Input.GetKeyDown(KeyCode.Backspace);
		bool flag2 = Input.GetKeyDown(KeyCode.Escape);
		bool flag3 = SGFW.GameInput.GetButtonDown("Interact");
		if (bIgnoreInput)
		{
			flag2 = false;
			flag = false;
			flag3 = false;
		}
		int num = 0;
		int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
		if (!this.m_bFirstFrame)
		{
			int i = 0;
			int count = this.menuOptions.Count;
			while (i < count)
			{
				UIElement_MenuSystem_MenuPage.MenuOption menuOption = this.menuOptions[i];
				if (menuOption.IsSelectable())
				{
					if (selectedIndex == num)
					{
						menuOption.OnUpdate(fDeltaTime, this.m_hMenuParent, bIgnoreInput);
						menuOption.TickSelectionTime(fDeltaTime, menuConfig);
					}
					else
					{
						menuOption.TickSelectionTime(-fDeltaTime, menuConfig);
					}
					num++;
				}
				i++;
			}
		}
		if (!this.m_bFirstFrame && (flag || flag2))
		{
			if (this.ExecuteActionIfAvailable(UIElement_MenuSystem_MenuPage.MenuOptionType.Back))
			{
				return;
			}
			if (this.m_hMenuParent.isIngameMenu && this.ExecuteActionIfAvailable(UIElement_MenuSystem_MenuPage.MenuOptionType.ReturnToGame))
			{
				return;
			}
		}
		if (!this.m_bFirstFrame && flag3)
		{
			UIElement_MenuSystem_MenuPage.MenuOption selectableOptionFromIndex = this.GetSelectableOptionFromIndex(this.m_hMenuNavigator.GetSelectedIndex());
			if (selectableOptionFromIndex != null)
			{
				this.m_hMenuParent.ExecuteMenuOption(this, selectableOptionFromIndex);
			}
		}
		this.m_bFirstFrame = false;
	}

	// Token: 0x060014B8 RID: 5304 RVA: 0x000AEF4C File Offset: 0x000AD14C
	public void OnHide(bool bClearSelection)
	{
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			this.menuOptions[i].ReleaseAllStrings();
			i++;
		}
		if (bClearSelection)
		{
			this.m_hMenuNavigator.SetSelectedIndex(0);
		}
	}

	// Token: 0x060014B9 RID: 5305 RVA: 0x000AEF94 File Offset: 0x000AD194
	public void OnShow()
	{
		this.m_hMenuNavigator.SetNumOptions(0, this.GetNumSelectableOptions());
		this.m_bFirstFrame = true;
		this.m_fScrolling = 0f;
		this.m_fSelectionTime = 0f;
		if (this.m_hMenuParent != null)
		{
			this.Refresh(this.m_hMenuParent.GetFontScaling());
		}
		this.SyncMenuOptionsFromSettings();
		float menuOptionFadeTime = this.GetMenuConfig().menuOptionFadeTime;
		int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
		int num = 0;
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			UIElement_MenuSystem_MenuPage.MenuOption menuOption = this.menuOptions[i];
			menuOption.OnMenuShown();
			menuOption.SetSelectionTime(0f, menuOptionFadeTime);
			if (menuOption.IsSelectable())
			{
				if (selectedIndex == num)
				{
					menuOption.SetSelectionTime(menuOptionFadeTime, menuOptionFadeTime);
				}
				num++;
			}
			i++;
		}
	}

	// Token: 0x060014BA RID: 5306 RVA: 0x000AF068 File Offset: 0x000AD268
	private void Refresh(SGGlyphCache.FontScaling nFontScaling)
	{
		UIElement_MenuSystem_Config menuConfig = this.GetMenuConfig();
		float fWidth = UIElement.GetViewResolutionInfo(true, this.m_hMenuParent.GetParentView()).m_fWidth;
		float resolutionScaler = this.m_hMenuParent.GetResolutionScaler();
		bool autoScaleContent = this.m_hMenuParent.autoScaleContent;
		float num = 0f;
		float num2 = 0f;
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			UIElement_MenuSystem_MenuPage.MenuOption menuOption = this.menuOptions[i];
			num2 = ((menuOption.menuAction == UIElement_MenuSystem_MenuPage.MenuOptionType.Header) ? menuConfig.headerSpacing : menuConfig.optionSpacing);
			menuOption.UpdateString(menuConfig, ref num, menuConfig.optionPreset, fWidth, nFontScaling, autoScaleContent);
			i++;
		}
		num -= num2;
		TextPreset optionPreset = menuConfig.optionPreset;
		Vector3 zero = Vector3.zero;
		zero.y = num * 0.5f;
		float num3 = 864f;
		float num4 = num3 * 0.5f;
		if (menuConfig.useCustomAnchor)
		{
			zero.y -= menuConfig.customAnchorOffset;
			SGAlignmentVertical sgalignmentVertical = menuConfig.customAnchor;
			if (sgalignmentVertical != SGAlignmentVertical.Top)
			{
				if (sgalignmentVertical == SGAlignmentVertical.Bottom)
				{
					zero.y = -num4;
				}
			}
			else
			{
				zero.y = num4;
			}
			zero.y -= menuConfig.customAnchorOffset;
			sgalignmentVertical = optionPreset.textAligmentV;
			if (sgalignmentVertical != SGAlignmentVertical.Top)
			{
				if (sgalignmentVertical == SGAlignmentVertical.Bottom)
				{
					zero.y += num * 0.5f;
				}
			}
			else
			{
				zero.y -= num * 0.5f;
			}
		}
		else
		{
			SGAlignmentVertical sgalignmentVertical = optionPreset.textAligmentV;
			if (sgalignmentVertical != SGAlignmentVertical.Top)
			{
				if (sgalignmentVertical == SGAlignmentVertical.Bottom)
				{
					zero.y = -num4 + num;
				}
			}
			else
			{
				zero.y = num4;
			}
		}
		zero.x = Mathf.Round(zero.x);
		zero.y = Mathf.Round(zero.y);
		UIElement_MenuSystem_MenuPage.MenuOption selected = this.GetSelected();
		if (selected != null)
		{
			zero.y = Mathf.Min(num4, zero.y);
			Vector2 contentOffsets = selected.GetContentOffsets();
			if (contentOffsets.x < this.m_fScrolling)
			{
				this.m_fScrolling = contentOffsets.x;
			}
			else if (contentOffsets.y > this.m_fScrolling + num3)
			{
				this.m_fScrolling = contentOffsets.y - num3;
			}
			zero.y += this.m_fScrolling;
		}
		Matrix4x4 worldTransform_Translate = this.m_hMenuParent.GetWorldTransform_Translate(zero);
		TextPreset optionPreset2 = menuConfig.optionPreset;
		TextPreset optionPreset3 = menuConfig.optionPreset;
		int num5 = 0;
		int j = 0;
		int count2 = this.menuOptions.Count;
		while (j < count2)
		{
			UIElement_MenuSystem_MenuPage.MenuOption menuOption2 = this.menuOptions[j];
			if (menuOption2.IsEnabled())
			{
				float colorLerpValue = menuOption2.GetColorLerpValue(menuConfig);
				menuOption2.SetMultiOptionsColors(optionPreset3, colorLerpValue, menuConfig);
				Color color;
				Color color2;
				Color color3;
				float num6;
				optionPreset2.GetSelectedColorInterpolated(out color, out color2, out color3, out num6, menuConfig.GetSelectionFadeInterpolationLerp(colorLerpValue));
				menuOption2.SetEmissiveColors(color2, color3);
				menuOption2.UpdateWorldTransform(ref worldTransform_Translate, resolutionScaler);
				if (menuOption2.IsSelectable())
				{
					num5++;
				}
			}
			j++;
		}
	}

	// Token: 0x060014BB RID: 5307 RVA: 0x000AF358 File Offset: 0x000AD558
	private UIElement_MenuSystem_MenuPage.MenuOption GetSelected()
	{
		int num = 0;
		int selectedIndex = this.m_hMenuNavigator.GetSelectedIndex();
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			UIElement_MenuSystem_MenuPage.MenuOption menuOption = this.menuOptions[i];
			if (menuOption.IsEnabled() && menuOption.IsSelectable())
			{
				if (selectedIndex == num)
				{
					return menuOption;
				}
				num++;
			}
			i++;
		}
		return null;
	}

	// Token: 0x060014BC RID: 5308 RVA: 0x000AF3B8 File Offset: 0x000AD5B8
	public void OnMenuSystemDestroyed()
	{
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			this.menuOptions[i].ReleaseAllStrings();
			i++;
		}
		this.m_hMenuParent = null;
	}

	// Token: 0x060014BD RID: 5309 RVA: 0x000AF3F8 File Offset: 0x000AD5F8
	private static void CalculateFadeShaderParams(Transform hTransform, float fScaling, out Vector4 vTopPlane, out Vector4 vBottomPlane, out float fWorldFadeDistance)
	{
		float num = 540f;
		float num2 = 432f;
		Vector3 vector = hTransform.TransformPoint(new Vector3(0f, -num * fScaling, 0f));
		Vector3 vector2 = hTransform.TransformDirection(Vector3.up);
		Vector3 vector3 = hTransform.TransformPoint(new Vector3(0f, -num2 * fScaling, 0f));
		Vector3 vector4 = hTransform.TransformPoint(new Vector3(0f, num * fScaling, 0f));
		Vector3 vector5 = hTransform.TransformDirection(Vector3.down);
		Plane plane = new Plane(vector2, vector);
		vBottomPlane = plane.normal;
		vBottomPlane.w = plane.distance;
		fWorldFadeDistance = plane.GetDistanceToPoint(vector3);
		plane = new Plane(vector5, vector4);
		vTopPlane = plane.normal;
		vTopPlane.w = plane.distance;
	}

	// Token: 0x060014BE RID: 5310 RVA: 0x000AF4D8 File Offset: 0x000AD6D8
	public void DrawInCommandBuffer(CommandBuffer hCommandBuffer, UIElement hParent)
	{
		if (this.m_hMenuParent == null)
		{
			return;
		}
		this.Refresh(this.m_hMenuParent.GetFontScaling());
		Vector4 vector;
		Vector4 vector2;
		float num;
		UIElement_MenuSystem_MenuPage.CalculateFadeShaderParams(this.m_hMenuParent.transform, this.m_hMenuParent.GetResolutionScaler(), out vector, out vector2, out num);
		hCommandBuffer.SetGlobalVector(SGGlyphString.ShaderParams.FadePlane0, vector);
		hCommandBuffer.SetGlobalVector(SGGlyphString.ShaderParams.FadePlane1, vector2);
		hCommandBuffer.SetGlobalFloat(SGGlyphString.ShaderParams.FadePlaneDistance0, num);
		hCommandBuffer.SetGlobalFloat(SGGlyphString.ShaderParams.FadePlaneDistance1, num);
		hCommandBuffer.SetGlobalFloat(SGGlyphString.ShaderParams.FadePlane1Additive, 0f);
		int i = 0;
		int count = this.menuOptions.Count;
		while (i < count)
		{
			this.menuOptions[i].DrawInCommandBuffer(hCommandBuffer, this.GetMenuConfig());
			i++;
		}
		hCommandBuffer.SetGlobalFloat(SGGlyphString.ShaderParams.FadePlaneDistance0, 0f);
		hCommandBuffer.SetGlobalFloat(SGGlyphString.ShaderParams.FadePlaneDistance1, 0f);
	}

	// Token: 0x040018E7 RID: 6375
	[SGLocalizedString]
	public string menuName;

	// Token: 0x040018E8 RID: 6376
	public UIElement_MenuSystem_Config menuConfigOverride;

	// Token: 0x040018E9 RID: 6377
	public List<UIElement_MenuSystem_MenuPage.MenuOption> menuOptions = new List<UIElement_MenuSystem_MenuPage.MenuOption>();

	// Token: 0x040018EA RID: 6378
	private SGMenuNavigator m_hMenuNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Wrap);

	// Token: 0x040018EB RID: 6379
	private UIElement_MenuSystem m_hMenuParent;

	// Token: 0x040018EC RID: 6380
	private float m_fSelectionTime;

	// Token: 0x040018ED RID: 6381
	private float m_fScrolling;

	// Token: 0x040018EE RID: 6382
	private bool m_bFirstFrame = true;

	// Token: 0x0200044F RID: 1103
	public enum MenuOptionType
	{
		// Token: 0x04002B5B RID: 11099
		ReturnToGame,
		// Token: 0x04002B5C RID: 11100
		Back,
		// Token: 0x04002B5D RID: 11101
		GoToMenuPage,
		// Token: 0x04002B5E RID: 11102
		MultiOption,
		// Token: 0x04002B5F RID: 11103
		ApplyOptions,
		// Token: 0x04002B60 RID: 11104
		QuitGame,
		// Token: 0x04002B61 RID: 11105
		Continue,
		// Token: 0x04002B62 RID: 11106
		NewGame,
		// Token: 0x04002B63 RID: 11107
		ExitToMenu,
		// Token: 0x04002B64 RID: 11108
		ChangeGrip,
		// Token: 0x04002B65 RID: 11109
		SettingVibration = 1000,
		// Token: 0x04002B66 RID: 11110
		SettingResolution,
		// Token: 0x04002B67 RID: 11111
		SettingFullScreen,
		// Token: 0x04002B68 RID: 11112
		SettingLanguage,
		// Token: 0x04002B69 RID: 11113
		SettingAudioCaptions,
		// Token: 0x04002B6A RID: 11114
		GameplayFlagToggle = 5000,
		// Token: 0x04002B6B RID: 11115
		CheatCommand,
		// Token: 0x04002B6C RID: 11116
		Header = 10000
	}

	// Token: 0x02000450 RID: 1104
	public enum MultiOptionTypeInternal
	{
		// Token: 0x04002B6E RID: 11118
		Invalid = -1,
		// Token: 0x04002B6F RID: 11119
		Vibration_Autofill,
		// Token: 0x04002B70 RID: 11120
		Resolution_Autofill,
		// Token: 0x04002B71 RID: 11121
		Language_Autofill,
		// Token: 0x04002B72 RID: 11122
		On,
		// Token: 0x04002B73 RID: 11123
		Off
	}

	// Token: 0x02000451 RID: 1105
	[Serializable]
	public class MultiOptionEntry
	{
		// Token: 0x06001FE4 RID: 8164 RVA: 0x000F6C3B File Offset: 0x000F4E3B
		public void TickSelectionTime(float fTime, UIElement_MenuSystem_Config hConfig)
		{
			this.m_fSelectionTime = Mathf.Clamp(this.m_fSelectionTime + fTime, 0f, hConfig.menuOptionFadeTime);
		}

		// Token: 0x06001FE5 RID: 8165 RVA: 0x000F6C5B File Offset: 0x000F4E5B
		public void SetSelectionTime(float fTime)
		{
			this.m_fSelectionTime = fTime;
		}

		// Token: 0x06001FE6 RID: 8166 RVA: 0x000F6C64 File Offset: 0x000F4E64
		public float GetColorLerpValue(UIElement_MenuSystem_Config hConfig)
		{
			return Mathf.InverseLerp(0f, hConfig.menuOptionFadeTime, this.m_fSelectionTime);
		}

		// Token: 0x06001FE7 RID: 8167 RVA: 0x000F6C7C File Offset: 0x000F4E7C
		public void UpdateWorldTransform(ref Matrix4x4 mParentWorldTransform, float fResolutionScaling)
		{
			this.m_hText.UpdateWorldTransform(ref mParentWorldTransform, fResolutionScaling);
		}

		// Token: 0x06001FE8 RID: 8168 RVA: 0x000F6C8B File Offset: 0x000F4E8B
		public void DrawInCommandBuffer(CommandBuffer hCommandBuffer)
		{
			this.m_hText.DrawInCommandBuffer(hCommandBuffer);
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x000F6C99 File Offset: 0x000F4E99
		public float GetTextWidth()
		{
			return this.m_hText.GetTextWidth();
		}

		// Token: 0x06001FEA RID: 8170 RVA: 0x000F6CA6 File Offset: 0x000F4EA6
		public void SetOffsetX(float fOffsetX)
		{
			this.m_hText.SetOffsetX(fOffsetX);
		}

		// Token: 0x06001FEB RID: 8171 RVA: 0x000F6CB4 File Offset: 0x000F4EB4
		public void SetEmissiveColors(Color colorA, Color colorB)
		{
			this.m_hText.SetEmissiveColors(colorA, colorB);
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x000F6CC4 File Offset: 0x000F4EC4
		public void UpdateString(UIElement_MenuSystem_Config hConfig, ref float fOffset, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bDynamicScaling)
		{
			UIElement_MenuSystem_MenuPage.MultiOptionEntry.l_hStrings.Clear();
			string text = "<left>";
			SGAlignmentHorizontal multiOptionAlignment = hConfig.multiOptionAlignment;
			if (multiOptionAlignment != SGAlignmentHorizontal.Center)
			{
				if (multiOptionAlignment == SGAlignmentHorizontal.Right)
				{
					text = "<right>";
				}
			}
			else
			{
				text = "<center>";
			}
			UIElement_MenuSystem_MenuPage.MultiOptionEntry.l_hStrings.Add(text);
			UIElement_MenuSystem_MenuPage.MultiOptionEntry.l_hStrings.Add(this.label);
			this.m_hText.UpdateString(UIElement_MenuSystem_MenuPage.MultiOptionEntry.l_hStrings, ref fOffset, hTextPreset, fTextRectWidth, nFontScaling, bDynamicScaling);
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x000F6D33 File Offset: 0x000F4F33
		public void ReleaseString()
		{
			this.m_hText.ReleaseString();
		}

		// Token: 0x04002B74 RID: 11124
		public string label;

		// Token: 0x04002B75 RID: 11125
		[NonSerialized]
		public UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal m_nInternalMultiOptionType = UIElement_MenuSystem_MenuPage.MultiOptionTypeInternal.Invalid;

		// Token: 0x04002B76 RID: 11126
		[NonSerialized]
		public UIElement_MenuSystem_MenuPage.MenuOption m_hTempParent;

		// Token: 0x04002B77 RID: 11127
		[NonSerialized]
		public int m_nUserData0;

		// Token: 0x04002B78 RID: 11128
		[NonSerialized]
		public int m_nUserData1;

		// Token: 0x04002B79 RID: 11129
		private SGGlyphString.DynamicDrawString m_hText = new SGGlyphString.DynamicDrawString();

		// Token: 0x04002B7A RID: 11130
		private float m_fSelectionTime;

		// Token: 0x04002B7B RID: 11131
		private static List<string> l_hStrings = new List<string>();
	}

	// Token: 0x02000452 RID: 1106
	[Serializable]
	public class MenuOption
	{
		// Token: 0x06001FF0 RID: 8176 RVA: 0x000F6D68 File Offset: 0x000F4F68
		public bool IsPlatformEnabled()
		{
			bool flag = false;
			if (this.enableOnPC)
			{
				flag |= true;
			}
			if (this.menuAction == UIElement_MenuSystem_MenuPage.MenuOptionType.ChangeGrip)
			{
				flag = false;
			}
			if (flag && this.onlyCheatBuild)
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001FF1 RID: 8177 RVA: 0x000F6DA0 File Offset: 0x000F4FA0
		public bool IsEnabled()
		{
			if (this.menuAction == UIElement_MenuSystem_MenuPage.MenuOptionType.GoToMenuPage && this.gotoPage == null)
			{
				return false;
			}
			if (this.menuAction == UIElement_MenuSystem_MenuPage.MenuOptionType.Continue)
			{
				SaveSlotsComponent saveSlotsComponent;
				if (SGFW.GameProfile.GetSaveComponent<SaveSlotsComponent>(out saveSlotsComponent))
				{
					int i = 0;
					int saveSlotCount = saveSlotsComponent.GetSaveSlotCount();
					while (i < saveSlotCount)
					{
						if (saveSlotsComponent.GetSaveSlot(i).m_nDateTimeTicks > 0L)
						{
							return true;
						}
						i++;
					}
				}
				return false;
			}
			return this.IsPlatformEnabled();
		}

		// Token: 0x06001FF2 RID: 8178 RVA: 0x000F6E0C File Offset: 0x000F500C
		public void TickSelectionTime(float fTime, UIElement_MenuSystem_Config hConfig)
		{
			this.m_fSelectionTime = Mathf.Clamp(this.m_fSelectionTime + fTime, 0f, hConfig.menuOptionFadeTime);
			int selectedIndex = this.m_hMultiOptionNavigator.GetSelectedIndex();
			float num = Mathf.Abs(fTime);
			List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> list = this.GetMultiOptions();
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				UIElement_MenuSystem_MenuPage.MultiOptionEntry multiOptionEntry = list[i];
				if (i == selectedIndex)
				{
					multiOptionEntry.TickSelectionTime(num, hConfig);
				}
				else
				{
					multiOptionEntry.TickSelectionTime(-num, hConfig);
				}
				i++;
			}
		}

		// Token: 0x06001FF3 RID: 8179 RVA: 0x000F6E88 File Offset: 0x000F5088
		public void SetSelectionTime(float fTime, float fMaxValue)
		{
			this.m_fSelectionTime = fTime;
			int selectedIndex = this.m_hMultiOptionNavigator.GetSelectedIndex();
			List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> list = this.GetMultiOptions();
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				UIElement_MenuSystem_MenuPage.MultiOptionEntry multiOptionEntry = list[i];
				if (i == selectedIndex)
				{
					multiOptionEntry.SetSelectionTime(fMaxValue);
				}
				else
				{
					multiOptionEntry.SetSelectionTime(0f);
				}
				i++;
			}
		}

		// Token: 0x06001FF4 RID: 8180 RVA: 0x000F6EE5 File Offset: 0x000F50E5
		public float GetColorLerpValue(UIElement_MenuSystem_Config hConfig)
		{
			return Mathf.InverseLerp(0f, hConfig.menuOptionFadeTime, this.m_fSelectionTime);
		}

		// Token: 0x06001FF5 RID: 8181 RVA: 0x000F6F00 File Offset: 0x000F5100
		public void RuntimeInit()
		{
			this.m_hMultiOptionNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);
			this.m_hText = new SGGlyphString.DynamicDrawString();
			this.m_nLastRuntimeMultiOption = UIElement_MenuSystem_MenuPage.MenuOptionType.ReturnToGame;
			this.m_vContentOffsets = Vector2.zero;
			this.m_hRuntimeMultiOptions = null;
			this.GetMultiOptions();
			this.m_hMultiOptionNavigator.SetAdditionalRightInput("Interact");
		}

		// Token: 0x06001FF6 RID: 8182 RVA: 0x000F6F54 File Offset: 0x000F5154
		public void OnMenuShown()
		{
			this.m_hMultiOptionNavigator.Reset();
		}

		// Token: 0x06001FF7 RID: 8183 RVA: 0x000F6F64 File Offset: 0x000F5164
		public void OnUpdate(float fDeltaTime, UIElement_MenuSystem hMenuSystem, bool bIgnoreInput)
		{
			List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> list = this.GetMultiOptions();
			int count = list.Count;
			this.m_hMultiOptionNavigator.SetNumOptions(count, 0);
			this.m_hMultiOptionNavigator.SetSelectionWrapMode(SGMenuNavigator.SelectionWrapMode.Wrap);
			if (count > 0 && !bIgnoreInput && this.m_hMultiOptionNavigator.Update(fDeltaTime))
			{
				for (int i = 0; i < count; i++)
				{
					list[i].SetSelectionTime(0f);
				}
				hMenuSystem.OnChangeMultiOptionFeedback(this);
			}
		}

		// Token: 0x06001FF8 RID: 8184 RVA: 0x000F6FD4 File Offset: 0x000F51D4
		public List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> GetMultiOptions()
		{
			if (this.menuAction != this.m_nLastRuntimeMultiOption && this.m_hRuntimeMultiOptions != null)
			{
				int i = 0;
				int count = this.m_hRuntimeMultiOptions.Count;
				while (i < count)
				{
					this.m_hRuntimeMultiOptions[i].ReleaseString();
					i++;
				}
				this.m_hRuntimeMultiOptions = null;
			}
			UIElement_MenuSystem_MenuPage.MenuOptionType menuOptionType = this.menuAction;
			switch (menuOptionType)
			{
			case UIElement_MenuSystem_MenuPage.MenuOptionType.SettingVibration:
				return UIElement_MenuSystem_AutoFillOptions.GetVibrationSettings();
			case UIElement_MenuSystem_MenuPage.MenuOptionType.SettingResolution:
				return UIElement_MenuSystem_AutoFillOptions.GetResolutions();
			case UIElement_MenuSystem_MenuPage.MenuOptionType.SettingFullScreen:
				this.m_nLastRuntimeMultiOption = this.menuAction;
				if (this.m_hRuntimeMultiOptions == null)
				{
					this.m_hRuntimeMultiOptions = UIElement_MenuSystem_AutoFillOptions.CreateYesNoSettings();
				}
				return this.m_hRuntimeMultiOptions;
			case UIElement_MenuSystem_MenuPage.MenuOptionType.SettingLanguage:
				return UIElement_MenuSystem_AutoFillOptions.GetLanguagesSetting();
			case UIElement_MenuSystem_MenuPage.MenuOptionType.SettingAudioCaptions:
				this.m_nLastRuntimeMultiOption = this.menuAction;
				if (this.m_hRuntimeMultiOptions == null)
				{
					this.m_hRuntimeMultiOptions = UIElement_MenuSystem_AutoFillOptions.CreateOnOffSettings();
				}
				return this.m_hRuntimeMultiOptions;
			default:
				if (menuOptionType != UIElement_MenuSystem_MenuPage.MenuOptionType.GameplayFlagToggle)
				{
					return this.multiOptions;
				}
				this.m_nLastRuntimeMultiOption = this.menuAction;
				if (this.m_hRuntimeMultiOptions == null)
				{
					this.m_hRuntimeMultiOptions = UIElement_MenuSystem_AutoFillOptions.CreateOnOffSettings();
				}
				return this.m_hRuntimeMultiOptions;
			}
		}

		// Token: 0x06001FF9 RID: 8185 RVA: 0x000F70E5 File Offset: 0x000F52E5
		public bool IsMultiEntry()
		{
			return this.IsEnabled() && UIElement_MenuSystem_MenuPage.IsMenuOptionTypeMultiSelect(this.menuAction);
		}

		// Token: 0x06001FFA RID: 8186 RVA: 0x000F70FC File Offset: 0x000F52FC
		public bool IsSelectable()
		{
			return this.IsEnabled() && this.menuAction < UIElement_MenuSystem_MenuPage.MenuOptionType.Header;
		}

		// Token: 0x06001FFB RID: 8187 RVA: 0x000F7118 File Offset: 0x000F5318
		public void SetMultiOptionsColors(TextPreset hMultiOptionTextPreset, float fParentLerp, UIElement_MenuSystem_Config hConfig)
		{
			List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> list = this.GetMultiOptions();
			if (list.Count > 0)
			{
				int i = 0;
				int count = list.Count;
				while (i < count)
				{
					UIElement_MenuSystem_MenuPage.MultiOptionEntry multiOptionEntry = list[i];
					float selectionFadeInterpolationLerp = hConfig.GetSelectionFadeInterpolationLerp(fParentLerp * multiOptionEntry.GetColorLerpValue(hConfig));
					Color color;
					Color color2;
					Color color3;
					float num;
					hMultiOptionTextPreset.GetSelectedColorInterpolated(out color, out color2, out color3, out num, selectionFadeInterpolationLerp);
					multiOptionEntry.SetEmissiveColors(color2, color3);
					i++;
				}
			}
		}

		// Token: 0x06001FFC RID: 8188 RVA: 0x000F717B File Offset: 0x000F537B
		public void SetEmissiveColors(Color colorA, Color colorB)
		{
			this.m_hText.SetEmissiveColors(colorA, colorB);
		}

		// Token: 0x06001FFD RID: 8189 RVA: 0x000F718A File Offset: 0x000F538A
		public void SetAlpha(float fAlpha)
		{
			this.m_hText.SetAlpha(fAlpha);
		}

		// Token: 0x06001FFE RID: 8190 RVA: 0x000F7198 File Offset: 0x000F5398
		public void UpdateWorldTransform(ref Matrix4x4 mParentWorldTransform, float fResolutionScaling)
		{
			if (!this.IsEnabled())
			{
				return;
			}
			this.m_hText.UpdateWorldTransform(ref mParentWorldTransform, fResolutionScaling);
			List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> list = this.GetMultiOptions();
			int count = list.Count;
			if (count > 0)
			{
				if (count > 3)
				{
					int num = 1;
					int selectedIndex = this.m_hMultiOptionNavigator.GetSelectedIndex();
					float num2 = 10f;
					float num3 = list[selectedIndex].GetTextWidth() * 0.5f;
					float num4 = num3 + num2 * 2f;
					for (int i = 1; i <= num; i++)
					{
						int num5 = selectedIndex - i;
						if (num5 < 0)
						{
							num5 += count;
						}
						float textWidth = list[num5].GetTextWidth();
						list[num5].SetOffsetX(-num4 - textWidth * 0.5f);
						num4 += textWidth + num2;
					}
					num4 = num3 + num2 * 2f;
					for (int j = 1; j <= num; j++)
					{
						int num6 = (selectedIndex + j) % count;
						float textWidth2 = list[num6].GetTextWidth();
						list[num6].SetOffsetX(num4 + textWidth2 * 0.5f);
						num4 += textWidth2 + num2;
					}
				}
				else
				{
					int selectedIndex2 = this.m_hMultiOptionNavigator.GetSelectedIndex();
					float num7 = 10f;
					float num8 = list[selectedIndex2].GetTextWidth() * 0.5f;
					float num9 = num8 + num7 * 2f;
					for (int k = selectedIndex2 - 1; k >= 0; k--)
					{
						float textWidth3 = list[k].GetTextWidth();
						list[k].SetOffsetX(-num9 - textWidth3 * 0.5f);
						num9 += textWidth3 + num7;
					}
					num9 = num8 + num7 * 2f;
					for (int l = selectedIndex2 + 1; l < count; l++)
					{
						float textWidth4 = list[l].GetTextWidth();
						list[l].SetOffsetX(num9 + textWidth4 * 0.5f);
						num9 += textWidth4 + num7;
					}
				}
				for (int m = 0; m < count; m++)
				{
					list[m].UpdateWorldTransform(ref mParentWorldTransform, fResolutionScaling);
				}
			}
		}

		// Token: 0x06001FFF RID: 8191 RVA: 0x000F73A8 File Offset: 0x000F55A8
		public void DrawInCommandBuffer(CommandBuffer hCommandBuffer, UIElement_MenuSystem_Config hConfig)
		{
			if (!this.IsEnabled())
			{
				return;
			}
			this.m_hText.DrawInCommandBuffer(hCommandBuffer);
			List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> list = this.GetMultiOptions();
			if (hConfig.showOnlyOneMultiOption)
			{
				int selectedIndex = this.m_hMultiOptionNavigator.GetSelectedIndex();
				if (selectedIndex < list.Count)
				{
					list[selectedIndex].DrawInCommandBuffer(hCommandBuffer);
					return;
				}
			}
			else
			{
				int count = list.Count;
				if (count > 3)
				{
					int num = 1;
					int selectedIndex2 = this.m_hMultiOptionNavigator.GetSelectedIndex();
					int num2 = selectedIndex2 - num;
					int num3 = selectedIndex2 + num;
					for (int i = num2; i <= num3; i++)
					{
						int num4 = ((i < 0) ? (i + count) : (i % count));
						list[num4].DrawInCommandBuffer(hCommandBuffer);
					}
					return;
				}
				for (int j = 0; j < count; j++)
				{
					list[j].DrawInCommandBuffer(hCommandBuffer);
				}
			}
		}

		// Token: 0x06002000 RID: 8192 RVA: 0x000F7470 File Offset: 0x000F5670
		public void UpdateString(UIElement_MenuSystem_Config hConfig, ref float fOffset, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bDynamicScaling)
		{
			if (!this.IsEnabled())
			{
				this.m_vContentOffsets.x = (this.m_vContentOffsets.y = fOffset);
				this.m_hText.ReleaseString();
				return;
			}
			string text = this.label;
			if (string.IsNullOrEmpty(text))
			{
				switch (this.menuAction)
				{
				case UIElement_MenuSystem_MenuPage.MenuOptionType.ReturnToGame:
					text = "SGT_MENU_RETURN_TO_GAME";
					break;
				case UIElement_MenuSystem_MenuPage.MenuOptionType.Back:
					text = "SGT_MENU_BACK";
					break;
				case UIElement_MenuSystem_MenuPage.MenuOptionType.GoToMenuPage:
					if (this.gotoPage != null && !string.IsNullOrEmpty(this.gotoPage.menuName))
					{
						text = this.gotoPage.menuName;
					}
					break;
				case UIElement_MenuSystem_MenuPage.MenuOptionType.ApplyOptions:
					text = "SGT_MENU_APPLY";
					break;
				case UIElement_MenuSystem_MenuPage.MenuOptionType.QuitGame:
					text = "SGT_MENU_QUIT";
					break;
				case UIElement_MenuSystem_MenuPage.MenuOptionType.Continue:
					text = "SGT_MENU_CONTINUE";
					break;
				case UIElement_MenuSystem_MenuPage.MenuOptionType.NewGame:
					text = "SGT_MENU_NEW_GAME";
					break;
				case UIElement_MenuSystem_MenuPage.MenuOptionType.ChangeGrip:
					text = "SGT_MENU_CHANGE_GRIP";
					break;
				}
			}
			float num = fOffset;
			this.m_vContentOffsets.x = fOffset;
			this.m_hText.UpdateString(text, ref fOffset, hTextPreset, fTextRectWidth, nFontScaling, bDynamicScaling);
			this.m_vContentOffsets.y = fOffset;
			if (this.GetMultiOptions().Count > 0)
			{
				this.RefreshMultiOptions(hConfig, num, ref fOffset, hTextPreset, fTextRectWidth, nFontScaling, bDynamicScaling);
			}
			fOffset += ((this.menuAction == UIElement_MenuSystem_MenuPage.MenuOptionType.Header) ? hConfig.headerSpacing : hConfig.optionSpacing);
		}

		// Token: 0x06002001 RID: 8193 RVA: 0x000F75C8 File Offset: 0x000F57C8
		private void RefreshMultiOptionsSingleLine(UIElement_MenuSystem_Config hConfig, float fOffset, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bDynamicScaling)
		{
			List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> list = this.GetMultiOptions();
			float num = fOffset;
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				fOffset = num;
				list[i].UpdateString(hConfig, ref fOffset, hTextPreset, fTextRectWidth, nFontScaling, bDynamicScaling);
				i++;
			}
		}

		// Token: 0x06002002 RID: 8194 RVA: 0x000F760C File Offset: 0x000F580C
		private void RefreshMultiOptionsBelow(UIElement_MenuSystem_Config hConfig, ref float fOffset, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bDynamicScaling)
		{
			List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> list = this.GetMultiOptions();
			fOffset += hConfig.multiOptionHeaderSpacing;
			float num = fOffset;
			float num2 = fOffset;
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				fOffset = num2;
				list[i].UpdateString(hConfig, ref fOffset, hTextPreset, fTextRectWidth, nFontScaling, bDynamicScaling);
				num = Mathf.Max(num, fOffset);
				this.m_vContentOffsets.y = Mathf.Max(this.m_vContentOffsets.y, fOffset);
				i++;
			}
			fOffset = num;
		}

		// Token: 0x06002003 RID: 8195 RVA: 0x000F7687 File Offset: 0x000F5887
		private void RefreshMultiOptions(UIElement_MenuSystem_Config hConfig, float fLabelOffset, ref float fOffset, TextPreset hTextPreset, float fTextRectWidth, SGGlyphCache.FontScaling nFontScaling, bool bDynamicScaling)
		{
			if (hConfig.UseSingleLineMultiOptions())
			{
				this.RefreshMultiOptionsSingleLine(hConfig, fLabelOffset, hConfig.optionPreset, fTextRectWidth, nFontScaling, bDynamicScaling);
				return;
			}
			this.RefreshMultiOptionsBelow(hConfig, ref fOffset, hConfig.optionPreset, fTextRectWidth, nFontScaling, bDynamicScaling);
		}

		// Token: 0x06002004 RID: 8196 RVA: 0x000F76BC File Offset: 0x000F58BC
		public void ReleaseAllStrings()
		{
			this.m_hText.ReleaseString();
			List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> list = this.GetMultiOptions();
			int i = 0;
			int count = list.Count;
			while (i < count)
			{
				list[i].ReleaseString();
				i++;
			}
		}

		// Token: 0x06002005 RID: 8197 RVA: 0x000F76FA File Offset: 0x000F58FA
		public Vector2 GetContentOffsets()
		{
			return this.m_vContentOffsets;
		}

		// Token: 0x04002B7C RID: 11132
		private const int MAX_MULTI_OPTIONS_BEFORE_WRAP = 3;

		// Token: 0x04002B7D RID: 11133
		public UIElement_MenuSystem_MenuPage.MenuOptionType menuAction;

		// Token: 0x04002B7E RID: 11134
		[SGLocalizedString]
		public string label;

		// Token: 0x04002B7F RID: 11135
		public string menuOptionUserString;

		// Token: 0x04002B80 RID: 11136
		public int actionUserData;

		// Token: 0x04002B81 RID: 11137
		public UIElement_MenuSystem_MenuPage gotoPage;

		// Token: 0x04002B82 RID: 11138
		public bool enableOnSwitch = true;

		// Token: 0x04002B83 RID: 11139
		public bool enableOnPC = true;

		// Token: 0x04002B84 RID: 11140
		public bool onlyCheatBuild;

		// Token: 0x04002B85 RID: 11141
		private float m_fSelectionTime;

		// Token: 0x04002B86 RID: 11142
		[HideInInspector]
		public List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> multiOptions = new List<UIElement_MenuSystem_MenuPage.MultiOptionEntry>();

		// Token: 0x04002B87 RID: 11143
		[NonSerialized]
		public SGMenuNavigator m_hMultiOptionNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);

		// Token: 0x04002B88 RID: 11144
		private SGGlyphString.DynamicDrawString m_hText = new SGGlyphString.DynamicDrawString();

		// Token: 0x04002B89 RID: 11145
		private UIElement_MenuSystem_MenuPage.MenuOptionType m_nLastRuntimeMultiOption;

		// Token: 0x04002B8A RID: 11146
		private List<UIElement_MenuSystem_MenuPage.MultiOptionEntry> m_hRuntimeMultiOptions;

		// Token: 0x04002B8B RID: 11147
		private Vector2 m_vContentOffsets = Vector2.zero;
	}
}
