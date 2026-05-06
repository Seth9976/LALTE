using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000044 RID: 68
	public class CSteamHTMLSurface : ISteamHTMLSurface
	{
		// Token: 0x06000583 RID: 1411 RVA: 0x00006019 File Offset: 0x00004219
		public CSteamHTMLSurface(IntPtr SteamHTMLSurface)
		{
			this.m_pSteamHTMLSurface = SteamHTMLSurface;
		}

		// Token: 0x06000584 RID: 1412 RVA: 0x00006028 File Offset: 0x00004228
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamHTMLSurface;
		}

		// Token: 0x06000585 RID: 1413 RVA: 0x00006030 File Offset: 0x00004230
		private void CheckIfUsable()
		{
			if (this.m_pSteamHTMLSurface == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x06000586 RID: 1414 RVA: 0x0000604F File Offset: 0x0000424F
		public override void DestructISteamHTMLSurface()
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_DestructISteamHTMLSurface(this.m_pSteamHTMLSurface);
		}

		// Token: 0x06000587 RID: 1415 RVA: 0x00006062 File Offset: 0x00004262
		public override bool Init()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTMLSurface_Init(this.m_pSteamHTMLSurface);
		}

		// Token: 0x06000588 RID: 1416 RVA: 0x00006075 File Offset: 0x00004275
		public override bool Shutdown()
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTMLSurface_Shutdown(this.m_pSteamHTMLSurface);
		}

		// Token: 0x06000589 RID: 1417 RVA: 0x00006088 File Offset: 0x00004288
		public override ulong CreateBrowser(string pchUserAgent, string pchUserCSS)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTMLSurface_CreateBrowser(this.m_pSteamHTMLSurface, pchUserAgent, pchUserCSS);
		}

		// Token: 0x0600058A RID: 1418 RVA: 0x0000609D File Offset: 0x0000429D
		public override void RemoveBrowser(uint unBrowserHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_RemoveBrowser(this.m_pSteamHTMLSurface, unBrowserHandle);
		}

		// Token: 0x0600058B RID: 1419 RVA: 0x000060B1 File Offset: 0x000042B1
		public override void LoadURL(uint unBrowserHandle, string pchURL, string pchPostData)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_LoadURL(this.m_pSteamHTMLSurface, unBrowserHandle, pchURL, pchPostData);
		}

		// Token: 0x0600058C RID: 1420 RVA: 0x000060C7 File Offset: 0x000042C7
		public override void SetSize(uint unBrowserHandle, uint unWidth, uint unHeight)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_SetSize(this.m_pSteamHTMLSurface, unBrowserHandle, unWidth, unHeight);
		}

		// Token: 0x0600058D RID: 1421 RVA: 0x000060DD File Offset: 0x000042DD
		public override void StopLoad(uint unBrowserHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_StopLoad(this.m_pSteamHTMLSurface, unBrowserHandle);
		}

		// Token: 0x0600058E RID: 1422 RVA: 0x000060F1 File Offset: 0x000042F1
		public override void Reload(uint unBrowserHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_Reload(this.m_pSteamHTMLSurface, unBrowserHandle);
		}

		// Token: 0x0600058F RID: 1423 RVA: 0x00006105 File Offset: 0x00004305
		public override void GoBack(uint unBrowserHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_GoBack(this.m_pSteamHTMLSurface, unBrowserHandle);
		}

		// Token: 0x06000590 RID: 1424 RVA: 0x00006119 File Offset: 0x00004319
		public override void GoForward(uint unBrowserHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_GoForward(this.m_pSteamHTMLSurface, unBrowserHandle);
		}

		// Token: 0x06000591 RID: 1425 RVA: 0x0000612D File Offset: 0x0000432D
		public override void AddHeader(uint unBrowserHandle, string pchKey, string pchValue)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_AddHeader(this.m_pSteamHTMLSurface, unBrowserHandle, pchKey, pchValue);
		}

		// Token: 0x06000592 RID: 1426 RVA: 0x00006143 File Offset: 0x00004343
		public override void ExecuteJavascript(uint unBrowserHandle, string pchScript)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_ExecuteJavascript(this.m_pSteamHTMLSurface, unBrowserHandle, pchScript);
		}

		// Token: 0x06000593 RID: 1427 RVA: 0x00006158 File Offset: 0x00004358
		public override void MouseUp(uint unBrowserHandle, uint eMouseButton)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_MouseUp(this.m_pSteamHTMLSurface, unBrowserHandle, eMouseButton);
		}

		// Token: 0x06000594 RID: 1428 RVA: 0x0000616D File Offset: 0x0000436D
		public override void MouseDown(uint unBrowserHandle, uint eMouseButton)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_MouseDown(this.m_pSteamHTMLSurface, unBrowserHandle, eMouseButton);
		}

		// Token: 0x06000595 RID: 1429 RVA: 0x00006182 File Offset: 0x00004382
		public override void MouseDoubleClick(uint unBrowserHandle, uint eMouseButton)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_MouseDoubleClick(this.m_pSteamHTMLSurface, unBrowserHandle, eMouseButton);
		}

		// Token: 0x06000596 RID: 1430 RVA: 0x00006197 File Offset: 0x00004397
		public override void MouseMove(uint unBrowserHandle, int x, int y)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_MouseMove(this.m_pSteamHTMLSurface, unBrowserHandle, x, y);
		}

		// Token: 0x06000597 RID: 1431 RVA: 0x000061AD File Offset: 0x000043AD
		public override void MouseWheel(uint unBrowserHandle, int nDelta)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_MouseWheel(this.m_pSteamHTMLSurface, unBrowserHandle, nDelta);
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x000061C2 File Offset: 0x000043C2
		public override void KeyDown(uint unBrowserHandle, uint nNativeKeyCode, uint eHTMLKeyModifiers)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_KeyDown(this.m_pSteamHTMLSurface, unBrowserHandle, nNativeKeyCode, eHTMLKeyModifiers);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x000061D8 File Offset: 0x000043D8
		public override void KeyUp(uint unBrowserHandle, uint nNativeKeyCode, uint eHTMLKeyModifiers)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_KeyUp(this.m_pSteamHTMLSurface, unBrowserHandle, nNativeKeyCode, eHTMLKeyModifiers);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x000061EE File Offset: 0x000043EE
		public override void KeyChar(uint unBrowserHandle, uint cUnicodeChar, uint eHTMLKeyModifiers)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_KeyChar(this.m_pSteamHTMLSurface, unBrowserHandle, cUnicodeChar, eHTMLKeyModifiers);
		}

		// Token: 0x0600059B RID: 1435 RVA: 0x00006204 File Offset: 0x00004404
		public override void SetHorizontalScroll(uint unBrowserHandle, uint nAbsolutePixelScroll)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_SetHorizontalScroll(this.m_pSteamHTMLSurface, unBrowserHandle, nAbsolutePixelScroll);
		}

		// Token: 0x0600059C RID: 1436 RVA: 0x00006219 File Offset: 0x00004419
		public override void SetVerticalScroll(uint unBrowserHandle, uint nAbsolutePixelScroll)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_SetVerticalScroll(this.m_pSteamHTMLSurface, unBrowserHandle, nAbsolutePixelScroll);
		}

		// Token: 0x0600059D RID: 1437 RVA: 0x0000622E File Offset: 0x0000442E
		public override void SetKeyFocus(uint unBrowserHandle, bool bHasKeyFocus)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_SetKeyFocus(this.m_pSteamHTMLSurface, unBrowserHandle, bHasKeyFocus);
		}

		// Token: 0x0600059E RID: 1438 RVA: 0x00006243 File Offset: 0x00004443
		public override void ViewSource(uint unBrowserHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_ViewSource(this.m_pSteamHTMLSurface, unBrowserHandle);
		}

		// Token: 0x0600059F RID: 1439 RVA: 0x00006257 File Offset: 0x00004457
		public override void CopyToClipboard(uint unBrowserHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_CopyToClipboard(this.m_pSteamHTMLSurface, unBrowserHandle);
		}

		// Token: 0x060005A0 RID: 1440 RVA: 0x0000626B File Offset: 0x0000446B
		public override void PasteFromClipboard(uint unBrowserHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_PasteFromClipboard(this.m_pSteamHTMLSurface, unBrowserHandle);
		}

		// Token: 0x060005A1 RID: 1441 RVA: 0x0000627F File Offset: 0x0000447F
		public override void Find(uint unBrowserHandle, string pchSearchStr, bool bCurrentlyInFind, bool bReverse)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_Find(this.m_pSteamHTMLSurface, unBrowserHandle, pchSearchStr, bCurrentlyInFind, bReverse);
		}

		// Token: 0x060005A2 RID: 1442 RVA: 0x00006297 File Offset: 0x00004497
		public override void StopFind(uint unBrowserHandle)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_StopFind(this.m_pSteamHTMLSurface, unBrowserHandle);
		}

		// Token: 0x060005A3 RID: 1443 RVA: 0x000062AB File Offset: 0x000044AB
		public override void GetLinkAtPosition(uint unBrowserHandle, int x, int y)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_GetLinkAtPosition(this.m_pSteamHTMLSurface, unBrowserHandle, x, y);
		}

		// Token: 0x060005A4 RID: 1444 RVA: 0x000062C1 File Offset: 0x000044C1
		public override void SetCookie(string pchHostname, string pchKey, string pchValue, string pchPath, ulong nExpires, bool bSecure, bool bHTTPOnly)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_SetCookie(this.m_pSteamHTMLSurface, pchHostname, pchKey, pchValue, pchPath, nExpires, bSecure, bHTTPOnly);
		}

		// Token: 0x060005A5 RID: 1445 RVA: 0x000062DF File Offset: 0x000044DF
		public override void SetPageScaleFactor(uint unBrowserHandle, float flZoom, int nPointX, int nPointY)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_SetPageScaleFactor(this.m_pSteamHTMLSurface, unBrowserHandle, flZoom, nPointX, nPointY);
		}

		// Token: 0x060005A6 RID: 1446 RVA: 0x000062F7 File Offset: 0x000044F7
		public override void SetBackgroundMode(uint unBrowserHandle, bool bBackgroundMode)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_SetBackgroundMode(this.m_pSteamHTMLSurface, unBrowserHandle, bBackgroundMode);
		}

		// Token: 0x060005A7 RID: 1447 RVA: 0x0000630C File Offset: 0x0000450C
		public override void SetDPIScalingFactor(uint unBrowserHandle, float flDPIScaling)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_SetDPIScalingFactor(this.m_pSteamHTMLSurface, unBrowserHandle, flDPIScaling);
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x00006321 File Offset: 0x00004521
		public override void AllowStartRequest(uint unBrowserHandle, bool bAllowed)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_AllowStartRequest(this.m_pSteamHTMLSurface, unBrowserHandle, bAllowed);
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x00006336 File Offset: 0x00004536
		public override void JSDialogResponse(uint unBrowserHandle, bool bResult)
		{
			this.CheckIfUsable();
			NativeEntrypoints.SteamAPI_ISteamHTMLSurface_JSDialogResponse(this.m_pSteamHTMLSurface, unBrowserHandle, bResult);
		}

		// Token: 0x04000041 RID: 65
		private IntPtr m_pSteamHTMLSurface;
	}
}
