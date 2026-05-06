using System;
using Rewired.Data;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Utils;

namespace Rewired.InputManagers
{
	// Token: 0x02000005 RID: 5
	[CustomClassObfuscation(renamePrivateMembers = true, renamePubIntMembers = false)]
	[CustomObfuscation(rename = false)]
	internal class Initializer : PlatformInitializer
	{
		// Token: 0x06000039 RID: 57 RVA: 0x00002871 File Offset: 0x00000A71
		public static PlatformInitializer GetPlatformInitializer()
		{
			if (Initializer.cdEzfeHFrprGXdTcYSceuqASasuJ == null)
			{
				Initializer.cdEzfeHFrprGXdTcYSceuqASasuJ = new Initializer();
			}
			return Initializer.cdEzfeHFrprGXdTcYSceuqASasuJ;
		}

		// Token: 0x0600003A RID: 58 RVA: 0x0000F708 File Offset: 0x0000D908
		public override object Initialize(IConfigVars_Internal configVars)
		{
			if (UnityTools.platform == Platform.Windows || UnityTools.platform == Platform.WindowsAppStore)
			{
				try
				{
					return new EEPiLkdYZxWiqAyXYxpXevPzXUif((ConfigVars)configVars, new Func<BridgedControllerHWInfo, HardwareJoystickMap_InputManager>(ReInput.GetHardwareJoystickMap_InputManager), new Func<int>(ReInput.GetNewJoystickId));
				}
				catch (Exception)
				{
					Logger.LogWarning("Rewired will fall back to Unity input. Certain features may not be available.\n");
					return null;
				}
			}
			return null;
		}

		// Token: 0x0600003B RID: 59 RVA: 0x00002889 File Offset: 0x00000A89
		public override IElementIdentifierTool CreateTool(string inputSourceString)
		{
			if (inputSourceString == "DirectInput")
			{
				return new hYRmQxuWBOqdlihGWtELLcNrXAPG();
			}
			if (inputSourceString == "RawInput")
			{
				return new NjbHscqfaYEPGKtMCzCmPALoCRkn();
			}
			return null;
		}

		// Token: 0x04000024 RID: 36
		internal const string initErrorMsg = "";

		// Token: 0x04000025 RID: 37
		private static PlatformInitializer cdEzfeHFrprGXdTcYSceuqASasuJ;
	}
}
