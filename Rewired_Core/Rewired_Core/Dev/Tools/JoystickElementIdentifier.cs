using System;
using Rewired.Interfaces;
using Rewired.Internal;
using Rewired.Platforms;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.Dev.Tools
{
	// Token: 0x02000503 RID: 1283
	[AddComponentMenu("")]
	[RequireComponent(typeof(GUIText))]
	public sealed class JoystickElementIdentifier : MonoBehaviour
	{
		// Token: 0x0600342C RID: 13356 RVA: 0x000C337C File Offset: 0x000C157C
		public void Awake()
		{
			if (!this.xAFdvqSZtViXggfQqGyCYQuknntq())
			{
				return;
			}
			if (base.transform.position != Vector3.zero)
			{
				base.transform.position = Vector3.zero;
			}
			if (ReInput.UserData.ConfigVars.alwaysUseUnityInput || ReInput.usingUnityInput)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU = new ISRjdsIVwwOmsyIdQZPygQBSIDnW();
			}
			else
			{
				Platform platform = UnityTools.platform;
				if (UnityTools.isEditor)
				{
					switch (UnityTools.editorPlatform)
					{
					case EditorPlatform.OSX:
						platform = Platform.OSX;
						break;
					case EditorPlatform.Windows:
						platform = Platform.Windows;
						break;
					case EditorPlatform.Linux:
						platform = Platform.Linux;
						break;
					}
				}
				InputSource inputSource = ReInput.primaryInputManager.inputSourceType;
				if (inputSource == InputSource.Fallback || inputSource == InputSource.Fallback_PreConfigured)
				{
					this.bxXzZnMimdBgOebMygdpyLibbkTU = new ISRjdsIVwwOmsyIdQZPygQBSIDnW();
				}
				if (this.bxXzZnMimdBgOebMygdpyLibbkTU == null)
				{
					if (platform <= Platform.WebGL)
					{
						switch (platform)
						{
						case Platform.Windows:
							inputSource = ReInput.primaryInputManager.inputSourceType;
							if (inputSource != InputSource.DirectInput)
							{
								if (inputSource == InputSource.RawInput)
								{
									this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("Rewired_Windows", "RawInput") as IElementIdentifierTool;
								}
							}
							else
							{
								this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("Rewired_Windows", "DirectInput") as IElementIdentifierTool;
							}
							break;
						case Platform.WindowsAppStore:
							this.bxXzZnMimdBgOebMygdpyLibbkTU = new ISRjdsIVwwOmsyIdQZPygQBSIDnW();
							break;
						case Platform.WindowsPhone8:
						case Platform.iOS:
							break;
						case Platform.OSX:
							this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("Rewired_OSX", "OSX") as IElementIdentifierTool;
							break;
						case Platform.Linux:
							this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("Rewired_Linux", "Linux") as IElementIdentifierTool;
							break;
						default:
							if (platform == Platform.WebGL)
							{
								this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("Rewired_WebGL", "WebGL") as IElementIdentifierTool;
							}
							break;
						}
					}
					else if (platform != Platform.WindowsUWP)
					{
						if (platform != Platform.Stadia)
						{
							if (platform - Platform.GameCoreXboxOne <= 1)
							{
								this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("Rewired_GameCore", "GameCore") as IElementIdentifierTool;
							}
						}
						else
						{
							this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("Rewired_Stadia", "Stadia") as IElementIdentifierTool;
						}
					}
					else
					{
						this.bxXzZnMimdBgOebMygdpyLibbkTU = RDHKzyNSrWkHHkaXhIYNmropmNTx.wvYFjyGcVIgEFtXRLtzNhkxBbQoGA("", "WindowsUWP") as IElementIdentifierTool;
					}
				}
			}
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU == null)
			{
				Logger.LogWarning("There was an error initializing the platform tool for the current platform and input source. Unity input will be shown instead.");
				this.bxXzZnMimdBgOebMygdpyLibbkTU = new ISRjdsIVwwOmsyIdQZPygQBSIDnW();
			}
			this.bxXzZnMimdBgOebMygdpyLibbkTU.Initialize(GUIText.CreateLogger(base.gameObject));
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x00036D48 File Offset: 0x00034F48
		public void Start()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.Start();
			}
		}

		// Token: 0x0600342E RID: 13358 RVA: 0x00036D5D File Offset: 0x00034F5D
		public void Update()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.Update();
			}
		}

		// Token: 0x0600342F RID: 13359 RVA: 0x00036D72 File Offset: 0x00034F72
		public void OnDestroy()
		{
			if (this.bxXzZnMimdBgOebMygdpyLibbkTU != null)
			{
				this.bxXzZnMimdBgOebMygdpyLibbkTU.OnDestroy();
			}
			this.bxXzZnMimdBgOebMygdpyLibbkTU = null;
		}

		// Token: 0x06003430 RID: 13360 RVA: 0x00036D8E File Offset: 0x00034F8E
		private bool xAFdvqSZtViXggfQqGyCYQuknntq()
		{
			if (!ReInput.isReady)
			{
				Logger.LogError("No active Rewired Input Manager was found in the scene! You must create a Rewired Input Manager for the tool to function.");
				return false;
			}
			return true;
		}

		// Token: 0x04001D52 RID: 7506
		private IElementIdentifierTool bxXzZnMimdBgOebMygdpyLibbkTU;
	}
}
