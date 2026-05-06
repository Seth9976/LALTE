using System;
using UnityEngine;

// Token: 0x020000BE RID: 190
public class AdventureGameCustomLogic : MonoBehaviour
{
	// Token: 0x060008D8 RID: 2264 RVA: 0x0003DC20 File Offset: 0x0003BE20
	public virtual Texture2D GetSceneImageOverride(int nAnimationFrame)
	{
		return null;
	}

	// Token: 0x060008D9 RID: 2265 RVA: 0x0003DC23 File Offset: 0x0003BE23
	public void SetAdventureGameLogic(AdventureGameLogic hAdventureGameLogic)
	{
		this.m_hAdventureGameLogic = hAdventureGameLogic;
	}

	// Token: 0x060008DA RID: 2266 RVA: 0x0003DC2C File Offset: 0x0003BE2C
	public virtual void SetActiveScene(AdventureGameScene hActiveScene)
	{
		this.m_hActiveScene = hActiveScene;
	}

	// Token: 0x060008DB RID: 2267 RVA: 0x0003DC35 File Offset: 0x0003BE35
	public virtual void OnActiveSceneSet(AdventureGameScene hActiveScene)
	{
	}

	// Token: 0x060008DC RID: 2268 RVA: 0x0003DC37 File Offset: 0x0003BE37
	public virtual string GetOverviewText(AdventureGameScene hActiveScene)
	{
		return string.Empty;
	}

	// Token: 0x060008DD RID: 2269 RVA: 0x0003DC3E File Offset: 0x0003BE3E
	public virtual void OnOptionPress(int nOption)
	{
	}

	// Token: 0x060008DE RID: 2270 RVA: 0x0003DC40 File Offset: 0x0003BE40
	public virtual void OnScenarioShow()
	{
	}

	// Token: 0x060008DF RID: 2271 RVA: 0x0003DC42 File Offset: 0x0003BE42
	public virtual void OnScenarioHide()
	{
	}

	// Token: 0x060008E0 RID: 2272 RVA: 0x0003DC44 File Offset: 0x0003BE44
	public virtual void OnUpdate(float fDeltaTime, bool bNoInput)
	{
	}

	// Token: 0x060008E1 RID: 2273 RVA: 0x0003DC46 File Offset: 0x0003BE46
	public virtual void OnReset()
	{
	}

	// Token: 0x060008E2 RID: 2274 RVA: 0x0003DC48 File Offset: 0x0003BE48
	public virtual void QueueRenderItems(UIElement_AdventureGame hUIElement)
	{
	}

	// Token: 0x060008E3 RID: 2275 RVA: 0x0003DC4A File Offset: 0x0003BE4A
	public virtual void OnHotspotEventCallback(AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hActiveState, ref bool bNeedsReprocess)
	{
	}

	// Token: 0x060008E4 RID: 2276 RVA: 0x0003DC4C File Offset: 0x0003BE4C
	public virtual bool IsInHotspotCustom(Vector2 vCursorPos, Vector3 vCursorPosWorld, AdventureGameHotSpot hHotSpot)
	{
		return false;
	}

	// Token: 0x060008E5 RID: 2277 RVA: 0x0003DC4F File Offset: 0x0003BE4F
	public virtual float GetBackgroundLoopVolumeScaler()
	{
		return 1f;
	}

	// Token: 0x060008E6 RID: 2278 RVA: 0x0003DC56 File Offset: 0x0003BE56
	public virtual int GetOptionCount(AdventureGameScene hScene)
	{
		return 0;
	}

	// Token: 0x060008E7 RID: 2279 RVA: 0x0003DC59 File Offset: 0x0003BE59
	public virtual bool GetOption(AdventureGameScene hScene, int nIndex, out string sText)
	{
		sText = string.Empty;
		return false;
	}

	// Token: 0x060008E8 RID: 2280 RVA: 0x0003DC63 File Offset: 0x0003BE63
	public virtual void OnInspectTextShow(int nMultipleDescriptionTextIndex, AdventureGameHotSpot hHotSpot, AdventureGameHotSpot.State hHotSpotState)
	{
	}

	// Token: 0x0400099E RID: 2462
	protected AdventureGameScene m_hActiveScene;

	// Token: 0x0400099F RID: 2463
	protected AdventureGameLogic m_hAdventureGameLogic;
}
