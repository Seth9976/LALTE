using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Token: 0x02000185 RID: 389
public class SGGameUI : MonoBehaviour
{
	// Token: 0x06001338 RID: 4920 RVA: 0x000A29F6 File Offset: 0x000A0BF6
	public static SGGameUI CreateInstance(string sName = "GameUI")
	{
		return new GameObject(sName).AddComponent<SGGameUI>();
	}

	// Token: 0x06001339 RID: 4921 RVA: 0x000A2A03 File Offset: 0x000A0C03
	public static SGGameUISubClass CreateInstance<SGGameUISubClass>(string sName = "GameUI") where SGGameUISubClass : SGGameUI
	{
		return new GameObject(sName)
		{
			transform = 
			{
				localPosition = new Vector3(0f, 0f, 1f)
			}
		}.AddComponent<SGGameUISubClass>();
	}

	// Token: 0x0600133A RID: 4922 RVA: 0x000A2A30 File Offset: 0x000A0C30
	public static void RegisterCategory(string sCategory)
	{
		if (SGGameUI.l_sCategories == null)
		{
			SGGameUI.l_sCategories = new List<string>();
			SGGameUI.l_sCategories.Add("unsorted");
			if (sCategory == "unsorted")
			{
				return;
			}
		}
		SGGameUI.l_sCategories.AddUnique(sCategory.ToLower());
	}

	// Token: 0x0600133B RID: 4923 RVA: 0x000A2A7C File Offset: 0x000A0C7C
	protected virtual void OnPreGameViewCommandBufferFill(List<UIElement> hUIElements)
	{
	}

	// Token: 0x0600133C RID: 4924 RVA: 0x000A2A7E File Offset: 0x000A0C7E
	protected virtual void OnPreMiniViewCommandBufferFill(List<UIElement> hUIElements)
	{
	}

	// Token: 0x0600133D RID: 4925 RVA: 0x000A2A80 File Offset: 0x000A0C80
	public void InitRenderers()
	{
		if (this.m_hGameViewElementsRenderer != null)
		{
			this.m_hGameViewElementsRenderer.ClearElements();
			this.m_hGameViewElementsRenderer.BeginMultiEditElements();
			UIElementsRenderer hGameViewElementsRenderer = this.m_hGameViewElementsRenderer;
			hGameViewElementsRenderer.m_hOnPreCommandBufferFill = (Action<List<UIElement>>)Delegate.Combine(hGameViewElementsRenderer.m_hOnPreCommandBufferFill, new Action<List<UIElement>>(this.OnPreGameViewCommandBufferFill));
		}
		if (this.m_hMiniViewElementsRenderer != null)
		{
			this.m_hMiniViewElementsRenderer.ClearElements();
			this.m_hMiniViewElementsRenderer.BeginMultiEditElements();
			UIElementsRenderer hGameViewElementsRenderer2 = this.m_hGameViewElementsRenderer;
			hGameViewElementsRenderer2.m_hOnPreCommandBufferFill = (Action<List<UIElement>>)Delegate.Combine(hGameViewElementsRenderer2.m_hOnPreCommandBufferFill, new Action<List<UIElement>>(this.OnPreMiniViewCommandBufferFill));
		}
		int num = LayerMask.NameToLayer("HideInGame");
		int i = 0;
		int count = this.m_hCategoryList.Count;
		while (i < count)
		{
			SGGameUI.Category category = this.m_hCategoryList[i];
			List<UIElement> hUIElements = category.m_hUIElements;
			bool flag = category.IsVisible();
			int j = 0;
			int count2 = hUIElements.Count;
			while (j < count2)
			{
				UIElement uielement = hUIElements[j];
				uielement.SetLayer(num);
				if (flag)
				{
					this.SetElementVisibleFromCategory(uielement, true);
				}
				j++;
			}
			i++;
		}
		if (this.m_hMiniViewElementsRenderer != null)
		{
			this.m_hMiniViewElementsRenderer.EndMultiEditElements();
		}
		if (this.m_hGameViewElementsRenderer != null)
		{
			this.m_hGameViewElementsRenderer.EndMultiEditElements();
		}
	}

