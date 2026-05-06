using System;

namespace Valve.Steamworks
{
	// Token: 0x02000029 RID: 41
	public abstract class ISteamHTMLSurface
	{
		// Token: 0x06000280 RID: 640
		public abstract IntPtr GetIntPtr();

		// Token: 0x06000281 RID: 641
		public abstract void DestructISteamHTMLSurface();

		// Token: 0x06000282 RID: 642
		public abstract bool Init();

		// Token: 0x06000283 RID: 643
		public abstract bool Shutdown();

		// Token: 0x06000284 RID: 644
		public abstract ulong CreateBrowser(string pchUserAgent, string pchUserCSS);

		// Token: 0x06000285 RID: 645
		public abstract void RemoveBrowser(uint unBrowserHandle);

		// Token: 0x06000286 RID: 646
		public abstract void LoadURL(uint unBrowserHandle, string pchURL, string pchPostData);

		// Token: 0x06000287 RID: 647
		public abstract void SetSize(uint unBrowserHandle, uint unWidth, uint unHeight);

		// Token: 0x06000288 RID: 648
		public abstract void StopLoad(uint unBrowserHandle);

		// Token: 0x06000289 RID: 649
		public abstract void Reload(uint unBrowserHandle);

		// Token: 0x0600028A RID: 650
		public abstract void GoBack(uint unBrowserHandle);

		// Token: 0x0600028B RID: 651
		public abstract void GoForward(uint unBrowserHandle);

		// Token: 0x0600028C RID: 652
		public abstract void AddHeader(uint unBrowserHandle, string pchKey, string pchValue);

		// Token: 0x0600028D RID: 653
		public abstract void ExecuteJavascript(uint unBrowserHandle, string pchScript);

		// Token: 0x0600028E RID: 654
		public abstract void MouseUp(uint unBrowserHandle, uint eMouseButton);

		// Token: 0x0600028F RID: 655
		public abstract void MouseDown(uint unBrowserHandle, uint eMouseButton);

		// Token: 0x06000290 RID: 656
		public abstract void MouseDoubleClick(uint unBrowserHandle, uint eMouseButton);

		// Token: 0x06000291 RID: 657
		public abstract void MouseMove(uint unBrowserHandle, int x, int y);

		// Token: 0x06000292 RID: 658
		public abstract void MouseWheel(uint unBrowserHandle, int nDelta);

		// Token: 0x06000293 RID: 659
		public abstract void KeyDown(uint unBrowserHandle, uint nNativeKeyCode, uint eHTMLKeyModifiers);

		// Token: 0x06000294 RID: 660
		public abstract void KeyUp(uint unBrowserHandle, uint nNativeKeyCode, uint eHTMLKeyModifiers);

		// Token: 0x06000295 RID: 661
		public abstract void KeyChar(uint unBrowserHandle, uint cUnicodeChar, uint eHTMLKeyModifiers);

		// Token: 0x06000296 RID: 662
		public abstract void SetHorizontalScroll(uint unBrowserHandle, uint nAbsolutePixelScroll);

		// Token: 0x06000297 RID: 663
		public abstract void SetVerticalScroll(uint unBrowserHandle, uint nAbsolutePixelScroll);

		// Token: 0x06000298 RID: 664
		public abstract void SetKeyFocus(uint unBrowserHandle, bool bHasKeyFocus);

		// Token: 0x06000299 RID: 665
		public abstract void ViewSource(uint unBrowserHandle);

		// Token: 0x0600029A RID: 666
		public abstract void CopyToClipboard(uint unBrowserHandle);

		// Token: 0x0600029B RID: 667
		public abstract void PasteFromClipboard(uint unBrowserHandle);

		// Token: 0x0600029C RID: 668
		public abstract void Find(uint unBrowserHandle, string pchSearchStr, bool bCurrentlyInFind, bool bReverse);

		// Token: 0x0600029D RID: 669
		public abstract void StopFind(uint unBrowserHandle);

		// Token: 0x0600029E RID: 670
		public abstract void GetLinkAtPosition(uint unBrowserHandle, int x, int y);

		// Token: 0x0600029F RID: 671
		public abstract void SetCookie(string pchHostname, string pchKey, string pchValue, string pchPath, ulong nExpires, bool bSecure, bool bHTTPOnly);

		// Token: 0x060002A0 RID: 672
		public abstract void SetPageScaleFactor(uint unBrowserHandle, float flZoom, int nPointX, int nPointY);

		// Token: 0x060002A1 RID: 673
		public abstract void SetBackgroundMode(uint unBrowserHandle, bool bBackgroundMode);

		// Token: 0x060002A2 RID: 674
		public abstract void SetDPIScalingFactor(uint unBrowserHandle, float flDPIScaling);

		// Token: 0x060002A3 RID: 675
		public abstract void AllowStartRequest(uint unBrowserHandle, bool bAllowed);

		// Token: 0x060002A4 RID: 676
		public abstract void JSDialogResponse(uint unBrowserHandle, bool bResult);
	}
}
