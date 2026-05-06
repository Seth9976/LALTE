using System;
using System.ComponentModel;
using System.Text.RegularExpressions;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Interfaces;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Rewired
{
	// Token: 0x020001C0 RID: 448
	[AddComponentMenu("Rewired/Input Manager")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public sealed class InputManager : InputManager_Base
	{
		// Token: 0x0600190D RID: 6413 RVA: 0x000D9D23 File Offset: 0x000D7F23
		protected override void OnInitialized()
		{
			this.SubscribeEvents();
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x000D9D2B File Offset: 0x000D7F2B
		protected override void OnDeinitialized()
		{
			this.UnsubscribeEvents();
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x000D9D34 File Offset: 0x000D7F34
		protected override void DetectPlatform()
		{
			this.scriptingBackend = ScriptingBackend.Mono;
			this.scriptingAPILevel = ScriptingAPILevel.Net20;
			this.editorPlatform = EditorPlatform.None;
			this.platform = Platform.Unknown;
			this.webplayerPlatform = WebplayerPlatform.None;
			this.isEditor = false;
			if (SystemInfo.deviceName == null)
			{
				string empty = string.Empty;
			}
			if (SystemInfo.deviceModel == null)
			{
				string empty2 = string.Empty;
			}
			this.platform = Platform.Windows;
			this.scriptingBackend = ScriptingBackend.Mono;
			this.scriptingAPILevel = ScriptingAPILevel.Net46;
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x000D9D9A File Offset: 0x000D7F9A
		protected override void CheckRecompile()
		{
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x000D9D9C File Offset: 0x000D7F9C
		protected override IExternalTools GetExternalTools()
		{
			return new ExternalTools();
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x000D9DA3 File Offset: 0x000D7FA3
		private bool CheckDeviceName(string searchPattern, string deviceName, string deviceModel)
		{
			return Regex.IsMatch(deviceName, searchPattern, RegexOptions.IgnoreCase) || Regex.IsMatch(deviceModel, searchPattern, RegexOptions.IgnoreCase);
		}

		// Token: 0x06001913 RID: 6419 RVA: 0x000D9DB9 File Offset: 0x000D7FB9
		private void SubscribeEvents()
		{
			this.UnsubscribeEvents();
			SceneManager.sceneLoaded += this.OnSceneLoaded;
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x000D9DD2 File Offset: 0x000D7FD2
		private void UnsubscribeEvents()
		{
			SceneManager.sceneLoaded -= this.OnSceneLoaded;
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x000D9DE5 File Offset: 0x000D7FE5
		private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
		{
			base.OnSceneLoaded();
		}

		// Token: 0x04001E6B RID: 7787
		private bool ignoreRecompile;
	}
}