	// Token: 0x0600133E RID: 4926 RVA: 0x000A2BCC File Offset: 0x000A0DCC
	public void InitUninitializedElementsFromScene(Scene scene)
	{
		int num = LayerMask.NameToLayer("HideInGame");
		foreach (UIElement uielement in SGHelpers.GetSceneObjectsOfType<UIElement>(scene, true))
		{
			if (uielement.GetParentCategory() == null)
			{
				SGGameUI.Category orCreateCategoryFromElementName = this.GetOrCreateCategoryFromElementName(uielement.name);
				orCreateCategoryFromElementName.InitAndAddElement(uielement);
				uielement.SetLayer(num);
				if (orCreateCategoryFromElementName.IsVisible())
				{
					this.SetElementVisibleFromCategory(uielement, true);
				}
			}
		}
		this.InitRenderers();
	}

	// Token: 0x0600133F RID: 4927 RVA: 0x000A2C5C File Offset: 0x000A0E5C
	public virtual void InitElementsFromScene(Scene scene)
	{
		foreach (UIElement uielement in SGHelpers.GetSceneObjectsOfType<UIElement>(scene, true))
		{
			this.GetOrCreateCategoryFromElementName(uielement.name).InitAndAddElement(uielement);
		}
		this.InitRenderers();
	}

	// Token: 0x06001340 RID: 4928 RVA: 0x000A2CC4 File Offset: 0x000A0EC4
	public virtual void OnEarlyUpdate(float fDeltaTime)
	{
		foreach (SGGameUI.Category category in this.m_hCategoryList)
		{
			int count = category.m_hEarlyUpdateUIElements.Count;
			if (count > 0 && category.IsVisible())
			{
				for (int i = 0; i < count; i++)
				{
					category.m_hEarlyUpdateUIElements[i].EarlyUpdateElement(fDeltaTime);
				}
			}
		}
	}

	// Token: 0x06001341 RID: 4929 RVA: 0x000A2D48 File Offset: 0x000A0F48
	public virtual void OnUpdate(float fDeltaTime, bool bIsPassiveLoop)
	{
		foreach (SGGameUI.Category category in this.m_hCategoryList)
		{
			int count = category.m_hUpdateUIElements.Count;
			if (count > 0 && category.IsVisible())
			{
				for (int i = 0; i < count; i++)
				{
					category.m_hUpdateUIElements[i].UpdateElement(fDeltaTime);
				}
			}
		}
	}

	// Token: 0x06001342 RID: 4930 RVA: 0x000A2DCC File Offset: 0x000A0FCC
	public void SetCameras(Camera hGameViewCamera, Camera hMiniViewCamera)
	{
		if (this.m_hGameViewElementsRenderer != null)
		{
			this.m_hGameViewElementsRenderer.ClearElements();
			UIElementsRenderer hGameViewElementsRenderer = this.m_hGameViewElementsRenderer;
			hGameViewElementsRenderer.m_hOnPreCommandBufferFill = (Action<List<UIElement>>)Delegate.Remove(hGameViewElementsRenderer.m_hOnPreCommandBufferFill, new Action<List<UIElement>>(this.OnPreGameViewCommandBufferFill));
		}
		if (this.m_hMiniViewElementsRenderer != null)
		{
			this.m_hMiniViewElementsRenderer.ClearElements();
			UIElementsRenderer hGameViewElementsRenderer2 = this.m_hGameViewElementsRenderer;
			hGameViewElementsRenderer2.m_hOnPreCommandBufferFill = (Action<List<UIElement>>)Delegate.Remove(hGameViewElementsRenderer2.m_hOnPreCommandBufferFill, new Action<List<UIElement>>(this.OnPreMiniViewCommandBufferFill));
		}
		this.m_hGameViewElementsRenderer = (this.m_hMiniViewElementsRenderer = null);
		if (hGameViewCamera != null)
		{
			this.m_hGameViewElementsRenderer = hGameViewCamera.GetOrAddComponent<UIElementsRenderer>();
		}
		if (hMiniViewCamera != null)
		{
			this.m_hMiniViewElementsRenderer = hMiniViewCamera.GetOrAddComponent<UIElementsRenderer>();
		}
		this.InitRenderers();
	}

	// Token: 0x06001343 RID: 4931 RVA: 0x000A2E9C File Offset: 0x000A109C
	public void AddElement(UIElement hElement)
	{
		SGGameUI.Category orCreateCategoryFromElementName = this.GetOrCreateCategoryFromElementName(hElement.name);
		orCreateCategoryFromElementName.AddElement(hElement);
		this.SetElementVisibleFromCategory(hElement, orCreateCategoryFromElementName.IsVisible());
	}

