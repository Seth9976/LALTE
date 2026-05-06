using System;
using Valve.Interop;

namespace Valve.Steamworks
{
	// Token: 0x02000040 RID: 64
	public class CSteamHTTP : ISteamHTTP
	{
		// Token: 0x060004F0 RID: 1264 RVA: 0x000052AA File Offset: 0x000034AA
		public CSteamHTTP(IntPtr SteamHTTP)
		{
			this.m_pSteamHTTP = SteamHTTP;
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x000052B9 File Offset: 0x000034B9
		public override IntPtr GetIntPtr()
		{
			return this.m_pSteamHTTP;
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x000052C1 File Offset: 0x000034C1
		private void CheckIfUsable()
		{
			if (this.m_pSteamHTTP == IntPtr.Zero)
			{
				throw new Exception("Steam Pointer not configured");
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x000052E0 File Offset: 0x000034E0
		public override uint CreateHTTPRequest(uint eHTTPRequestMethod, string pchAbsoluteURL)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_CreateHTTPRequest(this.m_pSteamHTTP, eHTTPRequestMethod, pchAbsoluteURL);
		}

		// Token: 0x060004F4 RID: 1268 RVA: 0x000052F5 File Offset: 0x000034F5
		public override bool SetHTTPRequestContextValue(uint hRequest, ulong ulContextValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SetHTTPRequestContextValue(this.m_pSteamHTTP, hRequest, ulContextValue);
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0000530A File Offset: 0x0000350A
		public override bool SetHTTPRequestNetworkActivityTimeout(uint hRequest, uint unTimeoutSeconds)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SetHTTPRequestNetworkActivityTimeout(this.m_pSteamHTTP, hRequest, unTimeoutSeconds);
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0000531F File Offset: 0x0000351F
		public override bool SetHTTPRequestHeaderValue(uint hRequest, string pchHeaderName, string pchHeaderValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SetHTTPRequestHeaderValue(this.m_pSteamHTTP, hRequest, pchHeaderName, pchHeaderValue);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x00005335 File Offset: 0x00003535
		public override bool SetHTTPRequestGetOrPostParameter(uint hRequest, string pchParamName, string pchParamValue)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SetHTTPRequestGetOrPostParameter(this.m_pSteamHTTP, hRequest, pchParamName, pchParamValue);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0000534B File Offset: 0x0000354B
		public override bool SendHTTPRequest(uint hRequest, ref ulong pCallHandle)
		{
			this.CheckIfUsable();
			pCallHandle = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SendHTTPRequest(this.m_pSteamHTTP, hRequest, ref pCallHandle);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00005364 File Offset: 0x00003564
		public override bool SendHTTPRequestAndStreamResponse(uint hRequest, ref ulong pCallHandle)
		{
			this.CheckIfUsable();
			pCallHandle = 0UL;
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SendHTTPRequestAndStreamResponse(this.m_pSteamHTTP, hRequest, ref pCallHandle);
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0000537D File Offset: 0x0000357D
		public override bool DeferHTTPRequest(uint hRequest)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_DeferHTTPRequest(this.m_pSteamHTTP, hRequest);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00005391 File Offset: 0x00003591
		public override bool PrioritizeHTTPRequest(uint hRequest)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_PrioritizeHTTPRequest(this.m_pSteamHTTP, hRequest);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000053A5 File Offset: 0x000035A5
		public override bool GetHTTPResponseHeaderSize(uint hRequest, string pchHeaderName, ref uint unResponseHeaderSize)
		{
			this.CheckIfUsable();
			unResponseHeaderSize = 0U;
			return NativeEntrypoints.SteamAPI_ISteamHTTP_GetHTTPResponseHeaderSize(this.m_pSteamHTTP, hRequest, pchHeaderName, ref unResponseHeaderSize);
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x000053BE File Offset: 0x000035BE
		public override bool GetHTTPResponseHeaderValue(uint hRequest, string pchHeaderName, IntPtr pHeaderValueBuffer, uint unBufferSize)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_GetHTTPResponseHeaderValue(this.m_pSteamHTTP, hRequest, pchHeaderName, pHeaderValueBuffer, unBufferSize);
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x000053D6 File Offset: 0x000035D6
		public override bool GetHTTPResponseBodySize(uint hRequest, ref uint unBodySize)
		{
			this.CheckIfUsable();
			unBodySize = 0U;
			return NativeEntrypoints.SteamAPI_ISteamHTTP_GetHTTPResponseBodySize(this.m_pSteamHTTP, hRequest, ref unBodySize);
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x000053EE File Offset: 0x000035EE
		public override bool GetHTTPResponseBodyData(uint hRequest, IntPtr pBodyDataBuffer, uint unBufferSize)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_GetHTTPResponseBodyData(this.m_pSteamHTTP, hRequest, pBodyDataBuffer, unBufferSize);
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00005404 File Offset: 0x00003604
		public override bool GetHTTPStreamingResponseBodyData(uint hRequest, uint cOffset, IntPtr pBodyDataBuffer, uint unBufferSize)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_GetHTTPStreamingResponseBodyData(this.m_pSteamHTTP, hRequest, cOffset, pBodyDataBuffer, unBufferSize);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0000541C File Offset: 0x0000361C
		public override bool ReleaseHTTPRequest(uint hRequest)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_ReleaseHTTPRequest(this.m_pSteamHTTP, hRequest);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00005430 File Offset: 0x00003630
		public override bool GetHTTPDownloadProgressPct(uint hRequest, ref float pflPercentOut)
		{
			this.CheckIfUsable();
			pflPercentOut = 0f;
			return NativeEntrypoints.SteamAPI_ISteamHTTP_GetHTTPDownloadProgressPct(this.m_pSteamHTTP, hRequest, ref pflPercentOut);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0000544C File Offset: 0x0000364C
		public override bool SetHTTPRequestRawPostBody(uint hRequest, string pchContentType, IntPtr pubBody, uint unBodyLen)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SetHTTPRequestRawPostBody(this.m_pSteamHTTP, hRequest, pchContentType, pubBody, unBodyLen);
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00005464 File Offset: 0x00003664
		public override uint CreateCookieContainer(bool bAllowResponsesToModify)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_CreateCookieContainer(this.m_pSteamHTTP, bAllowResponsesToModify);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00005478 File Offset: 0x00003678
		public override bool ReleaseCookieContainer(uint hCookieContainer)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_ReleaseCookieContainer(this.m_pSteamHTTP, hCookieContainer);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0000548C File Offset: 0x0000368C
		public override bool SetCookie(uint hCookieContainer, string pchHost, string pchUrl, string pchCookie)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SetCookie(this.m_pSteamHTTP, hCookieContainer, pchHost, pchUrl, pchCookie);
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x000054A4 File Offset: 0x000036A4
		public override bool SetHTTPRequestCookieContainer(uint hRequest, uint hCookieContainer)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SetHTTPRequestCookieContainer(this.m_pSteamHTTP, hRequest, hCookieContainer);
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x000054B9 File Offset: 0x000036B9
		public override bool SetHTTPRequestUserAgentInfo(uint hRequest, string pchUserAgentInfo)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SetHTTPRequestUserAgentInfo(this.m_pSteamHTTP, hRequest, pchUserAgentInfo);
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x000054CE File Offset: 0x000036CE
		public override bool SetHTTPRequestRequiresVerifiedCertificate(uint hRequest, bool bRequireVerifiedCertificate)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SetHTTPRequestRequiresVerifiedCertificate(this.m_pSteamHTTP, hRequest, bRequireVerifiedCertificate);
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x000054E3 File Offset: 0x000036E3
		public override bool SetHTTPRequestAbsoluteTimeoutMS(uint hRequest, uint unMilliseconds)
		{
			this.CheckIfUsable();
			return NativeEntrypoints.SteamAPI_ISteamHTTP_SetHTTPRequestAbsoluteTimeoutMS(this.m_pSteamHTTP, hRequest, unMilliseconds);
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x000054F8 File Offset: 0x000036F8
		public override bool GetHTTPRequestWasTimedOut(uint hRequest, ref bool pbWasTimedOut)
		{
			this.CheckIfUsable();
			pbWasTimedOut = false;
			return NativeEntrypoints.SteamAPI_ISteamHTTP_GetHTTPRequestWasTimedOut(this.m_pSteamHTTP, hRequest, ref pbWasTimedOut);
		}

		// Token: 0x0400003D RID: 61
		private IntPtr m_pSteamHTTP;
	}
}
