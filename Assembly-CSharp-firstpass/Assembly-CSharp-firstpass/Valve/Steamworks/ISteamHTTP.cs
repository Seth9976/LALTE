using System;

namespace Valve.Steamworks
{
	// Token: 0x02000025 RID: 37
	public abstract class ISteamHTTP
	{
		// Token: 0x060001F1 RID: 497
		public abstract IntPtr GetIntPtr();

		// Token: 0x060001F2 RID: 498
		public abstract uint CreateHTTPRequest(uint eHTTPRequestMethod, string pchAbsoluteURL);

		// Token: 0x060001F3 RID: 499
		public abstract bool SetHTTPRequestContextValue(uint hRequest, ulong ulContextValue);

		// Token: 0x060001F4 RID: 500
		public abstract bool SetHTTPRequestNetworkActivityTimeout(uint hRequest, uint unTimeoutSeconds);

		// Token: 0x060001F5 RID: 501
		public abstract bool SetHTTPRequestHeaderValue(uint hRequest, string pchHeaderName, string pchHeaderValue);

		// Token: 0x060001F6 RID: 502
		public abstract bool SetHTTPRequestGetOrPostParameter(uint hRequest, string pchParamName, string pchParamValue);

		// Token: 0x060001F7 RID: 503
		public abstract bool SendHTTPRequest(uint hRequest, ref ulong pCallHandle);

		// Token: 0x060001F8 RID: 504
		public abstract bool SendHTTPRequestAndStreamResponse(uint hRequest, ref ulong pCallHandle);

		// Token: 0x060001F9 RID: 505
		public abstract bool DeferHTTPRequest(uint hRequest);

		// Token: 0x060001FA RID: 506
		public abstract bool PrioritizeHTTPRequest(uint hRequest);

		// Token: 0x060001FB RID: 507
		public abstract bool GetHTTPResponseHeaderSize(uint hRequest, string pchHeaderName, ref uint unResponseHeaderSize);

		// Token: 0x060001FC RID: 508
		public abstract bool GetHTTPResponseHeaderValue(uint hRequest, string pchHeaderName, IntPtr pHeaderValueBuffer, uint unBufferSize);

		// Token: 0x060001FD RID: 509
		public abstract bool GetHTTPResponseBodySize(uint hRequest, ref uint unBodySize);

		// Token: 0x060001FE RID: 510
		public abstract bool GetHTTPResponseBodyData(uint hRequest, IntPtr pBodyDataBuffer, uint unBufferSize);

		// Token: 0x060001FF RID: 511
		public abstract bool GetHTTPStreamingResponseBodyData(uint hRequest, uint cOffset, IntPtr pBodyDataBuffer, uint unBufferSize);

		// Token: 0x06000200 RID: 512
		public abstract bool ReleaseHTTPRequest(uint hRequest);

		// Token: 0x06000201 RID: 513
		public abstract bool GetHTTPDownloadProgressPct(uint hRequest, ref float pflPercentOut);

		// Token: 0x06000202 RID: 514
		public abstract bool SetHTTPRequestRawPostBody(uint hRequest, string pchContentType, IntPtr pubBody, uint unBodyLen);

		// Token: 0x06000203 RID: 515
		public abstract uint CreateCookieContainer(bool bAllowResponsesToModify);

		// Token: 0x06000204 RID: 516
		public abstract bool ReleaseCookieContainer(uint hCookieContainer);

		// Token: 0x06000205 RID: 517
		public abstract bool SetCookie(uint hCookieContainer, string pchHost, string pchUrl, string pchCookie);

		// Token: 0x06000206 RID: 518
		public abstract bool SetHTTPRequestCookieContainer(uint hRequest, uint hCookieContainer);

		// Token: 0x06000207 RID: 519
		public abstract bool SetHTTPRequestUserAgentInfo(uint hRequest, string pchUserAgentInfo);

		// Token: 0x06000208 RID: 520
		public abstract bool SetHTTPRequestRequiresVerifiedCertificate(uint hRequest, bool bRequireVerifiedCertificate);

		// Token: 0x06000209 RID: 521
		public abstract bool SetHTTPRequestAbsoluteTimeoutMS(uint hRequest, uint unMilliseconds);

		// Token: 0x0600020A RID: 522
		public abstract bool GetHTTPRequestWasTimedOut(uint hRequest, ref bool pbWasTimedOut);
	}
}