	// Token: 0x06001344 RID: 4932 RVA: 0x000A2ECC File Offset: 0x000A10CC
	public void OnResolutionChanged()
	{
		int i = 0;
		int count = this.m_hCategoryList.Count;
		while (i < count)
		{
			SGGameUI.Category category = this.m_hCategoryList[i];
			category.RecalculateTransforms();
			List<UIElement> hUIElements = category.m_hUIElements;
			int j = 0;
			int count2 = hUIElements.Count;
			while (j < count2)
			{
				hUIElements[j].RecalculateTransform(true, true);
				j++;
			}
			i++;
		}
		this.OnResolutionChanged_Internal();
	}

	// Token: 0x06001345 RID: 4933 RVA: 0x000A2F32 File Offset: 0x000A1132
	protected virtual void OnResolutionChanged_Internal()
	{
	}

	// Token: 0x06001346 RID: 4934 RVA: 0x000A2F34 File Offset: 0x000A1134
	public virtual void OnReset()
	{
		int i = 0;
		int count = this.m_hCategoryList.Count;
		while (i < count)
		{
			List<UIElement> hUIElements = this.m_hCategoryList[i].m_hUIElements;
			int j = 0;
			int count2 = hUIElements.Count;
			while (j < count2)
			{
				hUIElements[j].OnResetUI();
				j++;
			}
			i++;
		}
	}

	// Token: 0x06001347 RID: 4935 RVA: 0x000A2F8C File Offset: 0x000A118C
	private void OnEnable()
	{
		this.OnResolutionChanged();
		SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
		deviceSpecific.OnResolutionChanged = (SGDeviceSpecific.OnResolutionChangedCallback)Delegate.Combine(deviceSpecific.OnResolutionChanged, new SGDeviceSpecific.OnResolutionChangedCallback(this.OnResolutionChanged));
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Combine(Camera.onPreCull, new Camera.CameraCallback(this.GlobalOnCameraPreCull));
	}

	// Token: 0x06001348 RID: 4936 RVA: 0x000A2FE8 File Offset: 0x000A11E8
	private void OnDisable()
	{
		Camera.onPreCull = (Camera.CameraCallback)Delegate.Remove(Camera.onPreCull, new Camera.CameraCallback(this.GlobalOnCameraPreCull));
		SGDeviceSpecific deviceSpecific = SGFW.DeviceSpecific;
		deviceSpecific.OnResolutionChanged = (SGDeviceSpecific.OnResolutionChangedCallback)Delegate.Remove(deviceSpecific.OnResolutionChanged, new SGDeviceSpecific.OnResolutionChangedCallback(this.OnResolutionChanged));
	}

	// Token: 0x06001349 RID: 4937 RVA: 0x000A303C File Offset: 0x000A123C
	private void GlobalOnCameraPreCull(Camera hCamera)
	{
		if (hCamera.CompareTag("GameViewCamera"))
		{
			return;
		}
		if (Time.renderedFrameCount == this.m_nLastPreCullCallback)
		{
			return;
		}
		this.m_nLastPreCullCallback = Time.renderedFrameCount;
		BlurPostEffect.l_bUIElementBlocksGameViewTargetOptimization = false;
		foreach (SGGameUI.Category category in this.m_hCategoryList)
		{
			if (category.IsVisible())
			{
				foreach (UIElement uielement in category.m_hUIElements)
				{
					if (uielement.IsVisible())
					{
						uielement.PreDrawUpdate();
						if (uielement.GetParentView() == UIElement.View.GameView && uielement.GetRenderQueue() == UIElement.RenderQueue.InViewAfterPostEffects)
						{
							BlurPostEffect.l_bUIElementBlocksGameViewTargetOptimization = true;
						}
					}
				}
			}
		}
	}

	// Token: 0x0600134A RID: 4938 RVA: 0x000A3120 File Offset: 0x000A1320
	private void SetElementVisibleFromCategory(UIElement hElement, bool bVisible)
	{
		UIElementsRenderer uielementsRenderer = this.m_hGameViewElementsRenderer;
		if (hElement.GetParentView() == UIElement.View.MiniView)
		{
			uielementsRenderer = this.m_hMiniViewElementsRenderer;
		}
		if (bVisible)
		{
			uielementsRenderer.AddElement(hElement);
			return;
		}
		uielementsRenderer.RemoveElement(hElement);
	}

