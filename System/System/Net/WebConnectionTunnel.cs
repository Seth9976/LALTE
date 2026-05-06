using System;
using System.IO;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x020006C4 RID: 1732
	internal class WebConnectionTunnel
	{
		// Token: 0x17000BA3 RID: 2979
		// (get) Token: 0x060037B4 RID: 14260 RVA: 0x000C3C82 File Offset: 0x000C1E82
		public HttpWebRequest Request { get; }

		// Token: 0x17000BA4 RID: 2980
		// (get) Token: 0x060037B5 RID: 14261 RVA: 0x000C3C8A File Offset: 0x000C1E8A
		public Uri ConnectUri { get; }

		// Token: 0x060037B6 RID: 14262 RVA: 0x000C3C92 File Offset: 0x000C1E92
		public WebConnectionTunnel(HttpWebRequest request, Uri connectUri)
		{
			this.Request = request;
			this.ConnectUri = connectUri;
		}

		// Token: 0x17000BA5 RID: 2981
		// (get) Token: 0x060037B7 RID: 14263 RVA: 0x000C3CA8 File Offset: 0x000C1EA8
		// (set) Token: 0x060037B8 RID: 14264 RVA: 0x000C3CB0 File Offset: 0x000C1EB0
		public bool Success { get; private set; }

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x060037B9 RID: 14265 RVA: 0x000C3CB9 File Offset: 0x000C1EB9
		// (set) Token: 0x060037BA RID: 14266 RVA: 0x000C3CC1 File Offset: 0x000C1EC1
		public bool CloseConnection { get; private set; }

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x060037BB RID: 14267 RVA: 0x000C3CCA File Offset: 0x000C1ECA
		// (set) Token: 0x060037BC RID: 14268 RVA: 0x000C3CD2 File Offset: 0x000C1ED2
		public int StatusCode { get; private set; }

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x060037BD RID: 14269 RVA: 0x000C3CDB File Offset: 0x000C1EDB
		// (set) Token: 0x060037BE RID: 14270 RVA: 0x000C3CE3 File Offset: 0x000C1EE3
		public string StatusDescription { get; private set; }

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x060037BF RID: 14271 RVA: 0x000C3CEC File Offset: 0x000C1EEC
		// (set) Token: 0x060037C0 RID: 14272 RVA: 0x000C3CF4 File Offset: 0x000C1EF4
		public string[] Challenge { get; private set; }

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x060037C1 RID: 14273 RVA: 0x000C3CFD File Offset: 0x000C1EFD
		// (set) Token: 0x060037C2 RID: 14274 RVA: 0x000C3D05 File Offset: 0x000C1F05
		public WebHeaderCollection Headers { get; private set; }

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x060037C3 RID: 14275 RVA: 0x000C3D0E File Offset: 0x000C1F0E
		// (set) Token: 0x060037C4 RID: 14276 RVA: 0x000C3D16 File Offset: 0x000C1F16
		public Version ProxyVersion { get; private set; }

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x060037C5 RID: 14277 RVA: 0x000C3D1F File Offset: 0x000C1F1F
		// (set) Token: 0x060037C6 RID: 14278 RVA: 0x000C3D27 File Offset: 0x000C1F27
		public byte[] Data { get; private set; }

		// Token: 0x060037C7 RID: 14279 RVA: 0x000C3D30 File Offset: 0x000C1F30
		internal async Task Initialize(Stream stream, CancellationToken cancellationToken)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CONNECT ");
			stringBuilder.Append(this.Request.Address.Host);
			stringBuilder.Append(':');
			stringBuilder.Append(this.Request.Address.Port);
			stringBuilder.Append(" HTTP/");
			if (this.Request.ProtocolVersion == HttpVersion.Version11)
			{
				stringBuilder.Append("1.1");
			}
			else
			{
				stringBuilder.Append("1.0");
			}
			stringBuilder.Append("\r\nHost: ");
			stringBuilder.Append(this.Request.Address.Authority);
			bool flag = false;
			string[] challenge = this.Challenge;
			this.Challenge = null;
			string text = this.Request.Headers["Proxy-Authorization"];
			bool have_auth = text != null;
			if (have_auth)
			{
				stringBuilder.Append("\r\nProxy-Authorization: ");
				stringBuilder.Append(text);
				flag = text.ToUpper().Contains("NTLM");
			}
			else if (challenge != null && this.StatusCode == 407)
			{
				ICredentials credentials = this.Request.Proxy.Credentials;
				have_auth = true;
				if (this.connectRequest == null)
				{
					this.connectRequest = (HttpWebRequest)WebRequest.Create(string.Concat(new string[]
					{
						this.ConnectUri.Scheme,
						"://",
						this.ConnectUri.Host,
						":",
						this.ConnectUri.Port.ToString(),
						"/"
					}));
					this.connectRequest.Method = "CONNECT";
					this.connectRequest.Credentials = credentials;
				}
				if (credentials != null)
				{
					for (int i = 0; i < challenge.Length; i++)
					{
						Authorization authorization = AuthenticationManager.Authenticate(challenge[i], this.connectRequest, credentials);
						if (authorization != null)
						{
							flag = authorization.ModuleAuthenticationType == "NTLM";
							stringBuilder.Append("\r\nProxy-Authorization: ");
							stringBuilder.Append(authorization.Message);
							break;
						}
					}
				}
			}
			if (flag)
			{
				stringBuilder.Append("\r\nProxy-Connection: keep-alive");
				this.ntlmAuthState++;
			}
			stringBuilder.Append("\r\n\r\n");
			this.StatusCode = 0;
			byte[] bytes = Encoding.Default.GetBytes(stringBuilder.ToString());
			await stream.WriteAsync(bytes, 0, bytes.Length, cancellationToken).ConfigureAwait(false);
			ValueTuple<WebHeaderCollection, byte[], int> valueTuple = await this.ReadHeaders(stream, cancellationToken).ConfigureAwait(false);
			this.Headers = valueTuple.Item1;
			this.Data = valueTuple.Item2;
			this.StatusCode = valueTuple.Item3;
			if ((!have_auth || this.ntlmAuthState == WebConnectionTunnel.NtlmAuthState.Challenge) && this.Headers != null && this.StatusCode == 407)
			{
				string text2 = this.Headers["Connection"];
				if (!string.IsNullOrEmpty(text2) && text2.ToLower() == "close")
				{
					this.CloseConnection = true;
				}
				this.Challenge = this.Headers.GetValues("Proxy-Authenticate");
				this.Success = false;
			}
			else
			{
				this.Success = this.StatusCode == 200 && this.Headers != null;
			}
			if (this.Challenge == null && (this.StatusCode == 401 || this.StatusCode == 407))
			{
				HttpWebResponse httpWebResponse = new HttpWebResponse(this.ConnectUri, "CONNECT", (HttpStatusCode)this.StatusCode, this.Headers);
				throw new WebException((this.StatusCode == 407) ? "(407) Proxy Authentication Required" : "(401) Unauthorized", null, WebExceptionStatus.ProtocolError, httpWebResponse);
			}
		}

		// Token: 0x060037C8 RID: 14280 RVA: 0x000C3D84 File Offset: 0x000C1F84
		private async Task<ValueTuple<WebHeaderCollection, byte[], int>> ReadHeaders(Stream stream, CancellationToken cancellationToken)
		{
			byte[] retBuffer = null;
			int status = 200;
			byte[] buffer = new byte[1024];
			MemoryStream ms = new MemoryStream();
			int num2;
			WebHeaderCollection webHeaderCollection;
			for (;;)
			{
				cancellationToken.ThrowIfCancellationRequested();
				int num = await stream.ReadAsync(buffer, 0, 1024, cancellationToken).ConfigureAwait(false);
				if (num == 0)
				{
					break;
				}
				ms.Write(buffer, 0, num);
				num2 = 0;
				string text = null;
				bool flag = false;
				webHeaderCollection = new WebHeaderCollection();
				while (WebConnection.ReadLine(ms.GetBuffer(), ref num2, (int)ms.Length, ref text))
				{
					if (text == null)
					{
						goto Block_2;
					}
					if (flag)
					{
						webHeaderCollection.Add(text);
					}
					else
					{
						string[] array = text.Split(' ', StringSplitOptions.None);
						if (array.Length < 2)
						{
							goto Block_6;
						}
						if (string.Compare(array[0], "HTTP/1.1", true) == 0)
						{
							this.ProxyVersion = HttpVersion.Version11;
						}
						else
						{
							if (string.Compare(array[0], "HTTP/1.0", true) != 0)
							{
								goto IL_022A;
							}
							this.ProxyVersion = HttpVersion.Version10;
						}
						status = (int)uint.Parse(array[1]);
						if (array.Length >= 3)
						{
							this.StatusDescription = string.Join(" ", array, 2, array.Length - 2);
						}
						flag = true;
					}
				}
			}
			throw WebConnection.GetException(WebExceptionStatus.ServerProtocolViolation, null);
			Block_2:
			string text2 = webHeaderCollection["Content-Length"];
			int num3;
			if (string.IsNullOrEmpty(text2) || !int.TryParse(text2, out num3))
			{
				num3 = 0;
			}
			if (ms.Length - (long)num2 - (long)num3 > 0L)
			{
				retBuffer = new byte[ms.Length - (long)num2 - (long)num3];
				Buffer.BlockCopy(ms.GetBuffer(), num2 + num3, retBuffer, 0, retBuffer.Length);
			}
			else
			{
				this.FlushContents(stream, num3 - (int)(ms.Length - (long)num2));
			}
			return new ValueTuple<WebHeaderCollection, byte[], int>(webHeaderCollection, retBuffer, status);
			Block_6:
			throw WebConnection.GetException(WebExceptionStatus.ServerProtocolViolation, null);
			IL_022A:
			throw WebConnection.GetException(WebExceptionStatus.ServerProtocolViolation, null);
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x000C3DD8 File Offset: 0x000C1FD8
		private void FlushContents(Stream stream, int contentLength)
		{
			while (contentLength > 0)
			{
				byte[] array = new byte[contentLength];
				int num = stream.Read(array, 0, contentLength);
				if (num <= 0)
				{
					break;
				}
				contentLength -= num;
			}
		}

		// Token: 0x04002085 RID: 8325
		private HttpWebRequest connectRequest;

		// Token: 0x04002086 RID: 8326
		private WebConnectionTunnel.NtlmAuthState ntlmAuthState;

		// Token: 0x020006C5 RID: 1733
		private enum NtlmAuthState
		{
			// Token: 0x04002090 RID: 8336
			None,
			// Token: 0x04002091 RID: 8337
			Challenge,
			// Token: 0x04002092 RID: 8338
			Response
		}
	}
}
