using System;
using System.Collections.Generic;
using Rewired.Data.Mapping;
using Rewired.Utils;
using UnityEngine;

namespace Rewired.Data
{
	// Token: 0x02000257 RID: 599
	public sealed class ControllerDataFiles : ScriptableObject
	{
		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001A70 RID: 6768 RVA: 0x00023C19 File Offset: 0x00021E19
		public Guid defaultHardwareJoystickMapGuid
		{
			get
			{
				if (!(this.defaultHardwareJoystickMap == null))
				{
					return this.defaultHardwareJoystickMap.Guid;
				}
				return Guid.Empty;
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x00023C3A File Offset: 0x00021E3A
		// (set) Token: 0x06001A72 RID: 6770 RVA: 0x00023C42 File Offset: 0x00021E42
		public HardwareJoystickTemplateMap[] JoystickTemplates
		{
			get
			{
				return this.joystickTemplates;
			}
			set
			{
				this.joystickTemplates = value;
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06001A73 RID: 6771 RVA: 0x00023C4B File Offset: 0x00021E4B
		// (set) Token: 0x06001A74 RID: 6772 RVA: 0x00023C53 File Offset: 0x00021E53
		public HardwareJoystickMap[] HardwareJoystickMaps
		{
			get
			{
				return this.hardwareJoystickMaps;
			}
			set
			{
				this.hardwareJoystickMaps = value;
			}
		}

		// Token: 0x170005C0 RID: 1472
		// (get) Token: 0x06001A75 RID: 6773 RVA: 0x00023C5C File Offset: 0x00021E5C
		// (set) Token: 0x06001A76 RID: 6774 RVA: 0x00023C64 File Offset: 0x00021E64
		public HardwareJoystickMap DefaultHardwareJoystickMap
		{
			get
			{
				return this.defaultHardwareJoystickMap;
			}
			set
			{
				this.defaultHardwareJoystickMap = value;
			}
		}

		// Token: 0x06001A78 RID: 6776 RVA: 0x0007F2D4 File Offset: 0x0007D4D4
		public string[] GetJoystickNames()
		{
			if (this.hardwareJoystickMaps == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < this.hardwareJoystickMaps.Length; i++)
			{
				if (!(this.hardwareJoystickMaps[i] == null) && !this.hardwareJoystickMaps[i].HideInLists)
				{
					list.Add(this.hardwareJoystickMaps[i].ControllerName);
				}
			}
			list.Insert(0, this.defaultHardwareJoystickMap.ControllerName);
			return list.ToArray();
		}

		// Token: 0x06001A79 RID: 6777 RVA: 0x0007F350 File Offset: 0x0007D550
		public string[] GetEditorJoystickNames()
		{
			if (this.hardwareJoystickMaps == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < this.hardwareJoystickMaps.Length; i++)
			{
				if (!(this.hardwareJoystickMaps[i] == null) && !this.hardwareJoystickMaps[i].HideInLists)
				{
					if (!string.IsNullOrEmpty(this.hardwareJoystickMaps[i].EditorControllerName))
					{
						list.Add(this.hardwareJoystickMaps[i].EditorControllerName);
					}
					else
					{
						list.Add(this.hardwareJoystickMaps[i].ControllerName);
					}
				}
			}
			list.Insert(0, this.defaultHardwareJoystickMap.ControllerName);
			return list.ToArray();
		}

		// Token: 0x06001A7A RID: 6778 RVA: 0x0007F3F4 File Offset: 0x0007D5F4
		public Guid[] GetJoystickGuids()
		{
			if (this.hardwareJoystickMaps == null)
			{
				return null;
			}
			List<Guid> list = new List<Guid>();
			for (int i = 0; i < this.hardwareJoystickMaps.Length; i++)
			{
				if (!(this.hardwareJoystickMaps[i] == null) && !this.hardwareJoystickMaps[i].HideInLists)
				{
					list.Add(this.hardwareJoystickMaps[i].Guid);
				}
			}
			list.Insert(0, this.defaultHardwareJoystickMap.Guid);
			return list.ToArray();
		}

		// Token: 0x06001A7B RID: 6779 RVA: 0x0007F470 File Offset: 0x0007D670
		public string[] GetJoystickTemplateNames()
		{
			if (this.joystickTemplates == null)
			{
				return null;
			}
			List<string> list = new List<string>();
			for (int i = 0; i < this.joystickTemplates.Length; i++)
			{
				if (!(this.joystickTemplates[i] == null))
				{
					list.Add(this.joystickTemplates[i].ControllerName);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001A7C RID: 6780 RVA: 0x0007F4CC File Offset: 0x0007D6CC
		public Guid[] GetJoystickTemplateGuids()
		{
			if (this.joystickTemplates == null)
			{
				return null;
			}
			List<Guid> list = new List<Guid>();
			for (int i = 0; i < this.joystickTemplates.Length; i++)
			{
				if (!(this.joystickTemplates[i] == null))
				{
					list.Add(this.joystickTemplates[i].Guid);
				}
			}
			return list.ToArray();
		}

		// Token: 0x06001A7D RID: 6781 RVA: 0x0007F528 File Offset: 0x0007D728
		public HardwareJoystickMap GetHardwareJoystickMap(Guid guid)
		{
			if (this.hardwareJoystickMaps == null)
			{
				return null;
			}
			if (guid == this.defaultHardwareJoystickMap.Guid)
			{
				return this.defaultHardwareJoystickMap;
			}
			for (int i = 0; i < this.hardwareJoystickMaps.Length; i++)
			{
				if (!(this.hardwareJoystickMaps[i] == null) && this.hardwareJoystickMaps[i].Guid == guid)
				{
					return this.hardwareJoystickMaps[i];
				}
			}
			return null;
		}

		// Token: 0x06001A7E RID: 6782 RVA: 0x0007F59C File Offset: 0x0007D79C
		public HardwareJoystickTemplateMap GetJoystickTemplate(Guid guid)
		{
			if (this.joystickTemplates == null)
			{
				return null;
			}
			for (int i = 0; i < this.joystickTemplates.Length; i++)
			{
				if (!(this.joystickTemplates[i] == null) && this.joystickTemplates[i].Guid == guid)
				{
					return this.joystickTemplates[i];
				}
			}
			return null;
		}

		// Token: 0x06001A7F RID: 6783 RVA: 0x00023C75 File Offset: 0x00021E75
		public IHardwareControllerTemplateMap GetControllerTemplate(Guid guid)
		{
			return this.GetJoystickTemplate(guid);
		}

		// Token: 0x06001A80 RID: 6784 RVA: 0x0007F5F8 File Offset: 0x0007D7F8
		public IHardwareControllerMap GetHardwareJoystickOrTemplateMap(Guid guid)
		{
			HardwareJoystickMap hardwareJoystickMap = this.GetHardwareJoystickMap(guid);
			if (hardwareJoystickMap != null)
			{
				return hardwareJoystickMap;
			}
			return this.GetJoystickTemplate(guid);
		}

		// Token: 0x06001A81 RID: 6785 RVA: 0x0007F620 File Offset: 0x0007D820
		internal ControllerTemplateElementIdentifier ThlbpJaEofMlTqxEXsitjpDphIkm(Guid A_1, int A_2)
		{
			if (A_2 < 0)
			{
				return null;
			}
			if (A_1 == Guid.Empty)
			{
				return null;
			}
			HardwareJoystickMap hardwareJoystickMap = this.GetHardwareJoystickMap(A_1);
			if (hardwareJoystickMap == null)
			{
				return null;
			}
			foreach (Guid guid in hardwareJoystickMap.TemplateGuids)
			{
				HardwareJoystickTemplateMap joystickTemplate = this.GetJoystickTemplate(guid);
				if (!(joystickTemplate == null))
				{
					ControllerTemplateElementIdentifier controllerTemplateElementIdentifier = joystickTemplate.CCakpVJedwVGIIwSvEEXhfPTTSgF(A_1, A_2);
					if (controllerTemplateElementIdentifier != null)
					{
						return controllerTemplateElementIdentifier;
					}
				}
			}
			return null;
		}

		// Token: 0x06001A82 RID: 6786 RVA: 0x0007F6B8 File Offset: 0x0007D8B8
		internal HardwareJoystickMap_InputManager ntAOVqGGKGOfbRBDwsROtAjOxWbw(Guid A_1, InputSource A_2)
		{
			this.umRrBkuEijLzDvplZsVPolSiTUm();
			BridgedController bridgedController = new BridgedController
			{
				isMock = true,
				inputManagerSource = A_2,
				inputSource = A_2
			};
			HardwareJoystickMap hardwareJoystickMap = this.GetHardwareJoystickMap(A_1);
			if (hardwareJoystickMap != null)
			{
				InputPlatform inputPlatform;
				int num;
				HardwareJoystickMap.Platform platform;
				HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager = this.fBDgmgBMSTLgiGExEXdVFOacSLhyA(hardwareJoystickMap, bridgedController, true, out inputPlatform, out num, out platform);
				if (hardwareJoystickMap_InputManager != null)
				{
					return hardwareJoystickMap_InputManager;
				}
			}
			return this.defaultHardwareJoystickMap.GetDefaultHardwareJoystickMap_InputManager(bridgedController);
		}

		// Token: 0x06001A83 RID: 6787 RVA: 0x0007F71C File Offset: 0x0007D91C
		internal HardwareJoystickMap_InputManager ZiZDqXVfjSRcLbZKiJuVElXUfFOfA(BridgedControllerHWInfo A_1)
		{
			if (A_1 == null)
			{
				return null;
			}
			this.umRrBkuEijLzDvplZsVPolSiTUm();
			if (A_1.inputSource == InputSource.SDL2 && A_1.hw_isSDL2Gamepad)
			{
				HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager = this.ucKiLqyoPEDRLBtImTQGVHilzZvgA(A_1);
				if (hardwareJoystickMap_InputManager != null)
				{
					return hardwareJoystickMap_InputManager;
				}
			}
			for (int i = 0; i < this.hardwareJoystickMaps.Length; i++)
			{
				InputPlatform inputPlatform;
				int num;
				HardwareJoystickMap.Platform platform;
				HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager2 = this.fBDgmgBMSTLgiGExEXdVFOacSLhyA(this.hardwareJoystickMaps[i], A_1, true, out inputPlatform, out num, out platform);
				if (hardwareJoystickMap_InputManager2 != null)
				{
					return hardwareJoystickMap_InputManager2;
				}
			}
			for (int j = 0; j < this.hardwareJoystickMaps.Length; j++)
			{
				InputPlatform inputPlatform2;
				int num2;
				HardwareJoystickMap.Platform platform2;
				HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager3 = this.fBDgmgBMSTLgiGExEXdVFOacSLhyA(this.hardwareJoystickMaps[j], A_1, false, out inputPlatform2, out num2, out platform2);
				if (hardwareJoystickMap_InputManager3 != null)
				{
					return hardwareJoystickMap_InputManager3;
				}
			}
			if (A_1.inputSource == InputSource.Fallback_PreConfigured)
			{
				HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager4 = this.KArovSvCKVAoDjfwdvWuDeFxFTGv(A_1, "[UNITY PRECONFIGURED JOYSTICK]");
				if (hardwareJoystickMap_InputManager4 != null)
				{
					hardwareJoystickMap_InputManager4.useSystemName = true;
					return hardwareJoystickMap_InputManager4;
				}
			}
			if (UnityTools.isAndroidPlatform && ReInput.configVars.android_supportUnknownGamepads)
			{
				HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager5 = this.ucKiLqyoPEDRLBtImTQGVHilzZvgA(A_1);
				if (hardwareJoystickMap_InputManager5 != null)
				{
					return hardwareJoystickMap_InputManager5;
				}
			}
			return this.defaultHardwareJoystickMap.GetDefaultHardwareJoystickMap_InputManager(A_1);
		}

		// Token: 0x06001A84 RID: 6788 RVA: 0x0007F814 File Offset: 0x0007DA14
		private HardwareJoystickMap_InputManager fBDgmgBMSTLgiGExEXdVFOacSLhyA(HardwareJoystickMap A_1, BridgedControllerHWInfo A_2, bool A_3, out InputPlatform A_4, out int A_5, out HardwareJoystickMap.Platform A_6)
		{
			A_4 = InputPlatform.Unknown;
			A_5 = -1;
			A_6 = null;
			if (A_1 == null)
			{
				return null;
			}
			if (!A_1.Matches(A_2, A_3, false, out A_4, out A_5, out A_6))
			{
				return null;
			}
			HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager = A_6.ToHardwareJoystickMap_InputManager(A_1, A_2.inputSource, A_4, A_5);
			if (hardwareJoystickMap_InputManager == null)
			{
				return null;
			}
			return hardwareJoystickMap_InputManager;
		}

		// Token: 0x06001A85 RID: 6789 RVA: 0x0007F868 File Offset: 0x0007DA68
		private HardwareJoystickMap_InputManager KArovSvCKVAoDjfwdvWuDeFxFTGv(BridgedControllerHWInfo A_1, string A_2)
		{
			BridgedControllerHWInfo bridgedControllerHWInfo = new BridgedControllerHWInfo(A_1);
			bridgedControllerHWInfo.hw_productName = A_2;
			bridgedControllerHWInfo.hardwareButtonCount = 0;
			bridgedControllerHWInfo.hardwareAxisCount = 0;
			bridgedControllerHWInfo.hardwareHatCount = 0;
			for (int i = 0; i < this.hardwareJoystickMaps.Length; i++)
			{
				InputPlatform inputPlatform;
				int num;
				HardwareJoystickMap.Platform platform;
				if (!(this.hardwareJoystickMaps[i] == null) && this.hardwareJoystickMaps[i].Matches(bridgedControllerHWInfo, false, false, out inputPlatform, out num, out platform))
				{
					HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager = platform.ToHardwareJoystickMap_InputManager(this.hardwareJoystickMaps[i], A_1.inputSource, inputPlatform, num);
					if (hardwareJoystickMap_InputManager != null)
					{
						return hardwareJoystickMap_InputManager;
					}
				}
			}
			return null;
		}

		// Token: 0x06001A86 RID: 6790 RVA: 0x0007F8F4 File Offset: 0x0007DAF4
		private HardwareJoystickMap_InputManager ucKiLqyoPEDRLBtImTQGVHilzZvgA(BridgedControllerHWInfo A_1)
		{
			HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager = this.KArovSvCKVAoDjfwdvWuDeFxFTGv(A_1, "[STANDARDIZED GAMEPAD]");
			if (hardwareJoystickMap_InputManager == null)
			{
				return null;
			}
			hardwareJoystickMap_InputManager.useSystemName = true;
			return hardwareJoystickMap_InputManager;
		}

		// Token: 0x06001A87 RID: 6791 RVA: 0x0007F91C File Offset: 0x0007DB1C
		private void umRrBkuEijLzDvplZsVPolSiTUm()
		{
			if (this.xXsYRrBnngCjictMfgwdFYnzRChK)
			{
				return;
			}
			if (ArrayTools.IsNullOrEmpty<HardwareJoystickMap>(this.hardwareJoystickMaps) || this.defaultHardwareJoystickMap == null || ArrayTools.IsNullOrEmpty<HardwareJoystickTemplateMap>(this.joystickTemplates))
			{
				Logger.LogError("ControllerDataFiles is missing critical data! The serialized data may have been corrupted. Please see the Known Issues in the documentation for possible causes and solutions.");
				return;
			}
			this.xXsYRrBnngCjictMfgwdFYnzRChK = true;
		}

		// Token: 0x0400112B RID: 4395
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap defaultHardwareJoystickMap;

		// Token: 0x0400112C RID: 4396
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap[] hardwareJoystickMaps;

		// Token: 0x0400112D RID: 4397
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickTemplateMap[] joystickTemplates;

		// Token: 0x0400112E RID: 4398
		[NonSerialized]
		private bool xXsYRrBnngCjictMfgwdFYnzRChK;
	}
}