	// Token: 0x0600134B RID: 4939 RVA: 0x000A3158 File Offset: 0x000A1358
	public bool GetCategory(string sName, out SGGameUI.Category hCategory)
	{
		int i = 0;
		int count = this.m_hCategoryList.Count;
		while (i < count)
		{
			SGGameUI.Category category = this.m_hCategoryList[i];
			if (category.CompareCategoryName(sName))
			{
				hCategory = category;
				return true;
			}
			i++;
		}
		hCategory = null;
		return false;
	}

	// Token: 0x0600134C RID: 4940 RVA: 0x000A319C File Offset: 0x000A139C
	private SGGameUI.Category GetOrCreateCategory(string sName)
	{
		SGGameUI.Category category;
		if (!this.GetCategory(sName, out category))
		{
			category = new SGGameUI.Category(this, sName, base.transform);
			this.m_hCategoryList.Add(category);
		}
		return category;
	}

	// Token: 0x0600134D RID: 4941 RVA: 0x000A31D0 File Offset: 0x000A13D0
	private SGGameUI.Category GetOrCreateCategoryFromElementName(string sElementName)
	{
		if (SGGameUI.l_sCategories == null)
		{
			SGGameUI.RegisterCategory("unsorted");
		}
		if (SGGameUI.l_sCategories.Count > 1)
		{
			int i = 1;
			int count = SGGameUI.l_sCategories.Count;
			while (i < count)
			{
				if (sElementName.IndexOf(SGGameUI.l_sCategories[i], StringComparison.InvariantCultureIgnoreCase) == 0)
				{
					return this.GetOrCreateCategory(SGGameUI.l_sCategories[i]);
				}
				i++;
			}
		}
		return this.GetOrCreateCategory("unsorted");
	}

	// Token: 0x0600134E RID: 4942 RVA: 0x000A3243 File Offset: 0x000A1443
	public int GetNumCategories()
	{
		return this.m_hCategoryList.Count;
	}

	// Token: 0x0600134F RID: 4943 RVA: 0x000A3250 File Offset: 0x000A1450
	public bool TryGetCategoryName(int nIndex, out string sNameOut)
	{
		if (nIndex < this.m_hCategoryList.Count && this.m_hCategoryList[nIndex] != null)
		{
			sNameOut = this.m_hCategoryList[nIndex].GetCategoryName();
		}
		else
		{
			sNameOut = string.Empty;
		}
		return !string.IsNullOrEmpty(sNameOut);
	}

	// Token: 0x06001350 RID: 4944 RVA: 0x000A329F File Offset: 0x000A149F
	public bool TryGetCategory(int nIndex, out SGGameUI.Category hCategory)
	{
		if (nIndex < this.m_hCategoryList.Count)
		{
			hCategory = this.m_hCategoryList[nIndex];
		}
		else
		{
			hCategory = null;
		}
		return hCategory != null;
	}

	// Token: 0x06001351 RID: 4945 RVA: 0x000A32C8 File Offset: 0x000A14C8
	public void SetCategoryVisible(string sCategory, bool bValue)
	{
		SGGameUI.Category category;
		if (this.GetCategory(sCategory, out category))
		{
			category.SetCategoryVisible(bValue);
		}
	}

	// Token: 0x06001352 RID: 4946 RVA: 0x000A32E8 File Offset: 0x000A14E8
	private void OnCategoryVisibilityChange(SGGameUI.Category hCategory, bool bNewState)
	{
		if (this.m_hGameViewElementsRenderer != null)
		{
			this.m_hGameViewElementsRenderer.BeginMultiEditElements();
		}
		if (this.m_hMiniViewElementsRenderer != null)
		{
			this.m_hMiniViewElementsRenderer.BeginMultiEditElements();
		}
		List<UIElement> hUIElements = hCategory.m_hUIElements;
		int i = 0;
		int count = hUIElements.Count;
		while (i < count)
		{
			this.SetElementVisibleFromCategory(hUIElements[i], bNewState);
			i++;
		}
		if (this.m_hMiniViewElementsRenderer != null)
		{
			this.m_hMiniViewElementsRenderer.EndMultiEditElements();
		}
		if (this.m_hGameViewElementsRenderer != null)
		{
			this.m_hGameViewElementsRenderer.EndMultiEditElements();
		}
	}

	// Token: 0x06001353 RID: 4947 RVA: 0x000A3381 File Offset: 0x000A1581
	public List<UIElement> GetCategoryElementList(string sCategory)
	{
		return this.GetOrCreateCategory(sCategory).m_hUIElements;
	}

	// Token: 0x06001354 RID: 4948 RVA: 0x000A3390 File Offset: 0x000A1590
	public UIElement FindElementByName(string sName)
	{
		List<UIElement> hUIElements = this.GetOrCreateCategoryFromElementName(sName).m_hUIElements;
		int i = 0;
		int count = hUIElements.Count;
		while (i < count)
		{
			if (hUIElements[i].name == sName)
			{
				return hUIElements[i];
			}
			i++;
		}
		return null;
	}

	// Token: 0x040017DE RID: 6110
	public const string UICategoryUnsorted = "unsorted";

	// Token: 0x040017DF RID: 6111
	private static List<string> l_sCategories;

	// Token: 0x040017E0 RID: 6112
	private static List<UIElement> l_hEmptyList = new List<UIElement>();

	// Token: 0x040017E1 RID: 6113
	private List<SGGameUI.Category> m_hCategoryList = new List<SGGameUI.Category>();

	// Token: 0x040017E2 RID: 6114
	protected UIElementsRenderer m_hGameViewElementsRenderer;

	// Token: 0x040017E3 RID: 6115
	protected UIElementsRenderer m_hMiniViewElementsRenderer;

	// Token: 0x040017E4 RID: 6116
	private int m_nLastPreCullCallback = -1;

	// Token: 0x02000433 RID: 1075
	public enum AspectVisibility
	{
		// Token: 0x04002AB0 RID: 10928
		All,
		// Token: 0x04002AB1 RID: 10929
		Wide,
		// Token: 0x04002AB2 RID: 10930
		Narrow
	}

	// Token: 0x02000434 RID: 1076
	public enum CategoryHideFlags
	{
		// Token: 0x04002AB4 RID: 10932
		None,
		// Token: 0x04002AB5 RID: 10933
		Menu
	}

	// Token: 0x02000435 RID: 1077
	public class Category
	{
		// Token: 0x06001FA3 RID: 8099 RVA: 0x000F572C File Offset: 0x000F392C
		public void RecalculateTransforms()
		{
			for (int i = 0; i < UIElement.ViewCount; i++)
			{
				UIElement.ViewResolutionInfo viewResolutionInfo = UIElement.l_hViewResolutionInfoRaw[i];
				this.m_hTransforms[i].localScale = Vector3.one * viewResolutionInfo.m_fResolutionScaler;
			}
			this.m_hOverViewGameViewTransform.localScale = Vector3.one * UIElement.l_hViewResolutionInfoRaw[1].m_fOverViewResolutionScaler;
		}

		// Token: 0x06001FA4 RID: 8100 RVA: 0x000F578F File Offset: 0x000F398F
		public Transform GetParent(UIElement.View nView, UIElement.RenderQueue nRenderQueue, bool bAutoScale)
		{
			if (!bAutoScale)
			{
				return this.m_hTransform;
			}
			if (nView == UIElement.View.GameView && UIElement.IsOverViewRenderQueue(nRenderQueue))
			{
				return this.m_hOverViewGameViewTransform;
			}
			return this.m_hTransforms[(int)nView];
		}

		// Token: 0x06001FA5 RID: 8101 RVA: 0x000F57B8 File Offset: 0x000F39B8
		public Category(SGGameUI hGameUI, string sName, Transform hParent)
		{
			this.m_hGameUI = hGameUI;
			this.m_sLookUpName = sName;
			this.m_hGameObject = new GameObject(sName);
			this.m_hGameObject.SetActive(false);
			this.m_hTransform = this.m_hGameObject.transform;
			this.m_hTransform.SetParent(hParent, false);
			for (int i = 0; i < UIElement.ViewCount; i++)
			{
				UIElement.View view = (UIElement.View)i;
				GameObject gameObject = new GameObject(view.ToString());
				this.m_hTransforms[i] = gameObject.transform;
				this.m_hTransforms[i].localPosition = new Vector3(0f, 0f, 1f);
				this.m_hTransforms[i].SetParent(this.m_hTransform, false);
			}
			GameObject gameObject2 = new GameObject("Over View - GameView");
			this.m_hOverViewGameViewTransform = gameObject2.transform;
			this.m_hOverViewGameViewTransform.localPosition = new Vector3(0f, 0f, 1f);
			this.m_hOverViewGameViewTransform.SetParent(this.m_hTransform, false);
		}

		// Token: 0x06001FA6 RID: 8102 RVA: 0x000F58F0 File Offset: 0x000F3AF0
		public void SetHideFlag(SGGameUI.CategoryHideFlags nFlag, bool bValue)
		{
			bool flag = this.IsVisible();
			if (bValue)
			{
				this.m_nHideFlags |= nFlag;
			}
			else
			{
				this.m_nHideFlags &= ~nFlag;
			}
			if (flag != this.IsVisible())
			{
				this.UpdateVisibilityFromState();
			}
		}

		// Token: 0x06001FA7 RID: 8103 RVA: 0x000F5928 File Offset: 0x000F3B28
		private void UpdateVisibilityFromState()
		{
			bool flag = this.IsVisible();
			this.m_hGameObject.SetActive(flag);
			this.m_hGameUI.OnCategoryVisibilityChange(this, flag);
		}

		// Token: 0x06001FA8 RID: 8104 RVA: 0x000F5955 File Offset: 0x000F3B55
		public void SetCategoryVisible(bool bValue)
		{
			bool flag = this.IsVisible();
			this.m_bVisible = bValue;
			if (flag != this.IsVisible())
			{
				this.UpdateVisibilityFromState();
			}
		}

		// Token: 0x06001FA9 RID: 8105 RVA: 0x000F5972 File Offset: 0x000F3B72
		public void InitAndAddElement(UIElement hElement)
		{
			hElement.Init(this);
			this.m_hUIElements.Add(hElement);
			if (hElement.WantsUpdateElement())
			{
				this.m_hUpdateUIElements.Add(hElement);
			}
			if (hElement.WantsEarlyUpdate())
			{
				this.m_hEarlyUpdateUIElements.Add(hElement);
			}
		}

		// Token: 0x06001FAA RID: 8106 RVA: 0x000F59B0 File Offset: 0x000F3BB0
		public void AddElement(UIElement hElement)
		{
			hElement.transform.SetParent(this.m_hTransform, false);
			this.m_hUIElements.Add(hElement);
			if (hElement.WantsUpdateElement())
			{
				this.m_hUpdateUIElements.Add(hElement);
			}
			if (hElement.WantsEarlyUpdate())
			{
				this.m_hEarlyUpdateUIElements.Add(hElement);
			}
		}

		// Token: 0x06001FAB RID: 8107 RVA: 0x000F5A03 File Offset: 0x000F3C03
		public bool IsVisible()
		{
			return this.m_bVisible && this.m_nHideFlags == SGGameUI.CategoryHideFlags.None;
		}

		// Token: 0x06001FAC RID: 8108 RVA: 0x000F5A18 File Offset: 0x000F3C18
		public bool CompareCategoryName(string sName)
		{
			return string.Compare(sName, this.m_sLookUpName, true) == 0;
		}

		// Token: 0x06001FAD RID: 8109 RVA: 0x000F5A2A File Offset: 0x000F3C2A
		public string GetCategoryName()
		{
			return this.m_sLookUpName;
		}

		// Token: 0x06001FAE RID: 8110 RVA: 0x000F5A34 File Offset: 0x000F3C34
		public void SetAlphaScaler(float fAlpha)
		{
			int i = 0;
			int count = this.m_hUIElements.Count;
			while (i < count)
			{
				this.m_hUIElements[i].SetAlphaScaler(fAlpha);
				i++;
			}
		}

		// Token: 0x06001FAF RID: 8111 RVA: 0x000F5A6B File Offset: 0x000F3C6B
		public SGGameUI GetGameUI()
		{
			return this.m_hGameUI;
		}

		// Token: 0x04002AB6 RID: 10934
		private SGGameUI.CategoryHideFlags m_nHideFlags;

		// Token: 0x04002AB7 RID: 10935
		private string m_sLookUpName;

		// Token: 0x04002AB8 RID: 10936
		private bool m_bVisible;

		// Token: 0x04002AB9 RID: 10937
		private SGGameUI m_hGameUI;

		// Token: 0x04002ABA RID: 10938
		public GameObject m_hGameObject;

		// Token: 0x04002ABB RID: 10939
		public Transform m_hTransform;

		// Token: 0x04002ABC RID: 10940
		public List<UIElement> m_hUIElements = new List<UIElement>();

		// Token: 0x04002ABD RID: 10941
		public List<UIElement> m_hEarlyUpdateUIElements = new List<UIElement>();

		// Token: 0x04002ABE RID: 10942
		public List<UIElement> m_hUpdateUIElements = new List<UIElement>();

		// Token: 0x04002ABF RID: 10943
		public Transform[] m_hTransforms = new Transform[UIElement.ViewCount];

		// Token: 0x04002AC0 RID: 10944
		public Transform m_hOverViewGameViewTransform;
	}
}
