using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text.RegularExpressions;
using Rewired.Interfaces;
using Rewired.Platforms;
using Rewired.Utils;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.Data.Mapping
{
	// Token: 0x020002C0 RID: 704
	[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
	public sealed class HardwareJoystickMap : ScriptableObject, IHardwareControllerMap, IHardwareControllerMap_Internal
	{
		// Token: 0x06001E65 RID: 7781 RVA: 0x0008C3BC File Offset: 0x0008A5BC
		public HardwareJoystickMap()
		{
			if (this.joystickTypes == null || this.joystickTypes.Length == 0)
			{
				this.joystickTypes = new JoystickType[1];
			}
			if (this.directInput == null)
			{
				this.directInput = new HardwareJoystickMap.Platform_DirectInput();
			}
			if (this.rawInput == null)
			{
				this.rawInput = new HardwareJoystickMap.Platform_RawInput();
			}
			if (this.xInput == null)
			{
				this.xInput = new HardwareJoystickMap.Platform_XInput();
			}
			if (this.windowsWGI == null)
			{
				this.windowsWGI = new HardwareJoystickMap.Platform_WindowsWGI();
			}
			if (this.osx == null)
			{
				this.osx = new HardwareJoystickMap.Platform_OSX();
			}
			if (this.appleGCController == null)
			{
				this.appleGCController = new HardwareJoystickMap.Platform_AppleGCController();
			}
			if (this.linux == null)
			{
				this.linux = new HardwareJoystickMap.Platform_Linux();
			}
			if (this.windowsUWP == null)
			{
				this.windowsUWP = new HardwareJoystickMap.Platform_WindowsUWP();
			}
			if (this.fallback_Android == null)
			{
				this.fallback_Android = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_iOS == null)
			{
				this.fallback_iOS = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_Linux == null)
			{
				this.fallback_Linux = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_Linux_PreConfigured == null)
			{
				this.fallback_Linux_PreConfigured = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_OSX == null)
			{
				this.fallback_OSX = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_PS4 == null)
			{
				this.fallback_PS4 = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_PSM == null)
			{
				this.fallback_PSM = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_PSVita == null)
			{
				this.fallback_PSVita = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_Windows == null)
			{
				this.fallback_Windows = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_WindowsUWP == null)
			{
				this.fallback_WindowsUWP = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_XBoxOne == null)
			{
				this.fallback_XBoxOne = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.fallback_AmazonFireTV == null)
			{
				this.fallback_AmazonFireTV = new HardwareJoystickMap.Platform_Fallback();
			}
			if (this.webGL == null)
			{
				this.webGL = new HardwareJoystickMap.Platform_WebGL();
			}
			if (this.xboxOne == null)
			{
				this.xboxOne = new HardwareJoystickMap.Platform_XboxOne();
			}
			if (this.gameCore == null)
			{
				this.gameCore = new HardwareJoystickMap.Platform_GameCore();
			}
			if (this.ps4 == null)
			{
				this.ps4 = new HardwareJoystickMap.Platform_PS4();
			}
			if (this.ps5 == null)
			{
				this.ps5 = new HardwareJoystickMap.Platform_PS5();
			}
			if (this.nintendoSwitch == null)
			{
				this.nintendoSwitch = new HardwareJoystickMap.Platform_NintendoSwitch();
			}
			if (this.stadia == null)
			{
				this.stadia = new HardwareJoystickMap.Platform_Stadia();
			}
			if (this.internalDriver == null)
			{
				this.internalDriver = new HardwareJoystickMap.Platform_InternalDriver();
			}
			if (this.sdl2_Linux == null)
			{
				this.sdl2_Linux = new HardwareJoystickMap.Platform_SDL2();
			}
			if (this.sdl2_Windows == null)
			{
				this.sdl2_Windows = new HardwareJoystickMap.Platform_SDL2();
			}
			if (this.sdl2_OSX == null)
			{
				this.sdl2_OSX = new HardwareJoystickMap.Platform_SDL2();
			}
		}

		// Token: 0x06001E66 RID: 7782 RVA: 0x0008C63C File Offset: 0x0008A83C
		public HardwareJoystickMap(HardwareJoystickMap A_1)
			: this()
		{
			this.controllerGuid = A_1.controllerGuid;
			if (A_1.templateGuids != null)
			{
				int num = A_1.templateGuids.Length;
				this.templateGuids = new string[num];
				for (int i = 0; i < num; i++)
				{
					this.templateGuids[i] = this.templateGuids[i];
				}
			}
			if (A_1.elementIdentifiers != null)
			{
				int num2 = A_1.elementIdentifiers.Length;
				this.elementIdentifiers = new ControllerElementIdentifier[num2];
				for (int j = 0; j < num2; j++)
				{
					this.elementIdentifiers[j] = this.elementIdentifiers[j].Clone();
				}
			}
			this.elementIdentifierIdCounter = A_1.elementIdentifierIdCounter;
			if (A_1.compoundElements != null)
			{
				int num3 = A_1.compoundElements.Length;
				this.compoundElements = new HardwareJoystickMap.CompoundElement[num3];
				for (int k = 0; k < num3; k++)
				{
					this.compoundElements[k] = A_1.compoundElements[k].DeepClone() as HardwareJoystickMap.CompoundElement;
				}
			}
			this.joystickTypes = ArrayTools.ShallowCopy<JoystickType>(A_1.joystickTypes);
			if (A_1.directInput != null)
			{
				this.directInput = MiscTools.DeepClone<HardwareJoystickMap.Platform_DirectInput>(A_1.directInput);
			}
			if (A_1.rawInput != null)
			{
				this.rawInput = MiscTools.DeepClone<HardwareJoystickMap.Platform_RawInput>(this.rawInput);
			}
			if (A_1.xInput != null)
			{
				this.xInput = MiscTools.DeepClone<HardwareJoystickMap.Platform_XInput>(A_1.xInput);
			}
			if (A_1.windowsWGI != null)
			{
				this.windowsWGI = MiscTools.DeepClone<HardwareJoystickMap.Platform_WindowsWGI>(A_1.windowsWGI);
			}
			if (A_1.osx != null)
			{
				this.osx = MiscTools.DeepClone<HardwareJoystickMap.Platform_OSX>(A_1.osx);
			}
			if (A_1.appleGCController != null)
			{
				this.appleGCController = MiscTools.DeepClone<HardwareJoystickMap.Platform_AppleGCController>(A_1.appleGCController);
			}
			if (A_1.linux != null)
			{
				this.linux = MiscTools.DeepClone<HardwareJoystickMap.Platform_Linux>(A_1.linux);
			}
			if (A_1.windowsUWP != null)
			{
				this.windowsUWP = MiscTools.DeepClone<HardwareJoystickMap.Platform_WindowsUWP>(A_1.windowsUWP);
			}
			if (A_1.fallback_Windows != null)
			{
				this.fallback_Windows = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_Windows);
			}
			if (A_1.fallback_WindowsUWP != null)
			{
				this.fallback_WindowsUWP = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_WindowsUWP);
			}
			if (A_1.fallback_OSX != null)
			{
				this.fallback_OSX = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_OSX);
			}
			if (A_1.fallback_Android != null)
			{
				this.fallback_Android = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_Android);
			}
			if (A_1.fallback_iOS != null)
			{
				this.fallback_iOS = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_iOS);
			}
			if (A_1.fallback_Linux != null)
			{
				this.fallback_Linux = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_Linux);
			}
			if (A_1.fallback_Linux_PreConfigured != null)
			{
				this.fallback_Linux_PreConfigured = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_Linux_PreConfigured);
			}
			if (A_1.fallback_PS4 != null)
			{
				this.fallback_PS4 = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_PS4);
			}
			if (A_1.fallback_PSM != null)
			{
				this.fallback_PSM = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_PSM);
			}
			if (A_1.fallback_PSVita != null)
			{
				this.fallback_PSVita = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_PSVita);
			}
			if (A_1.fallback_XBoxOne != null)
			{
				this.fallback_XBoxOne = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_XBoxOne);
			}
			if (A_1.nintendoSwitch != null)
			{
				this.nintendoSwitch = MiscTools.DeepClone<HardwareJoystickMap.Platform_NintendoSwitch>(A_1.nintendoSwitch);
			}
			if (A_1.stadia != null)
			{
				this.stadia = MiscTools.DeepClone<HardwareJoystickMap.Platform_Stadia>(A_1.stadia);
			}
			if (A_1.fallback_AmazonFireTV != null)
			{
				this.fallback_AmazonFireTV = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback>(this.fallback_AmazonFireTV);
			}
			if (A_1.webGL != null)
			{
				this.webGL = MiscTools.DeepClone<HardwareJoystickMap.Platform_WebGL>(A_1.webGL);
			}
			if (A_1.xboxOne != null)
			{
				this.xboxOne = MiscTools.DeepClone<HardwareJoystickMap.Platform_XboxOne>(A_1.xboxOne);
			}
			if (A_1.gameCore != null)
			{
				this.gameCore = MiscTools.DeepClone<HardwareJoystickMap.Platform_GameCore>(A_1.gameCore);
			}
			if (A_1.ps4 != null)
			{
				this.ps4 = MiscTools.DeepClone<HardwareJoystickMap.Platform_PS4>(A_1.ps4);
			}
			if (A_1.ps5 != null)
			{
				this.ps5 = MiscTools.DeepClone<HardwareJoystickMap.Platform_PS5>(A_1.ps5);
			}
			if (A_1.internalDriver != null)
			{
				this.internalDriver = MiscTools.DeepClone<HardwareJoystickMap.Platform_InternalDriver>(A_1.internalDriver);
			}
			if (A_1.sdl2_Linux != null)
			{
				this.sdl2_Linux = MiscTools.DeepClone<HardwareJoystickMap.Platform_SDL2>(A_1.sdl2_Linux);
			}
			if (A_1.sdl2_Windows != null)
			{
				this.sdl2_Windows = MiscTools.DeepClone<HardwareJoystickMap.Platform_SDL2>(A_1.sdl2_Windows);
			}
			if (A_1.sdl2_OSX != null)
			{
				this.sdl2_OSX = MiscTools.DeepClone<HardwareJoystickMap.Platform_SDL2>(A_1.sdl2_OSX);
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x06001E67 RID: 7783 RVA: 0x00026023 File Offset: 0x00024223
		public string ControllerName
		{
			get
			{
				return this.controllerName;
			}
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001E68 RID: 7784 RVA: 0x0002602B File Offset: 0x0002422B
		public string EditorControllerName
		{
			get
			{
				return this.editorControllerName;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001E69 RID: 7785 RVA: 0x00026033 File Offset: 0x00024233
		public Guid Guid
		{
			get
			{
				return StringTools.ToGuid(this.controllerGuid);
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001E6A RID: 7786 RVA: 0x00026040 File Offset: 0x00024240
		public IEnumerable<Guid> TemplateGuids
		{
			get
			{
				if (this.templateGuids == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.templateGuids.Length; i = num + 1)
				{
					yield return StringTools.ToGuid(this.templateGuids[i]);
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001E6B RID: 7787 RVA: 0x00026050 File Offset: 0x00024250
		public IEnumerable<ControllerElementIdentifier> ElementIdentifiers
		{
			get
			{
				if (this.elementIdentifiers == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elementIdentifiers.Length; i = num + 1)
				{
					yield return this.elementIdentifiers[i];
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x06001E6C RID: 7788 RVA: 0x00026060 File Offset: 0x00024260
		public int elementIdentifierCount
		{
			get
			{
				if (this.elementIdentifiers == null)
				{
					return 0;
				}
				return this.elementIdentifiers.Length;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x06001E6D RID: 7789 RVA: 0x00026074 File Offset: 0x00024274
		public bool HideInLists
		{
			get
			{
				return this.hideInLists;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001E6E RID: 7790 RVA: 0x0002607C File Offset: 0x0002427C
		internal IEnumerable<JoystickType> JoystickTypes
		{
			get
			{
				if (this.joystickTypes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.joystickTypes.Length; i = num + 1)
				{
					yield return this.joystickTypes[i];
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x06001E6F RID: 7791 RVA: 0x0008CA44 File Offset: 0x0008AC44
		[CustomObfuscation(rename = false)]
		public string[] GetElementIdentifierNames()
		{
			int num = ((this.elementIdentifiers != null) ? this.elementIdentifiers.Length : 0);
			if (num == 0)
			{
				return null;
			}
			string[] array = new string[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this.elementIdentifiers[i].name;
			}
			return array;
		}

		// Token: 0x06001E70 RID: 7792 RVA: 0x0008CA90 File Offset: 0x0008AC90
		[CustomObfuscation(rename = false)]
		public int[] GetElementIdentifierIds()
		{
			int num = ((this.elementIdentifiers != null) ? this.elementIdentifiers.Length : 0);
			if (num == 0)
			{
				return null;
			}
			int[] array = new int[num];
			for (int i = 0; i < num; i++)
			{
				array[i] = this.elementIdentifiers[i].id;
			}
			return array;
		}

		// Token: 0x06001E71 RID: 7793 RVA: 0x0008CADC File Offset: 0x0008ACDC
		[CustomObfuscation(rename = false)]
		public ControllerElementIdentifier GetElementIdentifier(int id)
		{
			int num = this.IndexOfElementIdentifier(id);
			if (num < 0 || num >= this.elementIdentifiers.Length)
			{
				return null;
			}
			return this.elementIdentifiers[num];
		}

		// Token: 0x06001E72 RID: 7794 RVA: 0x0002608C File Offset: 0x0002428C
		[CustomObfuscation(rename = false)]
		public bool ContainsElementIdentifier(int id)
		{
			return this.IndexOfElementIdentifier(id) >= 0;
		}

		// Token: 0x06001E73 RID: 7795 RVA: 0x0008CB0C File Offset: 0x0008AD0C
		[CustomObfuscation(rename = false)]
		public int GetElementIdentifierInfo(ControllerElementType type, out string[] names, out int[] ids)
		{
			names = null;
			ids = null;
			int num = ((this.elementIdentifiers != null) ? this.elementIdentifiers.Length : 0);
			if (num == 0)
			{
				return 0;
			}
			List<ControllerElementIdentifier> list = new List<ControllerElementIdentifier>();
			for (int i = 0; i < num; i++)
			{
				if (this.elementIdentifiers[i] != null && this.elementIdentifiers[i].elementType == type)
				{
					list.Add(this.elementIdentifiers[i]);
				}
			}
			int count = list.Count;
			if (count == 0)
			{
				return 0;
			}
			names = new string[count];
			ids = new int[count];
			for (int j = 0; j < count; j++)
			{
				names[j] = list[j].name;
				ids[j] = list[j].id;
			}
			return count;
		}

		// Token: 0x06001E74 RID: 7796 RVA: 0x0008CBC4 File Offset: 0x0008ADC4
		[CustomObfuscation(rename = false)]
		public int GetMappableElementIdentifierInfo(out string[] names, out int[] ids)
		{
			names = null;
			ids = null;
			int num = ((this.elementIdentifiers != null) ? this.elementIdentifiers.Length : 0);
			if (num == 0)
			{
				return 0;
			}
			List<ControllerElementIdentifier> list = new List<ControllerElementIdentifier>();
			for (int i = 0; i < num; i++)
			{
				if (this.elementIdentifiers[i] != null && InputTools.IsMappableType(this.elementIdentifiers[i].elementType))
				{
					list.Add(this.elementIdentifiers[i]);
				}
			}
			int count = list.Count;
			if (count == 0)
			{
				return 0;
			}
			names = new string[count];
			ids = new int[count];
			for (int j = 0; j < count; j++)
			{
				names[j] = list[j].name;
				ids[j] = list[j].id;
			}
			return count;
		}

		// Token: 0x06001E75 RID: 7797 RVA: 0x0002609B File Offset: 0x0002429B
		internal HardwareJoystickMap Clone()
		{
			return new HardwareJoystickMap(this);
		}

		// Token: 0x06001E76 RID: 7798 RVA: 0x0008CC80 File Offset: 0x0008AE80
		internal int IndexOfElementIdentifier(int id)
		{
			if (this.elementIdentifiers == null)
			{
				return -1;
			}
			for (int i = 0; i < this.elementIdentifiers.Length; i++)
			{
				if (this.elementIdentifiers[i].id == id)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06001E77 RID: 7799 RVA: 0x0008CCC0 File Offset: 0x0008AEC0
		internal ControllerElementType GetEffectiveElementIdentifierType(HardwareControllerMapIdentifier hardwareMapIdentifier, int elementIdentifierId, bool isDefaultMap)
		{
			ControllerElementIdentifier elementIdentifier = this.GetElementIdentifier(elementIdentifierId);
			if (elementIdentifier == null)
			{
				return ControllerElementType.Axis;
			}
			HardwareJoystickMap.Platform specificPlatformMap = this.GetSpecificPlatformMap(hardwareMapIdentifier);
			if (specificPlatformMap == null)
			{
				return ControllerElementType.Axis;
			}
			return specificPlatformMap.GetEffectiveElementIdentifierType(elementIdentifier);
		}

		// Token: 0x06001E78 RID: 7800 RVA: 0x0008CCF0 File Offset: 0x0008AEF0
		internal bool GetEffectiveAxisRange(HardwareControllerMapIdentifier hardwareMapIdentifier, int elementIdentifierId, bool isDefaultMap, out AxisRange axisRange)
		{
			axisRange = AxisRange.Full;
			ControllerElementIdentifier elementIdentifier = this.GetElementIdentifier(elementIdentifierId);
			if (elementIdentifier == null)
			{
				return false;
			}
			HardwareJoystickMap.Platform specificPlatformMap = this.GetSpecificPlatformMap(hardwareMapIdentifier);
			return specificPlatformMap != null && specificPlatformMap.GetEffectiveAxisRange(elementIdentifier, out axisRange);
		}

		// Token: 0x06001E79 RID: 7801 RVA: 0x0008CD24 File Offset: 0x0008AF24
		internal void GetElementIdentifiersForControllerElements(HardwareControllerMapIdentifier hardwareMapIdentifier, bool isDefaultMap, out int[] buttons, out int[] axes)
		{
			buttons = null;
			axes = null;
			HardwareJoystickMap.Platform specificPlatformMap = this.GetSpecificPlatformMap(hardwareMapIdentifier);
			if (specificPlatformMap == null)
			{
				return;
			}
			if (specificPlatformMap.assignedButtonCount <= 0)
			{
				return;
			}
			specificPlatformMap.GetGameElementIdentifierIdMappings(out buttons, out axes);
		}

		// Token: 0x06001E7A RID: 7802 RVA: 0x000260A3 File Offset: 0x000242A3
		internal static bool Matches(HardwareJoystickMap.Platform platform, BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
		{
			if (platform == null)
			{
				variantIndex = -1;
				platformMap = null;
				return false;
			}
			return platform.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
		}

		// Token: 0x06001E7B RID: 7803 RVA: 0x0008CD58 File Offset: 0x0008AF58
		internal bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch, bool isDefaultMap, out InputPlatform actualInputPlatform, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
		{
			actualInputPlatform = InputPlatform.Unknown;
			variantIndex = -1;
			platformMap = null;
			if (bridgedControllerHWInfo == null)
			{
				return false;
			}
			InputSource inputSource = bridgedControllerHWInfo.inputSource;
			switch (inputSource)
			{
			case InputSource.DirectInput:
				if (HardwareJoystickMap.Matches(this.directInput, bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					actualInputPlatform = InputPlatform.WindowsDirectInput;
					return true;
				}
				if (HardwareJoystickMap.Matches(this.rawInput, bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					actualInputPlatform = InputPlatform.WindowsRawInput;
					return true;
				}
				return false;
			case InputSource.XInput:
				if (this.xInput == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.WindowsXInput;
				return this.xInput.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.OSX:
				if (this.osx == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.OSXNative;
				return this.osx.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.Fallback:
			case InputSource.Fallback_PreConfigured:
				platformMap = this.FindFallbackMatch(bridgedControllerHWInfo, strictMatch, isDefaultMap, out actualInputPlatform, out variantIndex);
				return platformMap != null;
			case InputSource.RawInput:
				if (HardwareJoystickMap.Matches(this.rawInput, bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					actualInputPlatform = InputPlatform.WindowsRawInput;
					return true;
				}
				if (HardwareJoystickMap.Matches(this.directInput, bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					actualInputPlatform = InputPlatform.WindowsDirectInput;
					return true;
				}
				return false;
			case InputSource.Linux:
				if (this.linux == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.LinuxNative;
				return this.linux.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.WindowsUWP:
				if (this.windowsUWP == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.WindowsUWP;
				return this.windowsUWP.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.WebGL:
				if (this.webGL == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.WebGL;
				return this.webGL.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case (InputSource)10:
			case (InputSource)11:
			case (InputSource)12:
			case (InputSource)13:
			case (InputSource)14:
			case (InputSource)15:
			case (InputSource)16:
			case (InputSource)17:
			case InputSource.Ouya:
			case (InputSource)23:
				break;
			case InputSource.Steam:
				actualInputPlatform = InputPlatform.Steam;
				return false;
			case InputSource.SDL2:
				platformMap = this.FindSDL2Match(bridgedControllerHWInfo, strictMatch, isDefaultMap, out actualInputPlatform, out variantIndex);
				return platformMap != null;
			case InputSource.XboxOne:
				if (this.xboxOne == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.XboxOne;
				return this.xboxOne.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.PS4:
				if (this.ps4 == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.PS4;
				return this.ps4.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.NintendoSwitch:
				if (this.nintendoSwitch == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.NintendoSwitch;
				return this.nintendoSwitch.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.Stadia:
				if (this.stadia == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.Stadia;
				return this.stadia.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.GameCoreXboxOne:
			case InputSource.GameCoreScarlett:
				if (this.gameCore == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.GameCore;
				return this.gameCore.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.PS5:
				if (this.ps5 == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.PS5;
				return this.ps5.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.AppleGameController:
				if (this.appleGCController == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.AppleGameController;
				return this.appleGCController.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			case InputSource.WindowsGamingInput:
				if (this.windowsWGI == null)
				{
					return false;
				}
				actualInputPlatform = InputPlatform.WindowsWGI;
				return this.windowsWGI.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
			default:
				if (inputSource == InputSource.InternalDriver)
				{
					if (this.internalDriver == null)
					{
						return false;
					}
					actualInputPlatform = InputPlatform.InternalDriver;
					return this.internalDriver.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap);
				}
				break;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001E7C RID: 7804 RVA: 0x0008D078 File Offset: 0x0008B278
		internal HardwareJoystickMap_InputManager GetDefaultHardwareJoystickMap_InputManager(BridgedControllerHWInfo bridgedController)
		{
			InputSource inputSource = bridgedController.inputSource;
			if (inputSource <= InputSource.InternalDriver)
			{
				InputPlatform inputPlatform;
				HardwareJoystickMap.Platform platform;
				switch (inputSource)
				{
				case InputSource.None:
					return null;
				case InputSource.DirectInput:
					inputPlatform = InputPlatform.WindowsDirectInput;
					platform = this.directInput;
					break;
				case InputSource.XInput:
					inputPlatform = InputPlatform.WindowsXInput;
					platform = this.xInput;
					break;
				case InputSource.OSX:
					inputPlatform = InputPlatform.OSXNative;
					platform = this.osx;
					break;
				case InputSource.Fallback:
				case InputSource.Fallback_PreConfigured:
				{
					int num;
					platform = this.FindFallbackMap(inputSource, true, out inputPlatform, out num);
					break;
				}
				case InputSource.RawInput:
					inputPlatform = InputPlatform.WindowsRawInput;
					platform = this.rawInput;
					break;
				case InputSource.Linux:
					inputPlatform = InputPlatform.LinuxNative;
					platform = this.linux;
					break;
				case InputSource.WindowsUWP:
					inputPlatform = InputPlatform.WindowsUWP;
					platform = this.windowsUWP;
					break;
				case InputSource.WebGL:
					inputPlatform = InputPlatform.WebGL;
					platform = this.webGL;
					break;
				case (InputSource)10:
				case (InputSource)11:
				case (InputSource)12:
				case (InputSource)13:
				case (InputSource)14:
				case (InputSource)15:
				case (InputSource)16:
				case (InputSource)17:
				case InputSource.Ouya:
				case (InputSource)23:
					goto IL_01C5;
				case InputSource.Steam:
					goto IL_01BF;
				case InputSource.SDL2:
				{
					int num;
					platform = this.FindSDL2Map(inputSource, true, out inputPlatform, out num);
					break;
				}
				case InputSource.XboxOne:
					inputPlatform = InputPlatform.XboxOne;
					platform = this.xboxOne;
					break;
				case InputSource.PS4:
					inputPlatform = InputPlatform.PS4;
					platform = this.ps4;
					break;
				case InputSource.NintendoSwitch:
					inputPlatform = InputPlatform.NintendoSwitch;
					platform = this.nintendoSwitch;
					break;
				case InputSource.Stadia:
					inputPlatform = InputPlatform.Stadia;
					platform = this.stadia;
					break;
				case InputSource.GameCoreXboxOne:
				case InputSource.GameCoreScarlett:
					inputPlatform = InputPlatform.GameCore;
					platform = this.gameCore;
					if (!this.gameCore.hasData)
					{
						platform = HardwareJoystickMap.Platform_GameCore.CreateDefaultMap(bridgedController);
					}
					break;
				case InputSource.PS5:
					inputPlatform = InputPlatform.PS5;
					platform = this.ps5;
					break;
				case InputSource.AppleGameController:
					inputPlatform = InputPlatform.AppleGameController;
					platform = this.appleGCController;
					break;
				case InputSource.WindowsGamingInput:
					inputPlatform = InputPlatform.WindowsWGI;
					platform = this.windowsWGI;
					break;
				default:
					if (inputSource != InputSource.InternalDriver)
					{
						goto IL_01C5;
					}
					inputPlatform = InputPlatform.InternalDriver;
					platform = this.internalDriver;
					break;
				}
				if (platform == null)
				{
					return null;
				}
				return platform.ToHardwareJoystickMap_InputManager(this, inputSource, inputPlatform, -1);
			}
			else if (inputSource != InputSource.UnityKeyboardAndMouse && inputSource != InputSource.Custom)
			{
				goto IL_01C5;
			}
			IL_01BF:
			throw new NotImplementedException();
			IL_01C5:
			throw new NotImplementedException();
		}

		// Token: 0x06001E7D RID: 7805 RVA: 0x000260BC File Offset: 0x000242BC
		internal string[] GetTemplateGuidsOrig()
		{
			return this.templateGuids;
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001E7E RID: 7806 RVA: 0x000260C4 File Offset: 0x000242C4
		IEnumerable<IControllerElementIdentifierCommon_Internal> IHardwareControllerMap_Internal.ElementIdentifiers
		{
			get
			{
				if (this.elementIdentifiers == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elementIdentifiers.Length; i = num + 1)
				{
					yield return this.elementIdentifiers[i];
					num = i;
				}
				yield break;
			}
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x000260D4 File Offset: 0x000242D4
		IControllerElementIdentifierCommon_Internal IHardwareControllerMap_Internal.GetElementIdentifier(int id)
		{
			return this.GetElementIdentifier(id);
		}

		// Token: 0x06001E80 RID: 7808 RVA: 0x0008D260 File Offset: 0x0008B460
		private HardwareJoystickMap.Platform_Fallback_Base FindFallbackMatch(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch, bool isDefaultMap, out InputPlatform actualInputPlatform, out int variantIndex)
		{
			InputSource inputSource = bridgedControllerHWInfo.inputSource;
			Rewired.Platforms.Platform platform = UnityTools.platform;
			switch (UnityTools.editorPlatform)
			{
			case EditorPlatform.OSX:
				platform = Rewired.Platforms.Platform.OSX;
				break;
			case EditorPlatform.Windows:
				platform = Rewired.Platforms.Platform.Windows;
				break;
			case EditorPlatform.Linux:
				platform = Rewired.Platforms.Platform.Linux;
				break;
			}
			HardwareJoystickMap.Platform_Fallback_Base platform_Fallback_Base;
			switch (platform)
			{
			case Rewired.Platforms.Platform.Windows:
			case Rewired.Platforms.Platform.WindowsAppStore:
				platform_Fallback_Base = this.fallback_Windows;
				actualInputPlatform = InputPlatform.WindowsFallback;
				return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.WindowsPhone8:
			case Rewired.Platforms.Platform.Blackberry:
			case Rewired.Platforms.Platform.Xbox360:
			case Rewired.Platforms.Platform.PS3:
				goto IL_026F;
			case Rewired.Platforms.Platform.OSX:
				platform_Fallback_Base = this.fallback_OSX;
				actualInputPlatform = InputPlatform.OSXFallback;
				return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.iOS:
				break;
			case Rewired.Platforms.Platform.Linux:
				if (inputSource == InputSource.Fallback_PreConfigured)
				{
					platform_Fallback_Base = this.fallback_Linux_PreConfigured;
					actualInputPlatform = InputPlatform.LinuxFallback_PreConfigured;
					platform_Fallback_Base = this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
					if (isDefaultMap && platform_Fallback_Base != null && actualInputPlatform != InputPlatform.LinuxFallback_PreConfigured)
					{
						platform_Fallback_Base = null;
					}
					if (platform_Fallback_Base != null)
					{
						return platform_Fallback_Base;
					}
				}
				platform_Fallback_Base = this.fallback_Linux;
				actualInputPlatform = InputPlatform.LinuxFallback;
				return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.Android:
				platform_Fallback_Base = this.fallback_Android;
				actualInputPlatform = InputPlatform.AndroidFallback;
				return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.Webplayer:
				if (UnityTools.webplayerPlatform == WebplayerPlatform.Windows)
				{
					platform_Fallback_Base = this.fallback_Windows;
					actualInputPlatform = InputPlatform.WindowsFallback;
					return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
				}
				if (UnityTools.webplayerPlatform == WebplayerPlatform.OSX)
				{
					platform_Fallback_Base = this.fallback_OSX;
					actualInputPlatform = InputPlatform.OSXFallback;
					return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
				}
				goto IL_026F;
			case Rewired.Platforms.Platform.XboxOne:
				platform_Fallback_Base = this.fallback_XBoxOne;
				actualInputPlatform = InputPlatform.XBoxOneFallback;
				return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.PS4:
				platform_Fallback_Base = this.fallback_PS4;
				actualInputPlatform = InputPlatform.PS4Fallback;
				return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.PSVita:
				platform_Fallback_Base = this.fallback_PSVita;
				actualInputPlatform = InputPlatform.PSVitaFallback;
				return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.PSMobile:
				platform_Fallback_Base = this.fallback_PSM;
				actualInputPlatform = InputPlatform.PSMFallback;
				return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
			default:
				switch (platform)
				{
				case Rewired.Platforms.Platform.tvOS:
					break;
				case Rewired.Platforms.Platform.WindowsUWP:
					platform_Fallback_Base = this.fallback_WindowsUWP;
					actualInputPlatform = InputPlatform.WindowsUWPFallback;
					return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
				case Rewired.Platforms.Platform.Windows81Store:
				case Rewired.Platforms.Platform.N3DS:
				case Rewired.Platforms.Platform.Switch:
					goto IL_026F;
				default:
					if (platform != Rewired.Platforms.Platform.AmazonFireTV)
					{
						goto IL_026F;
					}
					platform_Fallback_Base = this.fallback_AmazonFireTV;
					actualInputPlatform = InputPlatform.AmazonFireTVFallback;
					platform_Fallback_Base = this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
					if (isDefaultMap && platform_Fallback_Base != null && actualInputPlatform != InputPlatform.AmazonFireTVFallback)
					{
						platform_Fallback_Base = null;
					}
					if (platform_Fallback_Base != null)
					{
						return platform_Fallback_Base;
					}
					platform_Fallback_Base = this.fallback_Android;
					actualInputPlatform = InputPlatform.AndroidFallback;
					return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
				}
				break;
			}
			platform_Fallback_Base = this.fallback_iOS;
			actualInputPlatform = InputPlatform.iOSFallback;
			return this.TryGetFirstMatchingMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, bridgedControllerHWInfo, strictMatch, isDefaultMap, ref actualInputPlatform, out variantIndex);
			IL_026F:
			if (isDefaultMap)
			{
				return this.GetUniversalDefaultMap<HardwareJoystickMap.Platform_Fallback_Base>(out actualInputPlatform, out variantIndex);
			}
			variantIndex = -1;
			actualInputPlatform = InputPlatform.Unknown;
			return null;
		}

		// Token: 0x06001E81 RID: 7809 RVA: 0x0008D4F4 File Offset: 0x0008B6F4
		private HardwareJoystickMap.Platform_Fallback_Base FindFallbackMap(InputSource inputSource, bool isDefaultMap, out InputPlatform actualInputPlatform, out int variantIndex)
		{
			Rewired.Platforms.Platform platform = UnityTools.platform;
			switch (UnityTools.editorPlatform)
			{
			case EditorPlatform.OSX:
				platform = Rewired.Platforms.Platform.OSX;
				break;
			case EditorPlatform.Windows:
				platform = Rewired.Platforms.Platform.Windows;
				break;
			case EditorPlatform.Linux:
				platform = Rewired.Platforms.Platform.Linux;
				break;
			}
			HardwareJoystickMap.Platform_Fallback_Base platform_Fallback_Base;
			switch (platform)
			{
			case Rewired.Platforms.Platform.Windows:
			case Rewired.Platforms.Platform.WindowsAppStore:
				platform_Fallback_Base = this.fallback_Windows;
				actualInputPlatform = InputPlatform.WindowsFallback;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.WindowsPhone8:
			case Rewired.Platforms.Platform.Blackberry:
			case Rewired.Platforms.Platform.Xbox360:
			case Rewired.Platforms.Platform.PS3:
				goto IL_022A;
			case Rewired.Platforms.Platform.OSX:
				platform_Fallback_Base = this.fallback_OSX;
				actualInputPlatform = InputPlatform.OSXFallback;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.iOS:
				break;
			case Rewired.Platforms.Platform.Linux:
				if (inputSource == InputSource.Fallback_PreConfigured)
				{
					platform_Fallback_Base = this.fallback_Linux_PreConfigured;
					actualInputPlatform = InputPlatform.LinuxFallback_PreConfigured;
					platform_Fallback_Base = this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
					if (isDefaultMap && platform_Fallback_Base != null && actualInputPlatform != InputPlatform.LinuxFallback_PreConfigured)
					{
						platform_Fallback_Base = null;
					}
					if (platform_Fallback_Base != null)
					{
						return platform_Fallback_Base;
					}
				}
				platform_Fallback_Base = this.fallback_Linux;
				actualInputPlatform = InputPlatform.LinuxFallback;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.Android:
				platform_Fallback_Base = this.fallback_Android;
				actualInputPlatform = InputPlatform.AndroidFallback;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.Webplayer:
				if (UnityTools.webplayerPlatform == WebplayerPlatform.Windows)
				{
					platform_Fallback_Base = this.fallback_Windows;
					actualInputPlatform = InputPlatform.WindowsFallback;
					return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
				}
				if (UnityTools.webplayerPlatform == WebplayerPlatform.OSX)
				{
					platform_Fallback_Base = this.fallback_OSX;
					actualInputPlatform = InputPlatform.OSXFallback;
					return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
				}
				goto IL_022A;
			case Rewired.Platforms.Platform.XboxOne:
				platform_Fallback_Base = this.fallback_XBoxOne;
				actualInputPlatform = InputPlatform.XBoxOneFallback;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.PS4:
				platform_Fallback_Base = this.fallback_PS4;
				actualInputPlatform = InputPlatform.PS4Fallback;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.PSVita:
				platform_Fallback_Base = this.fallback_PSVita;
				actualInputPlatform = InputPlatform.PSVitaFallback;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			case Rewired.Platforms.Platform.PSMobile:
				platform_Fallback_Base = this.fallback_PSM;
				actualInputPlatform = InputPlatform.PSMFallback;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			default:
				switch (platform)
				{
				case Rewired.Platforms.Platform.tvOS:
					break;
				case Rewired.Platforms.Platform.WindowsUWP:
					platform_Fallback_Base = this.fallback_WindowsUWP;
					actualInputPlatform = InputPlatform.WindowsUWPFallback;
					return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
				case Rewired.Platforms.Platform.Windows81Store:
				case Rewired.Platforms.Platform.N3DS:
				case Rewired.Platforms.Platform.Switch:
					goto IL_022A;
				default:
					if (platform != Rewired.Platforms.Platform.AmazonFireTV)
					{
						goto IL_022A;
					}
					platform_Fallback_Base = this.fallback_AmazonFireTV;
					actualInputPlatform = InputPlatform.AmazonFireTVFallback;
					platform_Fallback_Base = this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
					if (isDefaultMap && platform_Fallback_Base != null && actualInputPlatform != InputPlatform.AmazonFireTVFallback)
					{
						platform_Fallback_Base = null;
					}
					if (platform_Fallback_Base != null)
					{
						return platform_Fallback_Base;
					}
					platform_Fallback_Base = this.fallback_Android;
					actualInputPlatform = InputPlatform.AndroidFallback;
					return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
				}
				break;
			}
			platform_Fallback_Base = this.fallback_iOS;
			actualInputPlatform = InputPlatform.iOSFallback;
			return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_Fallback_Base>(platform_Fallback_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			IL_022A:
			if (isDefaultMap)
			{
				return this.GetUniversalDefaultMap<HardwareJoystickMap.Platform_Fallback_Base>(out actualInputPlatform, out variantIndex);
			}
			variantIndex = -1;
			actualInputPlatform = InputPlatform.Unknown;
			return null;
		}

		// Token: 0x06001E82 RID: 7810 RVA: 0x0008D740 File Offset: 0x0008B940
		private HardwareJoystickMap.Platform_SDL2_Base FindSDL2Match(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch, bool isDefaultMap, out InputPlatform actualInputPlatform, out int variantIndex)
		{
			Rewired.Platforms.Platform platform = UnityTools.platform;
			switch (UnityTools.editorPlatform)
			{
			case EditorPlatform.OSX:
				platform = Rewired.Platforms.Platform.OSX;
				break;
			case EditorPlatform.Windows:
				platform = Rewired.Platforms.Platform.Windows;
				break;
			case EditorPlatform.Linux:
				platform = Rewired.Platforms.Platform.Linux;
				break;
			}
			HardwareJoystickMap.Platform_SDL2_Base platform_SDL2_Base;
			if (platform == Rewired.Platforms.Platform.Windows)
			{
				platform_SDL2_Base = this.sdl2_Windows;
				actualInputPlatform = InputPlatform.SDL2Windows;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_SDL2_Base>(platform_SDL2_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			}
			if (platform == Rewired.Platforms.Platform.OSX)
			{
				platform_SDL2_Base = this.sdl2_OSX;
				actualInputPlatform = InputPlatform.SDL2OSX;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_SDL2_Base>(platform_SDL2_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			}
			if (platform != Rewired.Platforms.Platform.Linux)
			{
				if (isDefaultMap)
				{
					this.GetUniversalDefaultMap<HardwareJoystickMap.Platform_SDL2_Base>(out actualInputPlatform, out variantIndex);
				}
				actualInputPlatform = InputPlatform.Unknown;
				variantIndex = -1;
				return null;
			}
			platform_SDL2_Base = this.sdl2_Linux;
			actualInputPlatform = InputPlatform.SDL2Linux;
			return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_SDL2_Base>(platform_SDL2_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
		}

		// Token: 0x06001E83 RID: 7811 RVA: 0x0008D7EC File Offset: 0x0008B9EC
		private HardwareJoystickMap.Platform_SDL2_Base FindSDL2Map(InputSource inputSource, bool isDefaultMap, out InputPlatform actualInputPlatform, out int variantIndex)
		{
			Rewired.Platforms.Platform platform = UnityTools.platform;
			switch (UnityTools.editorPlatform)
			{
			case EditorPlatform.OSX:
				platform = Rewired.Platforms.Platform.OSX;
				break;
			case EditorPlatform.Windows:
				platform = Rewired.Platforms.Platform.Windows;
				break;
			case EditorPlatform.Linux:
				platform = Rewired.Platforms.Platform.Linux;
				break;
			}
			HardwareJoystickMap.Platform_SDL2_Base platform_SDL2_Base;
			if (platform == Rewired.Platforms.Platform.Windows)
			{
				platform_SDL2_Base = this.sdl2_Windows;
				actualInputPlatform = InputPlatform.SDL2Windows;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_SDL2_Base>(platform_SDL2_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			}
			if (platform == Rewired.Platforms.Platform.OSX)
			{
				platform_SDL2_Base = this.sdl2_OSX;
				actualInputPlatform = InputPlatform.SDL2OSX;
				return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_SDL2_Base>(platform_SDL2_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
			}
			if (platform != Rewired.Platforms.Platform.Linux)
			{
				if (isDefaultMap)
				{
					this.GetUniversalDefaultMap<HardwareJoystickMap.Platform_SDL2_Base>(out actualInputPlatform, out variantIndex);
				}
				actualInputPlatform = InputPlatform.Unknown;
				variantIndex = -1;
				return null;
			}
			platform_SDL2_Base = this.sdl2_Linux;
			actualInputPlatform = InputPlatform.SDL2Linux;
			return this.TryGetFirstValidMap<HardwareJoystickMap.Platform_SDL2_Base>(platform_SDL2_Base, isDefaultMap, ref actualInputPlatform, out variantIndex);
		}

		// Token: 0x06001E84 RID: 7812 RVA: 0x0008D890 File Offset: 0x0008BA90
		private T TryGetFirstValidMap<T>(T mainMap, bool isDefaultMap, ref InputPlatform actualInputPlatform, out int variantIndex) where T : HardwareJoystickMap.Platform
		{
			if (isDefaultMap)
			{
				if (mainMap == null || !mainMap.selfOrVariantIsAllowed)
				{
					return this.GetUniversalDefaultMap<T>(out actualInputPlatform, out variantIndex);
				}
				if (mainMap.isAllowed)
				{
					variantIndex = -1;
					return mainMap;
				}
				IList<HardwareJoystickMap.Platform> variants_base = mainMap.variants_base;
				if (variants_base != null)
				{
					for (int i = 0; i < variants_base.Count; i++)
					{
						HardwareJoystickMap.Platform platform = variants_base[i];
						if (platform != null && platform.isAllowed)
						{
							variantIndex = i;
							return platform as T;
						}
					}
				}
				return this.GetUniversalDefaultMap<T>(out actualInputPlatform, out variantIndex);
			}
			else
			{
				if (mainMap == null || !mainMap.selfOrVariantIsValid)
				{
					variantIndex = -1;
					return default(T);
				}
				return mainMap.GetFirstValidPlatformMap(out variantIndex) as T;
			}
		}

		// Token: 0x06001E85 RID: 7813 RVA: 0x0008D95C File Offset: 0x0008BB5C
		private T TryGetFirstMatchingMap<T>(T mainMap, BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch, bool isDefaultMap, ref InputPlatform actualInputPlatform, out int variantIndex) where T : HardwareJoystickMap.Platform
		{
			if (isDefaultMap)
			{
				if (mainMap == null)
				{
					return this.GetUniversalDefaultMap<T>(out actualInputPlatform, out variantIndex);
				}
				HardwareJoystickMap.Platform platform;
				if (mainMap.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platform))
				{
					return platform as T;
				}
				return this.GetUniversalDefaultMap<T>(out actualInputPlatform, out variantIndex);
			}
			else
			{
				if (mainMap == null)
				{
					variantIndex = -1;
					return default(T);
				}
				HardwareJoystickMap.Platform platform;
				if (mainMap.Matches(bridgedControllerHWInfo, strictMatch, out variantIndex, out platform))
				{
					return platform as T;
				}
				variantIndex = -1;
				return default(T);
			}
		}

		// Token: 0x06001E86 RID: 7814 RVA: 0x0008D9EC File Offset: 0x0008BBEC
		private T GetUniversalDefaultMap<T>(out InputPlatform actualInputPlatform, out int variantIndex) where T : HardwareJoystickMap.Platform
		{
			T universalDefaultMapRoot = this.GetUniversalDefaultMapRoot<T>(typeof(T), out actualInputPlatform);
			actualInputPlatform = InputPlatform.SDL2Windows;
			variantIndex = -1;
			if (universalDefaultMapRoot == null || !universalDefaultMapRoot.selfOrVariantIsAllowed)
			{
				return default(T);
			}
			if (universalDefaultMapRoot.isAllowed)
			{
				return universalDefaultMapRoot;
			}
			IList<HardwareJoystickMap.Platform> variants_base = universalDefaultMapRoot.variants_base;
			if (variants_base != null)
			{
				for (int i = 0; i < variants_base.Count; i++)
				{
					if (variants_base[i] != null && variants_base[i].isAllowed)
					{
						variantIndex = i;
						return variants_base[i] as T;
					}
				}
			}
			return default(T);
		}

		// Token: 0x06001E87 RID: 7815 RVA: 0x0008DA98 File Offset: 0x0008BC98
		private T GetUniversalDefaultMapRoot<T>(Type type, out InputPlatform actualInputPlatform) where T : HardwareJoystickMap.Platform
		{
			if (type == typeof(HardwareJoystickMap.Platform_Fallback_Base))
			{
				actualInputPlatform = InputPlatform.WindowsFallback;
				return this.fallback_Windows as T;
			}
			if (type == typeof(HardwareJoystickMap.Platform_SDL2_Base))
			{
				actualInputPlatform = InputPlatform.SDL2Windows;
				return this.sdl2_Windows as T;
			}
			throw new NotImplementedException();
		}

		// Token: 0x06001E88 RID: 7816 RVA: 0x0008DAF0 File Offset: 0x0008BCF0
		private HardwareJoystickMap.Platform GetSpecificPlatformMap(HardwareControllerMapIdentifier hardwareMapIdentifier)
		{
			HardwareJoystickMap.Platform specificPlatformRoot = this.GetSpecificPlatformRoot(hardwareMapIdentifier.actualInputPlatform);
			if (specificPlatformRoot == null)
			{
				return null;
			}
			return specificPlatformRoot.GetPlatformMap(hardwareMapIdentifier.variantIndex);
		}

		// Token: 0x06001E89 RID: 7817 RVA: 0x0008DB1C File Offset: 0x0008BD1C
		private HardwareJoystickMap.Platform GetSpecificPlatformRoot(InputPlatform exactInputPlatform)
		{
			switch (exactInputPlatform)
			{
			case InputPlatform.Unknown:
			case InputPlatform.Steam:
				throw new NotImplementedException();
			case InputPlatform.WindowsDirectInput:
				return this.directInput;
			case InputPlatform.WindowsRawInput:
				return this.rawInput;
			case InputPlatform.WindowsXInput:
				return this.xInput;
			case InputPlatform.WindowsFallback:
				return this.fallback_Windows;
			case InputPlatform.WindowsUWP:
				return this.windowsUWP;
			case InputPlatform.WindowsUWPFallback:
				return this.fallback_WindowsUWP;
			case InputPlatform.WindowsWGI:
				return this.windowsWGI;
			case InputPlatform.OSXNative:
				return this.osx;
			case InputPlatform.OSXFallback:
				return this.fallback_OSX;
			case InputPlatform.LinuxNative:
				return this.linux;
			case InputPlatform.LinuxFallback:
				return this.fallback_Linux;
			case InputPlatform.LinuxFallback_PreConfigured:
				return this.fallback_Linux_PreConfigured;
			case InputPlatform.AndroidFallback:
				return this.fallback_Android;
			case InputPlatform.AmazonFireTVFallback:
				return this.fallback_AmazonFireTV;
			case InputPlatform.RazerForgeTVFallback:
				return this.fallback_Android;
			case InputPlatform.iOSFallback:
				return this.fallback_iOS;
			case InputPlatform.PS4Fallback:
				return this.fallback_PS4;
			case InputPlatform.PSMFallback:
				return this.fallback_PSM;
			case InputPlatform.PSVitaFallback:
				return this.fallback_PSVita;
			case InputPlatform.XBoxOneFallback:
				return this.fallback_XBoxOne;
			case InputPlatform.Fallback:
				throw new NotImplementedException();
			case InputPlatform.XboxOne:
				return this.xboxOne;
			case InputPlatform.GameCore:
				return this.gameCore;
			case InputPlatform.PS4:
				return this.ps4;
			case InputPlatform.PS5:
				return this.ps5;
			case InputPlatform.NintendoSwitch:
				return this.nintendoSwitch;
			case InputPlatform.Stadia:
				return this.stadia;
			case InputPlatform.Custom:
				throw new NotImplementedException();
			case InputPlatform.InternalDriver:
				return this.internalDriver;
			case InputPlatform.SDL2:
				throw new NotImplementedException();
			case InputPlatform.SDL2Windows:
				return this.sdl2_Windows;
			case InputPlatform.SDL2OSX:
				return this.sdl2_OSX;
			case InputPlatform.SDL2Linux:
				return this.sdl2_Linux;
			case InputPlatform.WebGL:
				return this.webGL;
			case InputPlatform.AppleGameController:
				return this.appleGCController;
			}
			throw new NotImplementedException();
		}

		// Token: 0x04001318 RID: 4888
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string controllerName;

		// Token: 0x04001319 RID: 4889
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string editorControllerName;

		// Token: 0x0400131A RID: 4890
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string description;

		// Token: 0x0400131B RID: 4891
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private string controllerGuid;

		// Token: 0x0400131C RID: 4892
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private string[] templateGuids;

		// Token: 0x0400131D RID: 4893
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool hideInLists;

		// Token: 0x0400131E RID: 4894
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private JoystickType[] joystickTypes;

		// Token: 0x0400131F RID: 4895
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private ControllerElementIdentifier[] elementIdentifiers;

		// Token: 0x04001320 RID: 4896
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.CompoundElement[] compoundElements;

		// Token: 0x04001321 RID: 4897
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_DirectInput directInput;

		// Token: 0x04001322 RID: 4898
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_RawInput rawInput;

		// Token: 0x04001323 RID: 4899
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_XInput xInput;

		// Token: 0x04001324 RID: 4900
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_WindowsWGI windowsWGI;

		// Token: 0x04001325 RID: 4901
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_OSX osx;

		// Token: 0x04001326 RID: 4902
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_Linux linux;

		// Token: 0x04001327 RID: 4903
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_WindowsUWP windowsUWP;

		// Token: 0x04001328 RID: 4904
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_Fallback fallback_Windows;

		// Token: 0x04001329 RID: 4905
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_Fallback fallback_WindowsUWP;

		// Token: 0x0400132A RID: 4906
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_Fallback fallback_OSX;

		// Token: 0x0400132B RID: 4907
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_Fallback fallback_Linux;

		// Token: 0x0400132C RID: 4908
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_Fallback fallback_Linux_PreConfigured;

		// Token: 0x0400132D RID: 4909
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_Fallback fallback_Android;

		// Token: 0x0400132E RID: 4910
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_Fallback fallback_iOS;

		// Token: 0x0400132F RID: 4911
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_Fallback fallback_XBoxOne;

		// Token: 0x04001330 RID: 4912
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_Fallback fallback_PS4;

		// Token: 0x04001331 RID: 4913
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_PS5 ps5;

		// Token: 0x04001332 RID: 4914
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_Fallback fallback_PSM;

		// Token: 0x04001333 RID: 4915
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_Fallback fallback_PSVita;

		// Token: 0x04001334 RID: 4916
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_Fallback fallback_AmazonFireTV;

		// Token: 0x04001335 RID: 4917
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_WebGL webGL;

		// Token: 0x04001336 RID: 4918
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_XboxOne xboxOne;

		// Token: 0x04001337 RID: 4919
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_GameCore gameCore;

		// Token: 0x04001338 RID: 4920
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_PS4 ps4;

		// Token: 0x04001339 RID: 4921
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_NintendoSwitch nintendoSwitch;

		// Token: 0x0400133A RID: 4922
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_Stadia stadia;

		// Token: 0x0400133B RID: 4923
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_InternalDriver internalDriver;

		// Token: 0x0400133C RID: 4924
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private HardwareJoystickMap.Platform_SDL2 sdl2_Linux;

		// Token: 0x0400133D RID: 4925
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_SDL2 sdl2_Windows;

		// Token: 0x0400133E RID: 4926
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_SDL2 sdl2_OSX;

		// Token: 0x0400133F RID: 4927
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private HardwareJoystickMap.Platform_AppleGCController appleGCController;

		// Token: 0x04001340 RID: 4928
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private int elementIdentifierIdCounter;

		// Token: 0x020002C1 RID: 705
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public abstract class Platform : IDeepCloneable
		{
			// Token: 0x17000652 RID: 1618
			// (get) Token: 0x06001E8A RID: 7818
			internal abstract InputPlatform platform { get; }

			// Token: 0x17000653 RID: 1619
			// (get) Token: 0x06001E8B RID: 7819
			public abstract int assignedButtonCount { get; }

			// Token: 0x17000654 RID: 1620
			// (get) Token: 0x06001E8C RID: 7820
			public abstract int assignedAxisCount { get; }

			// Token: 0x17000655 RID: 1621
			// (get) Token: 0x06001E8D RID: 7821 RVA: 0x0001534B File Offset: 0x0001354B
			public virtual string controllerNameOverride
			{
				get
				{
					return null;
				}
			}

			// Token: 0x17000656 RID: 1622
			// (get) Token: 0x06001E8E RID: 7822
			internal abstract HardwareJoystickMap.Elements_Base elements_base { get; }

			// Token: 0x17000657 RID: 1623
			// (get) Token: 0x06001E8F RID: 7823 RVA: 0x000260DD File Offset: 0x000242DD
			internal virtual bool isAllowed
			{
				get
				{
					return !this.disabled && (this.assignedButtonCount > 0 || this.assignedAxisCount > 0);
				}
			}

			// Token: 0x06001E90 RID: 7824
			internal abstract bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap);

			// Token: 0x06001E91 RID: 7825
			internal abstract string[] GetAxisNames(ControllerElementIdentifier[] identifiers);

			// Token: 0x06001E92 RID: 7826
			internal abstract string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers);

			// Token: 0x06001E93 RID: 7827
			internal abstract void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes);

			// Token: 0x06001E94 RID: 7828
			internal abstract bool IsElementIdentifierMapped(int elementIdentifierId);

			// Token: 0x17000658 RID: 1624
			// (get) Token: 0x06001E95 RID: 7829
			internal abstract bool hasData { get; }

			// Token: 0x17000659 RID: 1625
			// (get) Token: 0x06001E96 RID: 7830
			internal abstract bool disabled { get; }

			// Token: 0x1700065A RID: 1626
			// (get) Token: 0x06001E97 RID: 7831
			internal abstract IList<HardwareJoystickMap.Platform> variants_base { get; }

			// Token: 0x1700065B RID: 1627
			// (get) Token: 0x06001E98 RID: 7832 RVA: 0x000260FD File Offset: 0x000242FD
			internal IEnumerable<HardwareJoystickMap.Platform> Variants
			{
				get
				{
					IList<HardwareJoystickMap.Platform> variants_base = this.variants_base;
					if (variants_base == null)
					{
						yield break;
					}
					int num;
					for (int i = 0; i < variants_base.Count; i = num + 1)
					{
						if (variants_base[i] != null)
						{
							yield return variants_base[i];
						}
						num = i;
					}
					yield break;
				}
			}

			// Token: 0x1700065C RID: 1628
			// (get) Token: 0x06001E99 RID: 7833 RVA: 0x0002610D File Offset: 0x0002430D
			internal bool hasVariants
			{
				get
				{
					return this.variantCount > 0;
				}
			}

			// Token: 0x1700065D RID: 1629
			// (get) Token: 0x06001E9A RID: 7834 RVA: 0x00026118 File Offset: 0x00024318
			[CustomObfuscation(rename = false)]
			internal int variantCount
			{
				get
				{
					if (this.variants_base == null)
					{
						return 0;
					}
					return this.variants_base.Count;
				}
			}

			// Token: 0x1700065E RID: 1630
			// (get) Token: 0x06001E9B RID: 7835 RVA: 0x0008DCE8 File Offset: 0x0008BEE8
			internal bool selfOrVariantHasData
			{
				get
				{
					if (this.hasData)
					{
						return true;
					}
					using (IEnumerator<HardwareJoystickMap.Platform> enumerator = this.Variants.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.hasData)
							{
								return true;
							}
						}
					}
					return false;
				}
			}

			// Token: 0x1700065F RID: 1631
			// (get) Token: 0x06001E9C RID: 7836 RVA: 0x0008DD48 File Offset: 0x0008BF48
			internal bool selfOrVariantIsValid
			{
				get
				{
					if (!this.selfOrVariantHasData)
					{
						return false;
					}
					if (this.isAllowed && this.hasData)
					{
						return true;
					}
					foreach (HardwareJoystickMap.Platform platform in this.Variants)
					{
						if (platform.isAllowed && platform.hasData)
						{
							return true;
						}
					}
					return false;
				}
			}

			// Token: 0x17000660 RID: 1632
			// (get) Token: 0x06001E9D RID: 7837 RVA: 0x0008DDC4 File Offset: 0x0008BFC4
			internal bool selfOrVariantIsAllowed
			{
				get
				{
					if (this.isAllowed)
					{
						return true;
					}
					using (IEnumerator<HardwareJoystickMap.Platform> enumerator = this.Variants.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.isAllowed)
							{
								return true;
							}
						}
					}
					return false;
				}
			}

			// Token: 0x06001E9E RID: 7838 RVA: 0x0008DE24 File Offset: 0x0008C024
			internal HardwareJoystickMap.Platform GetFirstValidPlatformMap(out int variantIndex)
			{
				variantIndex = -1;
				if (!this.selfOrVariantIsValid)
				{
					return null;
				}
				if (this.isAllowed && this.hasData)
				{
					variantIndex = -1;
					return this;
				}
				IList<HardwareJoystickMap.Platform> variants_base = this.variants_base;
				if (variants_base != null)
				{
					for (int i = 0; i < variants_base.Count; i++)
					{
						HardwareJoystickMap.Platform platform = variants_base[i];
						if (platform != null && platform.isAllowed && platform.hasData)
						{
							variantIndex = i;
							return platform;
						}
					}
				}
				return null;
			}

			// Token: 0x06001E9F RID: 7839 RVA: 0x0008DE90 File Offset: 0x0008C090
			internal int IndexOfElementIdentifier(ControllerElementIdentifier[] elementIdentifiers, int id)
			{
				if (elementIdentifiers == null)
				{
					return -1;
				}
				for (int i = 0; i < elementIdentifiers.Length; i++)
				{
					if (elementIdentifiers[i].id == id)
					{
						return i;
					}
				}
				return -1;
			}

			// Token: 0x06001EA0 RID: 7840
			internal abstract AxisCalibrationData[] GetAxisCalibrationData();

			// Token: 0x06001EA1 RID: 7841
			internal abstract void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos);

			// Token: 0x06001EA2 RID: 7842
			internal abstract void GetButtonData(out HardwareButtonInfo[] buttonInfos);

			// Token: 0x06001EA3 RID: 7843
			internal abstract ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier);

			// Token: 0x06001EA4 RID: 7844
			internal abstract bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange);

			// Token: 0x06001EA5 RID: 7845 RVA: 0x0008DEC0 File Offset: 0x0008C0C0
			internal HardwareJoystickMap.Platform GetPlatformMap(int variantIndex)
			{
				if (variantIndex < 0)
				{
					return this;
				}
				if (!this.hasVariants)
				{
					return null;
				}
				IList<HardwareJoystickMap.Platform> variants_base = this.variants_base;
				if (this.variantCount <= variantIndex)
				{
					return null;
				}
				return variants_base[variantIndex];
			}

			// Token: 0x06001EA6 RID: 7846 RVA: 0x0008DEF8 File Offset: 0x0008C0F8
			internal HardwareJoystickMap_InputManager ToHardwareJoystickMap_InputManager(HardwareJoystickMap hardwareJoystickMap, InputSource inputSource, InputPlatform actualInputPlatform, int variantIndex)
			{
				if (hardwareJoystickMap == null)
				{
					return null;
				}
				HardwareJoystickMap.Platform platform = MiscTools.DeepClone<HardwareJoystickMap.Platform>(this);
				string text = platform.controllerNameOverride;
				if (string.IsNullOrEmpty(text))
				{
					text = hardwareJoystickMap.controllerName;
				}
				HardwareJoystickMap_InputManager hardwareJoystickMap_InputManager = new HardwareJoystickMap_InputManager(new HardwareControllerMapIdentifier(hardwareJoystickMap.Guid, inputSource, actualInputPlatform, variantIndex), hardwareJoystickMap.joystickTypes, platform, text, platform.assignedButtonCount, platform.assignedAxisCount, hardwareJoystickMap.elementIdentifiers.Length, hardwareJoystickMap.compoundElements);
				ControllerElementIdentifier[] elementIdentifiers = hardwareJoystickMap.elementIdentifiers;
				int elementIdentifierCount = hardwareJoystickMap.elementIdentifierCount;
				for (int i = 0; i < elementIdentifierCount; i++)
				{
					hardwareJoystickMap_InputManager.elementIdentifiers[i] = new ControllerElementIdentifier(elementIdentifiers[i], hardwareJoystickMap_InputManager.map.IsElementIdentifierMapped(elementIdentifiers[i].id), hardwareJoystickMap_InputManager.map.GetEffectiveElementIdentifierType(elementIdentifiers[i]));
				}
				if (inputSource == InputSource.PS4 && (hardwareJoystickMap.Guid == Consts.joystickGuid_SonyDualShock4 || hardwareJoystickMap.Guid == Consts.joystickGuid_SonyPS4AimController))
				{
					for (int j = 0; j < elementIdentifierCount; j++)
					{
						switch (elementIdentifiers[j].id)
						{
						case 0:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "left stick x";
							hardwareJoystickMap_InputManager.elementIdentifiers[j].positiveName = "left stick right";
							hardwareJoystickMap_InputManager.elementIdentifiers[j].negativeName = "left stick left";
							break;
						case 1:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "left stick y";
							hardwareJoystickMap_InputManager.elementIdentifiers[j].positiveName = "left stick up";
							hardwareJoystickMap_InputManager.elementIdentifiers[j].negativeName = "left stick down";
							break;
						case 2:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "right stick x";
							hardwareJoystickMap_InputManager.elementIdentifiers[j].positiveName = "right stick right";
							hardwareJoystickMap_InputManager.elementIdentifiers[j].negativeName = "right stick left";
							break;
						case 3:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "right stick y";
							hardwareJoystickMap_InputManager.elementIdentifiers[j].positiveName = "right stick up";
							hardwareJoystickMap_InputManager.elementIdentifiers[j].negativeName = "right stick down";
							break;
						case 4:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "L2 button";
							hardwareJoystickMap_InputManager.elementIdentifiers[j].positiveName = "L2 button";
							break;
						case 5:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "R2 button";
							hardwareJoystickMap_InputManager.elementIdentifiers[j].positiveName = "R2 button";
							break;
						case 6:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "cross button";
							break;
						case 7:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "circle button";
							break;
						case 8:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "square button";
							break;
						case 9:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "triangle button";
							break;
						case 10:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "L1 button";
							break;
						case 11:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "R1 button";
							break;
						case 12:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "SHARE button";
							break;
						case 13:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "OPTIONS button";
							break;
						case 14:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "PS button";
							break;
						case 15:
							if (hardwareJoystickMap.Guid == Consts.joystickGuid_SonyPS4AimController)
							{
								hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "pad button";
							}
							else
							{
								hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "touch pad button";
							}
							break;
						case 16:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "L3 button";
							break;
						case 17:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "R3 button";
							break;
						case 18:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "up button";
							break;
						case 19:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "right button";
							break;
						case 20:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "down button";
							break;
						case 21:
							hardwareJoystickMap_InputManager.elementIdentifiers[j].name = "left button";
							break;
						}
					}
				}
				if (inputSource == InputSource.PS5)
				{
					if (hardwareJoystickMap.Guid == Consts.joystickGuid_SonyDualSense)
					{
						for (int k = 0; k < elementIdentifierCount; k++)
						{
							switch (elementIdentifiers[k].id)
							{
							case 0:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "left stick x";
								hardwareJoystickMap_InputManager.elementIdentifiers[k].positiveName = "left stick right";
								hardwareJoystickMap_InputManager.elementIdentifiers[k].negativeName = "left stick left";
								break;
							case 1:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "left stick y";
								hardwareJoystickMap_InputManager.elementIdentifiers[k].positiveName = "left stick up";
								hardwareJoystickMap_InputManager.elementIdentifiers[k].negativeName = "left stick down";
								break;
							case 2:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "right stick x";
								hardwareJoystickMap_InputManager.elementIdentifiers[k].positiveName = "right stick right";
								hardwareJoystickMap_InputManager.elementIdentifiers[k].negativeName = "right stick left";
								break;
							case 3:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "right stick y";
								hardwareJoystickMap_InputManager.elementIdentifiers[k].positiveName = "right stick up";
								hardwareJoystickMap_InputManager.elementIdentifiers[k].negativeName = "right stick down";
								break;
							case 4:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "L2 button";
								hardwareJoystickMap_InputManager.elementIdentifiers[k].positiveName = "L2 button";
								break;
							case 5:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "R2 button";
								hardwareJoystickMap_InputManager.elementIdentifiers[k].positiveName = "R2 button";
								break;
							case 6:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "cross button";
								break;
							case 7:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "circle button";
								break;
							case 8:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "square button";
								break;
							case 9:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "triangle button";
								break;
							case 10:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "L1 button";
								break;
							case 11:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "R1 button";
								break;
							case 12:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "create button";
								break;
							case 13:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "options button";
								break;
							case 14:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "PS button";
								break;
							case 15:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "touch pad button";
								break;
							case 16:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "L3 button";
								break;
							case 17:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "R3 button";
								break;
							case 18:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "up button";
								break;
							case 19:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "right button";
								break;
							case 20:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "down button";
								break;
							case 21:
								hardwareJoystickMap_InputManager.elementIdentifiers[k].name = "left button";
								break;
							}
						}
					}
					else if (hardwareJoystickMap.Guid == Consts.joystickGuid_SonyPS4Drums || hardwareJoystickMap.Guid == Consts.joystickGuid_SonyPS4Guitar || hardwareJoystickMap.Guid == Consts.joystickGuid_SonyPS4SteeringWheel)
					{
						for (int l = 0; l < elementIdentifierCount; l++)
						{
							int num = elementIdentifiers[l].id;
							if (num != 19)
							{
								if (num == 20)
								{
									hardwareJoystickMap_InputManager.elementIdentifiers[l].name = "options button";
								}
							}
							else
							{
								hardwareJoystickMap_InputManager.elementIdentifiers[l].name = "create button";
							}
						}
					}
					else if (hardwareJoystickMap.Guid == Consts.joystickGuid_SonyPS4FlightStick)
					{
						for (int m = 0; m < elementIdentifierCount; m++)
						{
							int num = elementIdentifiers[m].id;
							if (num != 21)
							{
								if (num == 22)
								{
									hardwareJoystickMap_InputManager.elementIdentifiers[m].name = "options button";
								}
							}
							else
							{
								hardwareJoystickMap_InputManager.elementIdentifiers[m].name = "create button";
							}
						}
					}
				}
				for (int n = 0; n < elementIdentifierCount; n++)
				{
					if (hardwareJoystickMap_InputManager.elementIdentifiers[n].elementType == ControllerElementType.Axis)
					{
						if (string.IsNullOrEmpty(hardwareJoystickMap_InputManager.elementIdentifiers[n].positiveName))
						{
							hardwareJoystickMap_InputManager.elementIdentifiers[n].positiveName = hardwareJoystickMap_InputManager.elementIdentifiers[n].name + " +";
						}
						if (string.IsNullOrEmpty(hardwareJoystickMap_InputManager.elementIdentifiers[n].negativeName))
						{
							hardwareJoystickMap_InputManager.elementIdentifiers[n].negativeName = hardwareJoystickMap_InputManager.elementIdentifiers[n].name + " -";
						}
					}
				}
				return hardwareJoystickMap_InputManager;
			}

			// Token: 0x06001EA7 RID: 7847
			public abstract object DeepClone();

			// Token: 0x06001EA8 RID: 7848
			internal abstract void CopyVars(HardwareJoystickMap.Platform destination);

			// Token: 0x04001341 RID: 4929
			public string description;
		}

		// Token: 0x020002C3 RID: 707
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public abstract class Elements_Base : IDeepCloneable
		{
			// Token: 0x06001EB2 RID: 7858 RVA: 0x00011D31 File Offset: 0x0000FF31
			internal virtual void CopyVars(HardwareJoystickMap.Elements_Base destination)
			{
			}

			// Token: 0x17000663 RID: 1635
			// (get) Token: 0x06001EB3 RID: 7859
			public abstract int buttonCount { get; }

			// Token: 0x17000664 RID: 1636
			// (get) Token: 0x06001EB4 RID: 7860
			public abstract int axisCount { get; }

			// Token: 0x06001EB5 RID: 7861
			internal abstract ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier);

			// Token: 0x06001EB6 RID: 7862
			internal abstract bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange);

			// Token: 0x06001EB7 RID: 7863
			public abstract object DeepClone();
		}

		// Token: 0x020002C4 RID: 708
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public abstract class MatchingCriteria_Base : IDeepCloneable
		{
			// Token: 0x17000665 RID: 1637
			// (get) Token: 0x06001EB9 RID: 7865
			internal abstract bool hasData { get; }

			// Token: 0x17000666 RID: 1638
			// (get) Token: 0x06001EBA RID: 7866 RVA: 0x0002615E File Offset: 0x0002435E
			internal virtual bool isAllowed
			{
				get
				{
					return !this.disabled;
				}
			}

			// Token: 0x06001EBB RID: 7867 RVA: 0x0008E92C File Offset: 0x0008CB2C
			internal virtual bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch)
			{
				bool flag;
				return !this.disabled && this.isAllowed && this.ElementCountsMatch(BridgedControllerHWInfo, out flag) && (string.IsNullOrEmpty(BridgedControllerHWInfo.definitionMatchTag) || BridgedControllerHWInfo.definitionMatchTag.Equals(this.tag, 5));
			}

			// Token: 0x17000667 RID: 1639
			// (get) Token: 0x06001EBC RID: 7868
			internal abstract int alternateElementCount { get; }

			// Token: 0x06001EBD RID: 7869
			internal abstract HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base GetAlternateElementCount(int index);

			// Token: 0x06001EBE RID: 7870 RVA: 0x0008E980 File Offset: 0x0008CB80
			internal virtual bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
			{
				alternateMatched = false;
				if (bridgedControllerHWInfo == null)
				{
					return false;
				}
				int alternateElementCount = this.alternateElementCount;
				for (int i = 0; i < alternateElementCount; i++)
				{
					HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base alternateElementCount2 = this.GetAlternateElementCount(i);
					if (alternateElementCount2 != null && alternateElementCount2.kDrsWkMmAXAdaUqGRIoDPUeKTcGO(bridgedControllerHWInfo))
					{
						alternateMatched = true;
						return true;
					}
				}
				return (this.axisCount < 0 || this.axisCount == bridgedControllerHWInfo.hardwareAxisCount) && (this.buttonCount < 0 || this.buttonCount == bridgedControllerHWInfo.hardwareButtonCount);
			}

			// Token: 0x06001EBF RID: 7871 RVA: 0x0002616B File Offset: 0x0002436B
			internal virtual void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
			{
				destination.axisCount = this.axisCount;
				destination.buttonCount = this.buttonCount;
				destination.disabled = this.disabled;
				destination.tag = this.tag;
			}

			// Token: 0x06001EC0 RID: 7872 RVA: 0x0002619D File Offset: 0x0002439D
			internal static bool StringMatches(string searchIn, string searchFor, bool useRegex)
			{
				if (searchIn == null)
				{
					searchIn = string.Empty;
				}
				if (searchFor == null)
				{
					searchFor = string.Empty;
				}
				if (useRegex)
				{
					return Regex.IsMatch(searchIn, searchFor, 1);
				}
				return searchFor.Trim().Equals(searchIn.Trim(), 5);
			}

			// Token: 0x06001EC1 RID: 7873
			public abstract object DeepClone();

			// Token: 0x04001348 RID: 4936
			public int axisCount;

			// Token: 0x04001349 RID: 4937
			public int buttonCount;

			// Token: 0x0400134A RID: 4938
			public bool disabled;

			// Token: 0x0400134B RID: 4939
			public string tag;

			// Token: 0x020002C5 RID: 709
			[Serializable]
			public class ElementCount_Base : IDeepCloneable
			{
				// Token: 0x06001EC4 RID: 7876 RVA: 0x0008E9F4 File Offset: 0x0008CBF4
				public virtual object DeepClone()
				{
					HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base elementCount_Base = new HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base();
					this.HRBflrmCUubHhjlzZqVqAEsvoTOB(elementCount_Base);
					return elementCount_Base;
				}

				// Token: 0x06001EC5 RID: 7877 RVA: 0x000261D1 File Offset: 0x000243D1
				internal virtual void HRBflrmCUubHhjlzZqVqAEsvoTOB(HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base A_1)
				{
					if (A_1 == null)
					{
						return;
					}
					A_1.axisCount = this.axisCount;
					A_1.buttonCount = this.buttonCount;
				}

				// Token: 0x06001EC6 RID: 7878 RVA: 0x000261EF File Offset: 0x000243EF
				internal virtual bool kDrsWkMmAXAdaUqGRIoDPUeKTcGO(BridgedControllerHWInfo A_1)
				{
					return A_1 != null && (this.axisCount < 0 || this.axisCount == A_1.hardwareAxisCount) && (this.buttonCount < 0 || this.buttonCount == A_1.hardwareButtonCount);
				}

				// Token: 0x0400134C RID: 4940
				public int axisCount;

				// Token: 0x0400134D RID: 4941
				public int buttonCount;
			}
		}

		// Token: 0x020002C6 RID: 710
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class CompoundElement : IDeepCloneable
		{
			// Token: 0x17000668 RID: 1640
			// (get) Token: 0x06001EC7 RID: 7879 RVA: 0x00026228 File Offset: 0x00024428
			public int elementCount
			{
				get
				{
					if (this.componentElementIdentifiers == null)
					{
						return 0;
					}
					return this.componentElementIdentifiers.Length;
				}
			}

			// Token: 0x06001EC8 RID: 7880 RVA: 0x0002623C File Offset: 0x0002443C
			public CompoundElement()
			{
				if (this.componentElementIdentifiers == null)
				{
					this.componentElementIdentifiers = new int[0];
				}
			}

			// Token: 0x06001EC9 RID: 7881 RVA: 0x0002626B File Offset: 0x0002446B
			public CompoundElement(HardwareJoystickMap.CompoundElement A_1)
			{
				this.ImportVars(A_1);
			}

			// Token: 0x06001ECA RID: 7882 RVA: 0x0002628D File Offset: 0x0002448D
			public int GetComponentElementIdentifierId(int index)
			{
				if (index < 0 || index >= this.elementCount)
				{
					return -1;
				}
				return this.componentElementIdentifiers[index];
			}

			// Token: 0x06001ECB RID: 7883 RVA: 0x000262A6 File Offset: 0x000244A6
			public virtual object DeepClone()
			{
				return new HardwareJoystickMap.CompoundElement(this);
			}

			// Token: 0x06001ECC RID: 7884 RVA: 0x000262AE File Offset: 0x000244AE
			protected virtual void ImportVars(HardwareJoystickMap.CompoundElement source)
			{
				this.type = source.type;
				this.elementIdentifier = source.elementIdentifier;
				this.componentElementIdentifiers = ArrayTools.ShallowCopy<int>(source.componentElementIdentifiers);
			}

			// Token: 0x06001ECD RID: 7885 RVA: 0x0008EA10 File Offset: 0x0008CC10
			internal static void SortHatElementsClockwise(HardwareJoystickMap.CompoundElement element)
			{
				if (element == null)
				{
					return;
				}
				if (element.type != CompoundControllerElementType.Hat)
				{
					return;
				}
				if (element.componentElementIdentifiers == null)
				{
					return;
				}
				if (element.componentElementIdentifiers.Length != 8)
				{
					return;
				}
				int[] array = new int[]
				{
					element.componentElementIdentifiers[0],
					element.componentElementIdentifiers[4],
					element.componentElementIdentifiers[1],
					element.componentElementIdentifiers[5],
					element.componentElementIdentifiers[2],
					element.componentElementIdentifiers[6],
					element.componentElementIdentifiers[3],
					element.componentElementIdentifiers[7]
				};
				Array.Copy(array, element.componentElementIdentifiers, array.Length);
			}

			// Token: 0x0400134E RID: 4942
			public CompoundControllerElementType type;

			// Token: 0x0400134F RID: 4943
			public int elementIdentifier = -1;

			// Token: 0x04001350 RID: 4944
			public int[] componentElementIdentifiers = new int[0];
		}

		// Token: 0x020002C7 RID: 711
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class VidPid
		{
			// Token: 0x04001351 RID: 4945
			public int vendorId;

			// Token: 0x04001352 RID: 4946
			public int productId;
		}

		// Token: 0x020002C8 RID: 712
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class AxisCalibrationInfoEntry : IDeepCloneable
		{
			// Token: 0x06001ECF RID: 7887 RVA: 0x000262D9 File Offset: 0x000244D9
			public AxisCalibrationInfoEntry(HardwareJoystickMap.AxisCalibrationInfoEntry A_1)
			{
				this.ImportVars(A_1);
			}

			// Token: 0x06001ED0 RID: 7888 RVA: 0x000262E8 File Offset: 0x000244E8
			public virtual object DeepClone()
			{
				return new HardwareJoystickMap.AxisCalibrationInfoEntry(this);
			}

			// Token: 0x06001ED1 RID: 7889 RVA: 0x000262F0 File Offset: 0x000244F0
			protected virtual void ImportVars(HardwareJoystickMap.AxisCalibrationInfoEntry source)
			{
				this.key = source.key;
				this.calibration = MiscTools.DeepClone<AxisCalibrationInfo>(source.calibration);
			}

			// Token: 0x06001ED2 RID: 7890 RVA: 0x0008EAB0 File Offset: 0x0008CCB0
			public static Dictionary<int, AxisCalibrationInfo> ToDictionary(HardwareJoystickMap.AxisCalibrationInfoEntry[] calibrations, bool deepClone)
			{
				if (calibrations == null)
				{
					return new Dictionary<int, AxisCalibrationInfo>();
				}
				Dictionary<int, AxisCalibrationInfo> dictionary = new Dictionary<int, AxisCalibrationInfo>();
				foreach (HardwareJoystickMap.AxisCalibrationInfoEntry axisCalibrationInfoEntry in calibrations)
				{
					if (axisCalibrationInfoEntry != null && axisCalibrationInfoEntry.calibration != null && Enum.IsDefined(typeof(AlternateAxisCalibrationType), axisCalibrationInfoEntry.key))
					{
						if (dictionary.ContainsKey((int)axisCalibrationInfoEntry.key))
						{
							Logger.LogError("A duplicate key was found in AxisCalibrationInfoEntry array in HardwareJoystickMap. Skipping.");
						}
						else if (deepClone)
						{
							dictionary.Add((int)axisCalibrationInfoEntry.key, (AxisCalibrationInfo)axisCalibrationInfoEntry.calibration.DeepClone());
						}
						else
						{
							dictionary.Add((int)axisCalibrationInfoEntry.key, axisCalibrationInfoEntry.calibration);
						}
					}
				}
				return dictionary;
			}

			// Token: 0x04001353 RID: 4947
			[SerializeField]
			internal AlternateAxisCalibrationType key;

			// Token: 0x04001354 RID: 4948
			[SerializeField]
			internal AxisCalibrationInfo calibration;
		}

		// Token: 0x020002C9 RID: 713
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public abstract class Platform_RawOrDirectInput : HardwareJoystickMap.Platform
		{
			// Token: 0x17000669 RID: 1641
			// (get) Token: 0x06001ED3 RID: 7891 RVA: 0x0002630F File Offset: 0x0002450F
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedAxisCount != 0 || this.assignedButtonCount != 0);
				}
			}

			// Token: 0x1700066A RID: 1642
			// (get) Token: 0x06001ED4 RID: 7892 RVA: 0x0002633D File Offset: 0x0002453D
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x1700066B RID: 1643
			// (get) Token: 0x06001ED5 RID: 7893 RVA: 0x00026354 File Offset: 0x00024554
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x06001ED6 RID: 7894
			internal abstract IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base> IterateAxes();

			// Token: 0x06001ED7 RID: 7895
			internal abstract IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base> IterateButtons();

			// Token: 0x06001ED8 RID: 7896 RVA: 0x0008EB58 File Offset: 0x0008CD58
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				HardwareJoystickMap.Platform_RawOrDirectInput platform_RawOrDirectInput = destination as HardwareJoystickMap.Platform_RawOrDirectInput;
				if (platform_RawOrDirectInput == null)
				{
					return;
				}
				platform_RawOrDirectInput.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria>(this.matchingCriteria);
			}

			// Token: 0x04001355 RID: 4949
			public HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria matchingCriteria;

			// Token: 0x020002CA RID: 714
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class MatchingCriteria : HardwareJoystickMap.MatchingCriteria_Base
			{
				// Token: 0x1700066C RID: 1644
				// (get) Token: 0x06001EDA RID: 7898 RVA: 0x0002637D File Offset: 0x0002457D
				internal override bool hasData
				{
					get
					{
						return !this.disabled && ((this.productGUID != null && this.productGUID.Length != 0) || (this.productName != null && this.productName.Length != 0));
					}
				}

				// Token: 0x1700066D RID: 1645
				// (get) Token: 0x06001EDB RID: 7899 RVA: 0x000263B0 File Offset: 0x000245B0
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed;
					}
				}

				// Token: 0x06001EDC RID: 7900 RVA: 0x0008EB84 File Offset: 0x0008CD84
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (!strictMatch)
					{
						return this.ProductNameMatches(bridgedControllerHWInfo);
					}
					if (PidVid.ArrayContains(this.productGUID, ref bridgedControllerHWInfo.hw_pidVid))
					{
						return !ArrayTools.Contains<PidVid>(Consts.questionablePidVids, bridgedControllerHWInfo.hw_pidVid) || (this.productName == null || this.productName.Length == 0) || this.ProductNameMatches(bridgedControllerHWInfo);
					}
					return this.ProductNameMatches(bridgedControllerHWInfo);
				}

				// Token: 0x1700066E RID: 1646
				// (get) Token: 0x06001EDD RID: 7901 RVA: 0x000263BD File Offset: 0x000245BD
				internal override int alternateElementCount
				{
					get
					{
						if (this.alternateElementCounts == null)
						{
							return 0;
						}
						return this.alternateElementCounts.Length;
					}
				}

				// Token: 0x06001EDE RID: 7902 RVA: 0x000263D1 File Offset: 0x000245D1
				internal override HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base GetAlternateElementCount(int index)
				{
					if (this.alternateElementCounts == null || index < 0 || index >= this.alternateElementCounts.Length)
					{
						return null;
					}
					return this.alternateElementCounts[index];
				}

				// Token: 0x06001EDF RID: 7903 RVA: 0x000263F4 File Offset: 0x000245F4
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched) && (alternateMatched || this.hatCount < 0 || bridgedControllerHWInfo.hardwareHatCount == this.hatCount);
				}

				// Token: 0x06001EE0 RID: 7904 RVA: 0x0008EC10 File Offset: 0x0008CE10
				private bool ProductNameMatches(BridgedControllerHWInfo controller)
				{
					if (controller.hw_isBluetoothDevice && !string.IsNullOrEmpty(controller.hw_bluetoothDeviceName))
					{
						return this.ProductNameMatches(controller.hw_productName) || this.ProductNameMatches(controller.hw_bluetoothDeviceName);
					}
					return this.ProductNameMatches(controller.hw_productName);
				}

				// Token: 0x06001EE1 RID: 7905 RVA: 0x0008EC60 File Offset: 0x0008CE60
				private bool ProductNameMatches(string name)
				{
					if (string.IsNullOrEmpty(name) || this.productName == null)
					{
						return false;
					}
					string text = name.Trim();
					for (int i = 0; i < this.productName.Length; i++)
					{
						if (this.productName[i] != null && !(this.productName[i] == string.Empty) && HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text, this.productName[i], this.productName_useRegex))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06001EE2 RID: 7906 RVA: 0x0008ECD0 File Offset: 0x0008CED0
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x06001EE3 RID: 7907 RVA: 0x0008ECEC File Offset: 0x0008CEEC
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.hatCount = this.hatCount;
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.productGUID = ArrayTools.ShallowCopy<string>(this.productGUID);
					matchingCriteria.productId = ArrayTools.ShallowCopy<int>(this.productId);
					matchingCriteria.deviceType = this.deviceType;
				}

				// Token: 0x04001356 RID: 4950
				public int hatCount;

				// Token: 0x04001357 RID: 4951
				public HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria.ElementCount[] alternateElementCounts;

				// Token: 0x04001358 RID: 4952
				public bool productName_useRegex;

				// Token: 0x04001359 RID: 4953
				public string[] productName;

				// Token: 0x0400135A RID: 4954
				public string[] productGUID;

				// Token: 0x0400135B RID: 4955
				public int[] productId;

				// Token: 0x0400135C RID: 4956
				public HardwareJoystickMap.Platform_RawOrDirectInput.DeviceType deviceType;

				// Token: 0x020002CB RID: 715
				[Serializable]
				public sealed class ElementCount : HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base
				{
					// Token: 0x06001EE6 RID: 7910 RVA: 0x0008ED64 File Offset: 0x0008CF64
					public override object DeepClone()
					{
						HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria.ElementCount elementCount = new HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria.ElementCount();
						this.HRBflrmCUubHhjlzZqVqAEsvoTOB(elementCount);
						return elementCount;
					}

					// Token: 0x06001EE7 RID: 7911 RVA: 0x0008ED80 File Offset: 0x0008CF80
					internal override void HRBflrmCUubHhjlzZqVqAEsvoTOB(HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base A_1)
					{
						base.HRBflrmCUubHhjlzZqVqAEsvoTOB(A_1);
						HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria.ElementCount elementCount = A_1 as HardwareJoystickMap.Platform_RawOrDirectInput.MatchingCriteria.ElementCount;
						if (elementCount == null)
						{
							return;
						}
						elementCount.hatCount = this.hatCount;
					}

					// Token: 0x06001EE8 RID: 7912 RVA: 0x00026431 File Offset: 0x00024631
					internal override bool kDrsWkMmAXAdaUqGRIoDPUeKTcGO(BridgedControllerHWInfo A_1)
					{
						return base.kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1) && (this.hatCount < 0 || this.hatCount == A_1.hardwareHatCount);
					}

					// Token: 0x0400135D RID: 4957
					public int hatCount;
				}
			}

			// Token: 0x020002CC RID: 716
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Elements_Platform_Base : HardwareJoystickMap.Elements_Base
			{
				// Token: 0x06001EE9 RID: 7913
				internal abstract HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base GetAxis(int axisIndex);

				// Token: 0x1700066F RID: 1647
				// (get) Token: 0x06001EEA RID: 7914
				internal abstract IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base> Axes { get; }

				// Token: 0x17000670 RID: 1648
				// (get) Token: 0x06001EEB RID: 7915
				internal abstract IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base> Buttons { get; }
			}

			// Token: 0x020002CD RID: 717
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public class CustomCalculationSourceData : IDeepCloneable
			{
				// Token: 0x06001EED RID: 7917 RVA: 0x0008EDAC File Offset: 0x0008CFAC
				public object DeepClone()
				{
					return new HardwareJoystickMap.Platform_RawOrDirectInput.CustomCalculationSourceData
					{
						sourceType = this.sourceType,
						sourceAxis = this.sourceAxis,
						sourceButton = this.sourceButton,
						sourceOtherAxis = this.sourceOtherAxis,
						sourceAxisRange = this.sourceAxisRange,
						axisDeadZone = this.axisDeadZone,
						invert = this.invert,
						axisCalibrationType = this.axisCalibrationType,
						axisZero = this.axisZero,
						axisMin = this.axisMin,
						axisMax = this.axisMax
					};
				}

				// Token: 0x0400135E RID: 4958
				public int sourceType;

				// Token: 0x0400135F RID: 4959
				public int sourceAxis;

				// Token: 0x04001360 RID: 4960
				public int sourceButton;

				// Token: 0x04001361 RID: 4961
				public int sourceOtherAxis;

				// Token: 0x04001362 RID: 4962
				public AxisRange sourceAxisRange;

				// Token: 0x04001363 RID: 4963
				public float axisDeadZone;

				// Token: 0x04001364 RID: 4964
				public bool invert;

				// Token: 0x04001365 RID: 4965
				public AxisCalibrationType axisCalibrationType;

				// Token: 0x04001366 RID: 4966
				public float axisZero;

				// Token: 0x04001367 RID: 4967
				public float axisMin;

				// Token: 0x04001368 RID: 4968
				public float axisMax;
			}

			// Token: 0x020002CE RID: 718
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Element : IDeepCloneable
			{
				// Token: 0x06001EEF RID: 7919
				public abstract object DeepClone();

				// Token: 0x06001EF0 RID: 7920 RVA: 0x0002645F File Offset: 0x0002465F
				protected void ImportVars(HardwareJoystickMap.Platform_RawOrDirectInput.Element source)
				{
					this.customCalculation = source.customCalculation;
					this.customCalculationSourceData = ArrayTools.DeepClone<HardwareJoystickMap.Platform_RawOrDirectInput.CustomCalculationSourceData>(source.customCalculationSourceData);
				}

				// Token: 0x04001369 RID: 4969
				public CustomCalculation customCalculation;

				// Token: 0x0400136A RID: 4970
				public HardwareJoystickMap.Platform_RawOrDirectInput.CustomCalculationSourceData[] customCalculationSourceData;
			}

			// Token: 0x020002CF RID: 719
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Button_Base : HardwareJoystickMap.Platform_RawOrDirectInput.Element
			{
				// Token: 0x06001EF2 RID: 7922 RVA: 0x0002647E File Offset: 0x0002467E
				public Button_Base()
				{
					this.sourceType = HardwareElementSourceTypeWithHat.Button;
				}

				// Token: 0x06001EF3 RID: 7923 RVA: 0x0008EE44 File Offset: 0x0008D044
				protected void ImportVars(HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base source)
				{
					base.ImportVars(source);
					this.elementIdentifier = source.elementIdentifier;
					this.sourceType = source.sourceType;
					this.sourceButton = source.sourceButton;
					this.sourceAxis = source.sourceAxis;
					this.sourceAxisPole = source.sourceAxisPole;
					this.axisDeadZone = source.axisDeadZone;
					this.sourceHat = source.sourceHat;
					this.sourceHatType = source.sourceHatType;
					this.sourceHatDirection = source.sourceHatDirection;
					this.requireMultipleButtons = source.requireMultipleButtons;
					this.requiredButtons = ArrayTools.ShallowCopy<int>(source.requiredButtons);
					this.ignoreIfButtonsActive = source.ignoreIfButtonsActive;
					this.ignoreIfButtonsActiveButtons = ArrayTools.ShallowCopy<int>(source.ignoreIfButtonsActiveButtons);
					this.buttonInfo = MiscTools.DeepClone<HardwareButtonInfo>(source.buttonInfo);
				}

				// Token: 0x0400136B RID: 4971
				public int elementIdentifier;

				// Token: 0x0400136C RID: 4972
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x0400136D RID: 4973
				public int sourceButton;

				// Token: 0x0400136E RID: 4974
				public int sourceAxis;

				// Token: 0x0400136F RID: 4975
				public Pole sourceAxisPole;

				// Token: 0x04001370 RID: 4976
				public float axisDeadZone;

				// Token: 0x04001371 RID: 4977
				public int sourceHat;

				// Token: 0x04001372 RID: 4978
				public HatType sourceHatType;

				// Token: 0x04001373 RID: 4979
				public HatDirection sourceHatDirection;

				// Token: 0x04001374 RID: 4980
				public bool requireMultipleButtons;

				// Token: 0x04001375 RID: 4981
				public int[] requiredButtons;

				// Token: 0x04001376 RID: 4982
				public bool ignoreIfButtonsActive;

				// Token: 0x04001377 RID: 4983
				public int[] ignoreIfButtonsActiveButtons;

				// Token: 0x04001378 RID: 4984
				public HardwareButtonInfo buttonInfo;
			}

			// Token: 0x020002D0 RID: 720
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Axis_Base : HardwareJoystickMap.Platform_RawOrDirectInput.Element
			{
				// Token: 0x06001EF4 RID: 7924 RVA: 0x0002648D File Offset: 0x0002468D
				public Axis_Base()
				{
					this.sourceType = HardwareElementSourceTypeWithHat.Axis;
				}

				// Token: 0x06001EF5 RID: 7925 RVA: 0x0008EF10 File Offset: 0x0008D110
				protected void ImportVars(HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base source)
				{
					base.ImportVars(source);
					this.elementIdentifier = source.elementIdentifier;
					this.sourceType = source.sourceType;
					this.sourceAxis = source.sourceAxis;
					this.sourceAxisRange = source.sourceAxisRange;
					this.invert = source.invert;
					this.axisDeadZone = source.axisDeadZone;
					this.calibrateAxis = source.calibrateAxis;
					this.axisZero = source.axisZero;
					this.axisMin = source.axisMin;
					this.axisMax = source.axisMax;
					this.axisInfo = MiscTools.DeepClone<HardwareAxisInfo>(source.axisInfo);
					this.sourceButton = source.sourceButton;
					this.buttonAxisContribution = source.buttonAxisContribution;
					this.sourceHat = source.sourceHat;
					this.sourceHatDirection = source.sourceHatDirection;
					this.sourceHatRange = source.sourceHatRange;
					this.alternateCalibrations = MiscTools.DeepClone<HardwareJoystickMap.AxisCalibrationInfoEntry>(source.alternateCalibrations);
				}

				// Token: 0x04001379 RID: 4985
				public int elementIdentifier;

				// Token: 0x0400137A RID: 4986
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x0400137B RID: 4987
				public int sourceAxis;

				// Token: 0x0400137C RID: 4988
				public AxisRange sourceAxisRange;

				// Token: 0x0400137D RID: 4989
				public bool invert;

				// Token: 0x0400137E RID: 4990
				public float axisDeadZone;

				// Token: 0x0400137F RID: 4991
				public bool calibrateAxis;

				// Token: 0x04001380 RID: 4992
				public float axisZero;

				// Token: 0x04001381 RID: 4993
				public float axisMin;

				// Token: 0x04001382 RID: 4994
				public float axisMax;

				// Token: 0x04001383 RID: 4995
				public HardwareAxisInfo axisInfo;

				// Token: 0x04001384 RID: 4996
				public HardwareJoystickMap.AxisCalibrationInfoEntry[] alternateCalibrations;

				// Token: 0x04001385 RID: 4997
				public int sourceButton;

				// Token: 0x04001386 RID: 4998
				public Pole buttonAxisContribution;

				// Token: 0x04001387 RID: 4999
				public int sourceHat;

				// Token: 0x04001388 RID: 5000
				public AxisDirection sourceHatDirection;

				// Token: 0x04001389 RID: 5001
				public AxisRange sourceHatRange;
			}

			// Token: 0x020002D1 RID: 721
			public enum DeviceType
			{
				// Token: 0x0400138B RID: 5003
				Any,
				// Token: 0x0400138C RID: 5004
				Device = 17,
				// Token: 0x0400138D RID: 5005
				Mouse,
				// Token: 0x0400138E RID: 5006
				Keyboard,
				// Token: 0x0400138F RID: 5007
				Joystick,
				// Token: 0x04001390 RID: 5008
				Gamepad,
				// Token: 0x04001391 RID: 5009
				Driving,
				// Token: 0x04001392 RID: 5010
				Flight,
				// Token: 0x04001393 RID: 5011
				FirstPerson,
				// Token: 0x04001394 RID: 5012
				ControlDevice,
				// Token: 0x04001395 RID: 5013
				ScreenPointer,
				// Token: 0x04001396 RID: 5014
				Remote,
				// Token: 0x04001397 RID: 5015
				Supplemental
			}
		}

		// Token: 0x020002D2 RID: 722
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_DirectInput_Base : HardwareJoystickMap.Platform_RawOrDirectInput
		{
			// Token: 0x17000671 RID: 1649
			// (get) Token: 0x06001EF6 RID: 7926 RVA: 0x0001301E File Offset: 0x0001121E
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.WindowsDirectInput;
				}
			}

			// Token: 0x17000672 RID: 1650
			// (get) Token: 0x06001EF7 RID: 7927 RVA: 0x0002649C File Offset: 0x0002469C
			internal HardwareJoystickMap.Platform_DirectInput_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x17000673 RID: 1651
			// (get) Token: 0x06001EF8 RID: 7928 RVA: 0x000264B3 File Offset: 0x000246B3
			internal HardwareJoystickMap.Platform_DirectInput_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x17000674 RID: 1652
			// (get) Token: 0x06001EF9 RID: 7929 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x17000675 RID: 1653
			// (get) Token: 0x06001EFA RID: 7930 RVA: 0x000264CA File Offset: 0x000246CA
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x17000676 RID: 1654
			// (get) Token: 0x06001EFB RID: 7931 RVA: 0x000264E1 File Offset: 0x000246E1
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x06001EFC RID: 7932 RVA: 0x000264F8 File Offset: 0x000246F8
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x06001EFD RID: 7933 RVA: 0x0008EFFC File Offset: 0x0008D1FC
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				int num = identifiers.Length;
				if (num < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				int num2 = array.Length;
				for (int i = 0; i < num2; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num3 = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num3 < 0 || num3 >= num)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num3].name;
					}
				}
				return array;
			}

			// Token: 0x06001EFE RID: 7934 RVA: 0x0008F090 File Offset: 0x0008D290
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				int num = identifiers.Length;
				if (num < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < buttonCount; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num2 = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num2 < 0 || num2 >= num)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num2].name;
					}
				}
				return array;
			}

			// Token: 0x06001EFF RID: 7935 RVA: 0x0008F118 File Offset: 0x0008D318
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_DirectInput_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_DirectInput_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06001F00 RID: 7936 RVA: 0x0008F1B8 File Offset: 0x0008D3B8
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base button_Base in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_DirectInput_Base.Button button = (HardwareJoystickMap.Platform_DirectInput_Base.Button)button_Base;
					buttons[num] = button.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base axis_Base in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_DirectInput_Base.Axis axis = (HardwareJoystickMap.Platform_DirectInput_Base.Axis)axis_Base;
					axes[num] = axis.elementIdentifier;
					num++;
				}
			}

			// Token: 0x06001F01 RID: 7937 RVA: 0x0008F27C File Offset: 0x0008D47C
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_DirectInput_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x06001F02 RID: 7938 RVA: 0x0008F394 File Offset: 0x0008D594
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x06001F03 RID: 7939 RVA: 0x0008F45C File Offset: 0x0008D65C
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x06001F04 RID: 7940 RVA: 0x0002651F File Offset: 0x0002471F
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06001F05 RID: 7941 RVA: 0x00026537 File Offset: 0x00024737
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06001F06 RID: 7942 RVA: 0x00026553 File Offset: 0x00024753
			internal override IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num = this.elements.axes.Length;
				int num2;
				for (int i = 0; i < num; i = num2 + 1)
				{
					yield return this.elements.axes[i];
					num2 = i;
				}
				yield break;
			}

			// Token: 0x06001F07 RID: 7943 RVA: 0x00026563 File Offset: 0x00024763
			internal override IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num = this.elements.buttons.Length;
				int num2;
				for (int i = 0; i < num; i = num2 + 1)
				{
					yield return this.elements.buttons[i];
					num2 = i;
				}
				yield break;
			}

			// Token: 0x17000677 RID: 1655
			// (get) Token: 0x06001F08 RID: 7944 RVA: 0x00026573 File Offset: 0x00024773
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x06001F09 RID: 7945 RVA: 0x0008F4B0 File Offset: 0x0008D6B0
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_DirectInput_Base platform_DirectInput_Base = new HardwareJoystickMap.Platform_DirectInput_Base();
				this.CopyVars(platform_DirectInput_Base);
				return platform_DirectInput_Base;
			}

			// Token: 0x06001F0A RID: 7946 RVA: 0x0008F4CC File Offset: 0x0008D6CC
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_DirectInput_Base platform_DirectInput_Base = destination as HardwareJoystickMap.Platform_DirectInput_Base;
				if (platform_DirectInput_Base == null)
				{
					return;
				}
				platform_DirectInput_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_DirectInput_Base.Elements>(this.elements);
			}

			// Token: 0x04001398 RID: 5016
			public HardwareJoystickMap.Platform_DirectInput_Base.Elements elements;

			// Token: 0x020002D3 RID: 723
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Elements : HardwareJoystickMap.Platform_RawOrDirectInput.Elements_Platform_Base
			{
				// Token: 0x17000678 RID: 1656
				// (get) Token: 0x06001F0C RID: 7948 RVA: 0x00026583 File Offset: 0x00024783
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x17000679 RID: 1657
				// (get) Token: 0x06001F0D RID: 7949 RVA: 0x00026597 File Offset: 0x00024797
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x06001F0E RID: 7950 RVA: 0x000265AB File Offset: 0x000247AB
				internal override HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base GetAxis(int axisIndex)
				{
					if (this.axes == null || axisIndex < 0 || axisIndex >= this.axes.Length)
					{
						return null;
					}
					return this.axes[axisIndex];
				}

				// Token: 0x1700067A RID: 1658
				// (get) Token: 0x06001F0F RID: 7951 RVA: 0x000265CE File Offset: 0x000247CE
				internal override IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base> Axes
				{
					get
					{
						if (this.axes == null)
						{
							yield break;
						}
						int num;
						for (int i = 0; i < this.axes.Length; i = num + 1)
						{
							yield return this.axes[i];
							num = i;
						}
						yield break;
					}
				}

				// Token: 0x1700067B RID: 1659
				// (get) Token: 0x06001F10 RID: 7952 RVA: 0x000265DE File Offset: 0x000247DE
				internal override IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base> Buttons
				{
					get
					{
						if (this.buttons == null)
						{
							yield break;
						}
						int num;
						for (int i = 0; i < this.buttons.Length; i = num + 1)
						{
							yield return this.buttons[i];
							num = i;
						}
						yield break;
					}
				}

				// Token: 0x06001F11 RID: 7953 RVA: 0x0008F4FC File Offset: 0x0008D6FC
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x06001F12 RID: 7954 RVA: 0x0008F560 File Offset: 0x0008D760
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					int i = 0;
					while (i < this.axisCount)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							switch (this.axes[i].sourceType)
							{
							case HardwareElementSourceTypeWithHat.Button:
								axisRange = AxisRange.Positive;
								return true;
							case HardwareElementSourceTypeWithHat.Axis:
								axisRange = this.axes[i].sourceAxisRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							case HardwareElementSourceTypeWithHat.Hat:
								axisRange = this.axes[i].sourceHatRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							default:
								throw new NotImplementedException();
							}
						}
						else
						{
							i++;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x06001F13 RID: 7955 RVA: 0x0008F61C File Offset: 0x0008D81C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_DirectInput_Base.Elements elements = new HardwareJoystickMap.Platform_DirectInput_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x06001F14 RID: 7956 RVA: 0x0008F638 File Offset: 0x0008D838
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_DirectInput_Base.Elements elements = destination as HardwareJoystickMap.Platform_DirectInput_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_DirectInput_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_DirectInput_Base.Button>(this.buttons);
				}

				// Token: 0x04001399 RID: 5017
				public HardwareJoystickMap.Platform_DirectInput_Base.Axis[] axes;

				// Token: 0x0400139A RID: 5018
				public HardwareJoystickMap.Platform_DirectInput_Base.Button[] buttons;
			}

			// Token: 0x020002D6 RID: 726
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Button : HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base
			{
				// Token: 0x06001F27 RID: 7975 RVA: 0x0002665C File Offset: 0x0002485C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_DirectInput_Base.Button button = new HardwareJoystickMap.Platform_DirectInput_Base.Button();
					button.ImportVars(this);
					return button;
				}

				// Token: 0x06001F28 RID: 7976 RVA: 0x0002666A File Offset: 0x0002486A
				private void ImportVars(HardwareJoystickMap.Platform_DirectInput_Base.Button source)
				{
					base.ImportVars(source);
				}
			}

			// Token: 0x020002D7 RID: 727
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Axis : HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base
			{
				// Token: 0x06001F2A RID: 7978 RVA: 0x0002667B File Offset: 0x0002487B
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_DirectInput_Base.Axis axis = new HardwareJoystickMap.Platform_DirectInput_Base.Axis();
					axis.ImportVars(this);
					return axis;
				}

				// Token: 0x06001F2B RID: 7979 RVA: 0x00026689 File Offset: 0x00024889
				private void ImportVars(HardwareJoystickMap.Platform_DirectInput_Base.Axis source)
				{
					base.ImportVars(source);
				}
			}
		}

		// Token: 0x020002DA RID: 730
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_DirectInput : HardwareJoystickMap.Platform_DirectInput_Base
		{
			// Token: 0x17000684 RID: 1668
			// (get) Token: 0x06001F3C RID: 7996 RVA: 0x000266F0 File Offset: 0x000248F0
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x06001F3D RID: 7997 RVA: 0x0008F9F4 File Offset: 0x0008DBF4
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06001F3E RID: 7998 RVA: 0x0008FA50 File Offset: 0x0008DC50
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_DirectInput platform_DirectInput = new HardwareJoystickMap.Platform_DirectInput();
				this.CopyVars(platform_DirectInput);
				return platform_DirectInput;
			}

			// Token: 0x06001F3F RID: 7999 RVA: 0x0008FA6C File Offset: 0x0008DC6C
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_DirectInput platform_DirectInput = destination as HardwareJoystickMap.Platform_DirectInput;
				if (platform_DirectInput == null)
				{
					return;
				}
				platform_DirectInput.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_DirectInput_Base>(this.variants);
			}

			// Token: 0x040013B1 RID: 5041
			public HardwareJoystickMap.Platform_DirectInput_Base[] variants;
		}

		// Token: 0x020002DB RID: 731
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_RawInput_Base : HardwareJoystickMap.Platform_RawOrDirectInput
		{
			// Token: 0x17000685 RID: 1669
			// (get) Token: 0x06001F41 RID: 8001 RVA: 0x0001424C File Offset: 0x0001244C
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.WindowsRawInput;
				}
			}

			// Token: 0x17000686 RID: 1670
			// (get) Token: 0x06001F42 RID: 8002 RVA: 0x00026700 File Offset: 0x00024900
			internal HardwareJoystickMap.Platform_RawInput_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x17000687 RID: 1671
			// (get) Token: 0x06001F43 RID: 8003 RVA: 0x00026717 File Offset: 0x00024917
			internal HardwareJoystickMap.Platform_RawInput_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x17000688 RID: 1672
			// (get) Token: 0x06001F44 RID: 8004 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x17000689 RID: 1673
			// (get) Token: 0x06001F45 RID: 8005 RVA: 0x0002672E File Offset: 0x0002492E
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x1700068A RID: 1674
			// (get) Token: 0x06001F46 RID: 8006 RVA: 0x00026745 File Offset: 0x00024945
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x06001F47 RID: 8007 RVA: 0x000264F8 File Offset: 0x000246F8
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x06001F48 RID: 8008 RVA: 0x0008FA9C File Offset: 0x0008DC9C
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				int num = identifiers.Length;
				if (num < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				int num2 = array.Length;
				for (int i = 0; i < num2; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num3 = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num3 < 0 || num3 >= num)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num3].name;
					}
				}
				return array;
			}

			// Token: 0x06001F49 RID: 8009 RVA: 0x0008FB30 File Offset: 0x0008DD30
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				int num = identifiers.Length;
				if (num < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < buttonCount; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num2 = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num2 < 0 || num2 >= num)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num2].name;
					}
				}
				return array;
			}

			// Token: 0x06001F4A RID: 8010 RVA: 0x0008FBB8 File Offset: 0x0008DDB8
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_RawInput_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_RawInput_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06001F4B RID: 8011 RVA: 0x0008FC58 File Offset: 0x0008DE58
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base button_Base in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_RawInput_Base.Button button = (HardwareJoystickMap.Platform_RawInput_Base.Button)button_Base;
					buttons[num] = button.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base axis_Base in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_RawInput_Base.Axis axis = (HardwareJoystickMap.Platform_RawInput_Base.Axis)axis_Base;
					axes[num] = axis.elementIdentifier;
					num++;
				}
			}

			// Token: 0x06001F4C RID: 8012 RVA: 0x0008FD1C File Offset: 0x0008DF1C
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_RawInput_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x06001F4D RID: 8013 RVA: 0x0008FE34 File Offset: 0x0008E034
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x06001F4E RID: 8014 RVA: 0x0008FEFC File Offset: 0x0008E0FC
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x06001F4F RID: 8015 RVA: 0x0002675C File Offset: 0x0002495C
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06001F50 RID: 8016 RVA: 0x00026774 File Offset: 0x00024974
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06001F51 RID: 8017 RVA: 0x00026790 File Offset: 0x00024990
			internal override IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num = this.elements.axes.Length;
				int num2;
				for (int i = 0; i < num; i = num2 + 1)
				{
					yield return this.elements.axes[i];
					num2 = i;
				}
				yield break;
			}

			// Token: 0x06001F52 RID: 8018 RVA: 0x000267A0 File Offset: 0x000249A0
			internal override IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num = this.elements.buttons.Length;
				int num2;
				for (int i = 0; i < num; i = num2 + 1)
				{
					yield return this.elements.buttons[i];
					num2 = i;
				}
				yield break;
			}

			// Token: 0x1700068B RID: 1675
			// (get) Token: 0x06001F53 RID: 8019 RVA: 0x000267B0 File Offset: 0x000249B0
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x06001F54 RID: 8020 RVA: 0x0008FF50 File Offset: 0x0008E150
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_RawInput_Base platform_RawInput_Base = new HardwareJoystickMap.Platform_RawInput_Base();
				this.CopyVars(platform_RawInput_Base);
				return platform_RawInput_Base;
			}

			// Token: 0x06001F55 RID: 8021 RVA: 0x0008FF6C File Offset: 0x0008E16C
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_RawInput_Base platform_RawInput_Base = destination as HardwareJoystickMap.Platform_RawInput_Base;
				if (platform_RawInput_Base == null)
				{
					return;
				}
				platform_RawInput_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_RawInput_Base.Elements>(this.elements);
			}

			// Token: 0x040013B2 RID: 5042
			public HardwareJoystickMap.Platform_RawInput_Base.Elements elements;

			// Token: 0x020002DC RID: 732
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Elements : HardwareJoystickMap.Platform_RawOrDirectInput.Elements_Platform_Base
			{
				// Token: 0x1700068C RID: 1676
				// (get) Token: 0x06001F57 RID: 8023 RVA: 0x000267B8 File Offset: 0x000249B8
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x1700068D RID: 1677
				// (get) Token: 0x06001F58 RID: 8024 RVA: 0x000267CC File Offset: 0x000249CC
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x06001F59 RID: 8025 RVA: 0x000267E0 File Offset: 0x000249E0
				internal override HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base GetAxis(int axisIndex)
				{
					if (this.axes == null || axisIndex < 0 || axisIndex >= this.axes.Length)
					{
						return null;
					}
					return this.axes[axisIndex];
				}

				// Token: 0x1700068E RID: 1678
				// (get) Token: 0x06001F5A RID: 8026 RVA: 0x00026803 File Offset: 0x00024A03
				internal override IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base> Axes
				{
					get
					{
						if (this.axes == null)
						{
							yield break;
						}
						int num;
						for (int i = 0; i < this.axes.Length; i = num + 1)
						{
							yield return this.axes[i];
							num = i;
						}
						yield break;
					}
				}

				// Token: 0x1700068F RID: 1679
				// (get) Token: 0x06001F5B RID: 8027 RVA: 0x00026813 File Offset: 0x00024A13
				internal override IEnumerable<HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base> Buttons
				{
					get
					{
						if (this.buttons == null)
						{
							yield break;
						}
						int num;
						for (int i = 0; i < this.buttons.Length; i = num + 1)
						{
							yield return this.buttons[i];
							num = i;
						}
						yield break;
					}
				}

				// Token: 0x06001F5C RID: 8028 RVA: 0x0008FF9C File Offset: 0x0008E19C
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x06001F5D RID: 8029 RVA: 0x00090000 File Offset: 0x0008E200
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							HardwareElementSourceTypeWithHat sourceType = this.axes[i].sourceType;
							switch (sourceType)
							{
							case HardwareElementSourceTypeWithHat.Button:
								axisRange = AxisRange.Positive;
								return true;
							case HardwareElementSourceTypeWithHat.Axis:
								break;
							case HardwareElementSourceTypeWithHat.Hat:
								axisRange = this.axes[i].sourceHatRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							default:
								if (sourceType != HardwareElementSourceTypeWithHat.Custom)
								{
									throw new NotImplementedException();
								}
								break;
							}
							axisRange = this.axes[i].sourceAxisRange;
							if (this.axes[i].invert)
							{
								axisRange = InputTools.InvertAxisRange(axisRange);
							}
							return true;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x06001F5E RID: 8030 RVA: 0x000900C4 File Offset: 0x0008E2C4
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_RawInput_Base.Elements elements = new HardwareJoystickMap.Platform_RawInput_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x06001F5F RID: 8031 RVA: 0x000900E0 File Offset: 0x0008E2E0
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_RawInput_Base.Elements elements = destination as HardwareJoystickMap.Platform_RawInput_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_RawInput_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_RawInput_Base.Button>(this.buttons);
				}

				// Token: 0x040013B3 RID: 5043
				public HardwareJoystickMap.Platform_RawInput_Base.Axis[] axes;

				// Token: 0x040013B4 RID: 5044
				public HardwareJoystickMap.Platform_RawInput_Base.Button[] buttons;
			}

			// Token: 0x020002DF RID: 735
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Button : HardwareJoystickMap.Platform_RawOrDirectInput.Button_Base
			{
				// Token: 0x06001F72 RID: 8050 RVA: 0x00026881 File Offset: 0x00024A81
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_RawInput_Base.Button button = new HardwareJoystickMap.Platform_RawInput_Base.Button();
					button.ImportVars(this);
					return button;
				}

				// Token: 0x06001F73 RID: 8051 RVA: 0x0002688F File Offset: 0x00024A8F
				private void ImportVars(HardwareJoystickMap.Platform_RawInput_Base.Button source)
				{
					base.ImportVars(source);
					this.sourceOtherAxis = source.sourceOtherAxis;
				}

				// Token: 0x040013BF RID: 5055
				public int sourceOtherAxis;
			}

			// Token: 0x020002E0 RID: 736
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Axis : HardwareJoystickMap.Platform_RawOrDirectInput.Axis_Base
			{
				// Token: 0x06001F75 RID: 8053 RVA: 0x000268A4 File Offset: 0x00024AA4
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_RawInput_Base.Axis axis = new HardwareJoystickMap.Platform_RawInput_Base.Axis();
					axis.ImportVars(this);
					return axis;
				}

				// Token: 0x06001F76 RID: 8054 RVA: 0x000268B2 File Offset: 0x00024AB2
				private void ImportVars(HardwareJoystickMap.Platform_RawInput_Base.Axis source)
				{
					base.ImportVars(source);
					this.sourceOtherAxis = source.sourceOtherAxis;
				}

				// Token: 0x040013C0 RID: 5056
				public int sourceOtherAxis;
			}
		}

		// Token: 0x020002E3 RID: 739
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_RawInput : HardwareJoystickMap.Platform_RawInput_Base
		{
			// Token: 0x17000698 RID: 1688
			// (get) Token: 0x06001F87 RID: 8071 RVA: 0x00026925 File Offset: 0x00024B25
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x06001F88 RID: 8072 RVA: 0x0009049C File Offset: 0x0008E69C
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06001F89 RID: 8073 RVA: 0x000904F8 File Offset: 0x0008E6F8
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_RawInput platform_RawInput = new HardwareJoystickMap.Platform_RawInput();
				this.CopyVars(platform_RawInput);
				return platform_RawInput;
			}

			// Token: 0x06001F8A RID: 8074 RVA: 0x00090514 File Offset: 0x0008E714
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_RawInput platform_RawInput = destination as HardwareJoystickMap.Platform_RawInput;
				if (platform_RawInput == null)
				{
					return;
				}
				platform_RawInput.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_RawInput_Base>(this.variants);
			}

			// Token: 0x040013CD RID: 5069
			public HardwareJoystickMap.Platform_RawInput_Base[] variants;
		}

		// Token: 0x020002E4 RID: 740
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_XInput_Base : HardwareJoystickMap.Platform
		{
			// Token: 0x17000699 RID: 1689
			// (get) Token: 0x06001F8C RID: 8076 RVA: 0x00026935 File Offset: 0x00024B35
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x1700069A RID: 1690
			// (get) Token: 0x06001F8D RID: 8077 RVA: 0x0002694C File Offset: 0x00024B4C
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x1700069B RID: 1691
			// (get) Token: 0x06001F8E RID: 8078 RVA: 0x00026963 File Offset: 0x00024B63
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.WindowsXInput;
				}
			}

			// Token: 0x1700069C RID: 1692
			// (get) Token: 0x06001F8F RID: 8079 RVA: 0x00026966 File Offset: 0x00024B66
			internal HardwareJoystickMap.Platform_XInput_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x1700069D RID: 1693
			// (get) Token: 0x06001F90 RID: 8080 RVA: 0x0002697D File Offset: 0x00024B7D
			internal HardwareJoystickMap.Platform_XInput_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x1700069E RID: 1694
			// (get) Token: 0x06001F91 RID: 8081 RVA: 0x00026994 File Offset: 0x00024B94
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedAxisCount != 0 || this.assignedButtonCount != 0);
				}
			}

			// Token: 0x1700069F RID: 1695
			// (get) Token: 0x06001F92 RID: 8082 RVA: 0x000269C2 File Offset: 0x00024BC2
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x170006A0 RID: 1696
			// (get) Token: 0x06001F93 RID: 8083 RVA: 0x000269D9 File Offset: 0x00024BD9
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x170006A1 RID: 1697
			// (get) Token: 0x06001F94 RID: 8084 RVA: 0x000269FA File Offset: 0x00024BFA
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x170006A2 RID: 1698
			// (get) Token: 0x06001F95 RID: 8085 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06001F96 RID: 8086 RVA: 0x00026A02 File Offset: 0x00024C02
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x06001F97 RID: 8087 RVA: 0x00026A29 File Offset: 0x00024C29
			internal IEnumerable<HardwareJoystickMap.Platform_XInput_Base.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x06001F98 RID: 8088 RVA: 0x00026A39 File Offset: 0x00024C39
			internal IEnumerable<HardwareJoystickMap.Platform_XInput_Base.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x06001F99 RID: 8089 RVA: 0x00090544 File Offset: 0x0008E744
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					if (elementIdentifier < 0 || elementIdentifier >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[elementIdentifier].name;
					}
				}
				return array;
			}

			// Token: 0x06001F9A RID: 8090 RVA: 0x000905C8 File Offset: 0x0008E7C8
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x06001F9B RID: 8091 RVA: 0x00090650 File Offset: 0x0008E850
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_XInput_Base.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_XInput_Base.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06001F9C RID: 8092 RVA: 0x000906E4 File Offset: 0x0008E8E4
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_XInput_Base.Button button in this.IterateButtons())
				{
					buttons[num] = button.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_XInput_Base.Axis axis in this.IterateAxes())
				{
					axes[num] = axis.elementIdentifier;
					num++;
				}
			}

			// Token: 0x06001F9D RID: 8093 RVA: 0x0009079C File Offset: 0x0008E99C
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_XInput_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == HardwareElementSourceType.Axis || axes_orig[i].sourceType == HardwareElementSourceType.Custom)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != HardwareElementSourceType.Button)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x06001F9E RID: 8094 RVA: 0x000908A8 File Offset: 0x0008EAA8
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == HardwareElementSourceType.Axis || this.Axes_orig[i].sourceType == HardwareElementSourceType.Custom)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != HardwareElementSourceType.Button)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x06001F9F RID: 8095 RVA: 0x0009095C File Offset: 0x0008EB5C
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x06001FA0 RID: 8096 RVA: 0x00026A49 File Offset: 0x00024C49
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06001FA1 RID: 8097 RVA: 0x00026A61 File Offset: 0x00024C61
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06001FA2 RID: 8098 RVA: 0x000909B0 File Offset: 0x0008EBB0
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_XInput_Base platform_XInput_Base = new HardwareJoystickMap.Platform_XInput_Base();
				this.CopyVars(platform_XInput_Base);
				return platform_XInput_Base;
			}

			// Token: 0x06001FA3 RID: 8099 RVA: 0x000909CC File Offset: 0x0008EBCC
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				HardwareJoystickMap.Platform_XInput_Base platform_XInput_Base = destination as HardwareJoystickMap.Platform_XInput_Base;
				if (platform_XInput_Base == null)
				{
					return;
				}
				platform_XInput_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_XInput_Base.MatchingCriteria>(this.matchingCriteria);
				platform_XInput_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_XInput_Base.Elements>(this.elements);
			}

			// Token: 0x040013CE RID: 5070
			public HardwareJoystickMap.Platform_XInput_Base.MatchingCriteria matchingCriteria;

			// Token: 0x040013CF RID: 5071
			public HardwareJoystickMap.Platform_XInput_Base.Elements elements;

			// Token: 0x020002E5 RID: 741
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class MatchingCriteria : HardwareJoystickMap.MatchingCriteria_Base
			{
				// Token: 0x170006A3 RID: 1699
				// (get) Token: 0x06001FA5 RID: 8101 RVA: 0x00026A7D File Offset: 0x00024C7D
				internal override bool hasData
				{
					get
					{
						return !this.disabled && this.subType.Length != 0;
					}
				}

				// Token: 0x170006A4 RID: 1700
				// (get) Token: 0x06001FA6 RID: 8102 RVA: 0x000263B0 File Offset: 0x000245B0
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed;
					}
				}

				// Token: 0x06001FA7 RID: 8103 RVA: 0x00090A08 File Offset: 0x0008EC08
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (this.disabled)
					{
						return false;
					}
					if (!this.isAllowed)
					{
						return false;
					}
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					for (int i = 0; i < this.subType.Length; i++)
					{
						if (this.subType[i] == bridgedControllerHWInfo.hw_xInputSubType)
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x170006A5 RID: 1701
				// (get) Token: 0x06001FA8 RID: 8104 RVA: 0x00012B63 File Offset: 0x00010D63
				internal override int alternateElementCount
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06001FA9 RID: 8105 RVA: 0x0001534B File Offset: 0x0001354B
				internal override HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base GetAlternateElementCount(int index)
				{
					return null;
				}

				// Token: 0x06001FAA RID: 8106 RVA: 0x00026A95 File Offset: 0x00024C95
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched);
				}

				// Token: 0x06001FAB RID: 8107 RVA: 0x00090A6C File Offset: 0x0008EC6C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_XInput_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_XInput_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x06001FAC RID: 8108 RVA: 0x00090A88 File Offset: 0x0008EC88
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_XInput_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_XInput_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.subType = ArrayTools.ShallowCopy<XInputDeviceSubType>(this.subType);
				}

				// Token: 0x040013D0 RID: 5072
				public XInputDeviceSubType[] subType;
			}

			// Token: 0x020002E6 RID: 742
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Elements : HardwareJoystickMap.Elements_Base
			{
				// Token: 0x170006A6 RID: 1702
				// (get) Token: 0x06001FAE RID: 8110 RVA: 0x00026A9F File Offset: 0x00024C9F
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x170006A7 RID: 1703
				// (get) Token: 0x06001FAF RID: 8111 RVA: 0x00026AB3 File Offset: 0x00024CB3
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x06001FB0 RID: 8112 RVA: 0x00090AB8 File Offset: 0x0008ECB8
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_XInput_Base.Elements elements = new HardwareJoystickMap.Platform_XInput_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x06001FB1 RID: 8113 RVA: 0x00090AD4 File Offset: 0x0008ECD4
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_XInput_Base.Elements elements = destination as HardwareJoystickMap.Platform_XInput_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_XInput_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_XInput_Base.Button>(this.buttons);
				}

				// Token: 0x06001FB2 RID: 8114 RVA: 0x00090B18 File Offset: 0x0008ED18
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x06001FB3 RID: 8115 RVA: 0x00090B7C File Offset: 0x0008ED7C
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					int i = 0;
					while (i < this.axisCount)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							HardwareElementSourceType sourceType = this.axes[i].sourceType;
							if (sourceType == HardwareElementSourceType.Button)
							{
								axisRange = AxisRange.Positive;
								return true;
							}
							if (sourceType == HardwareElementSourceType.Axis || sourceType == HardwareElementSourceType.Custom)
							{
								axisRange = this.axes[i].sourceAxisRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							}
							throw new NotImplementedException();
						}
						else
						{
							i++;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x040013D1 RID: 5073
				public HardwareJoystickMap.Platform_XInput_Base.Axis[] axes;

				// Token: 0x040013D2 RID: 5074
				public HardwareJoystickMap.Platform_XInput_Base.Button[] buttons;
			}

			// Token: 0x020002E7 RID: 743
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Element : IDeepCloneable
			{
				// Token: 0x06001FB5 RID: 8117
				public abstract object DeepClone();

				// Token: 0x06001FB6 RID: 8118 RVA: 0x00026AC7 File Offset: 0x00024CC7
				internal virtual void CopyVars(HardwareJoystickMap.Platform_XInput_Base.Element destination)
				{
					destination.elementIdentifier = this.elementIdentifier;
					destination.sourceType = this.sourceType;
					destination.sourceButton = this.sourceButton;
					destination.sourceAxis = this.sourceAxis;
					destination.axisDeadZone = this.axisDeadZone;
				}

				// Token: 0x040013D3 RID: 5075
				public int elementIdentifier;

				// Token: 0x040013D4 RID: 5076
				public HardwareElementSourceType sourceType;

				// Token: 0x040013D5 RID: 5077
				public XInputButton sourceButton;

				// Token: 0x040013D6 RID: 5078
				public XInputAxis sourceAxis;

				// Token: 0x040013D7 RID: 5079
				public float axisDeadZone;
			}

			// Token: 0x020002E8 RID: 744
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Button : HardwareJoystickMap.Platform_XInput_Base.Element
			{
				// Token: 0x06001FB8 RID: 8120 RVA: 0x00026B05 File Offset: 0x00024D05
				public Button()
				{
					this.sourceType = HardwareElementSourceType.Button;
				}

				// Token: 0x06001FB9 RID: 8121 RVA: 0x00090C04 File Offset: 0x0008EE04
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_XInput_Base.Button button = new HardwareJoystickMap.Platform_XInput_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x06001FBA RID: 8122 RVA: 0x00090C20 File Offset: 0x0008EE20
				internal override void CopyVars(HardwareJoystickMap.Platform_XInput_Base.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_XInput_Base.Button button = destination as HardwareJoystickMap.Platform_XInput_Base.Button;
					if (button == null)
					{
						return;
					}
					button.sourceAxisPole = this.sourceAxisPole;
					button.buttonInfo = MiscTools.DeepClone<HardwareButtonInfo>(this.buttonInfo);
				}

				// Token: 0x040013D8 RID: 5080
				public Pole sourceAxisPole;

				// Token: 0x040013D9 RID: 5081
				public HardwareButtonInfo buttonInfo;
			}

			// Token: 0x020002E9 RID: 745
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Axis : HardwareJoystickMap.Platform_XInput_Base.Element
			{
				// Token: 0x06001FBB RID: 8123 RVA: 0x00026B14 File Offset: 0x00024D14
				public Axis()
				{
					this.sourceType = HardwareElementSourceType.Axis;
				}

				// Token: 0x06001FBC RID: 8124 RVA: 0x00090C5C File Offset: 0x0008EE5C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_XInput_Base.Axis axis = new HardwareJoystickMap.Platform_XInput_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x06001FBD RID: 8125 RVA: 0x00090C78 File Offset: 0x0008EE78
				internal override void CopyVars(HardwareJoystickMap.Platform_XInput_Base.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_XInput_Base.Axis axis = destination as HardwareJoystickMap.Platform_XInput_Base.Axis;
					if (axis == null)
					{
						return;
					}
					axis.invert = this.invert;
					axis.buttonAxisContribution = this.buttonAxisContribution;
					axis.sourceAxisRange = this.sourceAxisRange;
					axis.calibrateAxis = this.calibrateAxis;
					axis.axisZero = this.axisZero;
					axis.axisMin = this.axisMin;
					axis.axisMax = this.axisMax;
					axis.axisInfo = MiscTools.DeepClone<HardwareAxisInfo>(this.axisInfo);
					axis.alternateCalibrations = MiscTools.DeepClone<HardwareJoystickMap.AxisCalibrationInfoEntry>(this.alternateCalibrations);
				}

				// Token: 0x040013DA RID: 5082
				public bool invert;

				// Token: 0x040013DB RID: 5083
				public Pole buttonAxisContribution;

				// Token: 0x040013DC RID: 5084
				public AxisRange sourceAxisRange;

				// Token: 0x040013DD RID: 5085
				public bool calibrateAxis;

				// Token: 0x040013DE RID: 5086
				public float axisZero;

				// Token: 0x040013DF RID: 5087
				public float axisMin;

				// Token: 0x040013E0 RID: 5088
				public float axisMax;

				// Token: 0x040013E1 RID: 5089
				public HardwareJoystickMap.AxisCalibrationInfoEntry[] alternateCalibrations;

				// Token: 0x040013E2 RID: 5090
				public HardwareAxisInfo axisInfo;
			}
		}

		// Token: 0x020002EC RID: 748
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_XInput : HardwareJoystickMap.Platform_XInput_Base
		{
			// Token: 0x170006AC RID: 1708
			// (get) Token: 0x06001FCE RID: 8142 RVA: 0x00026B81 File Offset: 0x00024D81
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x06001FCF RID: 8143 RVA: 0x00090ED8 File Offset: 0x0008F0D8
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06001FD0 RID: 8144 RVA: 0x00090F34 File Offset: 0x0008F134
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_XInput platform_XInput = new HardwareJoystickMap.Platform_XInput();
				this.CopyVars(platform_XInput);
				return platform_XInput;
			}

			// Token: 0x06001FD1 RID: 8145 RVA: 0x00090F50 File Offset: 0x0008F150
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_XInput platform_XInput = destination as HardwareJoystickMap.Platform_XInput;
				if (platform_XInput == null)
				{
					return;
				}
				platform_XInput.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_XInput_Base>(this.variants);
			}

			// Token: 0x040013ED RID: 5101
			public HardwareJoystickMap.Platform_XInput_Base[] variants;
		}

		// Token: 0x020002ED RID: 749
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_OSX_Base : HardwareJoystickMap.Platform
		{
			// Token: 0x170006AD RID: 1709
			// (get) Token: 0x06001FD3 RID: 8147 RVA: 0x00026B91 File Offset: 0x00024D91
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x170006AE RID: 1710
			// (get) Token: 0x06001FD4 RID: 8148 RVA: 0x00026BA8 File Offset: 0x00024DA8
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x170006AF RID: 1711
			// (get) Token: 0x06001FD5 RID: 8149 RVA: 0x0001430F File Offset: 0x0001250F
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.OSXNative;
				}
			}

			// Token: 0x170006B0 RID: 1712
			// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x00026BBF File Offset: 0x00024DBF
			internal HardwareJoystickMap.Platform_OSX_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x170006B1 RID: 1713
			// (get) Token: 0x06001FD7 RID: 8151 RVA: 0x00026BD6 File Offset: 0x00024DD6
			internal HardwareJoystickMap.Platform_OSX_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x170006B2 RID: 1714
			// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x00026BED File Offset: 0x00024DED
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedAxisCount != 0 || this.assignedButtonCount != 0);
				}
			}

			// Token: 0x170006B3 RID: 1715
			// (get) Token: 0x06001FD9 RID: 8153 RVA: 0x00026C1B File Offset: 0x00024E1B
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x170006B4 RID: 1716
			// (get) Token: 0x06001FDA RID: 8154 RVA: 0x00026C32 File Offset: 0x00024E32
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x170006B5 RID: 1717
			// (get) Token: 0x06001FDB RID: 8155 RVA: 0x00026C53 File Offset: 0x00024E53
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x170006B6 RID: 1718
			// (get) Token: 0x06001FDC RID: 8156 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06001FDD RID: 8157 RVA: 0x00026C5B File Offset: 0x00024E5B
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x06001FDE RID: 8158 RVA: 0x00026C82 File Offset: 0x00024E82
			internal IEnumerable<HardwareJoystickMap.Platform_OSX_Base.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x06001FDF RID: 8159 RVA: 0x00026C92 File Offset: 0x00024E92
			internal IEnumerable<HardwareJoystickMap.Platform_OSX_Base.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x06001FE0 RID: 8160 RVA: 0x00090F80 File Offset: 0x0008F180
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				List<HardwareJoystickMap.Platform_OSX_Base.Axis> list = new List<HardwareJoystickMap.Platform_OSX_Base.Axis>();
				foreach (HardwareJoystickMap.Platform_OSX_Base.Axis axis in this.elements.IterateAxes())
				{
					list.Add(axis);
				}
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = list[i].elementIdentifier;
					if (elementIdentifier < 0 || elementIdentifier >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[elementIdentifier].name;
					}
				}
				return array;
			}

			// Token: 0x06001FE1 RID: 8161 RVA: 0x00091054 File Offset: 0x0008F254
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < buttonCount; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x06001FE2 RID: 8162 RVA: 0x000910DC File Offset: 0x0008F2DC
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_OSX_Base.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_OSX_Base.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06001FE3 RID: 8163 RVA: 0x00091170 File Offset: 0x0008F370
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_OSX_Base.Button button in this.IterateButtons())
				{
					buttons[num] = button.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_OSX_Base.Axis axis in this.IterateAxes())
				{
					axes[num] = axis.elementIdentifier;
					num++;
				}
			}

			// Token: 0x06001FE4 RID: 8164 RVA: 0x00091228 File Offset: 0x0008F428
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_OSX_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x06001FE5 RID: 8165 RVA: 0x00091340 File Offset: 0x0008F540
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x06001FE6 RID: 8166 RVA: 0x00091408 File Offset: 0x0008F608
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x06001FE7 RID: 8167 RVA: 0x00026CA2 File Offset: 0x00024EA2
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06001FE8 RID: 8168 RVA: 0x00026CBA File Offset: 0x00024EBA
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06001FE9 RID: 8169 RVA: 0x0009145C File Offset: 0x0008F65C
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_OSX_Base platform_OSX_Base = new HardwareJoystickMap.Platform_OSX_Base();
				this.CopyVars(platform_OSX_Base);
				return platform_OSX_Base;
			}

			// Token: 0x06001FEA RID: 8170 RVA: 0x00091478 File Offset: 0x0008F678
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				HardwareJoystickMap.Platform_OSX_Base platform_OSX_Base = destination as HardwareJoystickMap.Platform_OSX_Base;
				if (platform_OSX_Base == null)
				{
					return;
				}
				platform_OSX_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria>(this.matchingCriteria);
				platform_OSX_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_OSX_Base.Elements>(this.elements);
			}

			// Token: 0x040013EE RID: 5102
			public HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria matchingCriteria;

			// Token: 0x040013EF RID: 5103
			public HardwareJoystickMap.Platform_OSX_Base.Elements elements;

			// Token: 0x020002EE RID: 750
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class MatchingCriteria : HardwareJoystickMap.MatchingCriteria_Base
			{
				// Token: 0x170006B7 RID: 1719
				// (get) Token: 0x06001FEC RID: 8172 RVA: 0x000914B4 File Offset: 0x0008F6B4
				internal override bool hasData
				{
					get
					{
						return !this.disabled && ((this.productName != null && this.productName.Length != 0) || (this.productId != null && this.productId.Length != 0 && this.vendorId != null && this.vendorId.Length != 0));
					}
				}

				// Token: 0x170006B8 RID: 1720
				// (get) Token: 0x06001FED RID: 8173 RVA: 0x000263B0 File Offset: 0x000245B0
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed;
					}
				}

				// Token: 0x06001FEE RID: 8174 RVA: 0x00091504 File Offset: 0x0008F704
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (!strictMatch)
					{
						string text = ((bridgedControllerHWInfo.hw_productName == null) ? string.Empty : bridgedControllerHWInfo.hw_productName);
						text = text.Trim();
						return this.ProductNameMatches(text);
					}
					bool flag = false;
					for (int i = 0; i < this.vendorId.Length; i++)
					{
						if (this.vendorId[i] == bridgedControllerHWInfo.hw_vendorId && i < this.productId.Length && this.productId[i] == bridgedControllerHWInfo.hw_productId)
						{
							flag = true;
						}
					}
					if (!flag)
					{
						return false;
					}
					if (ArrayTools.Contains<int>(Consts.questionableVIDs, bridgedControllerHWInfo.hw_vendorId))
					{
						string text2 = ((bridgedControllerHWInfo.hw_productName == null) ? string.Empty : bridgedControllerHWInfo.hw_productName);
						if (!this.ProductNameMatches(text2))
						{
							return false;
						}
					}
					return true;
				}

				// Token: 0x170006B9 RID: 1721
				// (get) Token: 0x06001FEF RID: 8175 RVA: 0x00026CD6 File Offset: 0x00024ED6
				internal override int alternateElementCount
				{
					get
					{
						if (this.alternateElementCounts == null)
						{
							return 0;
						}
						return this.alternateElementCounts.Length;
					}
				}

				// Token: 0x06001FF0 RID: 8176 RVA: 0x00026CEA File Offset: 0x00024EEA
				internal override HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base GetAlternateElementCount(int index)
				{
					if (this.alternateElementCounts == null || index < 0 || index >= this.alternateElementCounts.Length)
					{
						return null;
					}
					return this.alternateElementCounts[index];
				}

				// Token: 0x06001FF1 RID: 8177 RVA: 0x00026D0D File Offset: 0x00024F0D
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched) && (alternateMatched || this.hatCount < 0 || bridgedControllerHWInfo.hardwareHatCount == this.hatCount);
				}

				// Token: 0x06001FF2 RID: 8178 RVA: 0x000915E0 File Offset: 0x0008F7E0
				private bool ProductNameMatches(string name)
				{
					if (this.productName == null)
					{
						return false;
					}
					for (int i = 0; i < this.productName.Length; i++)
					{
						string text = ((this.productName[i] == null) ? string.Empty : this.productName[i]);
						text = text.Trim();
						if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(name, text, this.productName_useRegex))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06001FF3 RID: 8179 RVA: 0x00091640 File Offset: 0x0008F840
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x06001FF4 RID: 8180 RVA: 0x0009165C File Offset: 0x0008F85C
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.hatCount = this.hatCount;
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.manufacturer = ArrayTools.ShallowCopy<string>(this.manufacturer);
					matchingCriteria.productId = ArrayTools.ShallowCopy<int>(this.productId);
					matchingCriteria.vendorId = ArrayTools.ShallowCopy<int>(this.vendorId);
				}

				// Token: 0x040013F0 RID: 5104
				public int hatCount;

				// Token: 0x040013F1 RID: 5105
				public HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria.ElementCount[] alternateElementCounts;

				// Token: 0x040013F2 RID: 5106
				public bool productName_useRegex;

				// Token: 0x040013F3 RID: 5107
				public string[] productName;

				// Token: 0x040013F4 RID: 5108
				public string[] manufacturer;

				// Token: 0x040013F5 RID: 5109
				public int[] productId;

				// Token: 0x040013F6 RID: 5110
				public int[] vendorId;

				// Token: 0x020002EF RID: 751
				[Serializable]
				public sealed class ElementCount : HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base
				{
					// Token: 0x06001FF7 RID: 8183 RVA: 0x000916D8 File Offset: 0x0008F8D8
					public override object DeepClone()
					{
						HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria.ElementCount elementCount = new HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria.ElementCount();
						this.HRBflrmCUubHhjlzZqVqAEsvoTOB(elementCount);
						return elementCount;
					}

					// Token: 0x06001FF8 RID: 8184 RVA: 0x000916F4 File Offset: 0x0008F8F4
					internal override void HRBflrmCUubHhjlzZqVqAEsvoTOB(HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base A_1)
					{
						base.HRBflrmCUubHhjlzZqVqAEsvoTOB(A_1);
						HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria.ElementCount elementCount = A_1 as HardwareJoystickMap.Platform_OSX_Base.MatchingCriteria.ElementCount;
						if (elementCount == null)
						{
							return;
						}
						elementCount.hatCount = this.hatCount;
					}

					// Token: 0x06001FF9 RID: 8185 RVA: 0x00026D3A File Offset: 0x00024F3A
					internal override bool kDrsWkMmAXAdaUqGRIoDPUeKTcGO(BridgedControllerHWInfo A_1)
					{
						return base.kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1) && (this.hatCount < 0 || this.hatCount == A_1.hardwareHatCount);
					}

					// Token: 0x040013F7 RID: 5111
					public int hatCount;
				}
			}

			// Token: 0x020002F0 RID: 752
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Elements : HardwareJoystickMap.Elements_Base
			{
				// Token: 0x170006BA RID: 1722
				// (get) Token: 0x06001FFA RID: 8186 RVA: 0x00026D60 File Offset: 0x00024F60
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x170006BB RID: 1723
				// (get) Token: 0x06001FFB RID: 8187 RVA: 0x00026D74 File Offset: 0x00024F74
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x06001FFC RID: 8188 RVA: 0x00026D88 File Offset: 0x00024F88
				public IEnumerable<HardwareJoystickMap.Platform_OSX_Base.Axis> IterateAxes()
				{
					if (this.axes == null)
					{
						yield break;
					}
					foreach (HardwareJoystickMap.Platform_OSX_Base.Axis axis in this.axes)
					{
						yield return axis;
					}
					HardwareJoystickMap.Platform_OSX_Base.Axis[] array = null;
					yield break;
				}

				// Token: 0x06001FFD RID: 8189 RVA: 0x00026D98 File Offset: 0x00024F98
				public IEnumerable<HardwareJoystickMap.Platform_OSX_Base.Button> IterateButtons()
				{
					if (this.buttons == null)
					{
						yield break;
					}
					foreach (HardwareJoystickMap.Platform_OSX_Base.Button button in this.buttons)
					{
						yield return button;
					}
					HardwareJoystickMap.Platform_OSX_Base.Button[] array = null;
					yield break;
				}

				// Token: 0x06001FFE RID: 8190 RVA: 0x00091720 File Offset: 0x0008F920
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_OSX_Base.Elements elements = new HardwareJoystickMap.Platform_OSX_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x06001FFF RID: 8191 RVA: 0x0009173C File Offset: 0x0008F93C
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_OSX_Base.Elements elements = destination as HardwareJoystickMap.Platform_OSX_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_OSX_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_OSX_Base.Button>(this.buttons);
				}

				// Token: 0x06002000 RID: 8192 RVA: 0x00091780 File Offset: 0x0008F980
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x06002001 RID: 8193 RVA: 0x000917E4 File Offset: 0x0008F9E4
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							HardwareElementSourceTypeWithHat sourceType = this.axes[i].sourceType;
							switch (sourceType)
							{
							case HardwareElementSourceTypeWithHat.Button:
								axisRange = AxisRange.Positive;
								return true;
							case HardwareElementSourceTypeWithHat.Axis:
								break;
							case HardwareElementSourceTypeWithHat.Hat:
								axisRange = this.axes[i].sourceHatRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							default:
								if (sourceType != HardwareElementSourceTypeWithHat.Custom)
								{
									throw new NotImplementedException();
								}
								break;
							}
							axisRange = this.axes[i].sourceAxisRange;
							if (this.axes[i].invert)
							{
								axisRange = InputTools.InvertAxisRange(axisRange);
							}
							return true;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x040013F8 RID: 5112
				public HardwareJoystickMap.Platform_OSX_Base.Axis[] axes;

				// Token: 0x040013F9 RID: 5113
				public HardwareJoystickMap.Platform_OSX_Base.Button[] buttons;
			}

			// Token: 0x020002F3 RID: 755
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Element : IDeepCloneable
			{
				// Token: 0x06002013 RID: 8211
				public abstract object DeepClone();
			}

			// Token: 0x020002F4 RID: 756
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Button : HardwareJoystickMap.Platform_OSX_Base.Element
			{
				// Token: 0x06002015 RID: 8213 RVA: 0x00026E06 File Offset: 0x00025006
				public Button()
				{
					this.sourceType = HardwareElementSourceTypeWithHat.Button;
				}

				// Token: 0x06002016 RID: 8214 RVA: 0x00091A68 File Offset: 0x0008FC68
				public override object DeepClone()
				{
					return new HardwareJoystickMap.Platform_OSX_Base.Button
					{
						elementIdentifier = this.elementIdentifier,
						sourceType = this.sourceType,
						sourceButton = this.sourceButton,
						sourceStick = this.sourceStick,
						sourceAxis = this.sourceAxis,
						sourceOtherAxis = this.sourceOtherAxis,
						sourceAxisPole = this.sourceAxisPole,
						axisDeadZone = this.axisDeadZone,
						sourceHat = this.sourceHat,
						sourceHatType = this.sourceHatType,
						sourceHatDirection = this.sourceHatDirection,
						requireMultipleButtons = this.requireMultipleButtons,
						requiredButtons = ArrayTools.ShallowCopy<int>(this.requiredButtons),
						ignoreIfButtonsActive = this.ignoreIfButtonsActive,
						ignoreIfButtonsActiveButtons = ArrayTools.ShallowCopy<int>(this.ignoreIfButtonsActiveButtons),
						buttonInfo = MiscTools.DeepClone<HardwareButtonInfo>(this.buttonInfo)
					};
				}

				// Token: 0x04001406 RID: 5126
				public int elementIdentifier;

				// Token: 0x04001407 RID: 5127
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x04001408 RID: 5128
				public int sourceButton;

				// Token: 0x04001409 RID: 5129
				public int sourceStick;

				// Token: 0x0400140A RID: 5130
				public OSXAxis sourceAxis;

				// Token: 0x0400140B RID: 5131
				public int sourceOtherAxis;

				// Token: 0x0400140C RID: 5132
				public Pole sourceAxisPole;

				// Token: 0x0400140D RID: 5133
				public float axisDeadZone;

				// Token: 0x0400140E RID: 5134
				public int sourceHat;

				// Token: 0x0400140F RID: 5135
				public HatType sourceHatType;

				// Token: 0x04001410 RID: 5136
				public HatDirection sourceHatDirection;

				// Token: 0x04001411 RID: 5137
				public bool requireMultipleButtons;

				// Token: 0x04001412 RID: 5138
				public int[] requiredButtons;

				// Token: 0x04001413 RID: 5139
				public bool ignoreIfButtonsActive;

				// Token: 0x04001414 RID: 5140
				public int[] ignoreIfButtonsActiveButtons;

				// Token: 0x04001415 RID: 5141
				public HardwareButtonInfo buttonInfo;
			}

			// Token: 0x020002F5 RID: 757
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Axis : HardwareJoystickMap.Platform_OSX_Base.Element
			{
				// Token: 0x06002017 RID: 8215 RVA: 0x00026E15 File Offset: 0x00025015
				public Axis()
				{
					this.sourceType = HardwareElementSourceTypeWithHat.Axis;
					this.axisZero = 0f;
					this.axisMin = -1f;
					this.axisMax = 1f;
				}

				// Token: 0x06002018 RID: 8216 RVA: 0x00091B4C File Offset: 0x0008FD4C
				public override object DeepClone()
				{
					return new HardwareJoystickMap.Platform_OSX_Base.Axis
					{
						elementIdentifier = this.elementIdentifier,
						sourceType = this.sourceType,
						sourceStick = this.sourceStick,
						sourceAxis = this.sourceAxis,
						sourceOtherAxis = this.sourceOtherAxis,
						sourceAxisRange = this.sourceAxisRange,
						invert = this.invert,
						axisDeadZone = this.axisDeadZone,
						calibrateAxis = this.calibrateAxis,
						axisZero = this.axisZero,
						axisMin = this.axisMin,
						axisMax = this.axisMax,
						axisInfo = MiscTools.DeepClone<HardwareAxisInfo>(this.axisInfo),
						sourceButton = this.sourceButton,
						buttonAxisContribution = this.buttonAxisContribution,
						sourceHat = this.sourceHat,
						sourceHatDirection = this.sourceHatDirection,
						sourceHatRange = this.sourceHatRange,
						alternateCalibrations = MiscTools.DeepClone<HardwareJoystickMap.AxisCalibrationInfoEntry>(this.alternateCalibrations)
					};
				}

				// Token: 0x04001416 RID: 5142
				public int elementIdentifier;

				// Token: 0x04001417 RID: 5143
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x04001418 RID: 5144
				public int sourceStick;

				// Token: 0x04001419 RID: 5145
				public OSXAxis sourceAxis;

				// Token: 0x0400141A RID: 5146
				public int sourceOtherAxis;

				// Token: 0x0400141B RID: 5147
				public AxisRange sourceAxisRange;

				// Token: 0x0400141C RID: 5148
				public bool invert;

				// Token: 0x0400141D RID: 5149
				public float axisDeadZone;

				// Token: 0x0400141E RID: 5150
				public bool calibrateAxis;

				// Token: 0x0400141F RID: 5151
				public float axisZero;

				// Token: 0x04001420 RID: 5152
				public float axisMin;

				// Token: 0x04001421 RID: 5153
				public float axisMax;

				// Token: 0x04001422 RID: 5154
				public HardwareJoystickMap.AxisCalibrationInfoEntry[] alternateCalibrations;

				// Token: 0x04001423 RID: 5155
				public HardwareAxisInfo axisInfo;

				// Token: 0x04001424 RID: 5156
				public int sourceButton;

				// Token: 0x04001425 RID: 5157
				public Pole buttonAxisContribution;

				// Token: 0x04001426 RID: 5158
				public int sourceHat;

				// Token: 0x04001427 RID: 5159
				public AxisDirection sourceHatDirection;

				// Token: 0x04001428 RID: 5160
				public AxisRange sourceHatRange;
			}
		}

		// Token: 0x020002F8 RID: 760
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_OSX : HardwareJoystickMap.Platform_OSX_Base
		{
			// Token: 0x170006C4 RID: 1732
			// (get) Token: 0x06002029 RID: 8233 RVA: 0x00026EA3 File Offset: 0x000250A3
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x0600202A RID: 8234 RVA: 0x00091E14 File Offset: 0x00090014
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0600202B RID: 8235 RVA: 0x00091E70 File Offset: 0x00090070
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_OSX platform_OSX = new HardwareJoystickMap.Platform_OSX();
				this.CopyVars(platform_OSX);
				return platform_OSX;
			}

			// Token: 0x0600202C RID: 8236 RVA: 0x00091E8C File Offset: 0x0009008C
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_OSX platform_OSX = destination as HardwareJoystickMap.Platform_OSX;
				if (platform_OSX == null)
				{
					return;
				}
				platform_OSX.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_OSX_Base>(this.variants);
			}

			// Token: 0x04001433 RID: 5171
			public HardwareJoystickMap.Platform_OSX_Base[] variants;
		}

		// Token: 0x020002F9 RID: 761
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_Linux_Base : HardwareJoystickMap.Platform
		{
			// Token: 0x170006C5 RID: 1733
			// (get) Token: 0x0600202E RID: 8238 RVA: 0x00025FF4 File Offset: 0x000241F4
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.LinuxNative;
				}
			}

			// Token: 0x170006C6 RID: 1734
			// (get) Token: 0x0600202F RID: 8239 RVA: 0x00026EB3 File Offset: 0x000250B3
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedAxisCount != 0 || this.assignedButtonCount != 0);
				}
			}

			// Token: 0x170006C7 RID: 1735
			// (get) Token: 0x06002030 RID: 8240 RVA: 0x00026EE1 File Offset: 0x000250E1
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x170006C8 RID: 1736
			// (get) Token: 0x06002031 RID: 8241 RVA: 0x00026EF8 File Offset: 0x000250F8
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x170006C9 RID: 1737
			// (get) Token: 0x06002032 RID: 8242 RVA: 0x00026F19 File Offset: 0x00025119
			internal HardwareJoystickMap.Platform_Linux_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x170006CA RID: 1738
			// (get) Token: 0x06002033 RID: 8243 RVA: 0x00026F30 File Offset: 0x00025130
			internal HardwareJoystickMap.Platform_Linux_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x170006CB RID: 1739
			// (get) Token: 0x06002034 RID: 8244 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06002035 RID: 8245 RVA: 0x00026F47 File Offset: 0x00025147
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x170006CC RID: 1740
			// (get) Token: 0x06002036 RID: 8246 RVA: 0x00026F6E File Offset: 0x0002516E
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x170006CD RID: 1741
			// (get) Token: 0x06002037 RID: 8247 RVA: 0x00026F85 File Offset: 0x00025185
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x06002038 RID: 8248 RVA: 0x00091EBC File Offset: 0x000900BC
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				int num = identifiers.Length;
				if (num < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				int num2 = array.Length;
				for (int i = 0; i < num2; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num3 = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num3 < 0 || num3 >= num)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num3].name;
					}
				}
				return array;
			}

			// Token: 0x06002039 RID: 8249 RVA: 0x00091F50 File Offset: 0x00090150
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				int num = identifiers.Length;
				if (num < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < buttonCount; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num2 = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num2 < 0 || num2 >= num)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num2].name;
					}
				}
				return array;
			}

			// Token: 0x0600203A RID: 8250 RVA: 0x00091FD8 File Offset: 0x000901D8
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Linux_Base.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Linux_Base.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0600203B RID: 8251 RVA: 0x0009206C File Offset: 0x0009026C
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Linux_Base.Button button in this.IterateButtons())
				{
					buttons[num] = button.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Linux_Base.Axis axis in this.IterateAxes())
				{
					axes[num] = axis.elementIdentifier;
					num++;
				}
			}

			// Token: 0x0600203C RID: 8252 RVA: 0x00092124 File Offset: 0x00090324
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_Linux_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x0600203D RID: 8253 RVA: 0x0009223C File Offset: 0x0009043C
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x0600203E RID: 8254 RVA: 0x00092304 File Offset: 0x00090504
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x0600203F RID: 8255 RVA: 0x00026F9C File Offset: 0x0002519C
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06002040 RID: 8256 RVA: 0x00026FB4 File Offset: 0x000251B4
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06002041 RID: 8257 RVA: 0x00026FD0 File Offset: 0x000251D0
			internal IEnumerable<HardwareJoystickMap.Platform_Linux_Base.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num = this.elements.axes.Length;
				int num2;
				for (int i = 0; i < num; i = num2 + 1)
				{
					yield return this.elements.axes[i];
					num2 = i;
				}
				yield break;
			}

			// Token: 0x06002042 RID: 8258 RVA: 0x00026FE0 File Offset: 0x000251E0
			internal IEnumerable<HardwareJoystickMap.Platform_Linux_Base.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num = this.elements.buttons.Length;
				int num2;
				for (int i = 0; i < num; i = num2 + 1)
				{
					yield return this.elements.buttons[i];
					num2 = i;
				}
				yield break;
			}

			// Token: 0x170006CE RID: 1742
			// (get) Token: 0x06002043 RID: 8259 RVA: 0x00026FF0 File Offset: 0x000251F0
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x06002044 RID: 8260 RVA: 0x00092358 File Offset: 0x00090558
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_Linux_Base platform_Linux_Base = new HardwareJoystickMap.Platform_Linux_Base();
				this.CopyVars(platform_Linux_Base);
				return platform_Linux_Base;
			}

			// Token: 0x06002045 RID: 8261 RVA: 0x00092374 File Offset: 0x00090574
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				HardwareJoystickMap.Platform_Linux_Base platform_Linux_Base = destination as HardwareJoystickMap.Platform_Linux_Base;
				if (platform_Linux_Base == null)
				{
					return;
				}
				platform_Linux_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_Linux_Base.Elements>(this.elements);
			}

			// Token: 0x04001434 RID: 5172
			public HardwareJoystickMap.Platform_Linux_Base.MatchingCriteria matchingCriteria;

			// Token: 0x04001435 RID: 5173
			public HardwareJoystickMap.Platform_Linux_Base.Elements elements;

			// Token: 0x020002FA RID: 762
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class MatchingCriteria : HardwareJoystickMap.MatchingCriteria_Base
			{
				// Token: 0x170006CF RID: 1743
				// (get) Token: 0x06002047 RID: 8263 RVA: 0x00026FF8 File Offset: 0x000251F8
				internal override bool hasData
				{
					get
					{
						return !this.disabled && ((this.productGUID != null && this.productGUID.Length != 0) || (this.productName != null && this.productName.Length != 0));
					}
				}

				// Token: 0x170006D0 RID: 1744
				// (get) Token: 0x06002048 RID: 8264 RVA: 0x000263B0 File Offset: 0x000245B0
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed;
					}
				}

				// Token: 0x06002049 RID: 8265 RVA: 0x000923A0 File Offset: 0x000905A0
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (strictMatch)
					{
						if (PidVid.ArrayContains(this.productGUID, ref bridgedControllerHWInfo.hw_pidVid))
						{
							if (!ArrayTools.Contains<PidVid>(Consts.questionablePidVids, bridgedControllerHWInfo.hw_pidVid))
							{
								return true;
							}
							if (this.productName == null || this.productName.Length == 0)
							{
								return true;
							}
						}
						return this.AnyNameMatches(bridgedControllerHWInfo);
					}
					return this.AnyNameMatches(bridgedControllerHWInfo);
				}

				// Token: 0x170006D1 RID: 1745
				// (get) Token: 0x0600204A RID: 8266 RVA: 0x0002702B File Offset: 0x0002522B
				internal override int alternateElementCount
				{
					get
					{
						if (this.alternateElementCounts == null)
						{
							return 0;
						}
						return this.alternateElementCounts.Length;
					}
				}

				// Token: 0x0600204B RID: 8267 RVA: 0x0002703F File Offset: 0x0002523F
				internal override HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base GetAlternateElementCount(int index)
				{
					if (this.alternateElementCounts == null || index < 0 || index >= this.alternateElementCounts.Length)
					{
						return null;
					}
					return this.alternateElementCounts[index];
				}

				// Token: 0x0600204C RID: 8268 RVA: 0x00027062 File Offset: 0x00025262
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched) && (alternateMatched || this.hatCount < 0 || bridgedControllerHWInfo.hardwareHatCount == this.hatCount);
				}

				// Token: 0x0600204D RID: 8269 RVA: 0x0002708F File Offset: 0x0002528F
				private bool AnyNameMatches(BridgedControllerHWInfo bridgedControllerHWInfo)
				{
					return this.NameMatches(bridgedControllerHWInfo.hw_productName, this.productName, this.productName_useRegex) || this.NameMatches(bridgedControllerHWInfo.hw_systemDeviceName, this.systemName, this.systemName_useRegex);
				}

				// Token: 0x0600204E RID: 8270 RVA: 0x00092424 File Offset: 0x00090624
				private bool NameMatches(string name, string[] names, bool useRegex)
				{
					if (string.IsNullOrEmpty(name) || names == null)
					{
						return false;
					}
					string text = name.Trim();
					for (int i = 0; i < names.Length; i++)
					{
						if (!string.IsNullOrEmpty(names[i]) && HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text, names[i], useRegex))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x0600204F RID: 8271 RVA: 0x0009246C File Offset: 0x0009066C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Linux_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_Linux_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x06002050 RID: 8272 RVA: 0x00092488 File Offset: 0x00090688
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Linux_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_Linux_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.hatCount = this.hatCount;
					matchingCriteria.manufacturer_useRegex = this.manufacturer_useRegex;
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.systemName_useRegex = this.systemName_useRegex;
					matchingCriteria.manufacturer = ArrayTools.ShallowCopy<string>(this.manufacturer);
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.systemName = ArrayTools.ShallowCopy<string>(this.systemName);
					matchingCriteria.productGUID = ArrayTools.ShallowCopy<string>(this.productGUID);
				}

				// Token: 0x04001436 RID: 5174
				public int hatCount;

				// Token: 0x04001437 RID: 5175
				public HardwareJoystickMap.Platform_Linux_Base.MatchingCriteria.ElementCount[] alternateElementCounts;

				// Token: 0x04001438 RID: 5176
				public bool manufacturer_useRegex;

				// Token: 0x04001439 RID: 5177
				public bool productName_useRegex;

				// Token: 0x0400143A RID: 5178
				public bool systemName_useRegex;

				// Token: 0x0400143B RID: 5179
				public string[] manufacturer;

				// Token: 0x0400143C RID: 5180
				public string[] productName;

				// Token: 0x0400143D RID: 5181
				public string[] systemName;

				// Token: 0x0400143E RID: 5182
				public string[] productGUID;

				// Token: 0x020002FB RID: 763
				[Serializable]
				public sealed class ElementCount : HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base
				{
					// Token: 0x06002053 RID: 8275 RVA: 0x0009251C File Offset: 0x0009071C
					public override object DeepClone()
					{
						HardwareJoystickMap.Platform_Linux_Base.MatchingCriteria.ElementCount elementCount = new HardwareJoystickMap.Platform_Linux_Base.MatchingCriteria.ElementCount();
						this.HRBflrmCUubHhjlzZqVqAEsvoTOB(elementCount);
						return elementCount;
					}

					// Token: 0x06002054 RID: 8276 RVA: 0x00092538 File Offset: 0x00090738
					internal override void HRBflrmCUubHhjlzZqVqAEsvoTOB(HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base A_1)
					{
						base.HRBflrmCUubHhjlzZqVqAEsvoTOB(A_1);
						HardwareJoystickMap.Platform_Linux_Base.MatchingCriteria.ElementCount elementCount = A_1 as HardwareJoystickMap.Platform_Linux_Base.MatchingCriteria.ElementCount;
						if (elementCount == null)
						{
							return;
						}
						elementCount.hatCount = this.hatCount;
					}

					// Token: 0x06002055 RID: 8277 RVA: 0x000270CA File Offset: 0x000252CA
					internal override bool kDrsWkMmAXAdaUqGRIoDPUeKTcGO(BridgedControllerHWInfo A_1)
					{
						return base.kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1) && (this.hatCount < 0 || this.hatCount == A_1.hardwareHatCount);
					}

					// Token: 0x0400143F RID: 5183
					public int hatCount;
				}
			}

			// Token: 0x020002FC RID: 764
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Elements : HardwareJoystickMap.Elements_Base
			{
				// Token: 0x170006D2 RID: 1746
				// (get) Token: 0x06002056 RID: 8278 RVA: 0x000270F0 File Offset: 0x000252F0
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x170006D3 RID: 1747
				// (get) Token: 0x06002057 RID: 8279 RVA: 0x00027104 File Offset: 0x00025304
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x06002058 RID: 8280 RVA: 0x00027118 File Offset: 0x00025318
				internal HardwareJoystickMap.Platform_Linux_Base.Axis GetAxis(int axisIndex)
				{
					if (this.axes == null || axisIndex < 0 || axisIndex >= this.axes.Length)
					{
						return null;
					}
					return this.axes[axisIndex];
				}

				// Token: 0x170006D4 RID: 1748
				// (get) Token: 0x06002059 RID: 8281 RVA: 0x0002713B File Offset: 0x0002533B
				internal IEnumerable<HardwareJoystickMap.Platform_Linux_Base.Axis> Axes
				{
					get
					{
						if (this.axes == null)
						{
							yield break;
						}
						int num;
						for (int i = 0; i < this.axes.Length; i = num + 1)
						{
							yield return this.axes[i];
							num = i;
						}
						yield break;
					}
				}

				// Token: 0x170006D5 RID: 1749
				// (get) Token: 0x0600205A RID: 8282 RVA: 0x0002714B File Offset: 0x0002534B
				internal IEnumerable<HardwareJoystickMap.Platform_Linux_Base.Button> Buttons
				{
					get
					{
						if (this.buttons == null)
						{
							yield break;
						}
						int num;
						for (int i = 0; i < this.buttons.Length; i = num + 1)
						{
							yield return this.buttons[i];
							num = i;
						}
						yield break;
					}
				}

				// Token: 0x0600205B RID: 8283 RVA: 0x00092564 File Offset: 0x00090764
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x0600205C RID: 8284 RVA: 0x000925C8 File Offset: 0x000907C8
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							HardwareElementSourceTypeWithHat sourceType = this.axes[i].sourceType;
							switch (sourceType)
							{
							case HardwareElementSourceTypeWithHat.Button:
								axisRange = AxisRange.Positive;
								return true;
							case HardwareElementSourceTypeWithHat.Axis:
								break;
							case HardwareElementSourceTypeWithHat.Hat:
								axisRange = this.axes[i].sourceHatRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							default:
								if (sourceType != HardwareElementSourceTypeWithHat.Custom)
								{
									throw new NotImplementedException();
								}
								break;
							}
							axisRange = this.axes[i].sourceAxisRange;
							if (this.axes[i].invert)
							{
								axisRange = InputTools.InvertAxisRange(axisRange);
							}
							return true;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x0600205D RID: 8285 RVA: 0x0009268C File Offset: 0x0009088C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Linux_Base.Elements elements = new HardwareJoystickMap.Platform_Linux_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x0600205E RID: 8286 RVA: 0x000926A8 File Offset: 0x000908A8
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Linux_Base.Elements elements = destination as HardwareJoystickMap.Platform_Linux_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_Linux_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_Linux_Base.Button>(this.buttons);
				}

				// Token: 0x04001440 RID: 5184
				public HardwareJoystickMap.Platform_Linux_Base.Axis[] axes;

				// Token: 0x04001441 RID: 5185
				public HardwareJoystickMap.Platform_Linux_Base.Button[] buttons;
			}

			// Token: 0x020002FF RID: 767
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Element : IDeepCloneable
			{
				// Token: 0x06002070 RID: 8304
				public abstract object DeepClone();

				// Token: 0x06002071 RID: 8305 RVA: 0x00011D31 File Offset: 0x0000FF31
				protected virtual void ImportVars(HardwareJoystickMap.Platform_Linux_Base.Element source)
				{
				}
			}

			// Token: 0x02000300 RID: 768
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public class Button : HardwareJoystickMap.Platform_Linux_Base.Element
			{
				// Token: 0x06002073 RID: 8307 RVA: 0x000271B9 File Offset: 0x000253B9
				public Button()
				{
					this.sourceType = HardwareElementSourceTypeWithHat.Button;
				}

				// Token: 0x06002074 RID: 8308 RVA: 0x000271C8 File Offset: 0x000253C8
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Linux_Base.Button button = new HardwareJoystickMap.Platform_Linux_Base.Button();
					button.ImportVars(this);
					return button;
				}

				// Token: 0x06002075 RID: 8309 RVA: 0x00092884 File Offset: 0x00090A84
				protected override void ImportVars(HardwareJoystickMap.Platform_Linux_Base.Element source)
				{
					base.ImportVars(source);
					HardwareJoystickMap.Platform_Linux_Base.Button button = source as HardwareJoystickMap.Platform_Linux_Base.Button;
					if (button == null)
					{
						return;
					}
					this.elementIdentifier = button.elementIdentifier;
					this.sourceType = button.sourceType;
					this.sourceButton = button.sourceButton;
					this.sourceAxis = button.sourceAxis;
					this.sourceAxisPole = button.sourceAxisPole;
					this.axisDeadZone = button.axisDeadZone;
					this.sourceHat = button.sourceHat;
					this.sourceHatType = button.sourceHatType;
					this.sourceHatDirection = button.sourceHatDirection;
					this.requireMultipleButtons = button.requireMultipleButtons;
					this.requiredButtons = ArrayTools.ShallowCopy<int>(button.requiredButtons);
					this.ignoreIfButtonsActive = button.ignoreIfButtonsActive;
					this.ignoreIfButtonsActiveButtons = ArrayTools.ShallowCopy<int>(button.ignoreIfButtonsActiveButtons);
					this.buttonInfo = MiscTools.DeepClone<HardwareButtonInfo>(button.buttonInfo);
				}

				// Token: 0x0400144C RID: 5196
				public int elementIdentifier;

				// Token: 0x0400144D RID: 5197
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x0400144E RID: 5198
				public int sourceButton;

				// Token: 0x0400144F RID: 5199
				public int sourceAxis;

				// Token: 0x04001450 RID: 5200
				public Pole sourceAxisPole;

				// Token: 0x04001451 RID: 5201
				public float axisDeadZone;

				// Token: 0x04001452 RID: 5202
				public int sourceHat;

				// Token: 0x04001453 RID: 5203
				public HatType sourceHatType;

				// Token: 0x04001454 RID: 5204
				public HatDirection sourceHatDirection;

				// Token: 0x04001455 RID: 5205
				public bool requireMultipleButtons;

				// Token: 0x04001456 RID: 5206
				public int[] requiredButtons;

				// Token: 0x04001457 RID: 5207
				public bool ignoreIfButtonsActive;

				// Token: 0x04001458 RID: 5208
				public int[] ignoreIfButtonsActiveButtons;

				// Token: 0x04001459 RID: 5209
				public HardwareButtonInfo buttonInfo;
			}

			// Token: 0x02000301 RID: 769
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public class Axis : HardwareJoystickMap.Platform_Linux_Base.Element
			{
				// Token: 0x06002076 RID: 8310 RVA: 0x000271D6 File Offset: 0x000253D6
				public Axis()
				{
					this.sourceType = HardwareElementSourceTypeWithHat.Axis;
				}

				// Token: 0x06002077 RID: 8311 RVA: 0x000271E5 File Offset: 0x000253E5
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Linux_Base.Axis axis = new HardwareJoystickMap.Platform_Linux_Base.Axis();
					axis.ImportVars(this);
					return axis;
				}

				// Token: 0x06002078 RID: 8312 RVA: 0x0009295C File Offset: 0x00090B5C
				protected override void ImportVars(HardwareJoystickMap.Platform_Linux_Base.Element source)
				{
					base.ImportVars(source);
					HardwareJoystickMap.Platform_Linux_Base.Axis axis = source as HardwareJoystickMap.Platform_Linux_Base.Axis;
					if (axis == null)
					{
						return;
					}
					this.elementIdentifier = axis.elementIdentifier;
					this.sourceType = axis.sourceType;
					this.sourceAxis = axis.sourceAxis;
					this.sourceAxisRange = axis.sourceAxisRange;
					this.invert = axis.invert;
					this.axisDeadZone = axis.axisDeadZone;
					this.calibrateAxis = axis.calibrateAxis;
					this.axisZero = axis.axisZero;
					this.axisMin = axis.axisMin;
					this.axisMax = axis.axisMax;
					this.axisInfo = MiscTools.DeepClone<HardwareAxisInfo>(axis.axisInfo);
					this.sourceButton = axis.sourceButton;
					this.buttonAxisContribution = axis.buttonAxisContribution;
					this.sourceHat = axis.sourceHat;
					this.sourceHatDirection = axis.sourceHatDirection;
					this.sourceHatRange = axis.sourceHatRange;
					this.alternateCalibrations = MiscTools.DeepClone<HardwareJoystickMap.AxisCalibrationInfoEntry>(axis.alternateCalibrations);
				}

				// Token: 0x0400145A RID: 5210
				public int elementIdentifier;

				// Token: 0x0400145B RID: 5211
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x0400145C RID: 5212
				public int sourceAxis;

				// Token: 0x0400145D RID: 5213
				public AxisRange sourceAxisRange;

				// Token: 0x0400145E RID: 5214
				public bool invert;

				// Token: 0x0400145F RID: 5215
				public float axisDeadZone;

				// Token: 0x04001460 RID: 5216
				public bool calibrateAxis;

				// Token: 0x04001461 RID: 5217
				public float axisZero;

				// Token: 0x04001462 RID: 5218
				public float axisMin;

				// Token: 0x04001463 RID: 5219
				public float axisMax;

				// Token: 0x04001464 RID: 5220
				public HardwareJoystickMap.AxisCalibrationInfoEntry[] alternateCalibrations;

				// Token: 0x04001465 RID: 5221
				public HardwareAxisInfo axisInfo;

				// Token: 0x04001466 RID: 5222
				public int sourceButton;

				// Token: 0x04001467 RID: 5223
				public Pole buttonAxisContribution;

				// Token: 0x04001468 RID: 5224
				public int sourceHat;

				// Token: 0x04001469 RID: 5225
				public AxisDirection sourceHatDirection;

				// Token: 0x0400146A RID: 5226
				public AxisRange sourceHatRange;
			}
		}

		// Token: 0x02000304 RID: 772
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_Linux : HardwareJoystickMap.Platform_Linux_Base
		{
			// Token: 0x170006DE RID: 1758
			// (get) Token: 0x06002089 RID: 8329 RVA: 0x00027251 File Offset: 0x00025451
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x0600208A RID: 8330 RVA: 0x00092C34 File Offset: 0x00090E34
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0600208B RID: 8331 RVA: 0x00092C90 File Offset: 0x00090E90
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_Linux platform_Linux = new HardwareJoystickMap.Platform_Linux();
				this.CopyVars(platform_Linux);
				return platform_Linux;
			}

			// Token: 0x0600208C RID: 8332 RVA: 0x00092CAC File Offset: 0x00090EAC
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_Linux platform_Linux = destination as HardwareJoystickMap.Platform_Linux;
				if (platform_Linux == null)
				{
					return;
				}
				platform_Linux.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_Linux_Base>(this.variants);
			}

			// Token: 0x04001477 RID: 5239
			public HardwareJoystickMap.Platform_Linux_Base[] variants;
		}

		// Token: 0x02000305 RID: 773
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_WindowsUWP_Base : HardwareJoystickMap.Platform
		{
			// Token: 0x170006DF RID: 1759
			// (get) Token: 0x0600208E RID: 8334 RVA: 0x00027261 File Offset: 0x00025461
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.WindowsUWP;
				}
			}

			// Token: 0x170006E0 RID: 1760
			// (get) Token: 0x0600208F RID: 8335 RVA: 0x00027264 File Offset: 0x00025464
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedAxisCount != 0 || this.assignedButtonCount != 0);
				}
			}

			// Token: 0x170006E1 RID: 1761
			// (get) Token: 0x06002090 RID: 8336 RVA: 0x00027292 File Offset: 0x00025492
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x170006E2 RID: 1762
			// (get) Token: 0x06002091 RID: 8337 RVA: 0x000272A9 File Offset: 0x000254A9
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x170006E3 RID: 1763
			// (get) Token: 0x06002092 RID: 8338 RVA: 0x000272CA File Offset: 0x000254CA
			internal HardwareJoystickMap.Platform_WindowsUWP_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x170006E4 RID: 1764
			// (get) Token: 0x06002093 RID: 8339 RVA: 0x000272E1 File Offset: 0x000254E1
			internal HardwareJoystickMap.Platform_WindowsUWP_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x170006E5 RID: 1765
			// (get) Token: 0x06002094 RID: 8340 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06002095 RID: 8341 RVA: 0x000272F8 File Offset: 0x000254F8
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x170006E6 RID: 1766
			// (get) Token: 0x06002096 RID: 8342 RVA: 0x0002731F File Offset: 0x0002551F
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x170006E7 RID: 1767
			// (get) Token: 0x06002097 RID: 8343 RVA: 0x00027336 File Offset: 0x00025536
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x06002098 RID: 8344 RVA: 0x00092CDC File Offset: 0x00090EDC
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				int num = identifiers.Length;
				if (num < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				int num2 = array.Length;
				for (int i = 0; i < num2; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num3 = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num3 < 0 || num3 >= num)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num3].name;
					}
				}
				return array;
			}

			// Token: 0x06002099 RID: 8345 RVA: 0x00092D70 File Offset: 0x00090F70
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				int num = identifiers.Length;
				if (num < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < buttonCount; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num2 = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num2 < 0 || num2 >= num)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num2].name;
					}
				}
				return array;
			}

			// Token: 0x0600209A RID: 8346 RVA: 0x00092DF8 File Offset: 0x00090FF8
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_WindowsUWP_Base.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_WindowsUWP_Base.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0600209B RID: 8347 RVA: 0x00092E8C File Offset: 0x0009108C
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_WindowsUWP_Base.Button button in this.IterateButtons())
				{
					buttons[num] = button.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_WindowsUWP_Base.Axis axis in this.IterateAxes())
				{
					axes[num] = axis.elementIdentifier;
					num++;
				}
			}

			// Token: 0x0600209C RID: 8348 RVA: 0x00092F44 File Offset: 0x00091144
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_WindowsUWP_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x0600209D RID: 8349 RVA: 0x0009305C File Offset: 0x0009125C
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x0600209E RID: 8350 RVA: 0x00093124 File Offset: 0x00091324
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x0600209F RID: 8351 RVA: 0x0002734D File Offset: 0x0002554D
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x060020A0 RID: 8352 RVA: 0x00027365 File Offset: 0x00025565
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x060020A1 RID: 8353 RVA: 0x00027381 File Offset: 0x00025581
			internal IEnumerable<HardwareJoystickMap.Platform_WindowsUWP_Base.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num = this.elements.axes.Length;
				int num2;
				for (int i = 0; i < num; i = num2 + 1)
				{
					yield return this.elements.axes[i];
					num2 = i;
				}
				yield break;
			}

			// Token: 0x060020A2 RID: 8354 RVA: 0x00027391 File Offset: 0x00025591
			internal IEnumerable<HardwareJoystickMap.Platform_WindowsUWP_Base.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num = this.elements.buttons.Length;
				int num2;
				for (int i = 0; i < num; i = num2 + 1)
				{
					yield return this.elements.buttons[i];
					num2 = i;
				}
				yield break;
			}

			// Token: 0x170006E8 RID: 1768
			// (get) Token: 0x060020A3 RID: 8355 RVA: 0x000273A1 File Offset: 0x000255A1
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x060020A4 RID: 8356 RVA: 0x00093178 File Offset: 0x00091378
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_WindowsUWP_Base platform_WindowsUWP_Base = new HardwareJoystickMap.Platform_WindowsUWP_Base();
				this.CopyVars(platform_WindowsUWP_Base);
				return platform_WindowsUWP_Base;
			}

			// Token: 0x060020A5 RID: 8357 RVA: 0x00093194 File Offset: 0x00091394
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				HardwareJoystickMap.Platform_WindowsUWP_Base platform_WindowsUWP_Base = destination as HardwareJoystickMap.Platform_WindowsUWP_Base;
				if (platform_WindowsUWP_Base == null)
				{
					return;
				}
				platform_WindowsUWP_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_WindowsUWP_Base.Elements>(this.elements);
			}

			// Token: 0x04001478 RID: 5240
			public HardwareJoystickMap.Platform_WindowsUWP_Base.MatchingCriteria matchingCriteria;

			// Token: 0x04001479 RID: 5241
			public HardwareJoystickMap.Platform_WindowsUWP_Base.Elements elements;

			// Token: 0x02000306 RID: 774
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class MatchingCriteria : HardwareJoystickMap.MatchingCriteria_Base
			{
				// Token: 0x170006E9 RID: 1769
				// (get) Token: 0x060020A7 RID: 8359 RVA: 0x000273A9 File Offset: 0x000255A9
				internal override bool hasData
				{
					get
					{
						return !this.disabled && ((this.productGUID != null && this.productGUID.Length != 0) || (this.productName != null && this.productName.Length != 0));
					}
				}

				// Token: 0x170006EA RID: 1770
				// (get) Token: 0x060020A8 RID: 8360 RVA: 0x000263B0 File Offset: 0x000245B0
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed;
					}
				}

				// Token: 0x060020A9 RID: 8361 RVA: 0x000931C0 File Offset: 0x000913C0
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (this.deviceType != (HardwareJoystickMap.Platform_WindowsUWP_Base.DeviceType)bridgedControllerHWInfo.deviceType)
					{
						return false;
					}
					if (!this.HasProductName() && (this.productGUID == null || this.productGUID.Length == 0))
					{
						return true;
					}
					if (strictMatch)
					{
						if (PidVid.ArrayContains(this.productGUID, ref bridgedControllerHWInfo.hw_pidVid))
						{
							if (!ArrayTools.Contains<PidVid>(Consts.questionablePidVids, bridgedControllerHWInfo.hw_pidVid))
							{
								return true;
							}
							if (this.productName == null || this.productName.Length == 0)
							{
								return true;
							}
						}
						return this.AnyNameMatches(bridgedControllerHWInfo);
					}
					return this.AnyNameMatches(bridgedControllerHWInfo);
				}

				// Token: 0x170006EB RID: 1771
				// (get) Token: 0x060020AA RID: 8362 RVA: 0x000273DC File Offset: 0x000255DC
				internal override int alternateElementCount
				{
					get
					{
						if (this.alternateElementCounts == null)
						{
							return 0;
						}
						return this.alternateElementCounts.Length;
					}
				}

				// Token: 0x060020AB RID: 8363 RVA: 0x000273F0 File Offset: 0x000255F0
				internal override HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base GetAlternateElementCount(int index)
				{
					if (this.alternateElementCounts == null || index < 0 || index >= this.alternateElementCounts.Length)
					{
						return null;
					}
					return this.alternateElementCounts[index];
				}

				// Token: 0x060020AC RID: 8364 RVA: 0x00027413 File Offset: 0x00025613
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched) && (alternateMatched || this.hatCount < 0 || bridgedControllerHWInfo.hardwareHatCount == this.hatCount);
				}

				// Token: 0x060020AD RID: 8365 RVA: 0x00027440 File Offset: 0x00025640
				private bool AnyNameMatches(BridgedControllerHWInfo bridgedControllerHWInfo)
				{
					return this.NameMatches(bridgedControllerHWInfo.hw_productName, this.productName, this.productName_useRegex);
				}

				// Token: 0x060020AE RID: 8366 RVA: 0x00092424 File Offset: 0x00090624
				private bool NameMatches(string name, string[] names, bool useRegex)
				{
					if (string.IsNullOrEmpty(name) || names == null)
					{
						return false;
					}
					string text = name.Trim();
					for (int i = 0; i < names.Length; i++)
					{
						if (!string.IsNullOrEmpty(names[i]) && HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text, names[i], useRegex))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x060020AF RID: 8367 RVA: 0x00093270 File Offset: 0x00091470
				private bool HasProductName()
				{
					if (this.productName == null)
					{
						return false;
					}
					for (int i = 0; i < this.productName.Length; i++)
					{
						if (!string.IsNullOrEmpty(this.productName[i]))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x060020B0 RID: 8368 RVA: 0x000932AC File Offset: 0x000914AC
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WindowsUWP_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_WindowsUWP_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x060020B1 RID: 8369 RVA: 0x000932C8 File Offset: 0x000914C8
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_WindowsUWP_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_WindowsUWP_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.hatCount = this.hatCount;
					matchingCriteria.manufacturer_useRegex = this.manufacturer_useRegex;
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.manufacturer = ArrayTools.ShallowCopy<string>(this.manufacturer);
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.productGUID = ArrayTools.ShallowCopy<string>(this.productGUID);
					matchingCriteria.deviceType = this.deviceType;
				}

				// Token: 0x0400147A RID: 5242
				public int hatCount;

				// Token: 0x0400147B RID: 5243
				public HardwareJoystickMap.Platform_WindowsUWP_Base.MatchingCriteria.ElementCount[] alternateElementCounts;

				// Token: 0x0400147C RID: 5244
				public bool manufacturer_useRegex;

				// Token: 0x0400147D RID: 5245
				public bool productName_useRegex;

				// Token: 0x0400147E RID: 5246
				public string[] manufacturer;

				// Token: 0x0400147F RID: 5247
				public string[] productName;

				// Token: 0x04001480 RID: 5248
				public string[] productGUID;

				// Token: 0x04001481 RID: 5249
				public HardwareJoystickMap.Platform_WindowsUWP_Base.DeviceType deviceType;

				// Token: 0x02000307 RID: 775
				[Serializable]
				public sealed class ElementCount : HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base
				{
					// Token: 0x060020B4 RID: 8372 RVA: 0x0009334C File Offset: 0x0009154C
					public override object DeepClone()
					{
						HardwareJoystickMap.Platform_WindowsUWP_Base.MatchingCriteria.ElementCount elementCount = new HardwareJoystickMap.Platform_WindowsUWP_Base.MatchingCriteria.ElementCount();
						this.HRBflrmCUubHhjlzZqVqAEsvoTOB(elementCount);
						return elementCount;
					}

					// Token: 0x060020B5 RID: 8373 RVA: 0x00093368 File Offset: 0x00091568
					internal override void HRBflrmCUubHhjlzZqVqAEsvoTOB(HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base A_1)
					{
						base.HRBflrmCUubHhjlzZqVqAEsvoTOB(A_1);
						HardwareJoystickMap.Platform_WindowsUWP_Base.MatchingCriteria.ElementCount elementCount = A_1 as HardwareJoystickMap.Platform_WindowsUWP_Base.MatchingCriteria.ElementCount;
						if (elementCount == null)
						{
							return;
						}
						elementCount.hatCount = this.hatCount;
					}

					// Token: 0x060020B6 RID: 8374 RVA: 0x0002745F File Offset: 0x0002565F
					internal override bool kDrsWkMmAXAdaUqGRIoDPUeKTcGO(BridgedControllerHWInfo A_1)
					{
						return base.kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1) && (this.hatCount < 0 || this.hatCount == A_1.hardwareHatCount);
					}

					// Token: 0x04001482 RID: 5250
					public int hatCount;
				}
			}

			// Token: 0x02000308 RID: 776
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Elements : HardwareJoystickMap.Elements_Base
			{
				// Token: 0x170006EC RID: 1772
				// (get) Token: 0x060020B7 RID: 8375 RVA: 0x00027485 File Offset: 0x00025685
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x170006ED RID: 1773
				// (get) Token: 0x060020B8 RID: 8376 RVA: 0x00027499 File Offset: 0x00025699
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x060020B9 RID: 8377 RVA: 0x000274AD File Offset: 0x000256AD
				internal HardwareJoystickMap.Platform_WindowsUWP_Base.Axis GetAxis(int axisIndex)
				{
					if (this.axes == null || axisIndex < 0 || axisIndex >= this.axes.Length)
					{
						return null;
					}
					return this.axes[axisIndex];
				}

				// Token: 0x170006EE RID: 1774
				// (get) Token: 0x060020BA RID: 8378 RVA: 0x000274D0 File Offset: 0x000256D0
				internal IEnumerable<HardwareJoystickMap.Platform_WindowsUWP_Base.Axis> Axes
				{
					get
					{
						if (this.axes == null)
						{
							yield break;
						}
						int num;
						for (int i = 0; i < this.axes.Length; i = num + 1)
						{
							yield return this.axes[i];
							num = i;
						}
						yield break;
					}
				}

				// Token: 0x170006EF RID: 1775
				// (get) Token: 0x060020BB RID: 8379 RVA: 0x000274E0 File Offset: 0x000256E0
				internal IEnumerable<HardwareJoystickMap.Platform_WindowsUWP_Base.Button> Buttons
				{
					get
					{
						if (this.buttons == null)
						{
							yield break;
						}
						int num;
						for (int i = 0; i < this.buttons.Length; i = num + 1)
						{
							yield return this.buttons[i];
							num = i;
						}
						yield break;
					}
				}

				// Token: 0x060020BC RID: 8380 RVA: 0x00093394 File Offset: 0x00091594
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x060020BD RID: 8381 RVA: 0x000933F8 File Offset: 0x000915F8
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							HardwareElementSourceTypeWithHat sourceType = this.axes[i].sourceType;
							switch (sourceType)
							{
							case HardwareElementSourceTypeWithHat.Button:
								axisRange = AxisRange.Positive;
								return true;
							case HardwareElementSourceTypeWithHat.Axis:
								break;
							case HardwareElementSourceTypeWithHat.Hat:
								axisRange = this.axes[i].sourceHatRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							default:
								if (sourceType != HardwareElementSourceTypeWithHat.Custom)
								{
									throw new NotImplementedException();
								}
								break;
							}
							axisRange = this.axes[i].sourceAxisRange;
							if (this.axes[i].invert)
							{
								axisRange = InputTools.InvertAxisRange(axisRange);
							}
							return true;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x060020BE RID: 8382 RVA: 0x000934BC File Offset: 0x000916BC
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WindowsUWP_Base.Elements elements = new HardwareJoystickMap.Platform_WindowsUWP_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x060020BF RID: 8383 RVA: 0x000934D8 File Offset: 0x000916D8
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_WindowsUWP_Base.Elements elements = destination as HardwareJoystickMap.Platform_WindowsUWP_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_WindowsUWP_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_WindowsUWP_Base.Button>(this.buttons);
				}

				// Token: 0x04001483 RID: 5251
				public HardwareJoystickMap.Platform_WindowsUWP_Base.Axis[] axes;

				// Token: 0x04001484 RID: 5252
				public HardwareJoystickMap.Platform_WindowsUWP_Base.Button[] buttons;
			}

			// Token: 0x0200030B RID: 779
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Element : IDeepCloneable
			{
				// Token: 0x060020D1 RID: 8401
				public abstract object DeepClone();

				// Token: 0x060020D2 RID: 8402 RVA: 0x00011D31 File Offset: 0x0000FF31
				protected virtual void ImportVars(HardwareJoystickMap.Platform_WindowsUWP_Base.Element source)
				{
				}
			}

			// Token: 0x0200030C RID: 780
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public class Button : HardwareJoystickMap.Platform_WindowsUWP_Base.Element
			{
				// Token: 0x060020D4 RID: 8404 RVA: 0x0002754E File Offset: 0x0002574E
				public Button()
				{
					this.sourceType = HardwareElementSourceTypeWithHat.Button;
				}

				// Token: 0x060020D5 RID: 8405 RVA: 0x0002755D File Offset: 0x0002575D
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WindowsUWP_Base.Button button = new HardwareJoystickMap.Platform_WindowsUWP_Base.Button();
					button.ImportVars(this);
					return button;
				}

				// Token: 0x060020D6 RID: 8406 RVA: 0x000936B4 File Offset: 0x000918B4
				protected override void ImportVars(HardwareJoystickMap.Platform_WindowsUWP_Base.Element source)
				{
					base.ImportVars(source);
					HardwareJoystickMap.Platform_WindowsUWP_Base.Button button = source as HardwareJoystickMap.Platform_WindowsUWP_Base.Button;
					if (button == null)
					{
						return;
					}
					this.elementIdentifier = button.elementIdentifier;
					this.sourceType = button.sourceType;
					this.sourceButton = button.sourceButton;
					this.sourceAxis = button.sourceAxis;
					this.sourceAxisPole = button.sourceAxisPole;
					this.axisDeadZone = button.axisDeadZone;
					this.sourceHat = button.sourceHat;
					this.sourceHatType = button.sourceHatType;
					this.sourceHatDirection = button.sourceHatDirection;
					this.requireMultipleButtons = button.requireMultipleButtons;
					this.requiredButtons = ArrayTools.ShallowCopy<int>(button.requiredButtons);
					this.ignoreIfButtonsActive = button.ignoreIfButtonsActive;
					this.ignoreIfButtonsActiveButtons = ArrayTools.ShallowCopy<int>(button.ignoreIfButtonsActiveButtons);
					this.buttonInfo = MiscTools.DeepClone<HardwareButtonInfo>(button.buttonInfo);
				}

				// Token: 0x0400148F RID: 5263
				public int elementIdentifier;

				// Token: 0x04001490 RID: 5264
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x04001491 RID: 5265
				public int sourceButton;

				// Token: 0x04001492 RID: 5266
				public int sourceAxis;

				// Token: 0x04001493 RID: 5267
				public Pole sourceAxisPole;

				// Token: 0x04001494 RID: 5268
				public float axisDeadZone;

				// Token: 0x04001495 RID: 5269
				public int sourceHat;

				// Token: 0x04001496 RID: 5270
				public HatType sourceHatType;

				// Token: 0x04001497 RID: 5271
				public HatDirection sourceHatDirection;

				// Token: 0x04001498 RID: 5272
				public bool requireMultipleButtons;

				// Token: 0x04001499 RID: 5273
				public int[] requiredButtons;

				// Token: 0x0400149A RID: 5274
				public bool ignoreIfButtonsActive;

				// Token: 0x0400149B RID: 5275
				public int[] ignoreIfButtonsActiveButtons;

				// Token: 0x0400149C RID: 5276
				public HardwareButtonInfo buttonInfo;
			}

			// Token: 0x0200030D RID: 781
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public class Axis : HardwareJoystickMap.Platform_WindowsUWP_Base.Element
			{
				// Token: 0x060020D7 RID: 8407 RVA: 0x0002756B File Offset: 0x0002576B
				public Axis()
				{
					this.sourceType = HardwareElementSourceTypeWithHat.Axis;
				}

				// Token: 0x060020D8 RID: 8408 RVA: 0x0002757A File Offset: 0x0002577A
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WindowsUWP_Base.Axis axis = new HardwareJoystickMap.Platform_WindowsUWP_Base.Axis();
					axis.ImportVars(this);
					return axis;
				}

				// Token: 0x060020D9 RID: 8409 RVA: 0x0009378C File Offset: 0x0009198C
				protected override void ImportVars(HardwareJoystickMap.Platform_WindowsUWP_Base.Element source)
				{
					base.ImportVars(source);
					HardwareJoystickMap.Platform_WindowsUWP_Base.Axis axis = source as HardwareJoystickMap.Platform_WindowsUWP_Base.Axis;
					if (axis == null)
					{
						return;
					}
					this.elementIdentifier = axis.elementIdentifier;
					this.sourceType = axis.sourceType;
					this.sourceAxis = axis.sourceAxis;
					this.sourceAxisRange = axis.sourceAxisRange;
					this.invert = axis.invert;
					this.axisDeadZone = axis.axisDeadZone;
					this.calibrateAxis = axis.calibrateAxis;
					this.axisZero = axis.axisZero;
					this.axisMin = axis.axisMin;
					this.axisMax = axis.axisMax;
					this.axisInfo = MiscTools.DeepClone<HardwareAxisInfo>(axis.axisInfo);
					this.sourceButton = axis.sourceButton;
					this.buttonAxisContribution = axis.buttonAxisContribution;
					this.sourceHat = axis.sourceHat;
					this.sourceHatDirection = axis.sourceHatDirection;
					this.sourceHatRange = axis.sourceHatRange;
					this.alternateCalibrations = MiscTools.DeepClone<HardwareJoystickMap.AxisCalibrationInfoEntry>(axis.alternateCalibrations);
				}

				// Token: 0x0400149D RID: 5277
				public int elementIdentifier;

				// Token: 0x0400149E RID: 5278
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x0400149F RID: 5279
				public int sourceAxis;

				// Token: 0x040014A0 RID: 5280
				public AxisRange sourceAxisRange;

				// Token: 0x040014A1 RID: 5281
				public bool invert;

				// Token: 0x040014A2 RID: 5282
				public float axisDeadZone;

				// Token: 0x040014A3 RID: 5283
				public bool calibrateAxis;

				// Token: 0x040014A4 RID: 5284
				public float axisZero;

				// Token: 0x040014A5 RID: 5285
				public float axisMin;

				// Token: 0x040014A6 RID: 5286
				public float axisMax;

				// Token: 0x040014A7 RID: 5287
				public HardwareJoystickMap.AxisCalibrationInfoEntry[] alternateCalibrations;

				// Token: 0x040014A8 RID: 5288
				public HardwareAxisInfo axisInfo;

				// Token: 0x040014A9 RID: 5289
				public int sourceButton;

				// Token: 0x040014AA RID: 5290
				public Pole buttonAxisContribution;

				// Token: 0x040014AB RID: 5291
				public int sourceHat;

				// Token: 0x040014AC RID: 5292
				public AxisDirection sourceHatDirection;

				// Token: 0x040014AD RID: 5293
				public AxisRange sourceHatRange;
			}

			// Token: 0x0200030E RID: 782
			public enum DeviceType
			{
				// Token: 0x040014AF RID: 5295
				HIDJoystick,
				// Token: 0x040014B0 RID: 5296
				WGIGamepad
			}
		}

		// Token: 0x02000311 RID: 785
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_WindowsUWP : HardwareJoystickMap.Platform_WindowsUWP_Base
		{
			// Token: 0x170006F8 RID: 1784
			// (get) Token: 0x060020EA RID: 8426 RVA: 0x000275E6 File Offset: 0x000257E6
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x060020EB RID: 8427 RVA: 0x00093A64 File Offset: 0x00091C64
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060020EC RID: 8428 RVA: 0x00093AC0 File Offset: 0x00091CC0
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_WindowsUWP platform_WindowsUWP = new HardwareJoystickMap.Platform_WindowsUWP();
				this.CopyVars(platform_WindowsUWP);
				return platform_WindowsUWP;
			}

			// Token: 0x060020ED RID: 8429 RVA: 0x00093ADC File Offset: 0x00091CDC
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_WindowsUWP platform_WindowsUWP = destination as HardwareJoystickMap.Platform_WindowsUWP;
				if (platform_WindowsUWP == null)
				{
					return;
				}
				platform_WindowsUWP.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_WindowsUWP_Base>(this.variants);
			}

			// Token: 0x040014BD RID: 5309
			public HardwareJoystickMap.Platform_WindowsUWP_Base[] variants;
		}

		// Token: 0x02000312 RID: 786
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_Fallback_Base : HardwareJoystickMap.Platform
		{
			// Token: 0x170006F9 RID: 1785
			// (get) Token: 0x060020EF RID: 8431 RVA: 0x000275F6 File Offset: 0x000257F6
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x170006FA RID: 1786
			// (get) Token: 0x060020F0 RID: 8432 RVA: 0x0002760D File Offset: 0x0002580D
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x170006FB RID: 1787
			// (get) Token: 0x060020F1 RID: 8433 RVA: 0x00027624 File Offset: 0x00025824
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.Fallback;
				}
			}

			// Token: 0x170006FC RID: 1788
			// (get) Token: 0x060020F2 RID: 8434 RVA: 0x00027628 File Offset: 0x00025828
			internal HardwareJoystickMap.Platform_Fallback_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x170006FD RID: 1789
			// (get) Token: 0x060020F3 RID: 8435 RVA: 0x0002763F File Offset: 0x0002583F
			internal HardwareJoystickMap.Platform_Fallback_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x170006FE RID: 1790
			// (get) Token: 0x060020F4 RID: 8436 RVA: 0x00027656 File Offset: 0x00025856
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x170006FF RID: 1791
			// (get) Token: 0x060020F5 RID: 8437 RVA: 0x00027684 File Offset: 0x00025884
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x17000700 RID: 1792
			// (get) Token: 0x060020F6 RID: 8438 RVA: 0x0002769B File Offset: 0x0002589B
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x17000701 RID: 1793
			// (get) Token: 0x060020F7 RID: 8439 RVA: 0x000276BC File Offset: 0x000258BC
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x17000702 RID: 1794
			// (get) Token: 0x060020F8 RID: 8440 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060020F9 RID: 8441 RVA: 0x000276C4 File Offset: 0x000258C4
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x060020FA RID: 8442 RVA: 0x000276EB File Offset: 0x000258EB
			internal IEnumerable<HardwareJoystickMap.Platform_Fallback_Base.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060020FB RID: 8443 RVA: 0x000276FB File Offset: 0x000258FB
			internal IEnumerable<HardwareJoystickMap.Platform_Fallback_Base.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060020FC RID: 8444 RVA: 0x00093B0C File Offset: 0x00091D0C
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060020FD RID: 8445 RVA: 0x00093B98 File Offset: 0x00091D98
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060020FE RID: 8446 RVA: 0x00093C20 File Offset: 0x00091E20
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Fallback_Base.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Fallback_Base.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060020FF RID: 8447 RVA: 0x00093CB4 File Offset: 0x00091EB4
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Fallback_Base.Button button in this.IterateButtons())
				{
					buttons[num] = button.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Fallback_Base.Axis axis in this.IterateAxes())
				{
					axes[num] = axis.elementIdentifier;
					num++;
				}
			}

			// Token: 0x06002100 RID: 8448 RVA: 0x00093D6C File Offset: 0x00091F6C
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_Fallback_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x06002101 RID: 8449 RVA: 0x00093E84 File Offset: 0x00092084
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x06002102 RID: 8450 RVA: 0x00093F4C File Offset: 0x0009214C
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x06002103 RID: 8451 RVA: 0x0002770B File Offset: 0x0002590B
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06002104 RID: 8452 RVA: 0x00027723 File Offset: 0x00025923
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06002105 RID: 8453 RVA: 0x00093FA0 File Offset: 0x000921A0
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_Fallback_Base platform_Fallback_Base = new HardwareJoystickMap.Platform_Fallback_Base();
				this.CopyVars(platform_Fallback_Base);
				return platform_Fallback_Base;
			}

			// Token: 0x06002106 RID: 8454 RVA: 0x00093FBC File Offset: 0x000921BC
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				HardwareJoystickMap.Platform_Fallback_Base platform_Fallback_Base = destination as HardwareJoystickMap.Platform_Fallback_Base;
				if (platform_Fallback_Base == null)
				{
					return;
				}
				platform_Fallback_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback_Base.MatchingCriteria>(this.matchingCriteria);
				platform_Fallback_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback_Base.Elements>(this.elements);
			}

			// Token: 0x040014BE RID: 5310
			public HardwareJoystickMap.Platform_Fallback_Base.MatchingCriteria matchingCriteria;

			// Token: 0x040014BF RID: 5311
			public HardwareJoystickMap.Platform_Fallback_Base.Elements elements;

			// Token: 0x02000313 RID: 787
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class MatchingCriteria : HardwareJoystickMap.MatchingCriteria_Base
			{
				// Token: 0x17000703 RID: 1795
				// (get) Token: 0x06002108 RID: 8456 RVA: 0x0002773F File Offset: 0x0002593F
				internal override bool hasData
				{
					get
					{
						return !this.disabled && (this.alwaysMatch || (this.productName != null && this.productName.Length != 0));
					}
				}

				// Token: 0x17000704 RID: 1796
				// (get) Token: 0x06002109 RID: 8457 RVA: 0x00093FF8 File Offset: 0x000921F8
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && (!this.matchUnityVersion || UnityTools.IsUnityVersionInRange(this.matchUnityVersion_min, this.matchUnityVersion_max)) && (!this.matchSysVersion || PlatformTools.IsSysVersionInRange(this.matchSysVersion_min, this.matchSysVersion_max));
					}
				}

				// Token: 0x0600210A RID: 8458 RVA: 0x0009404C File Offset: 0x0009224C
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!this.isAllowed)
					{
						return false;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					string text = bridgedControllerHWInfo.hw_productName;
					if (text == null)
					{
						text = string.Empty;
					}
					text = text.Trim();
					if (this.productName != null)
					{
						for (int i = 0; i < this.productName.Length; i++)
						{
							string text2 = this.productName[i];
							if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text, text2, this.productName_useRegex))
							{
								return true;
							}
						}
					}
					return false;
				}

				// Token: 0x17000705 RID: 1797
				// (get) Token: 0x0600210B RID: 8459 RVA: 0x00012B63 File Offset: 0x00010D63
				internal override int alternateElementCount
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x0600210C RID: 8460 RVA: 0x0001534B File Offset: 0x0001354B
				internal override HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base GetAlternateElementCount(int index)
				{
					return null;
				}

				// Token: 0x0600210D RID: 8461 RVA: 0x00026A95 File Offset: 0x00024C95
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched);
				}

				// Token: 0x0600210E RID: 8462 RVA: 0x000940E0 File Offset: 0x000922E0
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Fallback_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_Fallback_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x0600210F RID: 8463 RVA: 0x000940FC File Offset: 0x000922FC
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Fallback_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_Fallback_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.alwaysMatch = this.alwaysMatch;
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.matchUnityVersion = this.matchUnityVersion;
					matchingCriteria.matchUnityVersion_min = this.matchUnityVersion_min;
					matchingCriteria.matchUnityVersion_max = this.matchUnityVersion_max;
					matchingCriteria.matchSysVersion = this.matchSysVersion;
					matchingCriteria.matchSysVersion_min = this.matchSysVersion_min;
					matchingCriteria.matchSysVersion_max = this.matchSysVersion_max;
				}

				// Token: 0x040014C0 RID: 5312
				public bool alwaysMatch;

				// Token: 0x040014C1 RID: 5313
				public bool productName_useRegex;

				// Token: 0x040014C2 RID: 5314
				public string[] productName;

				// Token: 0x040014C3 RID: 5315
				public bool matchUnityVersion;

				// Token: 0x040014C4 RID: 5316
				public string matchUnityVersion_min;

				// Token: 0x040014C5 RID: 5317
				public string matchUnityVersion_max;

				// Token: 0x040014C6 RID: 5318
				public bool matchSysVersion;

				// Token: 0x040014C7 RID: 5319
				public string matchSysVersion_min;

				// Token: 0x040014C8 RID: 5320
				public string matchSysVersion_max;
			}

			// Token: 0x02000314 RID: 788
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Elements : HardwareJoystickMap.Elements_Base
			{
				// Token: 0x17000706 RID: 1798
				// (get) Token: 0x06002111 RID: 8465 RVA: 0x00027769 File Offset: 0x00025969
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x17000707 RID: 1799
				// (get) Token: 0x06002112 RID: 8466 RVA: 0x0002777D File Offset: 0x0002597D
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x06002113 RID: 8467 RVA: 0x0009418C File Offset: 0x0009238C
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x06002114 RID: 8468 RVA: 0x000941F0 File Offset: 0x000923F0
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					int i = 0;
					while (i < this.axisCount)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							HardwareElementSourceTypeWithHat sourceType = this.axes[i].sourceType;
							if (sourceType == HardwareElementSourceTypeWithHat.Button)
							{
								axisRange = AxisRange.Positive;
								return true;
							}
							if (sourceType == HardwareElementSourceTypeWithHat.Axis || sourceType == HardwareElementSourceTypeWithHat.Custom)
							{
								axisRange = this.axes[i].sourceAxisRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							}
							throw new NotImplementedException();
						}
						else
						{
							i++;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x06002115 RID: 8469 RVA: 0x00094278 File Offset: 0x00092478
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Fallback_Base.Elements elements = new HardwareJoystickMap.Platform_Fallback_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x06002116 RID: 8470 RVA: 0x00094294 File Offset: 0x00092494
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Fallback_Base.Elements elements = destination as HardwareJoystickMap.Platform_Fallback_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_Fallback_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_Fallback_Base.Button>(this.buttons);
				}

				// Token: 0x040014C9 RID: 5321
				public HardwareJoystickMap.Platform_Fallback_Base.Axis[] axes;

				// Token: 0x040014CA RID: 5322
				public HardwareJoystickMap.Platform_Fallback_Base.Button[] buttons;
			}

			// Token: 0x02000315 RID: 789
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public class CustomCalculationSourceData : IDeepCloneable
			{
				// Token: 0x06002118 RID: 8472 RVA: 0x000942D8 File Offset: 0x000924D8
				public object DeepClone()
				{
					return new HardwareJoystickMap.Platform_Fallback_Base.CustomCalculationSourceData
					{
						sourceType = this.sourceType,
						sourceElement = this.sourceElement,
						sourceAxisRange = this.sourceAxisRange,
						deadzone = this.deadzone,
						invert = this.invert
					};
				}

				// Token: 0x040014CB RID: 5323
				public int sourceType;

				// Token: 0x040014CC RID: 5324
				public int sourceElement;

				// Token: 0x040014CD RID: 5325
				public AxisRange sourceAxisRange;

				// Token: 0x040014CE RID: 5326
				public float deadzone;

				// Token: 0x040014CF RID: 5327
				public bool invert;
			}

			// Token: 0x02000316 RID: 790
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Element : IDeepCloneable
			{
				// Token: 0x0600211A RID: 8474
				public abstract object DeepClone();

				// Token: 0x0600211B RID: 8475 RVA: 0x00094328 File Offset: 0x00092528
				protected virtual void CopyVars(HardwareJoystickMap.Platform_Fallback_Base.Element destination)
				{
					if (destination == null)
					{
						return;
					}
					destination.elementIdentifier = this.elementIdentifier;
					destination.sourceType = this.sourceType;
					destination.sourceAxis = this.sourceAxis;
					destination.axisDeadZone = this.axisDeadZone;
					destination.sourceButton = this.sourceButton;
					destination.sourceKeyCode = this.sourceKeyCode;
					destination.customCalculation = this.customCalculation;
					destination.customCalculationSourceData = ArrayTools.DeepClone<HardwareJoystickMap.Platform_Fallback_Base.CustomCalculationSourceData>(this.customCalculationSourceData);
				}

				// Token: 0x040014D0 RID: 5328
				public int elementIdentifier;

				// Token: 0x040014D1 RID: 5329
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x040014D2 RID: 5330
				public UnityAxis sourceAxis;

				// Token: 0x040014D3 RID: 5331
				public float axisDeadZone;

				// Token: 0x040014D4 RID: 5332
				public UnityButton sourceButton;

				// Token: 0x040014D5 RID: 5333
				public KeyCode sourceKeyCode;

				// Token: 0x040014D6 RID: 5334
				public CustomCalculation customCalculation;

				// Token: 0x040014D7 RID: 5335
				public HardwareJoystickMap.Platform_Fallback_Base.CustomCalculationSourceData[] customCalculationSourceData;
			}

			// Token: 0x02000317 RID: 791
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Button : HardwareJoystickMap.Platform_Fallback_Base.Element
			{
				// Token: 0x0600211D RID: 8477 RVA: 0x000943A0 File Offset: 0x000925A0
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Fallback_Base.Button button = new HardwareJoystickMap.Platform_Fallback_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x0600211E RID: 8478 RVA: 0x000943BC File Offset: 0x000925BC
				protected override void CopyVars(HardwareJoystickMap.Platform_Fallback_Base.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Fallback_Base.Button button = destination as HardwareJoystickMap.Platform_Fallback_Base.Button;
					if (button == null)
					{
						return;
					}
					button.sourceAxisPole = this.sourceAxisPole;
					button.unityHat_sourceAxis1 = this.unityHat_sourceAxis1;
					button.unityHat_sourceAxis2 = this.unityHat_sourceAxis2;
					button.unityHat_isActiveAxisValues1 = this.unityHat_isActiveAxisValues1;
					button.unityHat_isActiveAxisValues2 = this.unityHat_isActiveAxisValues2;
					button.unityHat_isActiveAxisValues3 = this.unityHat_isActiveAxisValues3;
					button.unityHat_zeroValues = this.unityHat_zeroValues;
					button.unityHat_checkNeverPressed = this.unityHat_checkNeverPressed;
					button.unityHat_neverPressedZeroValues = this.unityHat_neverPressedZeroValues;
					button.requireMultipleButtons = this.requireMultipleButtons;
					button.requiredButtons = ArrayTools.ShallowCopy<UnityButton>(this.requiredButtons);
					button.ignoreIfButtonsActive = this.ignoreIfButtonsActive;
					button.ignoreIfButtonsActiveButtons = ArrayTools.ShallowCopy<UnityButton>(this.ignoreIfButtonsActiveButtons);
					button.buttonInfo = MiscTools.DeepClone<HardwareButtonInfo>(this.buttonInfo);
				}

				// Token: 0x040014D8 RID: 5336
				public Pole sourceAxisPole;

				// Token: 0x040014D9 RID: 5337
				public UnityAxis unityHat_sourceAxis1;

				// Token: 0x040014DA RID: 5338
				public UnityAxis unityHat_sourceAxis2;

				// Token: 0x040014DB RID: 5339
				public Vector2 unityHat_isActiveAxisValues1;

				// Token: 0x040014DC RID: 5340
				public Vector2 unityHat_isActiveAxisValues2;

				// Token: 0x040014DD RID: 5341
				public Vector2 unityHat_isActiveAxisValues3;

				// Token: 0x040014DE RID: 5342
				public Vector2 unityHat_zeroValues;

				// Token: 0x040014DF RID: 5343
				public bool unityHat_checkNeverPressed;

				// Token: 0x040014E0 RID: 5344
				public Vector2 unityHat_neverPressedZeroValues;

				// Token: 0x040014E1 RID: 5345
				public bool requireMultipleButtons;

				// Token: 0x040014E2 RID: 5346
				public UnityButton[] requiredButtons;

				// Token: 0x040014E3 RID: 5347
				public bool ignoreIfButtonsActive;

				// Token: 0x040014E4 RID: 5348
				public UnityButton[] ignoreIfButtonsActiveButtons;

				// Token: 0x040014E5 RID: 5349
				public HardwareButtonInfo buttonInfo;
			}

			// Token: 0x02000318 RID: 792
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Axis : HardwareJoystickMap.Platform_Fallback_Base.Element
			{
				// Token: 0x06002120 RID: 8480 RVA: 0x00094494 File Offset: 0x00092694
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Fallback_Base.Axis axis = new HardwareJoystickMap.Platform_Fallback_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x06002121 RID: 8481 RVA: 0x000944B0 File Offset: 0x000926B0
				protected override void CopyVars(HardwareJoystickMap.Platform_Fallback_Base.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Fallback_Base.Axis axis = destination as HardwareJoystickMap.Platform_Fallback_Base.Axis;
					if (axis == null)
					{
						return;
					}
					axis.invert = this.invert;
					axis.sourceAxisRange = this.sourceAxisRange;
					axis.buttonAxisContribution = this.buttonAxisContribution;
					axis.calibrateAxis = this.calibrateAxis;
					axis.axisZero = this.axisZero;
					axis.axisMin = this.axisMin;
					axis.axisMax = this.axisMax;
					axis.axisInfo = MiscTools.DeepClone<HardwareAxisInfo>(this.axisInfo);
					axis.alternateCalibrations = MiscTools.DeepClone<HardwareJoystickMap.AxisCalibrationInfoEntry>(this.alternateCalibrations);
				}

				// Token: 0x040014E6 RID: 5350
				public bool invert;

				// Token: 0x040014E7 RID: 5351
				public AxisRange sourceAxisRange;

				// Token: 0x040014E8 RID: 5352
				public Pole buttonAxisContribution;

				// Token: 0x040014E9 RID: 5353
				public bool calibrateAxis;

				// Token: 0x040014EA RID: 5354
				public float axisZero;

				// Token: 0x040014EB RID: 5355
				public float axisMin;

				// Token: 0x040014EC RID: 5356
				public float axisMax;

				// Token: 0x040014ED RID: 5357
				public HardwareJoystickMap.AxisCalibrationInfoEntry[] alternateCalibrations;

				// Token: 0x040014EE RID: 5358
				public HardwareAxisInfo axisInfo;
			}
		}

		// Token: 0x0200031B RID: 795
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_Fallback : HardwareJoystickMap.Platform_Fallback_Base
		{
			// Token: 0x1700070C RID: 1804
			// (get) Token: 0x06002133 RID: 8499 RVA: 0x000277F7 File Offset: 0x000259F7
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x06002134 RID: 8500 RVA: 0x00094710 File Offset: 0x00092910
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06002135 RID: 8501 RVA: 0x0009476C File Offset: 0x0009296C
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_Fallback platform_Fallback = new HardwareJoystickMap.Platform_Fallback();
				this.CopyVars(platform_Fallback);
				return platform_Fallback;
			}

			// Token: 0x06002136 RID: 8502 RVA: 0x00094788 File Offset: 0x00092988
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_Fallback platform_Fallback = destination as HardwareJoystickMap.Platform_Fallback;
				if (platform_Fallback == null)
				{
					return;
				}
				platform_Fallback.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_Fallback_Base>(this.variants);
			}

			// Token: 0x040014F9 RID: 5369
			public HardwareJoystickMap.Platform_Fallback_Base[] variants;
		}

		// Token: 0x0200031C RID: 796
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public abstract class Platform_Custom : HardwareJoystickMap.Platform
		{
			// Token: 0x1700070D RID: 1805
			// (get) Token: 0x06002138 RID: 8504
			internal abstract HardwareJoystickMap.Platform_Custom.Axis[] Axes { get; }

			// Token: 0x1700070E RID: 1806
			// (get) Token: 0x06002139 RID: 8505
			internal abstract HardwareJoystickMap.Platform_Custom.Button[] Buttons { get; }

			// Token: 0x0600213A RID: 8506
			internal abstract IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes();

			// Token: 0x0600213B RID: 8507
			internal abstract IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons();

			// Token: 0x0600213C RID: 8508 RVA: 0x00011D31 File Offset: 0x0000FF31
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
			}

			// Token: 0x0200031D RID: 797
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class MatchingCriteria : HardwareJoystickMap.MatchingCriteria_Base
			{
				// Token: 0x1700070F RID: 1807
				// (get) Token: 0x0600213E RID: 8510 RVA: 0x00027807 File Offset: 0x00025A07
				internal override bool hasData
				{
					get
					{
						return !this.disabled && this.alwaysMatch;
					}
				}

				// Token: 0x17000710 RID: 1808
				// (get) Token: 0x0600213F RID: 8511 RVA: 0x000263B0 File Offset: 0x000245B0
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed;
					}
				}

				// Token: 0x06002140 RID: 8512 RVA: 0x0002781E File Offset: 0x00025A1E
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (this.disabled)
					{
						return false;
					}
					if (!this.isAllowed)
					{
						return false;
					}
					bool flag = this.alwaysMatch;
					return true;
				}

				// Token: 0x17000711 RID: 1809
				// (get) Token: 0x06002141 RID: 8513 RVA: 0x00012B63 File Offset: 0x00010D63
				internal override int alternateElementCount
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x06002142 RID: 8514 RVA: 0x0001534B File Offset: 0x0001354B
				internal override HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base GetAlternateElementCount(int index)
				{
					return null;
				}

				// Token: 0x06002143 RID: 8515 RVA: 0x00026A95 File Offset: 0x00024C95
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched);
				}

				// Token: 0x06002144 RID: 8516 RVA: 0x000947B8 File Offset: 0x000929B8
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Custom.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_Custom.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.alwaysMatch = this.alwaysMatch;
				}

				// Token: 0x040014FA RID: 5370
				public bool alwaysMatch;
			}

			// Token: 0x0200031E RID: 798
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Elements : HardwareJoystickMap.Elements_Base
			{
			}

			// Token: 0x0200031F RID: 799
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public class CustomCalculationSourceData : IDeepCloneable
			{
				// Token: 0x06002147 RID: 8519 RVA: 0x000947E4 File Offset: 0x000929E4
				public virtual object DeepClone()
				{
					return new HardwareJoystickMap.Platform_Custom.CustomCalculationSourceData
					{
						sourceType = this.sourceType,
						sourceAxis = this.sourceAxis,
						sourceButton = this.sourceButton,
						sourceOtherAxis = this.sourceOtherAxis,
						sourceAxisRange = this.sourceAxisRange,
						axisDeadZone = this.axisDeadZone,
						invert = this.invert,
						axisCalibrationType = this.axisCalibrationType,
						axisZero = this.axisZero,
						axisMin = this.axisMin,
						axisMax = this.axisMax
					};
				}

				// Token: 0x040014FB RID: 5371
				public int sourceType;

				// Token: 0x040014FC RID: 5372
				public int sourceAxis;

				// Token: 0x040014FD RID: 5373
				public int sourceButton;

				// Token: 0x040014FE RID: 5374
				public int sourceOtherAxis;

				// Token: 0x040014FF RID: 5375
				public AxisRange sourceAxisRange;

				// Token: 0x04001500 RID: 5376
				public float axisDeadZone;

				// Token: 0x04001501 RID: 5377
				public bool invert;

				// Token: 0x04001502 RID: 5378
				public AxisCalibrationType axisCalibrationType;

				// Token: 0x04001503 RID: 5379
				public float axisZero;

				// Token: 0x04001504 RID: 5380
				public float axisMin;

				// Token: 0x04001505 RID: 5381
				public float axisMax;
			}

			// Token: 0x02000320 RID: 800
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Element : IDeepCloneable
			{
				// Token: 0x06002149 RID: 8521 RVA: 0x0009487C File Offset: 0x00092A7C
				internal virtual void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					destination.elementIdentifier = this.elementIdentifier;
					destination.sourceType = this.sourceType;
					destination.sourceAxis = this.sourceAxis;
					destination.axisDeadZone = this.axisDeadZone;
					destination.sourceButton = this.sourceButton;
					destination.customCalculation = this.customCalculation;
					destination.customCalculationSourceData = ArrayTools.DeepClone<HardwareJoystickMap.Platform_Custom.CustomCalculationSourceData>(this.customCalculationSourceData);
				}

				// Token: 0x0600214A RID: 8522
				public abstract object DeepClone();

				// Token: 0x04001506 RID: 5382
				public int elementIdentifier;

				// Token: 0x04001507 RID: 5383
				public int sourceType;

				// Token: 0x04001508 RID: 5384
				public int sourceAxis;

				// Token: 0x04001509 RID: 5385
				public float axisDeadZone;

				// Token: 0x0400150A RID: 5386
				public int sourceButton;

				// Token: 0x0400150B RID: 5387
				public CustomCalculation customCalculation;

				// Token: 0x0400150C RID: 5388
				public HardwareJoystickMap.Platform_Custom.CustomCalculationSourceData[] customCalculationSourceData;
			}

			// Token: 0x02000321 RID: 801
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Button : HardwareJoystickMap.Platform_Custom.Element
			{
				// Token: 0x0600214C RID: 8524 RVA: 0x000948E4 File Offset: 0x00092AE4
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Custom.Button button = destination as HardwareJoystickMap.Platform_Custom.Button;
					if (button == null)
					{
						return;
					}
					button.sourceAxisPole = this.sourceAxisPole;
					button.requireMultipleButtons = this.requireMultipleButtons;
					button.requiredButtons = ArrayTools.ShallowCopy<int>(this.requiredButtons);
					button.ignoreIfButtonsActive = this.ignoreIfButtonsActive;
					button.ignoreIfButtonsActiveButtons = ArrayTools.ShallowCopy<int>(this.ignoreIfButtonsActiveButtons);
					button.buttonInfo = MiscTools.DeepClone<HardwareButtonInfo>(this.buttonInfo);
				}

				// Token: 0x0400150D RID: 5389
				public Pole sourceAxisPole;

				// Token: 0x0400150E RID: 5390
				public bool requireMultipleButtons;

				// Token: 0x0400150F RID: 5391
				public int[] requiredButtons;

				// Token: 0x04001510 RID: 5392
				public bool ignoreIfButtonsActive;

				// Token: 0x04001511 RID: 5393
				public int[] ignoreIfButtonsActiveButtons;

				// Token: 0x04001512 RID: 5394
				public HardwareButtonInfo buttonInfo;
			}

			// Token: 0x02000322 RID: 802
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Axis : HardwareJoystickMap.Platform_Custom.Element
			{
				// Token: 0x0600214E RID: 8526 RVA: 0x0009495C File Offset: 0x00092B5C
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Custom.Axis axis = destination as HardwareJoystickMap.Platform_Custom.Axis;
					if (axis == null)
					{
						return;
					}
					axis.invert = this.invert;
					axis.sourceAxisRange = this.sourceAxisRange;
					axis.buttonAxisContribution = this.buttonAxisContribution;
					axis.calibrateAxis = this.calibrateAxis;
					axis.axisZero = this.axisZero;
					axis.axisMin = this.axisMin;
					axis.axisMax = this.axisMax;
					axis.axisInfo = MiscTools.DeepClone<HardwareAxisInfo>(this.axisInfo);
					axis.alternateCalibrations = MiscTools.DeepClone<HardwareJoystickMap.AxisCalibrationInfoEntry>(this.alternateCalibrations);
				}

				// Token: 0x04001513 RID: 5395
				public bool invert;

				// Token: 0x04001514 RID: 5396
				public AxisRange sourceAxisRange;

				// Token: 0x04001515 RID: 5397
				public Pole buttonAxisContribution;

				// Token: 0x04001516 RID: 5398
				public bool calibrateAxis;

				// Token: 0x04001517 RID: 5399
				public float axisZero;

				// Token: 0x04001518 RID: 5400
				public float axisMin;

				// Token: 0x04001519 RID: 5401
				public float axisMax;

				// Token: 0x0400151A RID: 5402
				public HardwareJoystickMap.AxisCalibrationInfoEntry[] alternateCalibrations;

				// Token: 0x0400151B RID: 5403
				public HardwareAxisInfo axisInfo;
			}
		}

		// Token: 0x02000323 RID: 803
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_XboxOne_Base : HardwareJoystickMap.Platform_Custom
		{
			// Token: 0x17000712 RID: 1810
			// (get) Token: 0x06002150 RID: 8528 RVA: 0x0002785E File Offset: 0x00025A5E
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x17000713 RID: 1811
			// (get) Token: 0x06002151 RID: 8529 RVA: 0x00027875 File Offset: 0x00025A75
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x17000714 RID: 1812
			// (get) Token: 0x06002152 RID: 8530 RVA: 0x0002788C File Offset: 0x00025A8C
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.XboxOne;
				}
			}

			// Token: 0x17000715 RID: 1813
			// (get) Token: 0x06002153 RID: 8531 RVA: 0x000949F4 File Offset: 0x00092BF4
			internal override HardwareJoystickMap.Platform_Custom.Axis[] Axes
			{
				get
				{
					if (this._axesOrigGame == null)
					{
						HardwareJoystickMap.Platform_XboxOne_Base.Axis[] axes_orig = this.Axes_orig;
						if (axes_orig != null)
						{
							this._axesOrigGame = new HardwareJoystickMap.Platform_Custom.Axis[axes_orig.Length];
							for (int i = 0; i < axes_orig.Length; i++)
							{
								this._axesOrigGame[i] = axes_orig[i];
							}
						}
					}
					return this._axesOrigGame;
				}
			}

			// Token: 0x17000716 RID: 1814
			// (get) Token: 0x06002154 RID: 8532 RVA: 0x00094A40 File Offset: 0x00092C40
			internal override HardwareJoystickMap.Platform_Custom.Button[] Buttons
			{
				get
				{
					if (this._buttonsOrigGame == null)
					{
						HardwareJoystickMap.Platform_XboxOne_Base.Button[] buttons_orig = this.Buttons_orig;
						if (buttons_orig != null)
						{
							this._buttonsOrigGame = new HardwareJoystickMap.Platform_Custom.Button[buttons_orig.Length];
							for (int i = 0; i < buttons_orig.Length; i++)
							{
								this._buttonsOrigGame[i] = buttons_orig[i];
							}
						}
					}
					return this._buttonsOrigGame;
				}
			}

			// Token: 0x17000717 RID: 1815
			// (get) Token: 0x06002155 RID: 8533 RVA: 0x00027890 File Offset: 0x00025A90
			internal HardwareJoystickMap.Platform_XboxOne_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x17000718 RID: 1816
			// (get) Token: 0x06002156 RID: 8534 RVA: 0x000278A7 File Offset: 0x00025AA7
			internal HardwareJoystickMap.Platform_XboxOne_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x17000719 RID: 1817
			// (get) Token: 0x06002157 RID: 8535 RVA: 0x000278BE File Offset: 0x00025ABE
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x1700071A RID: 1818
			// (get) Token: 0x06002158 RID: 8536 RVA: 0x000278EC File Offset: 0x00025AEC
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x1700071B RID: 1819
			// (get) Token: 0x06002159 RID: 8537 RVA: 0x00027903 File Offset: 0x00025B03
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x1700071C RID: 1820
			// (get) Token: 0x0600215A RID: 8538 RVA: 0x00027924 File Offset: 0x00025B24
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x1700071D RID: 1821
			// (get) Token: 0x0600215B RID: 8539 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x0600215C RID: 8540 RVA: 0x0002792C File Offset: 0x00025B2C
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x0600215D RID: 8541 RVA: 0x00027953 File Offset: 0x00025B53
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x0600215E RID: 8542 RVA: 0x00027963 File Offset: 0x00025B63
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x0600215F RID: 8543 RVA: 0x00094A8C File Offset: 0x00092C8C
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x06002160 RID: 8544 RVA: 0x00094B18 File Offset: 0x00092D18
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x06002161 RID: 8545 RVA: 0x00094BA0 File Offset: 0x00092DA0
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_XboxOne_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_XboxOne_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06002162 RID: 8546 RVA: 0x00094C40 File Offset: 0x00092E40
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Button button in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_XboxOne_Base.Button button2 = (HardwareJoystickMap.Platform_XboxOne_Base.Button)button;
					buttons[num] = button2.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Axis axis in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_XboxOne_Base.Axis axis2 = (HardwareJoystickMap.Platform_XboxOne_Base.Axis)axis;
					axes[num] = axis2.elementIdentifier;
					num++;
				}
			}

			// Token: 0x06002163 RID: 8547 RVA: 0x00094D04 File Offset: 0x00092F04
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_XboxOne_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == 1 || axes_orig[i].sourceType == 100)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != 0)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x06002164 RID: 8548 RVA: 0x00094E10 File Offset: 0x00093010
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == 1 || this.Axes_orig[i].sourceType == 100)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != 0)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x06002165 RID: 8549 RVA: 0x00094EC4 File Offset: 0x000930C4
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x06002166 RID: 8550 RVA: 0x00027973 File Offset: 0x00025B73
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06002167 RID: 8551 RVA: 0x0002798B File Offset: 0x00025B8B
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06002168 RID: 8552 RVA: 0x00094F18 File Offset: 0x00093118
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_XboxOne_Base platform_XboxOne_Base = new HardwareJoystickMap.Platform_XboxOne_Base();
				this.CopyVars(platform_XboxOne_Base);
				return platform_XboxOne_Base;
			}

			// Token: 0x06002169 RID: 8553 RVA: 0x00094F34 File Offset: 0x00093134
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_XboxOne_Base platform_XboxOne_Base = destination as HardwareJoystickMap.Platform_XboxOne_Base;
				if (platform_XboxOne_Base == null)
				{
					return;
				}
				platform_XboxOne_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_XboxOne_Base.MatchingCriteria>(this.matchingCriteria);
				platform_XboxOne_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_XboxOne_Base.Elements>(this.elements);
			}

			// Token: 0x0400151C RID: 5404
			public HardwareJoystickMap.Platform_XboxOne_Base.MatchingCriteria matchingCriteria;

			// Token: 0x0400151D RID: 5405
			public HardwareJoystickMap.Platform_XboxOne_Base.Elements elements;

			// Token: 0x0400151E RID: 5406
			private HardwareJoystickMap.Platform_Custom.Axis[] _axesOrigGame;

			// Token: 0x0400151F RID: 5407
			private HardwareJoystickMap.Platform_Custom.Button[] _buttonsOrigGame;

			// Token: 0x02000324 RID: 804
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class MatchingCriteria : HardwareJoystickMap.Platform_Custom.MatchingCriteria
			{
				// Token: 0x1700071E RID: 1822
				// (get) Token: 0x0600216B RID: 8555 RVA: 0x000279AF File Offset: 0x00025BAF
				internal override bool hasData
				{
					get
					{
						return base.hasData || (this.productName != null && this.productName.Length != 0);
					}
				}

				// Token: 0x1700071F RID: 1823
				// (get) Token: 0x0600216C RID: 8556 RVA: 0x000279CF File Offset: 0x00025BCF
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && !this.disabled;
					}
				}

				// Token: 0x0600216D RID: 8557 RVA: 0x00094F78 File Offset: 0x00093178
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					string text = bridgedControllerHWInfo.hw_productName;
					if (text == null)
					{
						text = string.Empty;
					}
					text = text.Trim();
					if (this.productName != null)
					{
						for (int i = 0; i < this.productName.Length; i++)
						{
							string text2 = this.productName[i];
							if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text, text2, this.productName_useRegex))
							{
								return true;
							}
						}
					}
					return false;
				}

				// Token: 0x0600216E RID: 8558 RVA: 0x00095004 File Offset: 0x00093204
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_XboxOne_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_XboxOne_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x0600216F RID: 8559 RVA: 0x00095020 File Offset: 0x00093220
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_XboxOne_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_XboxOne_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
				}

				// Token: 0x04001520 RID: 5408
				public bool productName_useRegex;

				// Token: 0x04001521 RID: 5409
				public string[] productName;
			}

			// Token: 0x02000325 RID: 805
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Elements : HardwareJoystickMap.Platform_Custom.Elements
			{
				// Token: 0x17000720 RID: 1824
				// (get) Token: 0x06002171 RID: 8561 RVA: 0x000279EE File Offset: 0x00025BEE
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x17000721 RID: 1825
				// (get) Token: 0x06002172 RID: 8562 RVA: 0x00027A02 File Offset: 0x00025C02
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x06002173 RID: 8563 RVA: 0x0009505C File Offset: 0x0009325C
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x06002174 RID: 8564 RVA: 0x000950C0 File Offset: 0x000932C0
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					int i = 0;
					while (i < this.axisCount)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							int sourceType = this.axes[i].sourceType;
							if (sourceType == 0)
							{
								axisRange = AxisRange.Positive;
								return true;
							}
							if (sourceType == 1 || sourceType == 100)
							{
								axisRange = this.axes[i].sourceAxisRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							}
							throw new NotImplementedException();
						}
						else
						{
							i++;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x06002175 RID: 8565 RVA: 0x00095148 File Offset: 0x00093348
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_XboxOne_Base.Elements elements = new HardwareJoystickMap.Platform_XboxOne_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x06002176 RID: 8566 RVA: 0x00095164 File Offset: 0x00093364
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_XboxOne_Base.Elements elements = destination as HardwareJoystickMap.Platform_XboxOne_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_XboxOne_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_XboxOne_Base.Button>(this.buttons);
				}

				// Token: 0x04001522 RID: 5410
				public HardwareJoystickMap.Platform_XboxOne_Base.Axis[] axes;

				// Token: 0x04001523 RID: 5411
				public HardwareJoystickMap.Platform_XboxOne_Base.Button[] buttons;
			}

			// Token: 0x02000326 RID: 806
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Button : HardwareJoystickMap.Platform_Custom.Button
			{
				// Token: 0x06002178 RID: 8568 RVA: 0x000951A8 File Offset: 0x000933A8
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_XboxOne_Base.Button button = new HardwareJoystickMap.Platform_XboxOne_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x06002179 RID: 8569 RVA: 0x00027A1E File Offset: 0x00025C1E
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_XboxOne_Base.Button button = destination as HardwareJoystickMap.Platform_XboxOne_Base.Button;
				}
			}

			// Token: 0x02000327 RID: 807
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Axis : HardwareJoystickMap.Platform_Custom.Axis
			{
				// Token: 0x0600217B RID: 8571 RVA: 0x000951C4 File Offset: 0x000933C4
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_XboxOne_Base.Axis axis = new HardwareJoystickMap.Platform_XboxOne_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x0600217C RID: 8572 RVA: 0x00027A36 File Offset: 0x00025C36
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_XboxOne_Base.Axis axis = destination as HardwareJoystickMap.Platform_XboxOne_Base.Axis;
				}
			}
		}

		// Token: 0x0200032A RID: 810
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_XboxOne : HardwareJoystickMap.Platform_XboxOne_Base
		{
			// Token: 0x17000726 RID: 1830
			// (get) Token: 0x0600218E RID: 8590 RVA: 0x00027AAC File Offset: 0x00025CAC
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x0600218F RID: 8591 RVA: 0x000953A8 File Offset: 0x000935A8
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06002190 RID: 8592 RVA: 0x00095404 File Offset: 0x00093604
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_XboxOne platform_XboxOne = new HardwareJoystickMap.Platform_XboxOne();
				this.CopyVars(platform_XboxOne);
				return platform_XboxOne;
			}

			// Token: 0x06002191 RID: 8593 RVA: 0x00095420 File Offset: 0x00093620
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_XboxOne platform_XboxOne = destination as HardwareJoystickMap.Platform_XboxOne;
				if (platform_XboxOne == null)
				{
					return;
				}
				platform_XboxOne.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_XboxOne_Base>(this.variants);
			}

			// Token: 0x0400152E RID: 5422
			public HardwareJoystickMap.Platform_XboxOne_Base[] variants;
		}

		// Token: 0x0200032B RID: 811
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_PS4_Base : HardwareJoystickMap.Platform_Custom
		{
			// Token: 0x17000727 RID: 1831
			// (get) Token: 0x06002193 RID: 8595 RVA: 0x00027ABC File Offset: 0x00025CBC
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x17000728 RID: 1832
			// (get) Token: 0x06002194 RID: 8596 RVA: 0x00027AD3 File Offset: 0x00025CD3
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x17000729 RID: 1833
			// (get) Token: 0x06002195 RID: 8597 RVA: 0x00027AEA File Offset: 0x00025CEA
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.PS4;
				}
			}

			// Token: 0x1700072A RID: 1834
			// (get) Token: 0x06002196 RID: 8598 RVA: 0x00095450 File Offset: 0x00093650
			internal override HardwareJoystickMap.Platform_Custom.Axis[] Axes
			{
				get
				{
					if (this._axesOrigGame == null)
					{
						HardwareJoystickMap.Platform_PS4_Base.Axis[] axes_orig = this.Axes_orig;
						if (axes_orig != null)
						{
							this._axesOrigGame = new HardwareJoystickMap.Platform_Custom.Axis[axes_orig.Length];
							for (int i = 0; i < axes_orig.Length; i++)
							{
								this._axesOrigGame[i] = axes_orig[i];
							}
						}
					}
					return this._axesOrigGame;
				}
			}

			// Token: 0x1700072B RID: 1835
			// (get) Token: 0x06002197 RID: 8599 RVA: 0x0009549C File Offset: 0x0009369C
			internal override HardwareJoystickMap.Platform_Custom.Button[] Buttons
			{
				get
				{
					if (this._buttonsOrigGame == null)
					{
						HardwareJoystickMap.Platform_PS4_Base.Button[] buttons_orig = this.Buttons_orig;
						if (buttons_orig != null)
						{
							this._buttonsOrigGame = new HardwareJoystickMap.Platform_Custom.Button[buttons_orig.Length];
							for (int i = 0; i < buttons_orig.Length; i++)
							{
								this._buttonsOrigGame[i] = buttons_orig[i];
							}
						}
					}
					return this._buttonsOrigGame;
				}
			}

			// Token: 0x1700072C RID: 1836
			// (get) Token: 0x06002198 RID: 8600 RVA: 0x00027AEE File Offset: 0x00025CEE
			internal HardwareJoystickMap.Platform_PS4_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x1700072D RID: 1837
			// (get) Token: 0x06002199 RID: 8601 RVA: 0x00027B05 File Offset: 0x00025D05
			internal HardwareJoystickMap.Platform_PS4_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x1700072E RID: 1838
			// (get) Token: 0x0600219A RID: 8602 RVA: 0x00027B1C File Offset: 0x00025D1C
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x1700072F RID: 1839
			// (get) Token: 0x0600219B RID: 8603 RVA: 0x00027B4A File Offset: 0x00025D4A
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x17000730 RID: 1840
			// (get) Token: 0x0600219C RID: 8604 RVA: 0x00027B61 File Offset: 0x00025D61
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x17000731 RID: 1841
			// (get) Token: 0x0600219D RID: 8605 RVA: 0x00027B82 File Offset: 0x00025D82
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x17000732 RID: 1842
			// (get) Token: 0x0600219E RID: 8606 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x0600219F RID: 8607 RVA: 0x00027B8A File Offset: 0x00025D8A
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x060021A0 RID: 8608 RVA: 0x00027BB1 File Offset: 0x00025DB1
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060021A1 RID: 8609 RVA: 0x00027BC1 File Offset: 0x00025DC1
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060021A2 RID: 8610 RVA: 0x000954E8 File Offset: 0x000936E8
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060021A3 RID: 8611 RVA: 0x00095574 File Offset: 0x00093774
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060021A4 RID: 8612 RVA: 0x000955FC File Offset: 0x000937FC
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_PS4_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_PS4_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060021A5 RID: 8613 RVA: 0x0009569C File Offset: 0x0009389C
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Button button in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_PS4_Base.Button button2 = (HardwareJoystickMap.Platform_PS4_Base.Button)button;
					buttons[num] = button2.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Axis axis in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_PS4_Base.Axis axis2 = (HardwareJoystickMap.Platform_PS4_Base.Axis)axis;
					axes[num] = axis2.elementIdentifier;
					num++;
				}
			}

			// Token: 0x060021A6 RID: 8614 RVA: 0x00095760 File Offset: 0x00093960
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_PS4_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == 1 || axes_orig[i].sourceType == 100)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != 0)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x060021A7 RID: 8615 RVA: 0x0009586C File Offset: 0x00093A6C
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == 1 || this.Axes_orig[i].sourceType == 100)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != 0)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x060021A8 RID: 8616 RVA: 0x00095920 File Offset: 0x00093B20
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x060021A9 RID: 8617 RVA: 0x00027BD1 File Offset: 0x00025DD1
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x060021AA RID: 8618 RVA: 0x00027BE9 File Offset: 0x00025DE9
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x060021AB RID: 8619 RVA: 0x00095974 File Offset: 0x00093B74
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_PS4_Base platform_PS4_Base = new HardwareJoystickMap.Platform_PS4_Base();
				this.CopyVars(platform_PS4_Base);
				return platform_PS4_Base;
			}

			// Token: 0x060021AC RID: 8620 RVA: 0x00095990 File Offset: 0x00093B90
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_PS4_Base platform_PS4_Base = destination as HardwareJoystickMap.Platform_PS4_Base;
				if (platform_PS4_Base == null)
				{
					return;
				}
				platform_PS4_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_PS4_Base.MatchingCriteria>(this.matchingCriteria);
				platform_PS4_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_PS4_Base.Elements>(this.elements);
			}

			// Token: 0x0400152F RID: 5423
			public HardwareJoystickMap.Platform_PS4_Base.MatchingCriteria matchingCriteria;

			// Token: 0x04001530 RID: 5424
			public HardwareJoystickMap.Platform_PS4_Base.Elements elements;

			// Token: 0x04001531 RID: 5425
			private HardwareJoystickMap.Platform_Custom.Axis[] _axesOrigGame;

			// Token: 0x04001532 RID: 5426
			private HardwareJoystickMap.Platform_Custom.Button[] _buttonsOrigGame;

			// Token: 0x0200032C RID: 812
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class MatchingCriteria : HardwareJoystickMap.Platform_Custom.MatchingCriteria
			{
				// Token: 0x17000733 RID: 1843
				// (get) Token: 0x060021AE RID: 8622 RVA: 0x00027C05 File Offset: 0x00025E05
				internal override bool hasData
				{
					get
					{
						return base.hasData || (this.productName != null && this.productName.Length != 0);
					}
				}

				// Token: 0x17000734 RID: 1844
				// (get) Token: 0x060021AF RID: 8623 RVA: 0x000279CF File Offset: 0x00025BCF
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && !this.disabled;
					}
				}

				// Token: 0x060021B0 RID: 8624 RVA: 0x000959D4 File Offset: 0x00093BD4
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					string text = bridgedControllerHWInfo.hw_productName;
					if (text == null)
					{
						text = string.Empty;
					}
					text = text.Trim();
					if (this.productName != null)
					{
						for (int i = 0; i < this.productName.Length; i++)
						{
							string text2 = this.productName[i];
							if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text, text2, this.productName_useRegex))
							{
								return true;
							}
						}
					}
					return false;
				}

				// Token: 0x060021B1 RID: 8625 RVA: 0x00095A60 File Offset: 0x00093C60
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_PS4_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_PS4_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x060021B2 RID: 8626 RVA: 0x00095A7C File Offset: 0x00093C7C
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_PS4_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_PS4_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
				}

				// Token: 0x04001533 RID: 5427
				public bool productName_useRegex;

				// Token: 0x04001534 RID: 5428
				public string[] productName;
			}

			// Token: 0x0200032D RID: 813
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Elements : HardwareJoystickMap.Platform_Custom.Elements
			{
				// Token: 0x17000735 RID: 1845
				// (get) Token: 0x060021B4 RID: 8628 RVA: 0x00027C25 File Offset: 0x00025E25
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x17000736 RID: 1846
				// (get) Token: 0x060021B5 RID: 8629 RVA: 0x00027C39 File Offset: 0x00025E39
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x060021B6 RID: 8630 RVA: 0x00095AB8 File Offset: 0x00093CB8
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x060021B7 RID: 8631 RVA: 0x00095B1C File Offset: 0x00093D1C
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					int i = 0;
					while (i < this.axisCount)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							int sourceType = this.axes[i].sourceType;
							if (sourceType == 0)
							{
								axisRange = AxisRange.Positive;
								return true;
							}
							if (sourceType == 1 || sourceType == 100)
							{
								axisRange = this.axes[i].sourceAxisRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							}
							throw new NotImplementedException();
						}
						else
						{
							i++;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x060021B8 RID: 8632 RVA: 0x00095BA4 File Offset: 0x00093DA4
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_PS4_Base.Elements elements = new HardwareJoystickMap.Platform_PS4_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x060021B9 RID: 8633 RVA: 0x00095BC0 File Offset: 0x00093DC0
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_PS4_Base.Elements elements = destination as HardwareJoystickMap.Platform_PS4_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_PS4_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_PS4_Base.Button>(this.buttons);
				}

				// Token: 0x04001535 RID: 5429
				public HardwareJoystickMap.Platform_PS4_Base.Axis[] axes;

				// Token: 0x04001536 RID: 5430
				public HardwareJoystickMap.Platform_PS4_Base.Button[] buttons;
			}

			// Token: 0x0200032E RID: 814
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Button : HardwareJoystickMap.Platform_Custom.Button
			{
				// Token: 0x060021BB RID: 8635 RVA: 0x00095C04 File Offset: 0x00093E04
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_PS4_Base.Button button = new HardwareJoystickMap.Platform_PS4_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x060021BC RID: 8636 RVA: 0x00027C4D File Offset: 0x00025E4D
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_PS4_Base.Button button = destination as HardwareJoystickMap.Platform_PS4_Base.Button;
				}
			}

			// Token: 0x0200032F RID: 815
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Axis : HardwareJoystickMap.Platform_Custom.Axis
			{
				// Token: 0x060021BE RID: 8638 RVA: 0x00095C20 File Offset: 0x00093E20
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_PS4_Base.Axis axis = new HardwareJoystickMap.Platform_PS4_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x060021BF RID: 8639 RVA: 0x00027C5D File Offset: 0x00025E5D
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_PS4_Base.Axis axis = destination as HardwareJoystickMap.Platform_PS4_Base.Axis;
				}
			}
		}

		// Token: 0x02000332 RID: 818
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_PS4 : HardwareJoystickMap.Platform_PS4_Base
		{
			// Token: 0x1700073B RID: 1851
			// (get) Token: 0x060021D1 RID: 8657 RVA: 0x00027CCB File Offset: 0x00025ECB
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x060021D2 RID: 8658 RVA: 0x00095E04 File Offset: 0x00094004
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060021D3 RID: 8659 RVA: 0x00095E60 File Offset: 0x00094060
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_PS4 platform_PS = new HardwareJoystickMap.Platform_PS4();
				this.CopyVars(platform_PS);
				return platform_PS;
			}

			// Token: 0x060021D4 RID: 8660 RVA: 0x00095E7C File Offset: 0x0009407C
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_PS4 platform_PS = destination as HardwareJoystickMap.Platform_PS4;
				if (platform_PS == null)
				{
					return;
				}
				platform_PS.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_PS4_Base>(this.variants);
			}

			// Token: 0x04001541 RID: 5441
			public HardwareJoystickMap.Platform_PS4_Base[] variants;
		}

		// Token: 0x02000333 RID: 819
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_NintendoSwitch_Base : HardwareJoystickMap.Platform_Custom
		{
			// Token: 0x1700073C RID: 1852
			// (get) Token: 0x060021D6 RID: 8662 RVA: 0x00027CDB File Offset: 0x00025EDB
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x1700073D RID: 1853
			// (get) Token: 0x060021D7 RID: 8663 RVA: 0x00027CF2 File Offset: 0x00025EF2
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x1700073E RID: 1854
			// (get) Token: 0x060021D8 RID: 8664 RVA: 0x00027D09 File Offset: 0x00025F09
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.NintendoSwitch;
				}
			}

			// Token: 0x1700073F RID: 1855
			// (get) Token: 0x060021D9 RID: 8665 RVA: 0x00095EAC File Offset: 0x000940AC
			internal override HardwareJoystickMap.Platform_Custom.Axis[] Axes
			{
				get
				{
					if (this._axesOrigGame == null)
					{
						HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis[] axes_orig = this.Axes_orig;
						if (axes_orig != null)
						{
							this._axesOrigGame = new HardwareJoystickMap.Platform_Custom.Axis[axes_orig.Length];
							for (int i = 0; i < axes_orig.Length; i++)
							{
								this._axesOrigGame[i] = axes_orig[i];
							}
						}
					}
					return this._axesOrigGame;
				}
			}

			// Token: 0x17000740 RID: 1856
			// (get) Token: 0x060021DA RID: 8666 RVA: 0x00095EF8 File Offset: 0x000940F8
			internal override HardwareJoystickMap.Platform_Custom.Button[] Buttons
			{
				get
				{
					if (this._buttonsOrigGame == null)
					{
						HardwareJoystickMap.Platform_NintendoSwitch_Base.Button[] buttons_orig = this.Buttons_orig;
						if (buttons_orig != null)
						{
							this._buttonsOrigGame = new HardwareJoystickMap.Platform_Custom.Button[buttons_orig.Length];
							for (int i = 0; i < buttons_orig.Length; i++)
							{
								this._buttonsOrigGame[i] = buttons_orig[i];
							}
						}
					}
					return this._buttonsOrigGame;
				}
			}

			// Token: 0x17000741 RID: 1857
			// (get) Token: 0x060021DB RID: 8667 RVA: 0x00027D0D File Offset: 0x00025F0D
			internal HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x17000742 RID: 1858
			// (get) Token: 0x060021DC RID: 8668 RVA: 0x00027D24 File Offset: 0x00025F24
			internal HardwareJoystickMap.Platform_NintendoSwitch_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x17000743 RID: 1859
			// (get) Token: 0x060021DD RID: 8669 RVA: 0x00027D3B File Offset: 0x00025F3B
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x17000744 RID: 1860
			// (get) Token: 0x060021DE RID: 8670 RVA: 0x00027D69 File Offset: 0x00025F69
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x17000745 RID: 1861
			// (get) Token: 0x060021DF RID: 8671 RVA: 0x00027D80 File Offset: 0x00025F80
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x17000746 RID: 1862
			// (get) Token: 0x060021E0 RID: 8672 RVA: 0x00027DA1 File Offset: 0x00025FA1
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x17000747 RID: 1863
			// (get) Token: 0x060021E1 RID: 8673 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060021E2 RID: 8674 RVA: 0x00027DA9 File Offset: 0x00025FA9
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x060021E3 RID: 8675 RVA: 0x00027DD0 File Offset: 0x00025FD0
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060021E4 RID: 8676 RVA: 0x00027DE0 File Offset: 0x00025FE0
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060021E5 RID: 8677 RVA: 0x00095F44 File Offset: 0x00094144
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060021E6 RID: 8678 RVA: 0x00095FD0 File Offset: 0x000941D0
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060021E7 RID: 8679 RVA: 0x00096058 File Offset: 0x00094258
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_NintendoSwitch_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060021E8 RID: 8680 RVA: 0x000960F8 File Offset: 0x000942F8
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Button button in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_NintendoSwitch_Base.Button button2 = (HardwareJoystickMap.Platform_NintendoSwitch_Base.Button)button;
					buttons[num] = button2.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Axis axis in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis axis2 = (HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis)axis;
					axes[num] = axis2.elementIdentifier;
					num++;
				}
			}

			// Token: 0x060021E9 RID: 8681 RVA: 0x000961BC File Offset: 0x000943BC
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == 1 || axes_orig[i].sourceType == 100)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != 0)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x060021EA RID: 8682 RVA: 0x000962C8 File Offset: 0x000944C8
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == 1 || this.Axes_orig[i].sourceType == 100)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != 0)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x060021EB RID: 8683 RVA: 0x0009637C File Offset: 0x0009457C
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x060021EC RID: 8684 RVA: 0x00027DF0 File Offset: 0x00025FF0
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x060021ED RID: 8685 RVA: 0x00027E08 File Offset: 0x00026008
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x060021EE RID: 8686 RVA: 0x000963D0 File Offset: 0x000945D0
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_NintendoSwitch_Base platform_NintendoSwitch_Base = new HardwareJoystickMap.Platform_NintendoSwitch_Base();
				this.CopyVars(platform_NintendoSwitch_Base);
				return platform_NintendoSwitch_Base;
			}

			// Token: 0x060021EF RID: 8687 RVA: 0x000963EC File Offset: 0x000945EC
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_NintendoSwitch_Base platform_NintendoSwitch_Base = destination as HardwareJoystickMap.Platform_NintendoSwitch_Base;
				if (platform_NintendoSwitch_Base == null)
				{
					return;
				}
				platform_NintendoSwitch_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_NintendoSwitch_Base.MatchingCriteria>(this.matchingCriteria);
				platform_NintendoSwitch_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_NintendoSwitch_Base.Elements>(this.elements);
			}

			// Token: 0x04001542 RID: 5442
			public HardwareJoystickMap.Platform_NintendoSwitch_Base.MatchingCriteria matchingCriteria;

			// Token: 0x04001543 RID: 5443
			public HardwareJoystickMap.Platform_NintendoSwitch_Base.Elements elements;

			// Token: 0x04001544 RID: 5444
			private HardwareJoystickMap.Platform_Custom.Axis[] _axesOrigGame;

			// Token: 0x04001545 RID: 5445
			private HardwareJoystickMap.Platform_Custom.Button[] _buttonsOrigGame;

			// Token: 0x02000334 RID: 820
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class MatchingCriteria : HardwareJoystickMap.Platform_Custom.MatchingCriteria
			{
				// Token: 0x17000748 RID: 1864
				// (get) Token: 0x060021F1 RID: 8689 RVA: 0x00027E24 File Offset: 0x00026024
				internal override bool hasData
				{
					get
					{
						return base.hasData || (this.productName != null && this.productName.Length != 0);
					}
				}

				// Token: 0x17000749 RID: 1865
				// (get) Token: 0x060021F2 RID: 8690 RVA: 0x000279CF File Offset: 0x00025BCF
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && !this.disabled;
					}
				}

				// Token: 0x060021F3 RID: 8691 RVA: 0x00096430 File Offset: 0x00094630
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					string text = bridgedControllerHWInfo.hw_productName;
					if (text == null)
					{
						text = string.Empty;
					}
					text = text.Trim();
					if (this.productName != null)
					{
						for (int i = 0; i < this.productName.Length; i++)
						{
							string text2 = this.productName[i];
							if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text, text2, this.productName_useRegex))
							{
								return true;
							}
						}
					}
					return false;
				}

				// Token: 0x060021F4 RID: 8692 RVA: 0x000964BC File Offset: 0x000946BC
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_NintendoSwitch_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_NintendoSwitch_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x060021F5 RID: 8693 RVA: 0x000964D8 File Offset: 0x000946D8
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_NintendoSwitch_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_NintendoSwitch_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
				}

				// Token: 0x04001546 RID: 5446
				public bool productName_useRegex;

				// Token: 0x04001547 RID: 5447
				public string[] productName;
			}

			// Token: 0x02000335 RID: 821
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Elements : HardwareJoystickMap.Platform_Custom.Elements
			{
				// Token: 0x1700074A RID: 1866
				// (get) Token: 0x060021F7 RID: 8695 RVA: 0x00027E44 File Offset: 0x00026044
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x1700074B RID: 1867
				// (get) Token: 0x060021F8 RID: 8696 RVA: 0x00027E58 File Offset: 0x00026058
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x060021F9 RID: 8697 RVA: 0x00096514 File Offset: 0x00094714
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x060021FA RID: 8698 RVA: 0x00096578 File Offset: 0x00094778
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					int i = 0;
					while (i < this.axisCount)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							int sourceType = this.axes[i].sourceType;
							if (sourceType == 0)
							{
								axisRange = AxisRange.Positive;
								return true;
							}
							if (sourceType == 1 || sourceType == 100)
							{
								axisRange = this.axes[i].sourceAxisRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							}
							throw new NotImplementedException();
						}
						else
						{
							i++;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x060021FB RID: 8699 RVA: 0x00096600 File Offset: 0x00094800
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_NintendoSwitch_Base.Elements elements = new HardwareJoystickMap.Platform_NintendoSwitch_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x060021FC RID: 8700 RVA: 0x0009661C File Offset: 0x0009481C
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_NintendoSwitch_Base.Elements elements = destination as HardwareJoystickMap.Platform_NintendoSwitch_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_NintendoSwitch_Base.Button>(this.buttons);
				}

				// Token: 0x04001548 RID: 5448
				public HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis[] axes;

				// Token: 0x04001549 RID: 5449
				public HardwareJoystickMap.Platform_NintendoSwitch_Base.Button[] buttons;
			}

			// Token: 0x02000336 RID: 822
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Button : HardwareJoystickMap.Platform_Custom.Button
			{
				// Token: 0x060021FE RID: 8702 RVA: 0x00096660 File Offset: 0x00094860
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_NintendoSwitch_Base.Button button = new HardwareJoystickMap.Platform_NintendoSwitch_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x060021FF RID: 8703 RVA: 0x00027E6C File Offset: 0x0002606C
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_NintendoSwitch_Base.Button button = destination as HardwareJoystickMap.Platform_NintendoSwitch_Base.Button;
				}
			}

			// Token: 0x02000337 RID: 823
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Axis : HardwareJoystickMap.Platform_Custom.Axis
			{
				// Token: 0x06002201 RID: 8705 RVA: 0x0009667C File Offset: 0x0009487C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis axis = new HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x06002202 RID: 8706 RVA: 0x00027E7C File Offset: 0x0002607C
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis axis = destination as HardwareJoystickMap.Platform_NintendoSwitch_Base.Axis;
				}
			}
		}

		// Token: 0x0200033A RID: 826
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_NintendoSwitch : HardwareJoystickMap.Platform_NintendoSwitch_Base
		{
			// Token: 0x17000750 RID: 1872
			// (get) Token: 0x06002214 RID: 8724 RVA: 0x00027EEA File Offset: 0x000260EA
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x06002215 RID: 8725 RVA: 0x00096860 File Offset: 0x00094A60
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06002216 RID: 8726 RVA: 0x000968BC File Offset: 0x00094ABC
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_NintendoSwitch platform_NintendoSwitch = new HardwareJoystickMap.Platform_NintendoSwitch();
				this.CopyVars(platform_NintendoSwitch);
				return platform_NintendoSwitch;
			}

			// Token: 0x06002217 RID: 8727 RVA: 0x000968D8 File Offset: 0x00094AD8
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_NintendoSwitch platform_NintendoSwitch = destination as HardwareJoystickMap.Platform_NintendoSwitch;
				if (platform_NintendoSwitch == null)
				{
					return;
				}
				platform_NintendoSwitch.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_NintendoSwitch_Base>(this.variants);
			}

			// Token: 0x04001554 RID: 5460
			public HardwareJoystickMap.Platform_NintendoSwitch_Base[] variants;
		}

		// Token: 0x0200033B RID: 827
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_Stadia_Base : HardwareJoystickMap.Platform_Custom
		{
			// Token: 0x17000751 RID: 1873
			// (get) Token: 0x06002219 RID: 8729 RVA: 0x00027EFA File Offset: 0x000260FA
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x17000752 RID: 1874
			// (get) Token: 0x0600221A RID: 8730 RVA: 0x00027F11 File Offset: 0x00026111
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x17000753 RID: 1875
			// (get) Token: 0x0600221B RID: 8731 RVA: 0x00027F28 File Offset: 0x00026128
			public override string controllerNameOverride
			{
				get
				{
					return this.controllerName;
				}
			}

			// Token: 0x17000754 RID: 1876
			// (get) Token: 0x0600221C RID: 8732 RVA: 0x00027F30 File Offset: 0x00026130
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.Stadia;
				}
			}

			// Token: 0x17000755 RID: 1877
			// (get) Token: 0x0600221D RID: 8733 RVA: 0x00096908 File Offset: 0x00094B08
			internal override HardwareJoystickMap.Platform_Custom.Axis[] Axes
			{
				get
				{
					if (this._axesOrigGame == null)
					{
						HardwareJoystickMap.Platform_Stadia_Base.Axis[] axes_orig = this.Axes_orig;
						if (axes_orig != null)
						{
							this._axesOrigGame = new HardwareJoystickMap.Platform_Custom.Axis[axes_orig.Length];
							for (int i = 0; i < axes_orig.Length; i++)
							{
								this._axesOrigGame[i] = axes_orig[i];
							}
						}
					}
					return this._axesOrigGame;
				}
			}

			// Token: 0x17000756 RID: 1878
			// (get) Token: 0x0600221E RID: 8734 RVA: 0x00096954 File Offset: 0x00094B54
			internal override HardwareJoystickMap.Platform_Custom.Button[] Buttons
			{
				get
				{
					if (this._buttonsOrigGame == null)
					{
						HardwareJoystickMap.Platform_Stadia_Base.Button[] buttons_orig = this.Buttons_orig;
						if (buttons_orig != null)
						{
							this._buttonsOrigGame = new HardwareJoystickMap.Platform_Custom.Button[buttons_orig.Length];
							for (int i = 0; i < buttons_orig.Length; i++)
							{
								this._buttonsOrigGame[i] = buttons_orig[i];
							}
						}
					}
					return this._buttonsOrigGame;
				}
			}

			// Token: 0x17000757 RID: 1879
			// (get) Token: 0x0600221F RID: 8735 RVA: 0x00027F34 File Offset: 0x00026134
			internal HardwareJoystickMap.Platform_Stadia_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x17000758 RID: 1880
			// (get) Token: 0x06002220 RID: 8736 RVA: 0x00027F4B File Offset: 0x0002614B
			internal HardwareJoystickMap.Platform_Stadia_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x17000759 RID: 1881
			// (get) Token: 0x06002221 RID: 8737 RVA: 0x00027F62 File Offset: 0x00026162
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x1700075A RID: 1882
			// (get) Token: 0x06002222 RID: 8738 RVA: 0x00027F90 File Offset: 0x00026190
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x1700075B RID: 1883
			// (get) Token: 0x06002223 RID: 8739 RVA: 0x00027FA7 File Offset: 0x000261A7
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x1700075C RID: 1884
			// (get) Token: 0x06002224 RID: 8740 RVA: 0x00027FC8 File Offset: 0x000261C8
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x1700075D RID: 1885
			// (get) Token: 0x06002225 RID: 8741 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06002226 RID: 8742 RVA: 0x00027FD0 File Offset: 0x000261D0
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x06002227 RID: 8743 RVA: 0x00027FF7 File Offset: 0x000261F7
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x06002228 RID: 8744 RVA: 0x00028007 File Offset: 0x00026207
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x06002229 RID: 8745 RVA: 0x000969A0 File Offset: 0x00094BA0
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x0600222A RID: 8746 RVA: 0x00096A2C File Offset: 0x00094C2C
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x0600222B RID: 8747 RVA: 0x00096AB4 File Offset: 0x00094CB4
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_Stadia_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_Stadia_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0600222C RID: 8748 RVA: 0x00096B54 File Offset: 0x00094D54
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Button button in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_Stadia_Base.Button button2 = (HardwareJoystickMap.Platform_Stadia_Base.Button)button;
					buttons[num] = button2.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Axis axis in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_Stadia_Base.Axis axis2 = (HardwareJoystickMap.Platform_Stadia_Base.Axis)axis;
					axes[num] = axis2.elementIdentifier;
					num++;
				}
			}

			// Token: 0x0600222D RID: 8749 RVA: 0x00096C18 File Offset: 0x00094E18
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_Stadia_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == 1 || axes_orig[i].sourceType == 100)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != 0)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x0600222E RID: 8750 RVA: 0x00096D24 File Offset: 0x00094F24
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == 1 || this.Axes_orig[i].sourceType == 100)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != 0)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x0600222F RID: 8751 RVA: 0x00096DD8 File Offset: 0x00094FD8
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x06002230 RID: 8752 RVA: 0x00028017 File Offset: 0x00026217
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06002231 RID: 8753 RVA: 0x0002802F File Offset: 0x0002622F
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06002232 RID: 8754 RVA: 0x00096E2C File Offset: 0x0009502C
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_Stadia_Base platform_Stadia_Base = new HardwareJoystickMap.Platform_Stadia_Base();
				this.CopyVars(platform_Stadia_Base);
				return platform_Stadia_Base;
			}

			// Token: 0x06002233 RID: 8755 RVA: 0x00096E48 File Offset: 0x00095048
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_Stadia_Base platform_Stadia_Base = destination as HardwareJoystickMap.Platform_Stadia_Base;
				if (platform_Stadia_Base == null)
				{
					return;
				}
				platform_Stadia_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_Stadia_Base.MatchingCriteria>(this.matchingCriteria);
				platform_Stadia_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_Stadia_Base.Elements>(this.elements);
				platform_Stadia_Base.controllerName = this.controllerName;
			}

			// Token: 0x04001555 RID: 5461
			public HardwareJoystickMap.Platform_Stadia_Base.MatchingCriteria matchingCriteria;

			// Token: 0x04001556 RID: 5462
			public HardwareJoystickMap.Platform_Stadia_Base.Elements elements;

			// Token: 0x04001557 RID: 5463
			public string controllerName;

			// Token: 0x04001558 RID: 5464
			private HardwareJoystickMap.Platform_Custom.Axis[] _axesOrigGame;

			// Token: 0x04001559 RID: 5465
			private HardwareJoystickMap.Platform_Custom.Button[] _buttonsOrigGame;

			// Token: 0x0200033C RID: 828
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class MatchingCriteria : HardwareJoystickMap.Platform_Custom.MatchingCriteria
			{
				// Token: 0x1700075E RID: 1886
				// (get) Token: 0x06002235 RID: 8757 RVA: 0x0002804B File Offset: 0x0002624B
				internal override bool hasData
				{
					get
					{
						return base.hasData || (this.productName != null && this.productName.Length != 0);
					}
				}

				// Token: 0x1700075F RID: 1887
				// (get) Token: 0x06002236 RID: 8758 RVA: 0x000279CF File Offset: 0x00025BCF
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && !this.disabled;
					}
				}

				// Token: 0x06002237 RID: 8759 RVA: 0x00096E98 File Offset: 0x00095098
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					string text = bridgedControllerHWInfo.hw_productName;
					if (text == null)
					{
						text = string.Empty;
					}
					text = text.Trim();
					if (this.productName != null)
					{
						for (int i = 0; i < this.productName.Length; i++)
						{
							string text2 = this.productName[i];
							if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text, text2, this.productName_useRegex))
							{
								return true;
							}
						}
					}
					return false;
				}

				// Token: 0x06002238 RID: 8760 RVA: 0x00096F24 File Offset: 0x00095124
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Stadia_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_Stadia_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x06002239 RID: 8761 RVA: 0x00096F40 File Offset: 0x00095140
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Stadia_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_Stadia_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
				}

				// Token: 0x0400155A RID: 5466
				public bool productName_useRegex;

				// Token: 0x0400155B RID: 5467
				public string[] productName;
			}

			// Token: 0x0200033D RID: 829
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Elements : HardwareJoystickMap.Platform_Custom.Elements
			{
				// Token: 0x17000760 RID: 1888
				// (get) Token: 0x0600223B RID: 8763 RVA: 0x0002806B File Offset: 0x0002626B
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x17000761 RID: 1889
				// (get) Token: 0x0600223C RID: 8764 RVA: 0x0002807F File Offset: 0x0002627F
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x0600223D RID: 8765 RVA: 0x00096F7C File Offset: 0x0009517C
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x0600223E RID: 8766 RVA: 0x00096FE0 File Offset: 0x000951E0
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					int i = 0;
					while (i < this.axisCount)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							int sourceType = this.axes[i].sourceType;
							if (sourceType == 0)
							{
								axisRange = AxisRange.Positive;
								return true;
							}
							if (sourceType == 1 || sourceType == 100)
							{
								axisRange = this.axes[i].sourceAxisRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							}
							throw new NotImplementedException();
						}
						else
						{
							i++;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x0600223F RID: 8767 RVA: 0x00097068 File Offset: 0x00095268
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Stadia_Base.Elements elements = new HardwareJoystickMap.Platform_Stadia_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x06002240 RID: 8768 RVA: 0x00097084 File Offset: 0x00095284
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Stadia_Base.Elements elements = destination as HardwareJoystickMap.Platform_Stadia_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_Stadia_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_Stadia_Base.Button>(this.buttons);
				}

				// Token: 0x0400155C RID: 5468
				public HardwareJoystickMap.Platform_Stadia_Base.Axis[] axes;

				// Token: 0x0400155D RID: 5469
				public HardwareJoystickMap.Platform_Stadia_Base.Button[] buttons;
			}

			// Token: 0x0200033E RID: 830
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Button : HardwareJoystickMap.Platform_Custom.Button
			{
				// Token: 0x06002242 RID: 8770 RVA: 0x000970C8 File Offset: 0x000952C8
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Stadia_Base.Button button = new HardwareJoystickMap.Platform_Stadia_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x06002243 RID: 8771 RVA: 0x00028093 File Offset: 0x00026293
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Stadia_Base.Button button = destination as HardwareJoystickMap.Platform_Stadia_Base.Button;
				}
			}

			// Token: 0x0200033F RID: 831
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Axis : HardwareJoystickMap.Platform_Custom.Axis
			{
				// Token: 0x06002245 RID: 8773 RVA: 0x000970E4 File Offset: 0x000952E4
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Stadia_Base.Axis axis = new HardwareJoystickMap.Platform_Stadia_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x06002246 RID: 8774 RVA: 0x000280A3 File Offset: 0x000262A3
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Stadia_Base.Axis axis = destination as HardwareJoystickMap.Platform_Stadia_Base.Axis;
				}
			}
		}

		// Token: 0x02000342 RID: 834
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_Stadia : HardwareJoystickMap.Platform_Stadia_Base
		{
			// Token: 0x17000766 RID: 1894
			// (get) Token: 0x06002258 RID: 8792 RVA: 0x00028111 File Offset: 0x00026311
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x06002259 RID: 8793 RVA: 0x000972C8 File Offset: 0x000954C8
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0600225A RID: 8794 RVA: 0x00097324 File Offset: 0x00095524
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_Stadia platform_Stadia = new HardwareJoystickMap.Platform_Stadia();
				this.CopyVars(platform_Stadia);
				return platform_Stadia;
			}

			// Token: 0x0600225B RID: 8795 RVA: 0x00097340 File Offset: 0x00095540
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_Stadia platform_Stadia = destination as HardwareJoystickMap.Platform_Stadia;
				if (platform_Stadia == null)
				{
					return;
				}
				platform_Stadia.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_Stadia_Base>(this.variants);
			}

			// Token: 0x04001568 RID: 5480
			public HardwareJoystickMap.Platform_Stadia_Base[] variants;
		}

		// Token: 0x02000343 RID: 835
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_GameCore_Base : HardwareJoystickMap.Platform_Custom
		{
			// Token: 0x17000767 RID: 1895
			// (get) Token: 0x0600225D RID: 8797 RVA: 0x00028121 File Offset: 0x00026321
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x17000768 RID: 1896
			// (get) Token: 0x0600225E RID: 8798 RVA: 0x00028138 File Offset: 0x00026338
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x17000769 RID: 1897
			// (get) Token: 0x0600225F RID: 8799 RVA: 0x0002814F File Offset: 0x0002634F
			public override string controllerNameOverride
			{
				get
				{
					return this.controllerName;
				}
			}

			// Token: 0x1700076A RID: 1898
			// (get) Token: 0x06002260 RID: 8800 RVA: 0x00028157 File Offset: 0x00026357
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.GameCore;
				}
			}

			// Token: 0x1700076B RID: 1899
			// (get) Token: 0x06002261 RID: 8801 RVA: 0x00097370 File Offset: 0x00095570
			internal override HardwareJoystickMap.Platform_Custom.Axis[] Axes
			{
				get
				{
					if (this._axesOrigGame == null)
					{
						HardwareJoystickMap.Platform_GameCore_Base.Axis[] axes_orig = this.Axes_orig;
						if (axes_orig != null)
						{
							this._axesOrigGame = new HardwareJoystickMap.Platform_Custom.Axis[axes_orig.Length];
							for (int i = 0; i < axes_orig.Length; i++)
							{
								this._axesOrigGame[i] = axes_orig[i];
							}
						}
					}
					return this._axesOrigGame;
				}
			}

			// Token: 0x1700076C RID: 1900
			// (get) Token: 0x06002262 RID: 8802 RVA: 0x000973BC File Offset: 0x000955BC
			internal override HardwareJoystickMap.Platform_Custom.Button[] Buttons
			{
				get
				{
					if (this._buttonsOrigGame == null)
					{
						HardwareJoystickMap.Platform_GameCore_Base.Button[] buttons_orig = this.Buttons_orig;
						if (buttons_orig != null)
						{
							this._buttonsOrigGame = new HardwareJoystickMap.Platform_Custom.Button[buttons_orig.Length];
							for (int i = 0; i < buttons_orig.Length; i++)
							{
								this._buttonsOrigGame[i] = buttons_orig[i];
							}
						}
					}
					return this._buttonsOrigGame;
				}
			}

			// Token: 0x1700076D RID: 1901
			// (get) Token: 0x06002263 RID: 8803 RVA: 0x0002815B File Offset: 0x0002635B
			internal HardwareJoystickMap.Platform_GameCore_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x1700076E RID: 1902
			// (get) Token: 0x06002264 RID: 8804 RVA: 0x00028172 File Offset: 0x00026372
			internal HardwareJoystickMap.Platform_GameCore_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x1700076F RID: 1903
			// (get) Token: 0x06002265 RID: 8805 RVA: 0x00028189 File Offset: 0x00026389
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x17000770 RID: 1904
			// (get) Token: 0x06002266 RID: 8806 RVA: 0x000281B7 File Offset: 0x000263B7
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x17000771 RID: 1905
			// (get) Token: 0x06002267 RID: 8807 RVA: 0x000281CE File Offset: 0x000263CE
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x17000772 RID: 1906
			// (get) Token: 0x06002268 RID: 8808 RVA: 0x000281EF File Offset: 0x000263EF
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x17000773 RID: 1907
			// (get) Token: 0x06002269 RID: 8809 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x0600226A RID: 8810 RVA: 0x000281F7 File Offset: 0x000263F7
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x0600226B RID: 8811 RVA: 0x0002821E File Offset: 0x0002641E
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x0600226C RID: 8812 RVA: 0x0002822E File Offset: 0x0002642E
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x0600226D RID: 8813 RVA: 0x00097408 File Offset: 0x00095608
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x0600226E RID: 8814 RVA: 0x00097494 File Offset: 0x00095694
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x0600226F RID: 8815 RVA: 0x0009751C File Offset: 0x0009571C
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_GameCore_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_GameCore_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06002270 RID: 8816 RVA: 0x000975BC File Offset: 0x000957BC
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Button button in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_GameCore_Base.Button button2 = (HardwareJoystickMap.Platform_GameCore_Base.Button)button;
					buttons[num] = button2.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Axis axis in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_GameCore_Base.Axis axis2 = (HardwareJoystickMap.Platform_GameCore_Base.Axis)axis;
					axes[num] = axis2.elementIdentifier;
					num++;
				}
			}

			// Token: 0x06002271 RID: 8817 RVA: 0x00097680 File Offset: 0x00095880
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_GameCore_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == 1 || axes_orig[i].sourceType == 100)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != 0 && axes_orig[i].sourceType != 2)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x06002272 RID: 8818 RVA: 0x00097798 File Offset: 0x00095998
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == 1 || this.Axes_orig[i].sourceType == 100)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != 0 && this.Axes_orig[i].sourceType != 2)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x06002273 RID: 8819 RVA: 0x00097860 File Offset: 0x00095A60
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x06002274 RID: 8820 RVA: 0x0002823E File Offset: 0x0002643E
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06002275 RID: 8821 RVA: 0x00028256 File Offset: 0x00026456
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06002276 RID: 8822 RVA: 0x000978B4 File Offset: 0x00095AB4
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_GameCore_Base platform_GameCore_Base = new HardwareJoystickMap.Platform_GameCore_Base();
				this.CopyVars(platform_GameCore_Base);
				return platform_GameCore_Base;
			}

			// Token: 0x06002277 RID: 8823 RVA: 0x000978D0 File Offset: 0x00095AD0
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_GameCore_Base platform_GameCore_Base = destination as HardwareJoystickMap.Platform_GameCore_Base;
				if (platform_GameCore_Base == null)
				{
					return;
				}
				platform_GameCore_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_GameCore_Base.MatchingCriteria>(this.matchingCriteria);
				platform_GameCore_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_GameCore_Base.Elements>(this.elements);
				platform_GameCore_Base.controllerName = this.controllerName;
			}

			// Token: 0x04001569 RID: 5481
			public HardwareJoystickMap.Platform_GameCore_Base.MatchingCriteria matchingCriteria;

			// Token: 0x0400156A RID: 5482
			public HardwareJoystickMap.Platform_GameCore_Base.Elements elements;

			// Token: 0x0400156B RID: 5483
			public string controllerName;

			// Token: 0x0400156C RID: 5484
			private HardwareJoystickMap.Platform_Custom.Axis[] _axesOrigGame;

			// Token: 0x0400156D RID: 5485
			private HardwareJoystickMap.Platform_Custom.Button[] _buttonsOrigGame;

			// Token: 0x02000344 RID: 836
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class MatchingCriteria : HardwareJoystickMap.Platform_Custom.MatchingCriteria
			{
				// Token: 0x17000774 RID: 1908
				// (get) Token: 0x06002279 RID: 8825 RVA: 0x00028272 File Offset: 0x00026472
				internal override bool hasData
				{
					get
					{
						return base.hasData || (this.productName != null && this.productName.Length != 0) || this.deviceType != HardwareJoystickMap.Platform_GameCore_Base.DeviceType.None || (this.vidPid != null && this.vidPid.Length != 0);
					}
				}

				// Token: 0x17000775 RID: 1909
				// (get) Token: 0x0600227A RID: 8826 RVA: 0x000279CF File Offset: 0x00025BCF
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && !this.disabled;
					}
				}

				// Token: 0x0600227B RID: 8827 RVA: 0x000282AF File Offset: 0x000264AF
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched) && (this.hatCount < 0 || this.hatCount == bridgedControllerHWInfo.hardwareHatCount);
				}

				// Token: 0x0600227C RID: 8828 RVA: 0x00097920 File Offset: 0x00095B20
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					bool flag;
					if (!this.ElementCountsMatch(bridgedControllerHWInfo, out flag))
					{
						return false;
					}
					if (this.deviceType != HardwareJoystickMap.Platform_GameCore_Base.DeviceType.None)
					{
						if (this.deviceType != (HardwareJoystickMap.Platform_GameCore_Base.DeviceType)bridgedControllerHWInfo.deviceType)
						{
							return false;
						}
						if (this.deviceType == HardwareJoystickMap.Platform_GameCore_Base.DeviceType.Gamepad && this.gamepadSubType != HardwareJoystickMap.Platform_GameCore_Base.GamepadSubType.None && this.gamepadSubType != (HardwareJoystickMap.Platform_GameCore_Base.GamepadSubType)bridgedControllerHWInfo.hw_xInputSubType)
						{
							return false;
						}
						if (!this.HasProductName() && (this.vidPid == null || this.vidPid.Length == 0))
						{
							return true;
						}
					}
					string text = bridgedControllerHWInfo.hw_productName;
					if (text == null)
					{
						text = string.Empty;
					}
					text = text.Trim();
					if (strictMatch)
					{
						if (this.vidPid != null)
						{
							for (int i = 0; i < this.vidPid.Length; i++)
							{
								int vendorId = this.vidPid[i].vendorId;
								int productId = this.vidPid[i].productId;
								if (ArrayTools.Contains<int>(Consts.questionableVIDs, bridgedControllerHWInfo.hw_vendorId))
								{
									string text2 = ((bridgedControllerHWInfo.hw_productName == null) ? string.Empty : bridgedControllerHWInfo.hw_productName);
									if (!this.ProductNameMatches(text2))
									{
										return false;
									}
								}
								if (bridgedControllerHWInfo.hw_vendorId == vendorId && bridgedControllerHWInfo.hw_productId == productId)
								{
									return true;
								}
							}
						}
						return false;
					}
					return this.ProductNameMatches(text);
				}

				// Token: 0x0600227D RID: 8829 RVA: 0x00097A6C File Offset: 0x00095C6C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_GameCore_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_GameCore_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x0600227E RID: 8830 RVA: 0x00097A88 File Offset: 0x00095C88
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_GameCore_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_GameCore_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.deviceType = this.deviceType;
					matchingCriteria.gamepadSubType = this.gamepadSubType;
					matchingCriteria.hatCount = this.hatCount;
					matchingCriteria.vidPid = ArrayTools.ShallowCopy<HardwareJoystickMap.VidPid>(this.vidPid);
				}

				// Token: 0x0600227F RID: 8831 RVA: 0x00097AFC File Offset: 0x00095CFC
				private bool HasProductName()
				{
					if (this.productName == null)
					{
						return false;
					}
					for (int i = 0; i < this.productName.Length; i++)
					{
						if (!string.IsNullOrEmpty(this.productName[i]))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06002280 RID: 8832 RVA: 0x00097B38 File Offset: 0x00095D38
				private bool ProductNameMatches(string name)
				{
					if (this.productName == null)
					{
						return false;
					}
					for (int i = 0; i < this.productName.Length; i++)
					{
						string text = this.productName[i];
						if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(name, text, this.productName_useRegex))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x0400156E RID: 5486
				public bool productName_useRegex;

				// Token: 0x0400156F RID: 5487
				public string[] productName;

				// Token: 0x04001570 RID: 5488
				public HardwareJoystickMap.VidPid[] vidPid;

				// Token: 0x04001571 RID: 5489
				public HardwareJoystickMap.Platform_GameCore_Base.DeviceType deviceType;

				// Token: 0x04001572 RID: 5490
				public HardwareJoystickMap.Platform_GameCore_Base.GamepadSubType gamepadSubType;

				// Token: 0x04001573 RID: 5491
				public int hatCount;
			}

			// Token: 0x02000345 RID: 837
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Elements : HardwareJoystickMap.Platform_Custom.Elements
			{
				// Token: 0x17000776 RID: 1910
				// (get) Token: 0x06002282 RID: 8834 RVA: 0x000282D6 File Offset: 0x000264D6
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x17000777 RID: 1911
				// (get) Token: 0x06002283 RID: 8835 RVA: 0x000282EA File Offset: 0x000264EA
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x06002284 RID: 8836 RVA: 0x00097B80 File Offset: 0x00095D80
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x06002285 RID: 8837 RVA: 0x00097BE4 File Offset: 0x00095DE4
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							int sourceType = this.axes[i].sourceType;
							switch (sourceType)
							{
							case 0:
								axisRange = AxisRange.Positive;
								return true;
							case 1:
								break;
							case 2:
								axisRange = this.axes[i].sourceHatRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							default:
								if (sourceType != 100)
								{
									throw new NotImplementedException();
								}
								break;
							}
							axisRange = this.axes[i].sourceAxisRange;
							if (this.axes[i].invert)
							{
								axisRange = InputTools.InvertAxisRange(axisRange);
							}
							return true;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x06002286 RID: 8838 RVA: 0x00097CA8 File Offset: 0x00095EA8
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_GameCore_Base.Elements elements = new HardwareJoystickMap.Platform_GameCore_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x06002287 RID: 8839 RVA: 0x00097CC4 File Offset: 0x00095EC4
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_GameCore_Base.Elements elements = destination as HardwareJoystickMap.Platform_GameCore_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_GameCore_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_GameCore_Base.Button>(this.buttons);
				}

				// Token: 0x04001574 RID: 5492
				public HardwareJoystickMap.Platform_GameCore_Base.Axis[] axes;

				// Token: 0x04001575 RID: 5493
				public HardwareJoystickMap.Platform_GameCore_Base.Button[] buttons;
			}

			// Token: 0x02000346 RID: 838
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Button : HardwareJoystickMap.Platform_Custom.Button
			{
				// Token: 0x06002289 RID: 8841 RVA: 0x00097D08 File Offset: 0x00095F08
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_GameCore_Base.Button button = new HardwareJoystickMap.Platform_GameCore_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x0600228A RID: 8842 RVA: 0x00097D24 File Offset: 0x00095F24
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_GameCore_Base.Button button = destination as HardwareJoystickMap.Platform_GameCore_Base.Button;
					if (button == null)
					{
						return;
					}
					button.sourceHat = this.sourceHat;
					button.sourceHatDirection = this.sourceHatDirection;
					button.sourceHatType = this.sourceHatType;
				}

				// Token: 0x04001576 RID: 5494
				public int sourceHat;

				// Token: 0x04001577 RID: 5495
				public HatDirection sourceHatDirection;

				// Token: 0x04001578 RID: 5496
				public HatType sourceHatType;
			}

			// Token: 0x02000347 RID: 839
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Axis : HardwareJoystickMap.Platform_Custom.Axis
			{
				// Token: 0x0600228C RID: 8844 RVA: 0x00097D68 File Offset: 0x00095F68
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_GameCore_Base.Axis axis = new HardwareJoystickMap.Platform_GameCore_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x0600228D RID: 8845 RVA: 0x00097D84 File Offset: 0x00095F84
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_GameCore_Base.Axis axis = destination as HardwareJoystickMap.Platform_GameCore_Base.Axis;
					if (axis == null)
					{
						return;
					}
					axis.sourceHat = this.sourceHat;
					axis.sourceHatDirection = this.sourceHatDirection;
					axis.sourceHatType = this.sourceHatType;
					axis.sourceHatRange = this.sourceHatRange;
				}

				// Token: 0x04001579 RID: 5497
				public int sourceHat;

				// Token: 0x0400157A RID: 5498
				public AxisDirection sourceHatDirection;

				// Token: 0x0400157B RID: 5499
				public HatType sourceHatType;

				// Token: 0x0400157C RID: 5500
				public AxisRange sourceHatRange;
			}

			// Token: 0x02000348 RID: 840
			public enum DeviceType
			{
				// Token: 0x0400157E RID: 5502
				None,
				// Token: 0x0400157F RID: 5503
				Gamepad,
				// Token: 0x04001580 RID: 5504
				ArcadeStick,
				// Token: 0x04001581 RID: 5505
				FlightStick,
				// Token: 0x04001582 RID: 5506
				RacingWheel,
				// Token: 0x04001583 RID: 5507
				Raw = 6
			}

			// Token: 0x02000349 RID: 841
			public enum GamepadSubType
			{
				// Token: 0x04001585 RID: 5509
				None,
				// Token: 0x04001586 RID: 5510
				Xbox360,
				// Token: 0x04001587 RID: 5511
				XboxOne,
				// Token: 0x04001588 RID: 5512
				DualShock,
				// Token: 0x04001589 RID: 5513
				NintendoProController,
				// Token: 0x0400158A RID: 5514
				Unknown = 1000
			}
		}

		// Token: 0x0200034C RID: 844
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_GameCore : HardwareJoystickMap.Platform_GameCore_Base
		{
			// Token: 0x1700077C RID: 1916
			// (get) Token: 0x0600229F RID: 8863 RVA: 0x0002835C File Offset: 0x0002655C
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x060022A0 RID: 8864 RVA: 0x00097F9C File Offset: 0x0009619C
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060022A1 RID: 8865 RVA: 0x00097FF8 File Offset: 0x000961F8
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_GameCore platform_GameCore = new HardwareJoystickMap.Platform_GameCore();
				this.CopyVars(platform_GameCore);
				return platform_GameCore;
			}

			// Token: 0x060022A2 RID: 8866 RVA: 0x00098014 File Offset: 0x00096214
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_GameCore platform_GameCore = destination as HardwareJoystickMap.Platform_GameCore;
				if (platform_GameCore == null)
				{
					return;
				}
				platform_GameCore.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_GameCore_Base>(this.variants);
			}

			// Token: 0x060022A3 RID: 8867 RVA: 0x00098044 File Offset: 0x00096244
			internal static HardwareJoystickMap.Platform_GameCore CreateDefaultMap(BridgedControllerHWInfo bridgedController)
			{
				HardwareJoystickMap.Platform_GameCore platform_GameCore = new HardwareJoystickMap.Platform_GameCore();
				ControllerElementIdentifier[] unknownJoystickElementIdentifiers_orig = Consts.unknownJoystickElementIdentifiers_orig;
				platform_GameCore.controllerName = "Unknown Controller";
				platform_GameCore.description = "";
				HardwareJoystickMap.Platform_GameCore_Base.Elements elements = new HardwareJoystickMap.Platform_GameCore_Base.Elements();
				platform_GameCore.elements = elements;
				int num = 32;
				elements.axes = new HardwareJoystickMap.Platform_GameCore_Base.Axis[num];
				for (int i = 0; i < num; i++)
				{
					HardwareJoystickMap.Platform_GameCore_Base.Axis axis = new HardwareJoystickMap.Platform_GameCore_Base.Axis();
					elements.axes[i] = axis;
					axis.axisDeadZone = 0.1f;
					axis.axisInfo = HardwareAxisInfo.Default;
					axis.axisMin = -1f;
					axis.axisMax = 1f;
					axis.axisZero = 0f;
					axis.calibrateAxis = false;
					axis.buttonAxisContribution = Pole.Positive;
					axis.elementIdentifier = i;
					axis.invert = false;
					axis.sourceAxis = i;
					axis.sourceAxisRange = AxisRange.Full;
					axis.sourceType = 1;
				}
				int num2 = 128;
				int num3 = 2 * 8;
				elements.buttons = new HardwareJoystickMap.Platform_GameCore_Base.Button[num2 + num3];
				for (int j = 0; j < num2; j++)
				{
					HardwareJoystickMap.Platform_GameCore_Base.Button button = new HardwareJoystickMap.Platform_GameCore_Base.Button();
					elements.buttons[j] = button;
					button.buttonInfo = new HardwareButtonInfo(false, false);
					button.elementIdentifier = 32 + j;
					button.sourceButton = j;
					button.sourceType = 0;
				}
				int num4 = num2;
				int num5 = 160;
				int num6 = 224;
				for (int k = 0; k < 2; k++)
				{
					for (int l = 0; l < 8; l++)
					{
						bool flag = l % 2 == 0;
						HardwareJoystickMap.Platform_GameCore_Base.Button button2 = new HardwareJoystickMap.Platform_GameCore_Base.Button();
						elements.buttons[num4++] = button2;
						button2.buttonInfo = new HardwareButtonInfo(false, false);
						HardwareJoystickMap.Platform_Custom.Element element = button2;
						int num7;
						if (!flag)
						{
							num6 = (num7 = num6) + 1;
						}
						else
						{
							num5 = (num7 = num5) + 1;
						}
						element.elementIdentifier = num7;
						button2.sourceHat = k;
						button2.sourceType = 2;
						button2.sourceHatDirection = (HatDirection)(flag ? (l / 2) : (4 + l / 2));
					}
				}
				HardwareJoystickMap.Platform_GameCore_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_GameCore_Base.MatchingCriteria();
				platform_GameCore.matchingCriteria = matchingCriteria;
				platform_GameCore.variants = new HardwareJoystickMap.Platform_GameCore_Base[0];
				return platform_GameCore;
			}

			// Token: 0x04001595 RID: 5525
			public HardwareJoystickMap.Platform_GameCore_Base[] variants;
		}

		// Token: 0x0200034D RID: 845
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_PS5_Base : HardwareJoystickMap.Platform_Custom
		{
			// Token: 0x1700077D RID: 1917
			// (get) Token: 0x060022A5 RID: 8869 RVA: 0x0002836C File Offset: 0x0002656C
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x1700077E RID: 1918
			// (get) Token: 0x060022A6 RID: 8870 RVA: 0x00028383 File Offset: 0x00026583
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x1700077F RID: 1919
			// (get) Token: 0x060022A7 RID: 8871 RVA: 0x0002839A File Offset: 0x0002659A
			public override string controllerNameOverride
			{
				get
				{
					return this.controllerName;
				}
			}

			// Token: 0x17000780 RID: 1920
			// (get) Token: 0x060022A8 RID: 8872 RVA: 0x000283A2 File Offset: 0x000265A2
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.PS5;
				}
			}

			// Token: 0x17000781 RID: 1921
			// (get) Token: 0x060022A9 RID: 8873 RVA: 0x00098258 File Offset: 0x00096458
			internal override HardwareJoystickMap.Platform_Custom.Axis[] Axes
			{
				get
				{
					if (this._axesOrigGame == null)
					{
						HardwareJoystickMap.Platform_PS5_Base.Axis[] axes_orig = this.Axes_orig;
						if (axes_orig != null)
						{
							this._axesOrigGame = new HardwareJoystickMap.Platform_Custom.Axis[axes_orig.Length];
							for (int i = 0; i < axes_orig.Length; i++)
							{
								this._axesOrigGame[i] = axes_orig[i];
							}
						}
					}
					return this._axesOrigGame;
				}
			}

			// Token: 0x17000782 RID: 1922
			// (get) Token: 0x060022AA RID: 8874 RVA: 0x000982A4 File Offset: 0x000964A4
			internal override HardwareJoystickMap.Platform_Custom.Button[] Buttons
			{
				get
				{
					if (this._buttonsOrigGame == null)
					{
						HardwareJoystickMap.Platform_PS5_Base.Button[] buttons_orig = this.Buttons_orig;
						if (buttons_orig != null)
						{
							this._buttonsOrigGame = new HardwareJoystickMap.Platform_Custom.Button[buttons_orig.Length];
							for (int i = 0; i < buttons_orig.Length; i++)
							{
								this._buttonsOrigGame[i] = buttons_orig[i];
							}
						}
					}
					return this._buttonsOrigGame;
				}
			}

			// Token: 0x17000783 RID: 1923
			// (get) Token: 0x060022AB RID: 8875 RVA: 0x000283A6 File Offset: 0x000265A6
			internal HardwareJoystickMap.Platform_PS5_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x17000784 RID: 1924
			// (get) Token: 0x060022AC RID: 8876 RVA: 0x000283BD File Offset: 0x000265BD
			internal HardwareJoystickMap.Platform_PS5_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x17000785 RID: 1925
			// (get) Token: 0x060022AD RID: 8877 RVA: 0x000283D4 File Offset: 0x000265D4
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x17000786 RID: 1926
			// (get) Token: 0x060022AE RID: 8878 RVA: 0x00028402 File Offset: 0x00026602
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x17000787 RID: 1927
			// (get) Token: 0x060022AF RID: 8879 RVA: 0x00028419 File Offset: 0x00026619
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x17000788 RID: 1928
			// (get) Token: 0x060022B0 RID: 8880 RVA: 0x0002843A File Offset: 0x0002663A
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x17000789 RID: 1929
			// (get) Token: 0x060022B1 RID: 8881 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060022B2 RID: 8882 RVA: 0x00028442 File Offset: 0x00026642
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x060022B3 RID: 8883 RVA: 0x00028469 File Offset: 0x00026669
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060022B4 RID: 8884 RVA: 0x00028479 File Offset: 0x00026679
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060022B5 RID: 8885 RVA: 0x000982F0 File Offset: 0x000964F0
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060022B6 RID: 8886 RVA: 0x0009837C File Offset: 0x0009657C
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060022B7 RID: 8887 RVA: 0x00098404 File Offset: 0x00096604
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_PS5_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_PS5_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060022B8 RID: 8888 RVA: 0x000984A4 File Offset: 0x000966A4
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Button button in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_PS5_Base.Button button2 = (HardwareJoystickMap.Platform_PS5_Base.Button)button;
					buttons[num] = button2.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Axis axis in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_PS5_Base.Axis axis2 = (HardwareJoystickMap.Platform_PS5_Base.Axis)axis;
					axes[num] = axis2.elementIdentifier;
					num++;
				}
			}

			// Token: 0x060022B9 RID: 8889 RVA: 0x00098568 File Offset: 0x00096768
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_PS5_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == 1 || axes_orig[i].sourceType == 100)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != 0)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x060022BA RID: 8890 RVA: 0x00098674 File Offset: 0x00096874
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == 1 || this.Axes_orig[i].sourceType == 100)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != 0)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x060022BB RID: 8891 RVA: 0x00098728 File Offset: 0x00096928
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x060022BC RID: 8892 RVA: 0x00028489 File Offset: 0x00026689
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x060022BD RID: 8893 RVA: 0x000284A1 File Offset: 0x000266A1
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x060022BE RID: 8894 RVA: 0x0009877C File Offset: 0x0009697C
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_PS5_Base platform_PS5_Base = new HardwareJoystickMap.Platform_PS5_Base();
				this.CopyVars(platform_PS5_Base);
				return platform_PS5_Base;
			}

			// Token: 0x060022BF RID: 8895 RVA: 0x00098798 File Offset: 0x00096998
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_PS5_Base platform_PS5_Base = destination as HardwareJoystickMap.Platform_PS5_Base;
				if (platform_PS5_Base == null)
				{
					return;
				}
				platform_PS5_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_PS5_Base.MatchingCriteria>(this.matchingCriteria);
				platform_PS5_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_PS5_Base.Elements>(this.elements);
				platform_PS5_Base.controllerName = this.controllerName;
			}

			// Token: 0x04001596 RID: 5526
			public HardwareJoystickMap.Platform_PS5_Base.MatchingCriteria matchingCriteria;

			// Token: 0x04001597 RID: 5527
			public HardwareJoystickMap.Platform_PS5_Base.Elements elements;

			// Token: 0x04001598 RID: 5528
			public string controllerName;

			// Token: 0x04001599 RID: 5529
			private HardwareJoystickMap.Platform_Custom.Axis[] _axesOrigGame;

			// Token: 0x0400159A RID: 5530
			private HardwareJoystickMap.Platform_Custom.Button[] _buttonsOrigGame;

			// Token: 0x0200034E RID: 846
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class MatchingCriteria : HardwareJoystickMap.Platform_Custom.MatchingCriteria
			{
				// Token: 0x1700078A RID: 1930
				// (get) Token: 0x060022C1 RID: 8897 RVA: 0x000284BD File Offset: 0x000266BD
				internal override bool hasData
				{
					get
					{
						return base.hasData || (this.productName != null && this.productName.Length != 0);
					}
				}

				// Token: 0x1700078B RID: 1931
				// (get) Token: 0x060022C2 RID: 8898 RVA: 0x000279CF File Offset: 0x00025BCF
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && !this.disabled;
					}
				}

				// Token: 0x060022C3 RID: 8899 RVA: 0x000987E8 File Offset: 0x000969E8
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					string text = bridgedControllerHWInfo.hw_productName;
					if (text == null)
					{
						text = string.Empty;
					}
					text = text.Trim();
					if (this.productName != null)
					{
						for (int i = 0; i < this.productName.Length; i++)
						{
							string text2 = this.productName[i];
							if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text, text2, this.productName_useRegex))
							{
								return true;
							}
						}
					}
					return false;
				}

				// Token: 0x060022C4 RID: 8900 RVA: 0x00098874 File Offset: 0x00096A74
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_PS5_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_PS5_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x060022C5 RID: 8901 RVA: 0x00098890 File Offset: 0x00096A90
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_PS5_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_PS5_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
				}

				// Token: 0x0400159B RID: 5531
				public bool productName_useRegex;

				// Token: 0x0400159C RID: 5532
				public string[] productName;
			}

			// Token: 0x0200034F RID: 847
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Elements : HardwareJoystickMap.Platform_Custom.Elements
			{
				// Token: 0x1700078C RID: 1932
				// (get) Token: 0x060022C7 RID: 8903 RVA: 0x000284DD File Offset: 0x000266DD
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x1700078D RID: 1933
				// (get) Token: 0x060022C8 RID: 8904 RVA: 0x000284F1 File Offset: 0x000266F1
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x060022C9 RID: 8905 RVA: 0x000988CC File Offset: 0x00096ACC
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x060022CA RID: 8906 RVA: 0x00098930 File Offset: 0x00096B30
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					int i = 0;
					while (i < this.axisCount)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							int sourceType = this.axes[i].sourceType;
							if (sourceType == 0)
							{
								axisRange = AxisRange.Positive;
								return true;
							}
							if (sourceType == 1 || sourceType == 100)
							{
								axisRange = this.axes[i].sourceAxisRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							}
							throw new NotImplementedException();
						}
						else
						{
							i++;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x060022CB RID: 8907 RVA: 0x000989B8 File Offset: 0x00096BB8
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_PS5_Base.Elements elements = new HardwareJoystickMap.Platform_PS5_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x060022CC RID: 8908 RVA: 0x000989D4 File Offset: 0x00096BD4
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_PS5_Base.Elements elements = destination as HardwareJoystickMap.Platform_PS5_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_PS5_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_PS5_Base.Button>(this.buttons);
				}

				// Token: 0x0400159D RID: 5533
				public HardwareJoystickMap.Platform_PS5_Base.Axis[] axes;

				// Token: 0x0400159E RID: 5534
				public HardwareJoystickMap.Platform_PS5_Base.Button[] buttons;
			}

			// Token: 0x02000350 RID: 848
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Button : HardwareJoystickMap.Platform_Custom.Button
			{
				// Token: 0x060022CE RID: 8910 RVA: 0x00098A18 File Offset: 0x00096C18
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_PS5_Base.Button button = new HardwareJoystickMap.Platform_PS5_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x060022CF RID: 8911 RVA: 0x00028505 File Offset: 0x00026705
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_PS5_Base.Button button = destination as HardwareJoystickMap.Platform_PS5_Base.Button;
				}
			}

			// Token: 0x02000351 RID: 849
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Axis : HardwareJoystickMap.Platform_Custom.Axis
			{
				// Token: 0x060022D1 RID: 8913 RVA: 0x00098A34 File Offset: 0x00096C34
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_PS5_Base.Axis axis = new HardwareJoystickMap.Platform_PS5_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x060022D2 RID: 8914 RVA: 0x00028515 File Offset: 0x00026715
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_PS5_Base.Axis axis = destination as HardwareJoystickMap.Platform_PS5_Base.Axis;
				}
			}
		}

		// Token: 0x02000354 RID: 852
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_PS5 : HardwareJoystickMap.Platform_PS5_Base
		{
			// Token: 0x17000792 RID: 1938
			// (get) Token: 0x060022E4 RID: 8932 RVA: 0x00028583 File Offset: 0x00026783
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x060022E5 RID: 8933 RVA: 0x00098C18 File Offset: 0x00096E18
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060022E6 RID: 8934 RVA: 0x00098C74 File Offset: 0x00096E74
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_PS5 platform_PS = new HardwareJoystickMap.Platform_PS5();
				this.CopyVars(platform_PS);
				return platform_PS;
			}

			// Token: 0x060022E7 RID: 8935 RVA: 0x00098C90 File Offset: 0x00096E90
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_PS5 platform_PS = destination as HardwareJoystickMap.Platform_PS5;
				if (platform_PS == null)
				{
					return;
				}
				platform_PS.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_PS5_Base>(this.variants);
			}

			// Token: 0x040015A9 RID: 5545
			public HardwareJoystickMap.Platform_PS5_Base[] variants;
		}

		// Token: 0x02000355 RID: 853
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_InternalDriver_Base : HardwareJoystickMap.Platform_Custom
		{
			// Token: 0x17000793 RID: 1939
			// (get) Token: 0x060022E9 RID: 8937 RVA: 0x00028593 File Offset: 0x00026793
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x17000794 RID: 1940
			// (get) Token: 0x060022EA RID: 8938 RVA: 0x000285AA File Offset: 0x000267AA
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x17000795 RID: 1941
			// (get) Token: 0x060022EB RID: 8939 RVA: 0x000285C1 File Offset: 0x000267C1
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.InternalDriver;
				}
			}

			// Token: 0x17000796 RID: 1942
			// (get) Token: 0x060022EC RID: 8940 RVA: 0x00098CC0 File Offset: 0x00096EC0
			internal override HardwareJoystickMap.Platform_Custom.Axis[] Axes
			{
				get
				{
					if (this._axesOrigGame == null)
					{
						HardwareJoystickMap.Platform_InternalDriver_Base.Axis[] axes_orig = this.Axes_orig;
						if (axes_orig != null)
						{
							this._axesOrigGame = new HardwareJoystickMap.Platform_Custom.Axis[axes_orig.Length];
							for (int i = 0; i < axes_orig.Length; i++)
							{
								this._axesOrigGame[i] = axes_orig[i];
							}
						}
					}
					return this._axesOrigGame;
				}
			}

			// Token: 0x17000797 RID: 1943
			// (get) Token: 0x060022ED RID: 8941 RVA: 0x00098D0C File Offset: 0x00096F0C
			internal override HardwareJoystickMap.Platform_Custom.Button[] Buttons
			{
				get
				{
					if (this._buttonsOrigGame == null)
					{
						HardwareJoystickMap.Platform_InternalDriver_Base.Button[] buttons_orig = this.Buttons_orig;
						if (buttons_orig != null)
						{
							this._buttonsOrigGame = new HardwareJoystickMap.Platform_Custom.Button[buttons_orig.Length];
							for (int i = 0; i < buttons_orig.Length; i++)
							{
								this._buttonsOrigGame[i] = buttons_orig[i];
							}
						}
					}
					return this._buttonsOrigGame;
				}
			}

			// Token: 0x17000798 RID: 1944
			// (get) Token: 0x060022EE RID: 8942 RVA: 0x000285C5 File Offset: 0x000267C5
			internal HardwareJoystickMap.Platform_InternalDriver_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x17000799 RID: 1945
			// (get) Token: 0x060022EF RID: 8943 RVA: 0x000285DC File Offset: 0x000267DC
			internal HardwareJoystickMap.Platform_InternalDriver_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x1700079A RID: 1946
			// (get) Token: 0x060022F0 RID: 8944 RVA: 0x000285F3 File Offset: 0x000267F3
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x1700079B RID: 1947
			// (get) Token: 0x060022F1 RID: 8945 RVA: 0x00028621 File Offset: 0x00026821
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x1700079C RID: 1948
			// (get) Token: 0x060022F2 RID: 8946 RVA: 0x00028638 File Offset: 0x00026838
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x1700079D RID: 1949
			// (get) Token: 0x060022F3 RID: 8947 RVA: 0x00028659 File Offset: 0x00026859
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x1700079E RID: 1950
			// (get) Token: 0x060022F4 RID: 8948 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060022F5 RID: 8949 RVA: 0x00028661 File Offset: 0x00026861
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x060022F6 RID: 8950 RVA: 0x00028688 File Offset: 0x00026888
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060022F7 RID: 8951 RVA: 0x00028698 File Offset: 0x00026898
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060022F8 RID: 8952 RVA: 0x00098D58 File Offset: 0x00096F58
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060022F9 RID: 8953 RVA: 0x00098DE4 File Offset: 0x00096FE4
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060022FA RID: 8954 RVA: 0x00098E6C File Offset: 0x0009706C
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_InternalDriver_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_InternalDriver_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060022FB RID: 8955 RVA: 0x00098F0C File Offset: 0x0009710C
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Button button in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_InternalDriver_Base.Button button2 = (HardwareJoystickMap.Platform_InternalDriver_Base.Button)button;
					buttons[num] = button2.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Axis axis in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_InternalDriver_Base.Axis axis2 = (HardwareJoystickMap.Platform_InternalDriver_Base.Axis)axis;
					axes[num] = axis2.elementIdentifier;
					num++;
				}
			}

			// Token: 0x060022FC RID: 8956 RVA: 0x00098FD0 File Offset: 0x000971D0
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_InternalDriver_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == 1 || axes_orig[i].sourceType == 100)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != 0 && axes_orig[i].sourceType != 2)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x060022FD RID: 8957 RVA: 0x000990E8 File Offset: 0x000972E8
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == 1 || this.Axes_orig[i].sourceType == 100)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != 0 && this.Axes_orig[i].sourceType != 2)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x060022FE RID: 8958 RVA: 0x000991B0 File Offset: 0x000973B0
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x060022FF RID: 8959 RVA: 0x000286A8 File Offset: 0x000268A8
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06002300 RID: 8960 RVA: 0x000286C0 File Offset: 0x000268C0
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06002301 RID: 8961 RVA: 0x00099204 File Offset: 0x00097404
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_InternalDriver_Base platform_InternalDriver_Base = new HardwareJoystickMap.Platform_InternalDriver_Base();
				this.CopyVars(platform_InternalDriver_Base);
				return platform_InternalDriver_Base;
			}

			// Token: 0x06002302 RID: 8962 RVA: 0x00099220 File Offset: 0x00097420
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_InternalDriver_Base platform_InternalDriver_Base = destination as HardwareJoystickMap.Platform_InternalDriver_Base;
				if (platform_InternalDriver_Base == null)
				{
					return;
				}
				platform_InternalDriver_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_InternalDriver_Base.MatchingCriteria>(this.matchingCriteria);
				platform_InternalDriver_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_InternalDriver_Base.Elements>(this.elements);
			}

			// Token: 0x040015AA RID: 5546
			public HardwareJoystickMap.Platform_InternalDriver_Base.MatchingCriteria matchingCriteria;

			// Token: 0x040015AB RID: 5547
			public HardwareJoystickMap.Platform_InternalDriver_Base.Elements elements;

			// Token: 0x040015AC RID: 5548
			private HardwareJoystickMap.Platform_Custom.Axis[] _axesOrigGame;

			// Token: 0x040015AD RID: 5549
			private HardwareJoystickMap.Platform_Custom.Button[] _buttonsOrigGame;

			// Token: 0x02000356 RID: 854
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class MatchingCriteria : HardwareJoystickMap.Platform_Custom.MatchingCriteria
			{
				// Token: 0x1700079F RID: 1951
				// (get) Token: 0x06002304 RID: 8964 RVA: 0x000286DC File Offset: 0x000268DC
				internal override bool hasData
				{
					get
					{
						return base.hasData || (this.productName != null && this.productName.Length != 0) || (this.vidPid != null && this.vidPid.Length != 0);
					}
				}

				// Token: 0x170007A0 RID: 1952
				// (get) Token: 0x06002305 RID: 8965 RVA: 0x000279CF File Offset: 0x00025BCF
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && !this.disabled;
					}
				}

				// Token: 0x06002306 RID: 8966 RVA: 0x00099264 File Offset: 0x00097464
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					bool flag;
					if (!this.ElementCountsMatch(bridgedControllerHWInfo, out flag))
					{
						return false;
					}
					string text = bridgedControllerHWInfo.hw_productName;
					if (text == null)
					{
						text = string.Empty;
					}
					text = text.Trim();
					if (strictMatch)
					{
						if (this.vidPid != null)
						{
							for (int i = 0; i < this.vidPid.Length; i++)
							{
								int vendorId = this.vidPid[i].vendorId;
								int productId = this.vidPid[i].productId;
								if (ArrayTools.Contains<int>(Consts.questionableVIDs, bridgedControllerHWInfo.hw_vendorId))
								{
									string text2 = ((bridgedControllerHWInfo.hw_productName == null) ? string.Empty : bridgedControllerHWInfo.hw_productName);
									if (!this.ProductNameMatches(text2))
									{
										return false;
									}
								}
								if (bridgedControllerHWInfo.hw_vendorId == vendorId && bridgedControllerHWInfo.hw_productId == productId)
								{
									return true;
								}
							}
						}
						return false;
					}
					return this.ProductNameMatches(text);
				}

				// Token: 0x06002307 RID: 8967 RVA: 0x0002870F File Offset: 0x0002690F
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched) && (alternateMatched || this.hatCount < 0 || bridgedControllerHWInfo.hardwareHatCount == this.hatCount);
				}

				// Token: 0x06002308 RID: 8968 RVA: 0x0009935C File Offset: 0x0009755C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_InternalDriver_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_InternalDriver_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x06002309 RID: 8969 RVA: 0x00099378 File Offset: 0x00097578
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_InternalDriver_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_InternalDriver_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.vidPid = ArrayTools.ShallowCopy<HardwareJoystickMap.VidPid>(this.vidPid);
					matchingCriteria.hatCount = this.hatCount;
				}

				// Token: 0x0600230A RID: 8970 RVA: 0x000993D4 File Offset: 0x000975D4
				private bool ProductNameMatches(string name)
				{
					if (this.productName == null)
					{
						return false;
					}
					for (int i = 0; i < this.productName.Length; i++)
					{
						string text = this.productName[i];
						if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(name, text, this.productName_useRegex))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x040015AE RID: 5550
				public bool productName_useRegex;

				// Token: 0x040015AF RID: 5551
				public string[] productName;

				// Token: 0x040015B0 RID: 5552
				public HardwareJoystickMap.VidPid[] vidPid;

				// Token: 0x040015B1 RID: 5553
				public int hatCount;
			}

			// Token: 0x02000357 RID: 855
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Elements : HardwareJoystickMap.Platform_Custom.Elements
			{
				// Token: 0x170007A1 RID: 1953
				// (get) Token: 0x0600230C RID: 8972 RVA: 0x0002873C File Offset: 0x0002693C
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x170007A2 RID: 1954
				// (get) Token: 0x0600230D RID: 8973 RVA: 0x00028750 File Offset: 0x00026950
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x0600230E RID: 8974 RVA: 0x0009941C File Offset: 0x0009761C
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x0600230F RID: 8975 RVA: 0x00099480 File Offset: 0x00097680
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							int sourceType = this.axes[i].sourceType;
							switch (sourceType)
							{
							case 0:
								axisRange = AxisRange.Positive;
								return true;
							case 1:
								break;
							case 2:
								axisRange = this.axes[i].sourceHatRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							default:
								if (sourceType != 100)
								{
									throw new NotImplementedException();
								}
								break;
							}
							axisRange = this.axes[i].sourceAxisRange;
							if (this.axes[i].invert)
							{
								axisRange = InputTools.InvertAxisRange(axisRange);
							}
							return true;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x06002310 RID: 8976 RVA: 0x00099544 File Offset: 0x00097744
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_InternalDriver_Base.Elements elements = new HardwareJoystickMap.Platform_InternalDriver_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x06002311 RID: 8977 RVA: 0x00099560 File Offset: 0x00097760
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_InternalDriver_Base.Elements elements = destination as HardwareJoystickMap.Platform_InternalDriver_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_InternalDriver_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_InternalDriver_Base.Button>(this.buttons);
				}

				// Token: 0x040015B2 RID: 5554
				public HardwareJoystickMap.Platform_InternalDriver_Base.Axis[] axes;

				// Token: 0x040015B3 RID: 5555
				public HardwareJoystickMap.Platform_InternalDriver_Base.Button[] buttons;
			}

			// Token: 0x02000358 RID: 856
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Button : HardwareJoystickMap.Platform_Custom.Button
			{
				// Token: 0x06002313 RID: 8979 RVA: 0x000995A4 File Offset: 0x000977A4
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_InternalDriver_Base.Button button = new HardwareJoystickMap.Platform_InternalDriver_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x06002314 RID: 8980 RVA: 0x000995C0 File Offset: 0x000977C0
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_InternalDriver_Base.Button button = destination as HardwareJoystickMap.Platform_InternalDriver_Base.Button;
					if (button == null)
					{
						return;
					}
					button.sourceHat = this.sourceHat;
					button.sourceHatDirection = this.sourceHatDirection;
					button.sourceHatType = this.sourceHatType;
				}

				// Token: 0x040015B4 RID: 5556
				public int sourceHat;

				// Token: 0x040015B5 RID: 5557
				public HatDirection sourceHatDirection;

				// Token: 0x040015B6 RID: 5558
				public HatType sourceHatType;
			}

			// Token: 0x02000359 RID: 857
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Axis : HardwareJoystickMap.Platform_Custom.Axis
			{
				// Token: 0x06002316 RID: 8982 RVA: 0x00099604 File Offset: 0x00097804
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_InternalDriver_Base.Axis axis = new HardwareJoystickMap.Platform_InternalDriver_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x06002317 RID: 8983 RVA: 0x00099620 File Offset: 0x00097820
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_InternalDriver_Base.Axis axis = destination as HardwareJoystickMap.Platform_InternalDriver_Base.Axis;
					if (axis == null)
					{
						return;
					}
					axis.sourceHat = this.sourceHat;
					axis.sourceHatDirection = this.sourceHatDirection;
					axis.sourceHatType = this.sourceHatType;
					axis.sourceHatRange = this.sourceHatRange;
				}

				// Token: 0x040015B7 RID: 5559
				public int sourceHat;

				// Token: 0x040015B8 RID: 5560
				public AxisDirection sourceHatDirection;

				// Token: 0x040015B9 RID: 5561
				public HatType sourceHatType;

				// Token: 0x040015BA RID: 5562
				public AxisRange sourceHatRange;
			}
		}

		// Token: 0x0200035C RID: 860
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_InternalDriver : HardwareJoystickMap.Platform_InternalDriver_Base
		{
			// Token: 0x170007A7 RID: 1959
			// (get) Token: 0x06002329 RID: 9001 RVA: 0x000287C2 File Offset: 0x000269C2
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x0600232A RID: 9002 RVA: 0x00099838 File Offset: 0x00097A38
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0600232B RID: 9003 RVA: 0x00099894 File Offset: 0x00097A94
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_InternalDriver platform_InternalDriver = new HardwareJoystickMap.Platform_InternalDriver();
				this.CopyVars(platform_InternalDriver);
				return platform_InternalDriver;
			}

			// Token: 0x0600232C RID: 9004 RVA: 0x000998B0 File Offset: 0x00097AB0
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_InternalDriver platform_InternalDriver = destination as HardwareJoystickMap.Platform_InternalDriver;
				if (platform_InternalDriver == null)
				{
					return;
				}
				platform_InternalDriver.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_InternalDriver_Base>(this.variants);
			}

			// Token: 0x040015C5 RID: 5573
			public HardwareJoystickMap.Platform_InternalDriver_Base[] variants;
		}

		// Token: 0x0200035D RID: 861
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_SDL2_Base : HardwareJoystickMap.Platform
		{
			// Token: 0x170007A8 RID: 1960
			// (get) Token: 0x0600232E RID: 9006 RVA: 0x000287D2 File Offset: 0x000269D2
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.SDL2;
				}
			}

			// Token: 0x170007A9 RID: 1961
			// (get) Token: 0x0600232F RID: 9007 RVA: 0x000287D6 File Offset: 0x000269D6
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedAxisCount != 0 || this.assignedButtonCount != 0);
				}
			}

			// Token: 0x170007AA RID: 1962
			// (get) Token: 0x06002330 RID: 9008 RVA: 0x00028804 File Offset: 0x00026A04
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x170007AB RID: 1963
			// (get) Token: 0x06002331 RID: 9009 RVA: 0x0002881B File Offset: 0x00026A1B
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x170007AC RID: 1964
			// (get) Token: 0x06002332 RID: 9010 RVA: 0x0002883C File Offset: 0x00026A3C
			internal HardwareJoystickMap.Platform_SDL2_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x170007AD RID: 1965
			// (get) Token: 0x06002333 RID: 9011 RVA: 0x00028853 File Offset: 0x00026A53
			internal HardwareJoystickMap.Platform_SDL2_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x170007AE RID: 1966
			// (get) Token: 0x06002334 RID: 9012 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06002335 RID: 9013 RVA: 0x0002886A File Offset: 0x00026A6A
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x170007AF RID: 1967
			// (get) Token: 0x06002336 RID: 9014 RVA: 0x00028891 File Offset: 0x00026A91
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x170007B0 RID: 1968
			// (get) Token: 0x06002337 RID: 9015 RVA: 0x000288A8 File Offset: 0x00026AA8
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x06002338 RID: 9016 RVA: 0x000998E0 File Offset: 0x00097AE0
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				int num = identifiers.Length;
				if (num < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				int num2 = array.Length;
				for (int i = 0; i < num2; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num3 = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num3 < 0 || num3 >= num)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num3].name;
					}
				}
				return array;
			}

			// Token: 0x06002339 RID: 9017 RVA: 0x00099974 File Offset: 0x00097B74
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				int num = identifiers.Length;
				if (num < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < buttonCount; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num2 = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num2 < 0 || num2 >= num)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num2].name;
					}
				}
				return array;
			}

			// Token: 0x0600233A RID: 9018 RVA: 0x000999FC File Offset: 0x00097BFC
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_SDL2_Base.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (enumerator.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_SDL2_Base.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (enumerator2.Current.elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0600233B RID: 9019 RVA: 0x00099A90 File Offset: 0x00097C90
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_SDL2_Base.Button button in this.IterateButtons())
				{
					buttons[num] = button.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_SDL2_Base.Axis axis in this.IterateAxes())
				{
					axes[num] = axis.elementIdentifier;
					num++;
				}
			}

			// Token: 0x0600233C RID: 9020 RVA: 0x00099B48 File Offset: 0x00097D48
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_SDL2_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x0600233D RID: 9021 RVA: 0x00099C60 File Offset: 0x00097E60
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Axis || this.Axes_orig[i].sourceType == HardwareElementSourceTypeWithHat.Custom)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Button && this.Axes_orig[i].sourceType != HardwareElementSourceTypeWithHat.Hat)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x0600233E RID: 9022 RVA: 0x00099D28 File Offset: 0x00097F28
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x0600233F RID: 9023 RVA: 0x000288BF File Offset: 0x00026ABF
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06002340 RID: 9024 RVA: 0x000288D7 File Offset: 0x00026AD7
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06002341 RID: 9025 RVA: 0x000288F3 File Offset: 0x00026AF3
			internal IEnumerable<HardwareJoystickMap.Platform_SDL2_Base.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num = this.elements.axes.Length;
				int num2;
				for (int i = 0; i < num; i = num2 + 1)
				{
					yield return this.elements.axes[i];
					num2 = i;
				}
				yield break;
			}

			// Token: 0x06002342 RID: 9026 RVA: 0x00028903 File Offset: 0x00026B03
			internal IEnumerable<HardwareJoystickMap.Platform_SDL2_Base.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num = this.elements.buttons.Length;
				int num2;
				for (int i = 0; i < num; i = num2 + 1)
				{
					yield return this.elements.buttons[i];
					num2 = i;
				}
				yield break;
			}

			// Token: 0x170007B1 RID: 1969
			// (get) Token: 0x06002343 RID: 9027 RVA: 0x00028913 File Offset: 0x00026B13
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x06002344 RID: 9028 RVA: 0x00099D7C File Offset: 0x00097F7C
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_SDL2_Base platform_SDL2_Base = new HardwareJoystickMap.Platform_SDL2_Base();
				this.CopyVars(platform_SDL2_Base);
				return platform_SDL2_Base;
			}

			// Token: 0x06002345 RID: 9029 RVA: 0x00099D98 File Offset: 0x00097F98
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				HardwareJoystickMap.Platform_SDL2_Base platform_SDL2_Base = destination as HardwareJoystickMap.Platform_SDL2_Base;
				if (platform_SDL2_Base == null)
				{
					return;
				}
				platform_SDL2_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_SDL2_Base.Elements>(this.elements);
			}

			// Token: 0x040015C6 RID: 5574
			public HardwareJoystickMap.Platform_SDL2_Base.MatchingCriteria matchingCriteria;

			// Token: 0x040015C7 RID: 5575
			public HardwareJoystickMap.Platform_SDL2_Base.Elements elements;

			// Token: 0x0200035E RID: 862
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class MatchingCriteria : HardwareJoystickMap.MatchingCriteria_Base
			{
				// Token: 0x170007B2 RID: 1970
				// (get) Token: 0x06002347 RID: 9031 RVA: 0x0002891B File Offset: 0x00026B1B
				internal override bool hasData
				{
					get
					{
						return !this.disabled && ((this.productGUID != null && this.productGUID.Length != 0) || (this.productName != null && this.productName.Length != 0));
					}
				}

				// Token: 0x170007B3 RID: 1971
				// (get) Token: 0x06002348 RID: 9032 RVA: 0x000263B0 File Offset: 0x000245B0
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed;
					}
				}

				// Token: 0x06002349 RID: 9033 RVA: 0x00099DC4 File Offset: 0x00097FC4
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (strictMatch)
					{
						if (PidVid.ArrayContains(this.productGUID, ref bridgedControllerHWInfo.hw_pidVid))
						{
							if (!ArrayTools.Contains<PidVid>(Consts.questionablePidVids, bridgedControllerHWInfo.hw_pidVid))
							{
								return true;
							}
							if (this.productName == null || this.productName.Length == 0)
							{
								return true;
							}
						}
						return this.AnyNameMatches(bridgedControllerHWInfo);
					}
					return this.AnyNameMatches(bridgedControllerHWInfo);
				}

				// Token: 0x170007B4 RID: 1972
				// (get) Token: 0x0600234A RID: 9034 RVA: 0x00012B63 File Offset: 0x00010D63
				internal override int alternateElementCount
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x0600234B RID: 9035 RVA: 0x0001534B File Offset: 0x0001354B
				internal override HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base GetAlternateElementCount(int index)
				{
					return null;
				}

				// Token: 0x0600234C RID: 9036 RVA: 0x0002894E File Offset: 0x00026B4E
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched) && (alternateMatched || this.hatCount < 0 || bridgedControllerHWInfo.hardwareHatCount == this.hatCount);
				}

				// Token: 0x0600234D RID: 9037 RVA: 0x0002897B File Offset: 0x00026B7B
				private bool AnyNameMatches(BridgedControllerHWInfo bridgedControllerHWInfo)
				{
					return this.NameMatches(bridgedControllerHWInfo.hw_productName, this.productName, this.productName_useRegex) || this.NameMatches(bridgedControllerHWInfo.hw_systemDeviceName, this.systemName, this.systemName_useRegex);
				}

				// Token: 0x0600234E RID: 9038 RVA: 0x00092424 File Offset: 0x00090624
				private bool NameMatches(string name, string[] names, bool useRegex)
				{
					if (string.IsNullOrEmpty(name) || names == null)
					{
						return false;
					}
					string text = name.Trim();
					for (int i = 0; i < names.Length; i++)
					{
						if (!string.IsNullOrEmpty(names[i]) && HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text, names[i], useRegex))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x0600234F RID: 9039 RVA: 0x00099E48 File Offset: 0x00098048
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_SDL2_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_SDL2_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x06002350 RID: 9040 RVA: 0x00099E64 File Offset: 0x00098064
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_SDL2_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_SDL2_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.hatCount = this.hatCount;
					matchingCriteria.manufacturer_useRegex = this.manufacturer_useRegex;
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.systemName_useRegex = this.systemName_useRegex;
					matchingCriteria.manufacturer = ArrayTools.ShallowCopy<string>(this.manufacturer);
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.systemName = ArrayTools.ShallowCopy<string>(this.systemName);
					matchingCriteria.productGUID = ArrayTools.ShallowCopy<string>(this.productGUID);
				}

				// Token: 0x040015C8 RID: 5576
				public int hatCount;

				// Token: 0x040015C9 RID: 5577
				public bool manufacturer_useRegex;

				// Token: 0x040015CA RID: 5578
				public bool productName_useRegex;

				// Token: 0x040015CB RID: 5579
				public bool systemName_useRegex;

				// Token: 0x040015CC RID: 5580
				public string[] manufacturer;

				// Token: 0x040015CD RID: 5581
				public string[] productName;

				// Token: 0x040015CE RID: 5582
				public string[] systemName;

				// Token: 0x040015CF RID: 5583
				public string[] productGUID;

				// Token: 0x0200035F RID: 863
				[Serializable]
				public sealed class ElementCount : HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base
				{
					// Token: 0x06002353 RID: 9043 RVA: 0x00099EF8 File Offset: 0x000980F8
					public override object DeepClone()
					{
						HardwareJoystickMap.Platform_SDL2_Base.MatchingCriteria.ElementCount elementCount = new HardwareJoystickMap.Platform_SDL2_Base.MatchingCriteria.ElementCount();
						this.HRBflrmCUubHhjlzZqVqAEsvoTOB(elementCount);
						return elementCount;
					}

					// Token: 0x06002354 RID: 9044 RVA: 0x00099F14 File Offset: 0x00098114
					internal override void HRBflrmCUubHhjlzZqVqAEsvoTOB(HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base A_1)
					{
						base.HRBflrmCUubHhjlzZqVqAEsvoTOB(A_1);
						HardwareJoystickMap.Platform_SDL2_Base.MatchingCriteria.ElementCount elementCount = A_1 as HardwareJoystickMap.Platform_SDL2_Base.MatchingCriteria.ElementCount;
						if (elementCount == null)
						{
							return;
						}
						elementCount.hatCount = this.hatCount;
					}

					// Token: 0x06002355 RID: 9045 RVA: 0x000289B6 File Offset: 0x00026BB6
					internal override bool kDrsWkMmAXAdaUqGRIoDPUeKTcGO(BridgedControllerHWInfo A_1)
					{
						return base.kDrsWkMmAXAdaUqGRIoDPUeKTcGO(A_1) && (this.hatCount < 0 || this.hatCount == A_1.hardwareHatCount);
					}

					// Token: 0x040015D0 RID: 5584
					public int hatCount;
				}
			}

			// Token: 0x02000360 RID: 864
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Elements : HardwareJoystickMap.Elements_Base
			{
				// Token: 0x170007B5 RID: 1973
				// (get) Token: 0x06002356 RID: 9046 RVA: 0x000289DC File Offset: 0x00026BDC
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x170007B6 RID: 1974
				// (get) Token: 0x06002357 RID: 9047 RVA: 0x000289F0 File Offset: 0x00026BF0
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x06002358 RID: 9048 RVA: 0x00028A04 File Offset: 0x00026C04
				internal HardwareJoystickMap.Platform_SDL2_Base.Axis GetAxis(int axisIndex)
				{
					if (this.axes == null || axisIndex < 0 || axisIndex >= this.axes.Length)
					{
						return null;
					}
					return this.axes[axisIndex];
				}

				// Token: 0x170007B7 RID: 1975
				// (get) Token: 0x06002359 RID: 9049 RVA: 0x00028A27 File Offset: 0x00026C27
				internal IEnumerable<HardwareJoystickMap.Platform_SDL2_Base.Axis> Axes
				{
					get
					{
						if (this.axes == null)
						{
							yield break;
						}
						int num;
						for (int i = 0; i < this.axes.Length; i = num + 1)
						{
							yield return this.axes[i];
							num = i;
						}
						yield break;
					}
				}

				// Token: 0x170007B8 RID: 1976
				// (get) Token: 0x0600235A RID: 9050 RVA: 0x00028A37 File Offset: 0x00026C37
				internal IEnumerable<HardwareJoystickMap.Platform_SDL2_Base.Button> Buttons
				{
					get
					{
						if (this.buttons == null)
						{
							yield break;
						}
						int num;
						for (int i = 0; i < this.buttons.Length; i = num + 1)
						{
							yield return this.buttons[i];
							num = i;
						}
						yield break;
					}
				}

				// Token: 0x0600235B RID: 9051 RVA: 0x00099F40 File Offset: 0x00098140
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x0600235C RID: 9052 RVA: 0x00099FA4 File Offset: 0x000981A4
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							HardwareElementSourceTypeWithHat sourceType = this.axes[i].sourceType;
							switch (sourceType)
							{
							case HardwareElementSourceTypeWithHat.Button:
								axisRange = AxisRange.Positive;
								return true;
							case HardwareElementSourceTypeWithHat.Axis:
								break;
							case HardwareElementSourceTypeWithHat.Hat:
								axisRange = this.axes[i].sourceHatRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							default:
								if (sourceType != HardwareElementSourceTypeWithHat.Custom)
								{
									throw new NotImplementedException();
								}
								break;
							}
							axisRange = this.axes[i].sourceAxisRange;
							if (this.axes[i].invert)
							{
								axisRange = InputTools.InvertAxisRange(axisRange);
							}
							return true;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x0600235D RID: 9053 RVA: 0x0009A068 File Offset: 0x00098268
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_SDL2_Base.Elements elements = new HardwareJoystickMap.Platform_SDL2_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x0600235E RID: 9054 RVA: 0x0009A084 File Offset: 0x00098284
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_SDL2_Base.Elements elements = destination as HardwareJoystickMap.Platform_SDL2_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_SDL2_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_SDL2_Base.Button>(this.buttons);
				}

				// Token: 0x040015D1 RID: 5585
				public HardwareJoystickMap.Platform_SDL2_Base.Axis[] axes;

				// Token: 0x040015D2 RID: 5586
				public HardwareJoystickMap.Platform_SDL2_Base.Button[] buttons;
			}

			// Token: 0x02000363 RID: 867
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public abstract class Element : IDeepCloneable
			{
				// Token: 0x06002370 RID: 9072
				public abstract object DeepClone();

				// Token: 0x06002371 RID: 9073 RVA: 0x00011D31 File Offset: 0x0000FF31
				protected virtual void ImportVars(HardwareJoystickMap.Platform_SDL2_Base.Element source)
				{
				}
			}

			// Token: 0x02000364 RID: 868
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public class Button : HardwareJoystickMap.Platform_SDL2_Base.Element
			{
				// Token: 0x06002373 RID: 9075 RVA: 0x00028AA5 File Offset: 0x00026CA5
				public Button()
				{
					this.sourceType = HardwareElementSourceTypeWithHat.Button;
				}

				// Token: 0x06002374 RID: 9076 RVA: 0x00028AB4 File Offset: 0x00026CB4
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_SDL2_Base.Button button = new HardwareJoystickMap.Platform_SDL2_Base.Button();
					button.ImportVars(this);
					return button;
				}

				// Token: 0x06002375 RID: 9077 RVA: 0x0009A260 File Offset: 0x00098460
				protected override void ImportVars(HardwareJoystickMap.Platform_SDL2_Base.Element source)
				{
					base.ImportVars(source);
					HardwareJoystickMap.Platform_SDL2_Base.Button button = source as HardwareJoystickMap.Platform_SDL2_Base.Button;
					if (button == null)
					{
						return;
					}
					this.elementIdentifier = button.elementIdentifier;
					this.sourceType = button.sourceType;
					this.sourceButton = button.sourceButton;
					this.sourceAxis = button.sourceAxis;
					this.sourceAxisPole = button.sourceAxisPole;
					this.axisDeadZone = button.axisDeadZone;
					this.sourceHat = button.sourceHat;
					this.sourceHatType = button.sourceHatType;
					this.sourceHatDirection = button.sourceHatDirection;
					this.requireMultipleButtons = button.requireMultipleButtons;
					this.requiredButtons = ArrayTools.ShallowCopy<int>(button.requiredButtons);
					this.ignoreIfButtonsActive = button.ignoreIfButtonsActive;
					this.ignoreIfButtonsActiveButtons = ArrayTools.ShallowCopy<int>(button.ignoreIfButtonsActiveButtons);
					this.buttonInfo = MiscTools.DeepClone<HardwareButtonInfo>(button.buttonInfo);
				}

				// Token: 0x040015DD RID: 5597
				public int elementIdentifier;

				// Token: 0x040015DE RID: 5598
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x040015DF RID: 5599
				public int sourceButton;

				// Token: 0x040015E0 RID: 5600
				public int sourceAxis;

				// Token: 0x040015E1 RID: 5601
				public Pole sourceAxisPole;

				// Token: 0x040015E2 RID: 5602
				public float axisDeadZone;

				// Token: 0x040015E3 RID: 5603
				public int sourceHat;

				// Token: 0x040015E4 RID: 5604
				public HatType sourceHatType;

				// Token: 0x040015E5 RID: 5605
				public HatDirection sourceHatDirection;

				// Token: 0x040015E6 RID: 5606
				public bool requireMultipleButtons;

				// Token: 0x040015E7 RID: 5607
				public int[] requiredButtons;

				// Token: 0x040015E8 RID: 5608
				public bool ignoreIfButtonsActive;

				// Token: 0x040015E9 RID: 5609
				public int[] ignoreIfButtonsActiveButtons;

				// Token: 0x040015EA RID: 5610
				public HardwareButtonInfo buttonInfo;
			}

			// Token: 0x02000365 RID: 869
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public class Axis : HardwareJoystickMap.Platform_SDL2_Base.Element
			{
				// Token: 0x06002376 RID: 9078 RVA: 0x00028AC2 File Offset: 0x00026CC2
				public Axis()
				{
					this.sourceType = HardwareElementSourceTypeWithHat.Axis;
				}

				// Token: 0x06002377 RID: 9079 RVA: 0x00028AD1 File Offset: 0x00026CD1
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_SDL2_Base.Axis axis = new HardwareJoystickMap.Platform_SDL2_Base.Axis();
					axis.ImportVars(this);
					return axis;
				}

				// Token: 0x06002378 RID: 9080 RVA: 0x0009A338 File Offset: 0x00098538
				protected override void ImportVars(HardwareJoystickMap.Platform_SDL2_Base.Element source)
				{
					base.ImportVars(source);
					HardwareJoystickMap.Platform_SDL2_Base.Axis axis = source as HardwareJoystickMap.Platform_SDL2_Base.Axis;
					if (axis == null)
					{
						return;
					}
					this.elementIdentifier = axis.elementIdentifier;
					this.sourceType = axis.sourceType;
					this.sourceAxis = axis.sourceAxis;
					this.sourceAxisRange = axis.sourceAxisRange;
					this.invert = axis.invert;
					this.axisDeadZone = axis.axisDeadZone;
					this.calibrateAxis = axis.calibrateAxis;
					this.axisZero = axis.axisZero;
					this.axisMin = axis.axisMin;
					this.axisMax = axis.axisMax;
					this.axisInfo = MiscTools.DeepClone<HardwareAxisInfo>(axis.axisInfo);
					this.sourceButton = axis.sourceButton;
					this.buttonAxisContribution = axis.buttonAxisContribution;
					this.sourceHat = axis.sourceHat;
					this.sourceHatDirection = axis.sourceHatDirection;
					this.sourceHatRange = axis.sourceHatRange;
					this.alternateCalibrations = MiscTools.DeepClone<HardwareJoystickMap.AxisCalibrationInfoEntry>(axis.alternateCalibrations);
				}

				// Token: 0x040015EB RID: 5611
				public int elementIdentifier;

				// Token: 0x040015EC RID: 5612
				public HardwareElementSourceTypeWithHat sourceType;

				// Token: 0x040015ED RID: 5613
				public int sourceAxis;

				// Token: 0x040015EE RID: 5614
				public AxisRange sourceAxisRange;

				// Token: 0x040015EF RID: 5615
				public bool invert;

				// Token: 0x040015F0 RID: 5616
				public float axisDeadZone;

				// Token: 0x040015F1 RID: 5617
				public bool calibrateAxis;

				// Token: 0x040015F2 RID: 5618
				public float axisZero;

				// Token: 0x040015F3 RID: 5619
				public float axisMin;

				// Token: 0x040015F4 RID: 5620
				public float axisMax;

				// Token: 0x040015F5 RID: 5621
				public HardwareJoystickMap.AxisCalibrationInfoEntry[] alternateCalibrations;

				// Token: 0x040015F6 RID: 5622
				public HardwareAxisInfo axisInfo;

				// Token: 0x040015F7 RID: 5623
				public int sourceButton;

				// Token: 0x040015F8 RID: 5624
				public Pole buttonAxisContribution;

				// Token: 0x040015F9 RID: 5625
				public int sourceHat;

				// Token: 0x040015FA RID: 5626
				public AxisDirection sourceHatDirection;

				// Token: 0x040015FB RID: 5627
				public AxisRange sourceHatRange;
			}
		}

		// Token: 0x02000368 RID: 872
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_SDL2 : HardwareJoystickMap.Platform_SDL2_Base
		{
			// Token: 0x170007C1 RID: 1985
			// (get) Token: 0x06002389 RID: 9097 RVA: 0x00028B3D File Offset: 0x00026D3D
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x0600238A RID: 9098 RVA: 0x0009A610 File Offset: 0x00098810
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0600238B RID: 9099 RVA: 0x0009A66C File Offset: 0x0009886C
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_SDL2 platform_SDL = new HardwareJoystickMap.Platform_SDL2();
				this.CopyVars(platform_SDL);
				return platform_SDL;
			}

			// Token: 0x0600238C RID: 9100 RVA: 0x0009A688 File Offset: 0x00098888
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_SDL2 platform_SDL = destination as HardwareJoystickMap.Platform_SDL2;
				if (platform_SDL == null)
				{
					return;
				}
				platform_SDL.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_SDL2_Base>(this.variants);
			}

			// Token: 0x04001608 RID: 5640
			public HardwareJoystickMap.Platform_SDL2_Base[] variants;
		}

		// Token: 0x02000369 RID: 873
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_Steam_Base : HardwareJoystickMap.Platform
		{
			// Token: 0x170007C2 RID: 1986
			// (get) Token: 0x0600238E RID: 9102 RVA: 0x00028B4D File Offset: 0x00026D4D
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x170007C3 RID: 1987
			// (get) Token: 0x0600238F RID: 9103 RVA: 0x00028B64 File Offset: 0x00026D64
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x170007C4 RID: 1988
			// (get) Token: 0x06002390 RID: 9104 RVA: 0x00028B7B File Offset: 0x00026D7B
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.Steam;
				}
			}

			// Token: 0x170007C5 RID: 1989
			// (get) Token: 0x06002391 RID: 9105 RVA: 0x00028B7F File Offset: 0x00026D7F
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedAxisCount != 0 || this.assignedButtonCount != 0);
				}
			}

			// Token: 0x170007C6 RID: 1990
			// (get) Token: 0x06002392 RID: 9106 RVA: 0x00028BAD File Offset: 0x00026DAD
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x170007C7 RID: 1991
			// (get) Token: 0x06002393 RID: 9107 RVA: 0x00028BC4 File Offset: 0x00026DC4
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x170007C8 RID: 1992
			// (get) Token: 0x06002394 RID: 9108 RVA: 0x00028BE5 File Offset: 0x00026DE5
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x170007C9 RID: 1993
			// (get) Token: 0x06002395 RID: 9109 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06002396 RID: 9110 RVA: 0x00028BED File Offset: 0x00026DED
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x06002397 RID: 9111 RVA: 0x00028C14 File Offset: 0x00026E14
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				return new string[0];
			}

			// Token: 0x06002398 RID: 9112 RVA: 0x00028C14 File Offset: 0x00026E14
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				return new string[0];
			}

			// Token: 0x06002399 RID: 9113 RVA: 0x00012B63 File Offset: 0x00010D63
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				return false;
			}

			// Token: 0x0600239A RID: 9114 RVA: 0x00028C1C File Offset: 0x00026E1C
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[0];
				axes = new int[0];
			}

			// Token: 0x0600239B RID: 9115 RVA: 0x00028C2E File Offset: 0x00026E2E
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				return new AxisCalibrationData[0];
			}

			// Token: 0x0600239C RID: 9116 RVA: 0x00028C36 File Offset: 0x00026E36
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = new AxisRange[0];
				axisInfos = new HardwareAxisInfo[0];
			}

			// Token: 0x0600239D RID: 9117 RVA: 0x00028C48 File Offset: 0x00026E48
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = new HardwareButtonInfo[0];
			}

			// Token: 0x0600239E RID: 9118 RVA: 0x00028C52 File Offset: 0x00026E52
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x0600239F RID: 9119 RVA: 0x00028C6A File Offset: 0x00026E6A
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x060023A0 RID: 9120 RVA: 0x0009A6B8 File Offset: 0x000988B8
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_Steam_Base platform_Steam_Base = new HardwareJoystickMap.Platform_Steam_Base();
				this.CopyVars(platform_Steam_Base);
				return platform_Steam_Base;
			}

			// Token: 0x060023A1 RID: 9121 RVA: 0x0009A6D4 File Offset: 0x000988D4
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				HardwareJoystickMap.Platform_Steam_Base platform_Steam_Base = destination as HardwareJoystickMap.Platform_Steam_Base;
				if (platform_Steam_Base == null)
				{
					return;
				}
				platform_Steam_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_Steam_Base.MatchingCriteria>(this.matchingCriteria);
				platform_Steam_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_Steam_Base.Elements>(this.elements);
			}

			// Token: 0x04001609 RID: 5641
			public HardwareJoystickMap.Platform_Steam_Base.MatchingCriteria matchingCriteria;

			// Token: 0x0400160A RID: 5642
			public HardwareJoystickMap.Platform_Steam_Base.Elements elements;

			// Token: 0x0200036A RID: 874
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class MatchingCriteria : HardwareJoystickMap.MatchingCriteria_Base
			{
				// Token: 0x170007CA RID: 1994
				// (get) Token: 0x060023A3 RID: 9123 RVA: 0x0001301E File Offset: 0x0001121E
				internal override bool hasData
				{
					get
					{
						return true;
					}
				}

				// Token: 0x170007CB RID: 1995
				// (get) Token: 0x060023A4 RID: 9124 RVA: 0x000263B0 File Offset: 0x000245B0
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed;
					}
				}

				// Token: 0x060023A5 RID: 9125 RVA: 0x00028C86 File Offset: 0x00026E86
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					return (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed) || (!this.disabled && this.isAllowed);
				}

				// Token: 0x170007CC RID: 1996
				// (get) Token: 0x060023A6 RID: 9126 RVA: 0x00012B63 File Offset: 0x00010D63
				internal override int alternateElementCount
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x060023A7 RID: 9127 RVA: 0x0001534B File Offset: 0x0001354B
				internal override HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base GetAlternateElementCount(int index)
				{
					return null;
				}

				// Token: 0x060023A8 RID: 9128 RVA: 0x00026A95 File Offset: 0x00024C95
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched);
				}

				// Token: 0x060023A9 RID: 9129 RVA: 0x0009A710 File Offset: 0x00098910
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Steam_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_Steam_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x060023AA RID: 9130 RVA: 0x00028CB7 File Offset: 0x00026EB7
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Steam_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_Steam_Base.MatchingCriteria;
				}
			}

			// Token: 0x0200036B RID: 875
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class Elements : HardwareJoystickMap.Elements_Base
			{
				// Token: 0x170007CD RID: 1997
				// (get) Token: 0x060023AC RID: 9132 RVA: 0x00012B63 File Offset: 0x00010D63
				public override int buttonCount
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x170007CE RID: 1998
				// (get) Token: 0x060023AD RID: 9133 RVA: 0x00012B63 File Offset: 0x00010D63
				public override int axisCount
				{
					get
					{
						return 0;
					}
				}

				// Token: 0x060023AE RID: 9134 RVA: 0x0009A72C File Offset: 0x0009892C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_Steam_Base.Elements elements = new HardwareJoystickMap.Platform_Steam_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x060023AF RID: 9135 RVA: 0x00028CC7 File Offset: 0x00026EC7
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_Steam_Base.Elements elements = destination as HardwareJoystickMap.Platform_Steam_Base.Elements;
				}

				// Token: 0x060023B0 RID: 9136 RVA: 0x00028CD7 File Offset: 0x00026ED7
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					return elementIdentifier.elementType;
				}

				// Token: 0x060023B1 RID: 9137 RVA: 0x00028CDF File Offset: 0x00026EDF
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					axisRange = AxisRange.Full;
					return false;
				}
			}
		}

		// Token: 0x0200036C RID: 876
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_Steam : HardwareJoystickMap.Platform_Steam_Base
		{
			// Token: 0x170007CF RID: 1999
			// (get) Token: 0x060023B3 RID: 9139 RVA: 0x00028CE5 File Offset: 0x00026EE5
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x060023B4 RID: 9140 RVA: 0x0009A748 File Offset: 0x00098948
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060023B5 RID: 9141 RVA: 0x0009A7A4 File Offset: 0x000989A4
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_Steam platform_Steam = new HardwareJoystickMap.Platform_Steam();
				this.CopyVars(platform_Steam);
				return platform_Steam;
			}

			// Token: 0x060023B6 RID: 9142 RVA: 0x0009A7C0 File Offset: 0x000989C0
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_Steam platform_Steam = destination as HardwareJoystickMap.Platform_Steam;
				if (platform_Steam == null)
				{
					return;
				}
				platform_Steam.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_Steam_Base>(this.variants);
			}

			// Token: 0x0400160B RID: 5643
			public HardwareJoystickMap.Platform_Steam_Base[] variants;
		}

		// Token: 0x0200036D RID: 877
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_WebGL_Base : HardwareJoystickMap.Platform_Custom
		{
			// Token: 0x170007D0 RID: 2000
			// (get) Token: 0x060023B8 RID: 9144 RVA: 0x00028CF5 File Offset: 0x00026EF5
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x170007D1 RID: 2001
			// (get) Token: 0x060023B9 RID: 9145 RVA: 0x00028D0C File Offset: 0x00026F0C
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x170007D2 RID: 2002
			// (get) Token: 0x060023BA RID: 9146 RVA: 0x00028D23 File Offset: 0x00026F23
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.WebGL;
				}
			}

			// Token: 0x170007D3 RID: 2003
			// (get) Token: 0x060023BB RID: 9147 RVA: 0x0009A7F0 File Offset: 0x000989F0
			internal override HardwareJoystickMap.Platform_Custom.Axis[] Axes
			{
				get
				{
					if (this._axesOrigGame == null)
					{
						HardwareJoystickMap.Platform_WebGL_Base.Axis[] axes_orig = this.Axes_orig;
						if (axes_orig != null)
						{
							this._axesOrigGame = new HardwareJoystickMap.Platform_Custom.Axis[axes_orig.Length];
							for (int i = 0; i < axes_orig.Length; i++)
							{
								this._axesOrigGame[i] = axes_orig[i];
							}
						}
					}
					return this._axesOrigGame;
				}
			}

			// Token: 0x170007D4 RID: 2004
			// (get) Token: 0x060023BC RID: 9148 RVA: 0x0009A83C File Offset: 0x00098A3C
			internal override HardwareJoystickMap.Platform_Custom.Button[] Buttons
			{
				get
				{
					if (this._buttonsOrigGame == null)
					{
						HardwareJoystickMap.Platform_WebGL_Base.Button[] buttons_orig = this.Buttons_orig;
						if (buttons_orig != null)
						{
							this._buttonsOrigGame = new HardwareJoystickMap.Platform_Custom.Button[buttons_orig.Length];
							for (int i = 0; i < buttons_orig.Length; i++)
							{
								this._buttonsOrigGame[i] = buttons_orig[i];
							}
						}
					}
					return this._buttonsOrigGame;
				}
			}

			// Token: 0x170007D5 RID: 2005
			// (get) Token: 0x060023BD RID: 9149 RVA: 0x00028D27 File Offset: 0x00026F27
			internal HardwareJoystickMap.Platform_WebGL_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x170007D6 RID: 2006
			// (get) Token: 0x060023BE RID: 9150 RVA: 0x00028D3E File Offset: 0x00026F3E
			internal HardwareJoystickMap.Platform_WebGL_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x170007D7 RID: 2007
			// (get) Token: 0x060023BF RID: 9151 RVA: 0x00028D55 File Offset: 0x00026F55
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x170007D8 RID: 2008
			// (get) Token: 0x060023C0 RID: 9152 RVA: 0x00028D83 File Offset: 0x00026F83
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x170007D9 RID: 2009
			// (get) Token: 0x060023C1 RID: 9153 RVA: 0x00028D9A File Offset: 0x00026F9A
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x170007DA RID: 2010
			// (get) Token: 0x060023C2 RID: 9154 RVA: 0x00028DBB File Offset: 0x00026FBB
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x170007DB RID: 2011
			// (get) Token: 0x060023C3 RID: 9155 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x060023C4 RID: 9156 RVA: 0x00028DC3 File Offset: 0x00026FC3
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x060023C5 RID: 9157 RVA: 0x00028DEA File Offset: 0x00026FEA
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060023C6 RID: 9158 RVA: 0x00028DFA File Offset: 0x00026FFA
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x060023C7 RID: 9159 RVA: 0x0009A888 File Offset: 0x00098A88
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060023C8 RID: 9160 RVA: 0x0009A914 File Offset: 0x00098B14
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x060023C9 RID: 9161 RVA: 0x0009A99C File Offset: 0x00098B9C
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_WebGL_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_WebGL_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060023CA RID: 9162 RVA: 0x0009AA3C File Offset: 0x00098C3C
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Button button in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_WebGL_Base.Button button2 = (HardwareJoystickMap.Platform_WebGL_Base.Button)button;
					buttons[num] = button2.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Axis axis in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_WebGL_Base.Axis axis2 = (HardwareJoystickMap.Platform_WebGL_Base.Axis)axis;
					axes[num] = axis2.elementIdentifier;
					num++;
				}
			}

			// Token: 0x060023CB RID: 9163 RVA: 0x0009AB00 File Offset: 0x00098D00
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_WebGL_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == 1 || axes_orig[i].sourceType == 100)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != 0)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x060023CC RID: 9164 RVA: 0x0009AC0C File Offset: 0x00098E0C
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == 1 || this.Axes_orig[i].sourceType == 100)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != 0)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x060023CD RID: 9165 RVA: 0x0009ACC0 File Offset: 0x00098EC0
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x060023CE RID: 9166 RVA: 0x00028E0A File Offset: 0x0002700A
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x060023CF RID: 9167 RVA: 0x00028E22 File Offset: 0x00027022
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x060023D0 RID: 9168 RVA: 0x0009AD14 File Offset: 0x00098F14
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_WebGL_Base platform_WebGL_Base = new HardwareJoystickMap.Platform_WebGL_Base();
				this.CopyVars(platform_WebGL_Base);
				return platform_WebGL_Base;
			}

			// Token: 0x060023D1 RID: 9169 RVA: 0x0009AD30 File Offset: 0x00098F30
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_WebGL_Base platform_WebGL_Base = destination as HardwareJoystickMap.Platform_WebGL_Base;
				if (platform_WebGL_Base == null)
				{
					return;
				}
				platform_WebGL_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria>(this.matchingCriteria);
				platform_WebGL_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_WebGL_Base.Elements>(this.elements);
			}

			// Token: 0x0400160C RID: 5644
			public HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria matchingCriteria;

			// Token: 0x0400160D RID: 5645
			public HardwareJoystickMap.Platform_WebGL_Base.Elements elements;

			// Token: 0x0400160E RID: 5646
			private HardwareJoystickMap.Platform_Custom.Axis[] _axesOrigGame;

			// Token: 0x0400160F RID: 5647
			private HardwareJoystickMap.Platform_Custom.Button[] _buttonsOrigGame;

			// Token: 0x0200036E RID: 878
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class MatchingCriteria : HardwareJoystickMap.Platform_Custom.MatchingCriteria
			{
				// Token: 0x170007DC RID: 2012
				// (get) Token: 0x060023D3 RID: 9171 RVA: 0x0009AD74 File Offset: 0x00098F74
				internal override bool hasData
				{
					get
					{
						return base.hasData || (this.productName != null && this.productName.Length != 0) || (this.mapping != null && this.mapping.Length != 0) || (this.productGUID != null && this.productGUID.Length != 0) || (this.elementCount != null && this.elementCount.Length != 0) || (this.clientInfo != null && this.clientInfo.Length != 0);
					}
				}

				// Token: 0x170007DD RID: 2013
				// (get) Token: 0x060023D4 RID: 9172 RVA: 0x000279CF File Offset: 0x00025BCF
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && !this.disabled;
					}
				}

				// Token: 0x060023D5 RID: 9173 RVA: 0x0009ADEC File Offset: 0x00098FEC
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					bool flag = false;
					string text = StringTools.Trim(this.tag);
					if (!string.IsNullOrEmpty(text) && !string.Equals(bridgedControllerHWInfo.definitionMatchTag, text, 5))
					{
						return false;
					}
					if (this.clientInfo != null && this.clientInfo.Length != 0)
					{
						bool flag2 = false;
						for (int i = 0; i < this.clientInfo.Length; i++)
						{
							HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria.ClientInfo clientInfo = this.clientInfo[i];
							if (clientInfo != null)
							{
								if (clientInfo.browser != 0)
								{
									if (clientInfo.browser != (int)bridgedControllerHWInfo.webGL_webBrowserType)
									{
										goto IL_00FE;
									}
									if (!HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria.CheckBrowserVersion(clientInfo.browser, clientInfo.browserVersionMin, clientInfo.browserVersionMax, bridgedControllerHWInfo.webGL_webBrowserVersionSplit))
									{
										return false;
									}
								}
								if (clientInfo.os != 0)
								{
									if (clientInfo.os != (int)bridgedControllerHWInfo.webGL_osType)
									{
										goto IL_00FE;
									}
									if (!HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria.CheckOSVersion(clientInfo.osVersionMin, clientInfo.osVersionMax, bridgedControllerHWInfo.webGL_osVersionSplit))
									{
										return false;
									}
								}
								flag2 = true;
								break;
							}
							IL_00FE:;
						}
						if (!flag2)
						{
							return false;
						}
						flag = true;
					}
					if (this.elementCount != null && this.elementCount.Length != 0)
					{
						bool flag3 = false;
						for (int j = 0; j < this.elementCount.Length; j++)
						{
							HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base elementCount_Base = this.elementCount[j];
							if (elementCount_Base != null && (elementCount_Base.buttonCount < 0 || elementCount_Base.buttonCount == bridgedControllerHWInfo.hardwareButtonCount) && (elementCount_Base.axisCount < 0 || elementCount_Base.axisCount == bridgedControllerHWInfo.hardwareAxisCount))
							{
								flag3 = true;
							}
						}
						if (!flag3)
						{
							return false;
						}
						flag = true;
					}
					if (this.mapping != null && this.mapping.Length != 0)
					{
						bool flag4 = false;
						for (int k = 0; k < this.mapping.Length; k++)
						{
							if (this.mapping[k] == (int)bridgedControllerHWInfo.webGL_mappingType)
							{
								flag4 = true;
							}
						}
						if (!flag4)
						{
							return false;
						}
						flag = true;
					}
					bool flag5 = false;
					bool flag6 = false;
					if (this.productGUID != null && this.productGUID.Length != 0 && !ArrayTools.Contains<PidVid>(Consts.questionablePidVids, bridgedControllerHWInfo.hw_pidVid))
					{
						flag6 = true;
						for (int l = 0; l < this.productGUID.Length; l++)
						{
							if (bridgedControllerHWInfo.hw_pidVid.Equals(this.productGUID[l]))
							{
								flag5 = true;
								break;
							}
						}
					}
					if (flag5)
					{
						return true;
					}
					string text2 = StringTools.Trim(bridgedControllerHWInfo.hw_productName);
					if (text2 == null)
					{
						text2 = string.Empty;
					}
					if (this.productName != null && this.productName.Length != 0)
					{
						flag6 = true;
						for (int m = 0; m < this.productName.Length; m++)
						{
							string text3 = this.productName[m];
							if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(text2, text3, this.productName_useRegex))
							{
								flag5 = true;
								break;
							}
						}
					}
					return flag5 || (!flag6 && flag);
				}

				// Token: 0x060023D6 RID: 9174 RVA: 0x0009B0A0 File Offset: 0x000992A0
				private static bool CheckBrowserVersion(int browser, string versionMin, string versionMax, string[] currentVersion)
				{
					versionMin = StringTools.Trim(versionMin);
					versionMax = StringTools.Trim(versionMax);
					bool flag = !string.IsNullOrEmpty(versionMin);
					bool flag2 = !string.IsNullOrEmpty(versionMax);
					if (!flag && !flag2)
					{
						return true;
					}
					if (currentVersion == null || currentVersion.Length == 0)
					{
						return false;
					}
					if (browser - -1 > 1)
					{
						if (browser - 1 > 5)
						{
						}
						if (flag)
						{
							string[] array = versionMin.Split(new char[] { '.' });
							int num = MathTools.Min(array.Length, currentVersion.Length);
							bool flag3 = false;
							for (int i = 0; i < num; i++)
							{
								int num2;
								bool flag4 = int.TryParse(array[i], ref num2);
								int num3;
								bool flag5 = int.TryParse(currentVersion[i], ref num3);
								if (flag4 && !flag5)
								{
									return false;
								}
								if (!flag4)
								{
									break;
								}
								if (num3 < num2)
								{
									return false;
								}
								flag3 = true;
							}
							if (!flag3)
							{
								return false;
							}
						}
						if (flag2)
						{
							string[] array2 = versionMax.Split(new char[] { '.' });
							int num4 = MathTools.Min(array2.Length, currentVersion.Length);
							bool flag6 = false;
							for (int j = 0; j < num4; j++)
							{
								int num5;
								bool flag7 = int.TryParse(array2[j], ref num5);
								int num6;
								bool flag8 = int.TryParse(currentVersion[j], ref num6);
								if (flag7 && !flag8)
								{
									return false;
								}
								if (!flag7)
								{
									break;
								}
								if (num6 > num5)
								{
									return false;
								}
								flag6 = true;
							}
							if (!flag6)
							{
								return false;
							}
						}
						return true;
					}
					return true;
				}

				// Token: 0x060023D7 RID: 9175 RVA: 0x0009B1D4 File Offset: 0x000993D4
				private static bool CheckOSVersion(string versionMin, string versionMax, string[] currentVersion)
				{
					versionMin = StringTools.Trim(versionMin);
					versionMax = StringTools.Trim(versionMax);
					bool flag = !string.IsNullOrEmpty(versionMin);
					bool flag2 = !string.IsNullOrEmpty(versionMax);
					if (!flag && !flag2)
					{
						return true;
					}
					if (currentVersion == null || currentVersion.Length == 0)
					{
						return false;
					}
					if (flag)
					{
						string[] array = versionMin.Split(new char[] { '.' });
						int num = MathTools.Min(array.Length, currentVersion.Length);
						bool flag3 = false;
						for (int i = 0; i < num; i++)
						{
							int num2;
							bool flag4 = int.TryParse(array[i], ref num2);
							int num3;
							bool flag5 = int.TryParse(currentVersion[i], ref num3);
							if (flag4 && !flag5)
							{
								return false;
							}
							if (!flag4)
							{
								break;
							}
							if (num3 < num2)
							{
								return false;
							}
							flag3 = true;
						}
						if (!flag3)
						{
							return false;
						}
					}
					if (flag2)
					{
						string[] array2 = versionMax.Split(new char[] { '.' });
						int num4 = MathTools.Min(array2.Length, currentVersion.Length);
						bool flag6 = false;
						for (int j = 0; j < num4; j++)
						{
							int num5;
							bool flag7 = int.TryParse(array2[j], ref num5);
							int num6;
							bool flag8 = int.TryParse(currentVersion[j], ref num6);
							if (flag7 && !flag8)
							{
								return false;
							}
							if (!flag7)
							{
								break;
							}
							if (num6 > num5)
							{
								return false;
							}
							flag6 = true;
						}
						if (!flag6)
						{
							return false;
						}
					}
					return true;
				}

				// Token: 0x060023D8 RID: 9176 RVA: 0x0009B2F8 File Offset: 0x000994F8
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x060023D9 RID: 9177 RVA: 0x0009B314 File Offset: 0x00099514
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.productGUID = ArrayTools.ShallowCopy<string>(this.productGUID);
					matchingCriteria.mapping = ArrayTools.ShallowCopy<int>(this.mapping);
					matchingCriteria.elementCount = ArrayTools.DeepClone<HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base>(this.elementCount);
					matchingCriteria.clientInfo = ArrayTools.DeepClone<HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria.ClientInfo>(this.clientInfo);
				}

				// Token: 0x04001610 RID: 5648
				public bool productName_useRegex;

				// Token: 0x04001611 RID: 5649
				public string[] productName;

				// Token: 0x04001612 RID: 5650
				public string[] productGUID;

				// Token: 0x04001613 RID: 5651
				public int[] mapping;

				// Token: 0x04001614 RID: 5652
				public HardwareJoystickMap.MatchingCriteria_Base.ElementCount_Base[] elementCount;

				// Token: 0x04001615 RID: 5653
				public HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria.ClientInfo[] clientInfo;

				// Token: 0x0200036F RID: 879
				[Serializable]
				public sealed class ClientInfo : IDeepCloneable
				{
					// Token: 0x060023DB RID: 9179 RVA: 0x0009B394 File Offset: 0x00099594
					public object DeepClone()
					{
						return new HardwareJoystickMap.Platform_WebGL_Base.MatchingCriteria.ClientInfo
						{
							browser = this.browser,
							browserVersionMin = this.browserVersionMin,
							browserVersionMax = this.browserVersionMax,
							os = this.os,
							osVersionMin = this.osVersionMin,
							osVersionMax = this.osVersionMax
						};
					}

					// Token: 0x04001616 RID: 5654
					public int browser;

					// Token: 0x04001617 RID: 5655
					public string browserVersionMin;

					// Token: 0x04001618 RID: 5656
					public string browserVersionMax;

					// Token: 0x04001619 RID: 5657
					public int os;

					// Token: 0x0400161A RID: 5658
					public string osVersionMin;

					// Token: 0x0400161B RID: 5659
					public string osVersionMax;
				}
			}

			// Token: 0x02000370 RID: 880
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Elements : HardwareJoystickMap.Platform_Custom.Elements
			{
				// Token: 0x170007DE RID: 2014
				// (get) Token: 0x060023DD RID: 9181 RVA: 0x00028E3E File Offset: 0x0002703E
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x170007DF RID: 2015
				// (get) Token: 0x060023DE RID: 9182 RVA: 0x00028E52 File Offset: 0x00027052
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x060023DF RID: 9183 RVA: 0x0009B3F0 File Offset: 0x000995F0
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x060023E0 RID: 9184 RVA: 0x0009B454 File Offset: 0x00099654
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					int i = 0;
					while (i < this.axisCount)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							int sourceType = this.axes[i].sourceType;
							if (sourceType == 0)
							{
								axisRange = AxisRange.Positive;
								return true;
							}
							if (sourceType == 1 || sourceType == 100)
							{
								axisRange = this.axes[i].sourceAxisRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							}
							throw new NotImplementedException();
						}
						else
						{
							i++;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x060023E1 RID: 9185 RVA: 0x0009B4DC File Offset: 0x000996DC
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WebGL_Base.Elements elements = new HardwareJoystickMap.Platform_WebGL_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x060023E2 RID: 9186 RVA: 0x0009B4F8 File Offset: 0x000996F8
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_WebGL_Base.Elements elements = destination as HardwareJoystickMap.Platform_WebGL_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_WebGL_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_WebGL_Base.Button>(this.buttons);
				}

				// Token: 0x0400161C RID: 5660
				public HardwareJoystickMap.Platform_WebGL_Base.Axis[] axes;

				// Token: 0x0400161D RID: 5661
				public HardwareJoystickMap.Platform_WebGL_Base.Button[] buttons;
			}

			// Token: 0x02000371 RID: 881
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Button : HardwareJoystickMap.Platform_Custom.Button
			{
				// Token: 0x060023E4 RID: 9188 RVA: 0x0009B53C File Offset: 0x0009973C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WebGL_Base.Button button = new HardwareJoystickMap.Platform_WebGL_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x060023E5 RID: 9189 RVA: 0x00028E66 File Offset: 0x00027066
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_WebGL_Base.Button button = destination as HardwareJoystickMap.Platform_WebGL_Base.Button;
				}
			}

			// Token: 0x02000372 RID: 882
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Axis : HardwareJoystickMap.Platform_Custom.Axis
			{
				// Token: 0x060023E7 RID: 9191 RVA: 0x0009B558 File Offset: 0x00099758
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WebGL_Base.Axis axis = new HardwareJoystickMap.Platform_WebGL_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x060023E8 RID: 9192 RVA: 0x00028E76 File Offset: 0x00027076
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_WebGL_Base.Axis axis = destination as HardwareJoystickMap.Platform_WebGL_Base.Axis;
				}
			}
		}

		// Token: 0x02000375 RID: 885
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_WebGL : HardwareJoystickMap.Platform_WebGL_Base
		{
			// Token: 0x170007E4 RID: 2020
			// (get) Token: 0x060023FA RID: 9210 RVA: 0x00028EE4 File Offset: 0x000270E4
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x060023FB RID: 9211 RVA: 0x0009B73C File Offset: 0x0009993C
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x060023FC RID: 9212 RVA: 0x0009B798 File Offset: 0x00099998
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_WebGL platform_WebGL = new HardwareJoystickMap.Platform_WebGL();
				this.CopyVars(platform_WebGL);
				return platform_WebGL;
			}

			// Token: 0x060023FD RID: 9213 RVA: 0x0009B7B4 File Offset: 0x000999B4
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_WebGL platform_WebGL = destination as HardwareJoystickMap.Platform_WebGL;
				if (platform_WebGL == null)
				{
					return;
				}
				platform_WebGL.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_WebGL_Base>(this.variants);
			}

			// Token: 0x04001628 RID: 5672
			public HardwareJoystickMap.Platform_WebGL_Base[] variants;
		}

		// Token: 0x02000376 RID: 886
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_AppleGCController_Base : HardwareJoystickMap.Platform_Custom
		{
			// Token: 0x170007E5 RID: 2021
			// (get) Token: 0x060023FF RID: 9215 RVA: 0x00028EF4 File Offset: 0x000270F4
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x170007E6 RID: 2022
			// (get) Token: 0x06002400 RID: 9216 RVA: 0x00028F0B File Offset: 0x0002710B
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x170007E7 RID: 2023
			// (get) Token: 0x06002401 RID: 9217 RVA: 0x00028F22 File Offset: 0x00027122
			public override string controllerNameOverride
			{
				get
				{
					return this.controllerName;
				}
			}

			// Token: 0x170007E8 RID: 2024
			// (get) Token: 0x06002402 RID: 9218 RVA: 0x00028F2A File Offset: 0x0002712A
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.AppleGameController;
				}
			}

			// Token: 0x170007E9 RID: 2025
			// (get) Token: 0x06002403 RID: 9219 RVA: 0x0009B7E4 File Offset: 0x000999E4
			internal override HardwareJoystickMap.Platform_Custom.Axis[] Axes
			{
				get
				{
					if (this._axesOrigGame == null)
					{
						HardwareJoystickMap.Platform_AppleGCController_Base.Axis[] axes_orig = this.Axes_orig;
						if (axes_orig != null)
						{
							this._axesOrigGame = new HardwareJoystickMap.Platform_Custom.Axis[axes_orig.Length];
							for (int i = 0; i < axes_orig.Length; i++)
							{
								this._axesOrigGame[i] = axes_orig[i];
							}
						}
					}
					return this._axesOrigGame;
				}
			}

			// Token: 0x170007EA RID: 2026
			// (get) Token: 0x06002404 RID: 9220 RVA: 0x0009B830 File Offset: 0x00099A30
			internal override HardwareJoystickMap.Platform_Custom.Button[] Buttons
			{
				get
				{
					if (this._buttonsOrigGame == null)
					{
						HardwareJoystickMap.Platform_AppleGCController_Base.Button[] buttons_orig = this.Buttons_orig;
						if (buttons_orig != null)
						{
							this._buttonsOrigGame = new HardwareJoystickMap.Platform_Custom.Button[buttons_orig.Length];
							for (int i = 0; i < buttons_orig.Length; i++)
							{
								this._buttonsOrigGame[i] = buttons_orig[i];
							}
						}
					}
					return this._buttonsOrigGame;
				}
			}

			// Token: 0x170007EB RID: 2027
			// (get) Token: 0x06002405 RID: 9221 RVA: 0x0009B87C File Offset: 0x00099A7C
			internal HardwareJoystickMap.Platform_AppleGCController_Base.CompoundElement[] CompoundElements
			{
				get
				{
					if (this._compoundElementsOrigGame == null)
					{
						HardwareJoystickMap.Platform_AppleGCController_Base.CompoundElement[] compoundElements_orig = this.CompoundElements_orig;
						if (compoundElements_orig != null)
						{
							this._compoundElementsOrigGame = new HardwareJoystickMap.Platform_AppleGCController_Base.CompoundElement[compoundElements_orig.Length];
							for (int i = 0; i < compoundElements_orig.Length; i++)
							{
								this._compoundElementsOrigGame[i] = compoundElements_orig[i];
							}
						}
					}
					return this._compoundElementsOrigGame;
				}
			}

			// Token: 0x170007EC RID: 2028
			// (get) Token: 0x06002406 RID: 9222 RVA: 0x00028F2E File Offset: 0x0002712E
			internal HardwareJoystickMap.Platform_AppleGCController_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x170007ED RID: 2029
			// (get) Token: 0x06002407 RID: 9223 RVA: 0x00028F45 File Offset: 0x00027145
			internal HardwareJoystickMap.Platform_AppleGCController_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x170007EE RID: 2030
			// (get) Token: 0x06002408 RID: 9224 RVA: 0x00028F5C File Offset: 0x0002715C
			internal HardwareJoystickMap.Platform_AppleGCController_Base.CompoundElement[] CompoundElements_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.compoundElements;
				}
			}

			// Token: 0x170007EF RID: 2031
			// (get) Token: 0x06002409 RID: 9225 RVA: 0x00028F73 File Offset: 0x00027173
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x170007F0 RID: 2032
			// (get) Token: 0x0600240A RID: 9226 RVA: 0x00028FA1 File Offset: 0x000271A1
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x170007F1 RID: 2033
			// (get) Token: 0x0600240B RID: 9227 RVA: 0x00028FB8 File Offset: 0x000271B8
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x170007F2 RID: 2034
			// (get) Token: 0x0600240C RID: 9228 RVA: 0x00028FD9 File Offset: 0x000271D9
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x170007F3 RID: 2035
			// (get) Token: 0x0600240D RID: 9229 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x0600240E RID: 9230 RVA: 0x00028FE1 File Offset: 0x000271E1
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x0600240F RID: 9231 RVA: 0x00029008 File Offset: 0x00027208
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x06002410 RID: 9232 RVA: 0x00029018 File Offset: 0x00027218
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x06002411 RID: 9233 RVA: 0x0009B8C8 File Offset: 0x00099AC8
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x06002412 RID: 9234 RVA: 0x0009B954 File Offset: 0x00099B54
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x06002413 RID: 9235 RVA: 0x0009B9DC File Offset: 0x00099BDC
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_AppleGCController_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_AppleGCController_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06002414 RID: 9236 RVA: 0x0009BA7C File Offset: 0x00099C7C
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Button button in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_AppleGCController_Base.Button button2 = (HardwareJoystickMap.Platform_AppleGCController_Base.Button)button;
					buttons[num] = button2.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Axis axis in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_AppleGCController_Base.Axis axis2 = (HardwareJoystickMap.Platform_AppleGCController_Base.Axis)axis;
					axes[num] = axis2.elementIdentifier;
					num++;
				}
			}

			// Token: 0x06002415 RID: 9237 RVA: 0x0009BB40 File Offset: 0x00099D40
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_AppleGCController_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == 1 || axes_orig[i].sourceType == 100)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != 0)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x06002416 RID: 9238 RVA: 0x0009BC4C File Offset: 0x00099E4C
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == 1 || this.Axes_orig[i].sourceType == 100)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != 0)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x06002417 RID: 9239 RVA: 0x0009BD00 File Offset: 0x00099F00
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x06002418 RID: 9240 RVA: 0x00029028 File Offset: 0x00027228
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06002419 RID: 9241 RVA: 0x00029040 File Offset: 0x00027240
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x0600241A RID: 9242 RVA: 0x0009BD54 File Offset: 0x00099F54
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_AppleGCController_Base platform_AppleGCController_Base = new HardwareJoystickMap.Platform_AppleGCController_Base();
				this.CopyVars(platform_AppleGCController_Base);
				return platform_AppleGCController_Base;
			}

			// Token: 0x0600241B RID: 9243 RVA: 0x0009BD70 File Offset: 0x00099F70
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_AppleGCController_Base platform_AppleGCController_Base = destination as HardwareJoystickMap.Platform_AppleGCController_Base;
				if (platform_AppleGCController_Base == null)
				{
					return;
				}
				platform_AppleGCController_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_AppleGCController_Base.MatchingCriteria>(this.matchingCriteria);
				platform_AppleGCController_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_AppleGCController_Base.Elements>(this.elements);
				platform_AppleGCController_Base.controllerName = this.controllerName;
			}

			// Token: 0x04001629 RID: 5673
			public HardwareJoystickMap.Platform_AppleGCController_Base.MatchingCriteria matchingCriteria;

			// Token: 0x0400162A RID: 5674
			public HardwareJoystickMap.Platform_AppleGCController_Base.Elements elements;

			// Token: 0x0400162B RID: 5675
			public string controllerName;

			// Token: 0x0400162C RID: 5676
			private HardwareJoystickMap.Platform_Custom.Axis[] _axesOrigGame;

			// Token: 0x0400162D RID: 5677
			private HardwareJoystickMap.Platform_Custom.Button[] _buttonsOrigGame;

			// Token: 0x0400162E RID: 5678
			private HardwareJoystickMap.Platform_AppleGCController_Base.CompoundElement[] _compoundElementsOrigGame;

			// Token: 0x02000377 RID: 887
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class MatchingCriteria : HardwareJoystickMap.Platform_Custom.MatchingCriteria
			{
				// Token: 0x170007F4 RID: 2036
				// (get) Token: 0x0600241D RID: 9245 RVA: 0x0009BDC0 File Offset: 0x00099FC0
				internal override bool hasData
				{
					get
					{
						return base.hasData || (this.productCategory != null && this.productCategory.Length != 0) || (this.productName != null && this.productName.Length != 0) || this.primaryProfileType != HardwareJoystickMap.Platform_AppleGCController_Base.AppleGCControllerProfileTypeFlags.None || (this.profileSubTypes != null && this.profileSubTypes.Length != 0);
					}
				}

				// Token: 0x170007F5 RID: 2037
				// (get) Token: 0x0600241E RID: 9246 RVA: 0x000279CF File Offset: 0x00025BCF
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && !this.disabled;
					}
				}

				// Token: 0x0600241F RID: 9247 RVA: 0x0009BE1C File Offset: 0x0009A01C
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					bool flag;
					if (!this.ElementCountsMatch(bridgedControllerHWInfo, out flag))
					{
						return false;
					}
					bool flag2 = this.HasProductName();
					bool flag3 = this.HasProductCategory();
					bool flag4 = false;
					if (this.primaryProfileType != HardwareJoystickMap.Platform_AppleGCController_Base.AppleGCControllerProfileTypeFlags.None)
					{
						if ((bridgedControllerHWInfo.deviceType & (ControlDeviceType)this.primaryProfileType) == ControlDeviceType.Keyboard)
						{
							return false;
						}
						if (this.profileSubTypes != null && this.profileSubTypes.Length != 0)
						{
							bool flag5 = false;
							for (int i = 0; i < this.profileSubTypes.Length; i++)
							{
								if (this.profileSubTypes[i] == (HardwareJoystickMap.Platform_AppleGCController_Base.AppleGCControllerProfileSubType)bridgedControllerHWInfo.hw_xInputSubType)
								{
									flag5 = true;
									break;
								}
							}
							if (!flag5)
							{
								return false;
							}
						}
						flag4 = true;
					}
					bool flag6 = false;
					if (flag3)
					{
						flag6 = true;
						if (!string.IsNullOrEmpty(bridgedControllerHWInfo.hw_systemDeviceName) && this.ProductCategoryMatches(bridgedControllerHWInfo.hw_systemDeviceName.Trim()))
						{
							return true;
						}
					}
					if (flag2)
					{
						flag6 = true;
						if (!string.IsNullOrEmpty(bridgedControllerHWInfo.hw_productName) && this.ProductNameMatches(bridgedControllerHWInfo.hw_productName.Trim()))
						{
							return true;
						}
					}
					return !flag6 && flag4;
				}

				// Token: 0x06002420 RID: 9248 RVA: 0x0009BF34 File Offset: 0x0009A134
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_AppleGCController_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_AppleGCController_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x06002421 RID: 9249 RVA: 0x0009BF50 File Offset: 0x0009A150
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_AppleGCController_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_AppleGCController_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.productCategory_useRegex = this.productCategory_useRegex;
					matchingCriteria.productCategory = ArrayTools.ShallowCopy<string>(this.productCategory);
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.primaryProfileType = this.primaryProfileType;
					matchingCriteria.profileSubTypes = ArrayTools.ShallowCopy<HardwareJoystickMap.Platform_AppleGCController_Base.AppleGCControllerProfileSubType>(this.profileSubTypes);
				}

				// Token: 0x06002422 RID: 9250 RVA: 0x0009BFC8 File Offset: 0x0009A1C8
				private bool HasProductCategory()
				{
					if (this.productCategory == null)
					{
						return false;
					}
					for (int i = 0; i < this.productCategory.Length; i++)
					{
						if (!string.IsNullOrEmpty(this.productCategory[i]))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06002423 RID: 9251 RVA: 0x0009C004 File Offset: 0x0009A204
				private bool ProductCategoryMatches(string name)
				{
					if (this.productCategory == null)
					{
						return false;
					}
					for (int i = 0; i < this.productCategory.Length; i++)
					{
						string text = this.productCategory[i];
						if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(name, text, this.productCategory_useRegex))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06002424 RID: 9252 RVA: 0x0009C04C File Offset: 0x0009A24C
				private bool HasProductName()
				{
					if (this.productName == null)
					{
						return false;
					}
					for (int i = 0; i < this.productName.Length; i++)
					{
						if (!string.IsNullOrEmpty(this.productName[i]))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06002425 RID: 9253 RVA: 0x0009C088 File Offset: 0x0009A288
				private bool ProductNameMatches(string name)
				{
					if (this.productName == null)
					{
						return false;
					}
					for (int i = 0; i < this.productName.Length; i++)
					{
						string text = this.productName[i];
						if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(name, text, this.productName_useRegex))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x0400162F RID: 5679
				public bool productCategory_useRegex;

				// Token: 0x04001630 RID: 5680
				public string[] productCategory;

				// Token: 0x04001631 RID: 5681
				public bool productName_useRegex;

				// Token: 0x04001632 RID: 5682
				public string[] productName;

				// Token: 0x04001633 RID: 5683
				public HardwareJoystickMap.Platform_AppleGCController_Base.AppleGCControllerProfileTypeFlags primaryProfileType;

				// Token: 0x04001634 RID: 5684
				public HardwareJoystickMap.Platform_AppleGCController_Base.AppleGCControllerProfileSubType[] profileSubTypes;
			}

			// Token: 0x02000378 RID: 888
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Elements : HardwareJoystickMap.Platform_Custom.Elements
			{
				// Token: 0x170007F6 RID: 2038
				// (get) Token: 0x06002427 RID: 9255 RVA: 0x0002905C File Offset: 0x0002725C
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x170007F7 RID: 2039
				// (get) Token: 0x06002428 RID: 9256 RVA: 0x00029070 File Offset: 0x00027270
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x170007F8 RID: 2040
				// (get) Token: 0x06002429 RID: 9257 RVA: 0x00029084 File Offset: 0x00027284
				public int compoundElementCount
				{
					get
					{
						if (this.compoundElements == null)
						{
							return 0;
						}
						return this.compoundElements.Length;
					}
				}

				// Token: 0x0600242A RID: 9258 RVA: 0x0009C0D0 File Offset: 0x0009A2D0
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x0600242B RID: 9259 RVA: 0x0009C134 File Offset: 0x0009A334
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					int i = 0;
					while (i < this.axisCount)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							int sourceType = this.axes[i].sourceType;
							if (sourceType == 0)
							{
								axisRange = AxisRange.Positive;
								return true;
							}
							if (sourceType == 1 || sourceType == 100)
							{
								axisRange = this.axes[i].sourceAxisRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							}
							throw new NotImplementedException();
						}
						else
						{
							i++;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x0600242C RID: 9260 RVA: 0x0009C1BC File Offset: 0x0009A3BC
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_AppleGCController_Base.Elements elements = new HardwareJoystickMap.Platform_AppleGCController_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x0600242D RID: 9261 RVA: 0x0009C1D8 File Offset: 0x0009A3D8
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_AppleGCController_Base.Elements elements = destination as HardwareJoystickMap.Platform_AppleGCController_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_AppleGCController_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_AppleGCController_Base.Button>(this.buttons);
					elements.compoundElements = ArrayTools.DeepClone<HardwareJoystickMap.Platform_AppleGCController_Base.CompoundElement>(this.compoundElements);
				}

				// Token: 0x04001635 RID: 5685
				public HardwareJoystickMap.Platform_AppleGCController_Base.Axis[] axes;

				// Token: 0x04001636 RID: 5686
				public HardwareJoystickMap.Platform_AppleGCController_Base.Button[] buttons;

				// Token: 0x04001637 RID: 5687
				public HardwareJoystickMap.Platform_AppleGCController_Base.CompoundElement[] compoundElements;
			}

			// Token: 0x02000379 RID: 889
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Button : HardwareJoystickMap.Platform_Custom.Button
			{
				// Token: 0x0600242F RID: 9263 RVA: 0x0009C22C File Offset: 0x0009A42C
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_AppleGCController_Base.Button button = new HardwareJoystickMap.Platform_AppleGCController_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x06002430 RID: 9264 RVA: 0x0009C248 File Offset: 0x0009A448
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_AppleGCController_Base.Button button = destination as HardwareJoystickMap.Platform_AppleGCController_Base.Button;
					if (button == null)
					{
						return;
					}
					button.sourceElementId = this.sourceElementId;
				}

				// Token: 0x04001638 RID: 5688
				public HardwareJoystickMap.Platform_AppleGCController_Base.AppleGCControllerElementIdentifier sourceElementId;
			}

			// Token: 0x0200037A RID: 890
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Axis : HardwareJoystickMap.Platform_Custom.Axis
			{
				// Token: 0x06002432 RID: 9266 RVA: 0x0009C274 File Offset: 0x0009A474
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_AppleGCController_Base.Axis axis = new HardwareJoystickMap.Platform_AppleGCController_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x06002433 RID: 9267 RVA: 0x0009C290 File Offset: 0x0009A490
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_AppleGCController_Base.Axis axis = destination as HardwareJoystickMap.Platform_AppleGCController_Base.Axis;
					if (axis == null)
					{
						return;
					}
					axis.sourceElementId = this.sourceElementId;
				}

				// Token: 0x04001639 RID: 5689
				public HardwareJoystickMap.Platform_AppleGCController_Base.AppleGCControllerElementIdentifier sourceElementId;
			}

			// Token: 0x0200037B RID: 891
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public sealed class CompoundElement : IDeepCloneable
			{
				// Token: 0x06002435 RID: 9269 RVA: 0x00029098 File Offset: 0x00027298
				internal void CopyVars(HardwareJoystickMap.Platform_AppleGCController_Base.CompoundElement destination)
				{
					destination.elementIdentifier = this.elementIdentifier;
					destination.sourceElementIndex = this.sourceElementIndex;
					destination.sourceElementId = this.sourceElementId;
				}

				// Token: 0x06002436 RID: 9270 RVA: 0x0009C2BC File Offset: 0x0009A4BC
				public object DeepClone()
				{
					HardwareJoystickMap.Platform_AppleGCController_Base.CompoundElement compoundElement = new HardwareJoystickMap.Platform_AppleGCController_Base.CompoundElement();
					this.CopyVars(compoundElement);
					return compoundElement;
				}

				// Token: 0x0400163A RID: 5690
				public int elementIdentifier;

				// Token: 0x0400163B RID: 5691
				public int sourceElementIndex;

				// Token: 0x0400163C RID: 5692
				public HardwareJoystickMap.Platform_AppleGCController_Base.AppleGCControllerElementIdentifierCompoundElements sourceElementId;
			}

			// Token: 0x0200037C RID: 892
			[EditorBrowsable(1)]
			public enum AppleGCControllerProfileTypeFlags
			{
				// Token: 0x0400163E RID: 5694
				None,
				// Token: 0x0400163F RID: 5695
				Generic,
				// Token: 0x04001640 RID: 5696
				ExtendedGamepad,
				// Token: 0x04001641 RID: 5697
				MicroGamepad = 4,
				// Token: 0x04001642 RID: 5698
				Unknown = -2147483648
			}

			// Token: 0x0200037D RID: 893
			[EditorBrowsable(1)]
			public enum AppleGCControllerProfileSubType
			{
				// Token: 0x04001644 RID: 5700
				None,
				// Token: 0x04001645 RID: 5701
				Xbox,
				// Token: 0x04001646 RID: 5702
				DualShock,
				// Token: 0x04001647 RID: 5703
				DualSense,
				// Token: 0x04001648 RID: 5704
				Unknown = -1
			}

			// Token: 0x0200037E RID: 894
			[EditorBrowsable(1)]
			public enum AppleGCControllerElementIdentifier
			{
				// Token: 0x0400164A RID: 5706
				None,
				// Token: 0x0400164B RID: 5707
				A,
				// Token: 0x0400164C RID: 5708
				B,
				// Token: 0x0400164D RID: 5709
				X,
				// Token: 0x0400164E RID: 5710
				Y,
				// Token: 0x0400164F RID: 5711
				LeftShoulder,
				// Token: 0x04001650 RID: 5712
				RightShoulder,
				// Token: 0x04001651 RID: 5713
				Menu,
				// Token: 0x04001652 RID: 5714
				Options,
				// Token: 0x04001653 RID: 5715
				Home,
				// Token: 0x04001654 RID: 5716
				LeftStickButton,
				// Token: 0x04001655 RID: 5717
				RightStickButton,
				// Token: 0x04001656 RID: 5718
				DPadUp,
				// Token: 0x04001657 RID: 5719
				DPadRight,
				// Token: 0x04001658 RID: 5720
				DPadDown,
				// Token: 0x04001659 RID: 5721
				DPadLeft,
				// Token: 0x0400165A RID: 5722
				LeftStickX,
				// Token: 0x0400165B RID: 5723
				LeftStickY,
				// Token: 0x0400165C RID: 5724
				RightStickX,
				// Token: 0x0400165D RID: 5725
				RightStickY,
				// Token: 0x0400165E RID: 5726
				LeftTrigger,
				// Token: 0x0400165F RID: 5727
				RightTrigger,
				// Token: 0x04001660 RID: 5728
				DPadVertical,
				// Token: 0x04001661 RID: 5729
				DPadHorizontal,
				// Token: 0x04001662 RID: 5730
				TouchpadButton,
				// Token: 0x04001663 RID: 5731
				Paddle1,
				// Token: 0x04001664 RID: 5732
				Paddle2,
				// Token: 0x04001665 RID: 5733
				Paddle3,
				// Token: 0x04001666 RID: 5734
				Paddle4,
				// Token: 0x04001667 RID: 5735
				IndexedButton,
				// Token: 0x04001668 RID: 5736
				IndexedAxis
			}

			// Token: 0x0200037F RID: 895
			[EditorBrowsable(1)]
			public enum AppleGCControllerElementIdentifierCompoundElements
			{
				// Token: 0x0400166A RID: 5738
				None,
				// Token: 0x0400166B RID: 5739
				IndexedStick = 31,
				// Token: 0x0400166C RID: 5740
				IndexedDPad,
				// Token: 0x0400166D RID: 5741
				LeftStick,
				// Token: 0x0400166E RID: 5742
				RightStick,
				// Token: 0x0400166F RID: 5743
				DPad
			}

			// Token: 0x02000380 RID: 896
			[CustomObfuscation(rename = false)]
			[EditorBrowsable(1)]
			internal enum AppleGCControllerElementIdentifierAxes
			{
				// Token: 0x04001671 RID: 5745
				[CustomObfuscation(rename = false)]
				None,
				// Token: 0x04001672 RID: 5746
				[CustomObfuscation(rename = false)]
				LeftStickX = 16,
				// Token: 0x04001673 RID: 5747
				[CustomObfuscation(rename = false)]
				LeftStickY,
				// Token: 0x04001674 RID: 5748
				[CustomObfuscation(rename = false)]
				RightStickX,
				// Token: 0x04001675 RID: 5749
				[CustomObfuscation(rename = false)]
				RightStickY,
				// Token: 0x04001676 RID: 5750
				[CustomObfuscation(rename = false)]
				DPadVertical = 22,
				// Token: 0x04001677 RID: 5751
				[CustomObfuscation(rename = false)]
				DPadHorizontal,
				// Token: 0x04001678 RID: 5752
				[CustomObfuscation(rename = false)]
				IndexedAxis = 30
			}

			// Token: 0x02000381 RID: 897
			[EditorBrowsable(1)]
			[CustomObfuscation(rename = false)]
			internal enum AppleGCControllerElementIdentifierButtons
			{
				// Token: 0x0400167A RID: 5754
				[CustomObfuscation(rename = false)]
				None,
				// Token: 0x0400167B RID: 5755
				[CustomObfuscation(rename = false)]
				A,
				// Token: 0x0400167C RID: 5756
				[CustomObfuscation(rename = false)]
				B,
				// Token: 0x0400167D RID: 5757
				[CustomObfuscation(rename = false)]
				X,
				// Token: 0x0400167E RID: 5758
				[CustomObfuscation(rename = false)]
				Y,
				// Token: 0x0400167F RID: 5759
				[CustomObfuscation(rename = false)]
				LeftShoulder,
				// Token: 0x04001680 RID: 5760
				[CustomObfuscation(rename = false)]
				RightShoulder,
				// Token: 0x04001681 RID: 5761
				[CustomObfuscation(rename = false)]
				Menu,
				// Token: 0x04001682 RID: 5762
				[CustomObfuscation(rename = false)]
				Options,
				// Token: 0x04001683 RID: 5763
				[CustomObfuscation(rename = false)]
				Home,
				// Token: 0x04001684 RID: 5764
				[CustomObfuscation(rename = false)]
				LeftStickButton,
				// Token: 0x04001685 RID: 5765
				[CustomObfuscation(rename = false)]
				RightStickButton,
				// Token: 0x04001686 RID: 5766
				[CustomObfuscation(rename = false)]
				DPadUp,
				// Token: 0x04001687 RID: 5767
				[CustomObfuscation(rename = false)]
				DPadRight,
				// Token: 0x04001688 RID: 5768
				[CustomObfuscation(rename = false)]
				DPadDown,
				// Token: 0x04001689 RID: 5769
				[CustomObfuscation(rename = false)]
				DPadLeft,
				// Token: 0x0400168A RID: 5770
				[CustomObfuscation(rename = false)]
				LeftTrigger = 20,
				// Token: 0x0400168B RID: 5771
				[CustomObfuscation(rename = false)]
				RightTrigger,
				// Token: 0x0400168C RID: 5772
				[CustomObfuscation(rename = false)]
				TouchpadButton = 24,
				// Token: 0x0400168D RID: 5773
				[CustomObfuscation(rename = false)]
				Paddle1,
				// Token: 0x0400168E RID: 5774
				[CustomObfuscation(rename = false)]
				Paddle2,
				// Token: 0x0400168F RID: 5775
				[CustomObfuscation(rename = false)]
				Paddle3,
				// Token: 0x04001690 RID: 5776
				[CustomObfuscation(rename = false)]
				Paddle4,
				// Token: 0x04001691 RID: 5777
				[CustomObfuscation(rename = false)]
				IndexedButton
			}
		}

		// Token: 0x02000384 RID: 900
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_AppleGCController : HardwareJoystickMap.Platform_AppleGCController_Base
		{
			// Token: 0x170007FD RID: 2045
			// (get) Token: 0x06002448 RID: 9288 RVA: 0x0002911C File Offset: 0x0002731C
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x06002449 RID: 9289 RVA: 0x0009C4A0 File Offset: 0x0009A6A0
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x0600244A RID: 9290 RVA: 0x0009C4FC File Offset: 0x0009A6FC
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_AppleGCController platform_AppleGCController = new HardwareJoystickMap.Platform_AppleGCController();
				this.CopyVars(platform_AppleGCController);
				return platform_AppleGCController;
			}

			// Token: 0x0600244B RID: 9291 RVA: 0x0009C518 File Offset: 0x0009A718
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_AppleGCController platform_AppleGCController = destination as HardwareJoystickMap.Platform_AppleGCController;
				if (platform_AppleGCController == null)
				{
					return;
				}
				platform_AppleGCController.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_AppleGCController_Base>(this.variants);
			}

			// Token: 0x0600244C RID: 9292 RVA: 0x0009C548 File Offset: 0x0009A748
			internal static HardwareJoystickMap.Platform_AppleGCController CreateDefaultMap(BridgedControllerHWInfo bridgedController)
			{
				HardwareJoystickMap.Platform_AppleGCController platform_AppleGCController = new HardwareJoystickMap.Platform_AppleGCController();
				ControllerElementIdentifier[] unknownJoystickElementIdentifiers_orig = Consts.unknownJoystickElementIdentifiers_orig;
				platform_AppleGCController.controllerName = "Unknown Controller";
				platform_AppleGCController.description = "";
				HardwareJoystickMap.Platform_AppleGCController_Base.Elements elements = new HardwareJoystickMap.Platform_AppleGCController_Base.Elements();
				platform_AppleGCController.elements = elements;
				int num = 32;
				elements.axes = new HardwareJoystickMap.Platform_AppleGCController_Base.Axis[num];
				for (int i = 0; i < num; i++)
				{
					HardwareJoystickMap.Platform_AppleGCController_Base.Axis axis = new HardwareJoystickMap.Platform_AppleGCController_Base.Axis();
					elements.axes[i] = axis;
					axis.axisDeadZone = 0.1f;
					axis.axisInfo = HardwareAxisInfo.Default;
					axis.axisMin = -1f;
					axis.axisMax = 1f;
					axis.axisZero = 0f;
					axis.calibrateAxis = false;
					axis.buttonAxisContribution = Pole.Positive;
					axis.elementIdentifier = i;
					axis.invert = false;
					axis.sourceAxis = i;
					axis.sourceAxisRange = AxisRange.Full;
					axis.sourceType = 1;
				}
				int num2 = 128;
				elements.buttons = new HardwareJoystickMap.Platform_AppleGCController_Base.Button[num2];
				for (int j = 0; j < num2; j++)
				{
					HardwareJoystickMap.Platform_AppleGCController_Base.Button button = new HardwareJoystickMap.Platform_AppleGCController_Base.Button();
					elements.buttons[j] = button;
					button.buttonInfo = new HardwareButtonInfo(false, false);
					button.elementIdentifier = 32 + j;
					button.sourceButton = j;
					button.sourceType = 0;
				}
				HardwareJoystickMap.Platform_AppleGCController_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_AppleGCController_Base.MatchingCriteria();
				platform_AppleGCController.matchingCriteria = matchingCriteria;
				platform_AppleGCController.variants = new HardwareJoystickMap.Platform_AppleGCController_Base[0];
				return platform_AppleGCController;
			}

			// Token: 0x0400169C RID: 5788
			public HardwareJoystickMap.Platform_AppleGCController_Base[] variants;
		}

		// Token: 0x02000385 RID: 901
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public class Platform_WindowsWGI_Base : HardwareJoystickMap.Platform_Custom
		{
			// Token: 0x170007FE RID: 2046
			// (get) Token: 0x0600244E RID: 9294 RVA: 0x0002912C File Offset: 0x0002732C
			public override int assignedButtonCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.buttonCount;
				}
			}

			// Token: 0x170007FF RID: 2047
			// (get) Token: 0x0600244F RID: 9295 RVA: 0x00029143 File Offset: 0x00027343
			public override int assignedAxisCount
			{
				get
				{
					if (this.elements == null)
					{
						return 0;
					}
					return this.elements.axisCount;
				}
			}

			// Token: 0x17000800 RID: 2048
			// (get) Token: 0x06002450 RID: 9296 RVA: 0x0002915A File Offset: 0x0002735A
			public override string controllerNameOverride
			{
				get
				{
					return this.controllerName;
				}
			}

			// Token: 0x17000801 RID: 2049
			// (get) Token: 0x06002451 RID: 9297 RVA: 0x0001756B File Offset: 0x0001576B
			internal override InputPlatform platform
			{
				get
				{
					return InputPlatform.WindowsWGI;
				}
			}

			// Token: 0x17000802 RID: 2050
			// (get) Token: 0x06002452 RID: 9298 RVA: 0x0009C6AC File Offset: 0x0009A8AC
			internal override HardwareJoystickMap.Platform_Custom.Axis[] Axes
			{
				get
				{
					if (this._axesOrigGame == null)
					{
						HardwareJoystickMap.Platform_WindowsWGI_Base.Axis[] axes_orig = this.Axes_orig;
						if (axes_orig != null)
						{
							this._axesOrigGame = new HardwareJoystickMap.Platform_Custom.Axis[axes_orig.Length];
							for (int i = 0; i < axes_orig.Length; i++)
							{
								this._axesOrigGame[i] = axes_orig[i];
							}
						}
					}
					return this._axesOrigGame;
				}
			}

			// Token: 0x17000803 RID: 2051
			// (get) Token: 0x06002453 RID: 9299 RVA: 0x0009C6F8 File Offset: 0x0009A8F8
			internal override HardwareJoystickMap.Platform_Custom.Button[] Buttons
			{
				get
				{
					if (this._buttonsOrigGame == null)
					{
						HardwareJoystickMap.Platform_WindowsWGI_Base.Button[] buttons_orig = this.Buttons_orig;
						if (buttons_orig != null)
						{
							this._buttonsOrigGame = new HardwareJoystickMap.Platform_Custom.Button[buttons_orig.Length];
							for (int i = 0; i < buttons_orig.Length; i++)
							{
								this._buttonsOrigGame[i] = buttons_orig[i];
							}
						}
					}
					return this._buttonsOrigGame;
				}
			}

			// Token: 0x17000804 RID: 2052
			// (get) Token: 0x06002454 RID: 9300 RVA: 0x00029162 File Offset: 0x00027362
			internal HardwareJoystickMap.Platform_WindowsWGI_Base.Axis[] Axes_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.axes;
				}
			}

			// Token: 0x17000805 RID: 2053
			// (get) Token: 0x06002455 RID: 9301 RVA: 0x00029179 File Offset: 0x00027379
			internal HardwareJoystickMap.Platform_WindowsWGI_Base.Button[] Buttons_orig
			{
				get
				{
					if (this.elements == null)
					{
						return null;
					}
					return this.elements.buttons;
				}
			}

			// Token: 0x17000806 RID: 2054
			// (get) Token: 0x06002456 RID: 9302 RVA: 0x00029190 File Offset: 0x00027390
			internal override bool hasData
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.hasData && (this.assignedButtonCount != 0 || this.assignedAxisCount != 0);
				}
			}

			// Token: 0x17000807 RID: 2055
			// (get) Token: 0x06002457 RID: 9303 RVA: 0x000291BE File Offset: 0x000273BE
			internal override bool disabled
			{
				get
				{
					return this.matchingCriteria != null && this.matchingCriteria.disabled;
				}
			}

			// Token: 0x17000808 RID: 2056
			// (get) Token: 0x06002458 RID: 9304 RVA: 0x000291D5 File Offset: 0x000273D5
			internal override bool isAllowed
			{
				get
				{
					return base.isAllowed && this.matchingCriteria != null && this.matchingCriteria.isAllowed;
				}
			}

			// Token: 0x17000809 RID: 2057
			// (get) Token: 0x06002459 RID: 9305 RVA: 0x000291F6 File Offset: 0x000273F6
			internal override HardwareJoystickMap.Elements_Base elements_base
			{
				get
				{
					return this.elements;
				}
			}

			// Token: 0x1700080A RID: 2058
			// (get) Token: 0x0600245A RID: 9306 RVA: 0x0001534B File Offset: 0x0001354B
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return null;
				}
			}

			// Token: 0x0600245B RID: 9307 RVA: 0x000291FE File Offset: 0x000273FE
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				variantIndex = -1;
				platformMap = null;
				if (this.matchingCriteria != null && this.matchingCriteria.Matches(BridgedControllerHWInfo, strictMatch))
				{
					platformMap = this;
					return true;
				}
				return false;
			}

			// Token: 0x0600245C RID: 9308 RVA: 0x00029225 File Offset: 0x00027425
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Axis> IterateAxes()
			{
				if (this.elements == null || this.elements.axes == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.axes.Length; i = num + 1)
				{
					yield return this.elements.axes[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x0600245D RID: 9309 RVA: 0x00029235 File Offset: 0x00027435
			internal override IEnumerable<HardwareJoystickMap.Platform_Custom.Button> IterateButtons()
			{
				if (this.elements == null || this.elements.buttons == null)
				{
					yield break;
				}
				int num;
				for (int i = 0; i < this.elements.buttons.Length; i = num + 1)
				{
					yield return this.elements.buttons[i];
					num = i;
				}
				yield break;
			}

			// Token: 0x0600245E RID: 9310 RVA: 0x0009C744 File Offset: 0x0009A944
			internal override string[] GetAxisNames(ControllerElementIdentifier[] identifiers)
			{
				if (identifiers.Length < this.elements.axisCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[this.elements.axisCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.axes[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x0600245F RID: 9311 RVA: 0x0009C7D0 File Offset: 0x0009A9D0
			internal override string[] GetEffectiveButtonNames(ControllerElementIdentifier[] identifiers)
			{
				int buttonCount = this.elements.buttonCount;
				if (identifiers.Length < buttonCount)
				{
					Logger.LogError("You have too few element identifiers!");
					return new string[0];
				}
				string[] array = new string[buttonCount];
				for (int i = 0; i < array.Length; i++)
				{
					int elementIdentifier = this.elements.buttons[i].elementIdentifier;
					int num = base.IndexOfElementIdentifier(identifiers, elementIdentifier);
					if (num < 0 || num >= identifiers.Length)
					{
						Logger.LogError("Element identifier index is out of bounds!");
					}
					else
					{
						array[i] = identifiers[num].name;
					}
				}
				return array;
			}

			// Token: 0x06002460 RID: 9312 RVA: 0x0009C858 File Offset: 0x0009AA58
			internal override bool IsElementIdentifierMapped(int elementIdentifierId)
			{
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Axis> enumerator = this.IterateAxes().GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_WindowsWGI_Base.Axis)enumerator.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				using (IEnumerator<HardwareJoystickMap.Platform_Custom.Button> enumerator2 = this.IterateButtons().GetEnumerator())
				{
					while (enumerator2.MoveNext())
					{
						if (((HardwareJoystickMap.Platform_WindowsWGI_Base.Button)enumerator2.Current).elementIdentifier == elementIdentifierId)
						{
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06002461 RID: 9313 RVA: 0x0009C8F8 File Offset: 0x0009AAF8
			internal override void GetGameElementIdentifierIdMappings(out int[] buttons, out int[] axes)
			{
				buttons = new int[this.assignedButtonCount];
				axes = new int[this.assignedAxisCount];
				int num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Button button in this.IterateButtons())
				{
					HardwareJoystickMap.Platform_WindowsWGI_Base.Button button2 = (HardwareJoystickMap.Platform_WindowsWGI_Base.Button)button;
					buttons[num] = button2.elementIdentifier;
					num++;
				}
				num = 0;
				foreach (HardwareJoystickMap.Platform_Custom.Axis axis in this.IterateAxes())
				{
					HardwareJoystickMap.Platform_WindowsWGI_Base.Axis axis2 = (HardwareJoystickMap.Platform_WindowsWGI_Base.Axis)axis;
					axes[num] = axis2.elementIdentifier;
					num++;
				}
			}

			// Token: 0x06002462 RID: 9314 RVA: 0x0009C9BC File Offset: 0x0009ABBC
			internal override AxisCalibrationData[] GetAxisCalibrationData()
			{
				HardwareJoystickMap.Platform_WindowsWGI_Base.Axis[] axes_orig = this.Axes_orig;
				if (axes_orig == null)
				{
					return null;
				}
				AxisCalibrationData[] array = new AxisCalibrationData[axes_orig.Length];
				for (int i = 0; i < axes_orig.Length; i++)
				{
					if (axes_orig[i].sourceType == 1 || axes_orig[i].sourceType == 100)
					{
						array[i] = AxisCalibrationData.Default;
						array[i].invert = axes_orig[i].invert;
						array[i].deadZone = axes_orig[i].axisDeadZone;
						if (this.Axes_orig[i].calibrateAxis)
						{
							array[i].zero = axes_orig[i].axisZero;
							array[i].min = axes_orig[i].axisMin;
							array[i].max = axes_orig[i].axisMax;
						}
					}
					else
					{
						if (axes_orig[i].sourceType != 0 && axes_orig[i].sourceType != 2)
						{
							throw new NotImplementedException();
						}
						array[i] = AxisCalibrationData.Default;
					}
					array[i].calibrations = HardwareJoystickMap.AxisCalibrationInfoEntry.ToDictionary(axes_orig[i].alternateCalibrations, true);
				}
				return array;
			}

			// Token: 0x06002463 RID: 9315 RVA: 0x0009CAD4 File Offset: 0x0009ACD4
			internal override void GetAxisData(out AxisRange[] axisRanges, out HardwareAxisInfo[] axisInfos)
			{
				axisRanges = null;
				axisInfos = null;
				if (this.Axes_orig == null)
				{
					return;
				}
				axisRanges = new AxisRange[this.Axes_orig.Length];
				axisInfos = new HardwareAxisInfo[this.Axes_orig.Length];
				for (int i = 0; i < this.Axes_orig.Length; i++)
				{
					axisInfos[i] = MiscTools.DeepClone<HardwareAxisInfo>(this.Axes_orig[i].axisInfo, true);
					if (this.Axes_orig[i].sourceType == 1 || this.Axes_orig[i].sourceType == 100)
					{
						axisRanges[i] = this.Axes_orig[i].sourceAxisRange;
					}
					else
					{
						if (this.Axes_orig[i].sourceType != 0 && this.Axes_orig[i].sourceType != 2)
						{
							throw new Exception();
						}
						axisRanges[i] = AxisRange.Full;
					}
				}
			}

			// Token: 0x06002464 RID: 9316 RVA: 0x0009CB9C File Offset: 0x0009AD9C
			internal override void GetButtonData(out HardwareButtonInfo[] buttonInfos)
			{
				buttonInfos = null;
				if (this.Buttons_orig == null)
				{
					return;
				}
				buttonInfos = new HardwareButtonInfo[this.Buttons_orig.Length];
				for (int i = 0; i < this.Buttons_orig.Length; i++)
				{
					buttonInfos[i] = MiscTools.DeepClone<HardwareButtonInfo>(this.Buttons_orig[i].buttonInfo, true);
				}
			}

			// Token: 0x06002465 RID: 9317 RVA: 0x00029245 File Offset: 0x00027445
			internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
			{
				if (this.elements == null)
				{
					return ControllerElementType.Axis;
				}
				return this.elements.GetEffectiveElementIdentifierType(elementIdentifier);
			}

			// Token: 0x06002466 RID: 9318 RVA: 0x0002925D File Offset: 0x0002745D
			internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
			{
				if (this.elements == null)
				{
					axisRange = AxisRange.Full;
					return false;
				}
				return this.elements.GetEffectiveAxisRange(elementIdentifier, out axisRange);
			}

			// Token: 0x06002467 RID: 9319 RVA: 0x0009CBF0 File Offset: 0x0009ADF0
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_WindowsWGI_Base platform_WindowsWGI_Base = new HardwareJoystickMap.Platform_WindowsWGI_Base();
				this.CopyVars(platform_WindowsWGI_Base);
				return platform_WindowsWGI_Base;
			}

			// Token: 0x06002468 RID: 9320 RVA: 0x0009CC0C File Offset: 0x0009AE0C
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_WindowsWGI_Base platform_WindowsWGI_Base = destination as HardwareJoystickMap.Platform_WindowsWGI_Base;
				if (platform_WindowsWGI_Base == null)
				{
					return;
				}
				platform_WindowsWGI_Base.matchingCriteria = MiscTools.DeepClone<HardwareJoystickMap.Platform_WindowsWGI_Base.MatchingCriteria>(this.matchingCriteria);
				platform_WindowsWGI_Base.elements = MiscTools.DeepClone<HardwareJoystickMap.Platform_WindowsWGI_Base.Elements>(this.elements);
				platform_WindowsWGI_Base.controllerName = this.controllerName;
			}

			// Token: 0x0400169D RID: 5789
			public HardwareJoystickMap.Platform_WindowsWGI_Base.MatchingCriteria matchingCriteria;

			// Token: 0x0400169E RID: 5790
			public HardwareJoystickMap.Platform_WindowsWGI_Base.Elements elements;

			// Token: 0x0400169F RID: 5791
			public string controllerName;

			// Token: 0x040016A0 RID: 5792
			private HardwareJoystickMap.Platform_Custom.Axis[] _axesOrigGame;

			// Token: 0x040016A1 RID: 5793
			private HardwareJoystickMap.Platform_Custom.Button[] _buttonsOrigGame;

			// Token: 0x02000386 RID: 902
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class MatchingCriteria : HardwareJoystickMap.Platform_Custom.MatchingCriteria
			{
				// Token: 0x1700080B RID: 2059
				// (get) Token: 0x0600246A RID: 9322 RVA: 0x00029279 File Offset: 0x00027479
				internal override bool hasData
				{
					get
					{
						return base.hasData || (this.productName != null && this.productName.Length != 0) || this.deviceType != HardwareJoystickMap.Platform_WindowsWGI_Base.DeviceType.None || (this.vidPid != null && this.vidPid.Length != 0);
					}
				}

				// Token: 0x1700080C RID: 2060
				// (get) Token: 0x0600246B RID: 9323 RVA: 0x000279CF File Offset: 0x00025BCF
				internal override bool isAllowed
				{
					get
					{
						return base.isAllowed && !this.disabled;
					}
				}

				// Token: 0x0600246C RID: 9324 RVA: 0x000292B6 File Offset: 0x000274B6
				internal override bool ElementCountsMatch(BridgedControllerHWInfo bridgedControllerHWInfo, out bool alternateMatched)
				{
					return base.ElementCountsMatch(bridgedControllerHWInfo, out alternateMatched) && (this.hatCount < 0 || this.hatCount == bridgedControllerHWInfo.hardwareHatCount);
				}

				// Token: 0x0600246D RID: 9325 RVA: 0x0009CC5C File Offset: 0x0009AE5C
				internal override bool Matches(BridgedControllerHWInfo bridgedControllerHWInfo, bool strictMatch)
				{
					if (bridgedControllerHWInfo.isMock && this.hasData && this.isAllowed)
					{
						return true;
					}
					if (this.alwaysMatch)
					{
						return true;
					}
					if (!base.Matches(bridgedControllerHWInfo, strictMatch))
					{
						return false;
					}
					bool flag;
					if (!this.ElementCountsMatch(bridgedControllerHWInfo, out flag))
					{
						return false;
					}
					if (this.deviceType != HardwareJoystickMap.Platform_WindowsWGI_Base.DeviceType.None)
					{
						if (this.deviceType != (HardwareJoystickMap.Platform_WindowsWGI_Base.DeviceType)bridgedControllerHWInfo.deviceType)
						{
							return false;
						}
						if (!this.HasProductName() && (this.vidPid == null || this.vidPid.Length == 0))
						{
							return true;
						}
					}
					string text = bridgedControllerHWInfo.hw_productName;
					if (text == null)
					{
						text = string.Empty;
					}
					text = text.Trim();
					if (strictMatch)
					{
						if (this.vidPid != null)
						{
							for (int i = 0; i < this.vidPid.Length; i++)
							{
								int vendorId = this.vidPid[i].vendorId;
								int productId = this.vidPid[i].productId;
								if (ArrayTools.Contains<int>(Consts.questionableVIDs, (int)bridgedControllerHWInfo.hw_pidVid.vendorId))
								{
									string text2 = ((bridgedControllerHWInfo.hw_productName == null) ? string.Empty : bridgedControllerHWInfo.hw_productName);
									if (!this.ProductNameMatches(text2))
									{
										return false;
									}
								}
								if ((vendorId < 0 || (int)bridgedControllerHWInfo.hw_pidVid.vendorId == vendorId) && (productId < 0 || (int)bridgedControllerHWInfo.hw_pidVid.productId == productId))
								{
									return true;
								}
							}
						}
						return false;
					}
					return this.ProductNameMatches(text);
				}

				// Token: 0x0600246E RID: 9326 RVA: 0x0009CDA4 File Offset: 0x0009AFA4
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WindowsWGI_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_WindowsWGI_Base.MatchingCriteria();
					this.CopyVars(matchingCriteria);
					return matchingCriteria;
				}

				// Token: 0x0600246F RID: 9327 RVA: 0x0009CDC0 File Offset: 0x0009AFC0
				internal override void CopyVars(HardwareJoystickMap.MatchingCriteria_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_WindowsWGI_Base.MatchingCriteria matchingCriteria = destination as HardwareJoystickMap.Platform_WindowsWGI_Base.MatchingCriteria;
					if (matchingCriteria == null)
					{
						return;
					}
					matchingCriteria.productName_useRegex = this.productName_useRegex;
					matchingCriteria.productName = ArrayTools.ShallowCopy<string>(this.productName);
					matchingCriteria.deviceType = this.deviceType;
					matchingCriteria.hatCount = this.hatCount;
					matchingCriteria.vidPid = ArrayTools.ShallowCopy<HardwareJoystickMap.VidPid>(this.vidPid);
				}

				// Token: 0x06002470 RID: 9328 RVA: 0x0009CE28 File Offset: 0x0009B028
				private bool HasProductName()
				{
					if (this.productName == null)
					{
						return false;
					}
					for (int i = 0; i < this.productName.Length; i++)
					{
						if (!string.IsNullOrEmpty(this.productName[i]))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x06002471 RID: 9329 RVA: 0x0009CE64 File Offset: 0x0009B064
				private bool ProductNameMatches(string name)
				{
					if (this.productName == null)
					{
						return false;
					}
					for (int i = 0; i < this.productName.Length; i++)
					{
						string text = this.productName[i];
						if (HardwareJoystickMap.MatchingCriteria_Base.StringMatches(name, text, this.productName_useRegex))
						{
							return true;
						}
					}
					return false;
				}

				// Token: 0x040016A2 RID: 5794
				public bool productName_useRegex;

				// Token: 0x040016A3 RID: 5795
				public string[] productName;

				// Token: 0x040016A4 RID: 5796
				public HardwareJoystickMap.VidPid[] vidPid;

				// Token: 0x040016A5 RID: 5797
				public HardwareJoystickMap.Platform_WindowsWGI_Base.DeviceType deviceType;

				// Token: 0x040016A6 RID: 5798
				public int hatCount;
			}

			// Token: 0x02000387 RID: 903
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Elements : HardwareJoystickMap.Platform_Custom.Elements
			{
				// Token: 0x1700080D RID: 2061
				// (get) Token: 0x06002473 RID: 9331 RVA: 0x000292DD File Offset: 0x000274DD
				public override int buttonCount
				{
					get
					{
						if (this.buttons == null)
						{
							return 0;
						}
						return this.buttons.Length;
					}
				}

				// Token: 0x1700080E RID: 2062
				// (get) Token: 0x06002474 RID: 9332 RVA: 0x000292F1 File Offset: 0x000274F1
				public override int axisCount
				{
					get
					{
						if (this.axes == null)
						{
							return 0;
						}
						return this.axes.Length;
					}
				}

				// Token: 0x06002475 RID: 9333 RVA: 0x0009CEAC File Offset: 0x0009B0AC
				internal override ControllerElementType GetEffectiveElementIdentifierType(ControllerElementIdentifier elementIdentifier)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Axis;
						}
					}
					for (int j = 0; j < this.buttonCount; j++)
					{
						if (this.buttons[j].elementIdentifier == elementIdentifier.id)
						{
							return ControllerElementType.Button;
						}
					}
					return elementIdentifier.elementType;
				}

				// Token: 0x06002476 RID: 9334 RVA: 0x0009CF10 File Offset: 0x0009B110
				internal override bool GetEffectiveAxisRange(ControllerElementIdentifier elementIdentifier, out AxisRange axisRange)
				{
					for (int i = 0; i < this.axisCount; i++)
					{
						if (this.axes[i].elementIdentifier == elementIdentifier.id)
						{
							int sourceType = this.axes[i].sourceType;
							switch (sourceType)
							{
							case 0:
								axisRange = AxisRange.Positive;
								return true;
							case 1:
								break;
							case 2:
								axisRange = this.axes[i].sourceHatRange;
								if (this.axes[i].invert)
								{
									axisRange = InputTools.InvertAxisRange(axisRange);
								}
								return true;
							default:
								if (sourceType != 100)
								{
									throw new NotImplementedException();
								}
								break;
							}
							axisRange = this.axes[i].sourceAxisRange;
							if (this.axes[i].invert)
							{
								axisRange = InputTools.InvertAxisRange(axisRange);
							}
							return true;
						}
					}
					axisRange = AxisRange.Full;
					return false;
				}

				// Token: 0x06002477 RID: 9335 RVA: 0x0009CFD4 File Offset: 0x0009B1D4
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WindowsWGI_Base.Elements elements = new HardwareJoystickMap.Platform_WindowsWGI_Base.Elements();
					this.CopyVars(elements);
					return elements;
				}

				// Token: 0x06002478 RID: 9336 RVA: 0x0009CFF0 File Offset: 0x0009B1F0
				internal override void CopyVars(HardwareJoystickMap.Elements_Base destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_WindowsWGI_Base.Elements elements = destination as HardwareJoystickMap.Platform_WindowsWGI_Base.Elements;
					if (elements == null)
					{
						return;
					}
					elements.axes = ArrayTools.DeepClone<HardwareJoystickMap.Platform_WindowsWGI_Base.Axis>(this.axes);
					elements.buttons = ArrayTools.DeepClone<HardwareJoystickMap.Platform_WindowsWGI_Base.Button>(this.buttons);
				}

				// Token: 0x040016A7 RID: 5799
				public HardwareJoystickMap.Platform_WindowsWGI_Base.Axis[] axes;

				// Token: 0x040016A8 RID: 5800
				public HardwareJoystickMap.Platform_WindowsWGI_Base.Button[] buttons;
			}

			// Token: 0x02000388 RID: 904
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Button : HardwareJoystickMap.Platform_Custom.Button
			{
				// Token: 0x0600247A RID: 9338 RVA: 0x0009D034 File Offset: 0x0009B234
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WindowsWGI_Base.Button button = new HardwareJoystickMap.Platform_WindowsWGI_Base.Button();
					this.CopyVars(button);
					return button;
				}

				// Token: 0x0600247B RID: 9339 RVA: 0x0009D050 File Offset: 0x0009B250
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_WindowsWGI_Base.Button button = destination as HardwareJoystickMap.Platform_WindowsWGI_Base.Button;
					if (button == null)
					{
						return;
					}
					button.sourceHat = this.sourceHat;
					button.sourceHatDirection = this.sourceHatDirection;
					button.sourceHatType = this.sourceHatType;
				}

				// Token: 0x040016A9 RID: 5801
				public int sourceHat;

				// Token: 0x040016AA RID: 5802
				public HatDirection sourceHatDirection;

				// Token: 0x040016AB RID: 5803
				public HatType sourceHatType;
			}

			// Token: 0x02000389 RID: 905
			[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
			[Serializable]
			public new sealed class Axis : HardwareJoystickMap.Platform_Custom.Axis
			{
				// Token: 0x0600247D RID: 9341 RVA: 0x0009D094 File Offset: 0x0009B294
				public override object DeepClone()
				{
					HardwareJoystickMap.Platform_WindowsWGI_Base.Axis axis = new HardwareJoystickMap.Platform_WindowsWGI_Base.Axis();
					this.CopyVars(axis);
					return axis;
				}

				// Token: 0x0600247E RID: 9342 RVA: 0x0009D0B0 File Offset: 0x0009B2B0
				internal override void CopyVars(HardwareJoystickMap.Platform_Custom.Element destination)
				{
					base.CopyVars(destination);
					HardwareJoystickMap.Platform_WindowsWGI_Base.Axis axis = destination as HardwareJoystickMap.Platform_WindowsWGI_Base.Axis;
					if (axis == null)
					{
						return;
					}
					axis.sourceHat = this.sourceHat;
					axis.sourceHatDirection = this.sourceHatDirection;
					axis.sourceHatType = this.sourceHatType;
					axis.sourceHatRange = this.sourceHatRange;
				}

				// Token: 0x040016AC RID: 5804
				public int sourceHat;

				// Token: 0x040016AD RID: 5805
				public AxisDirection sourceHatDirection;

				// Token: 0x040016AE RID: 5806
				public HatType sourceHatType;

				// Token: 0x040016AF RID: 5807
				public AxisRange sourceHatRange;
			}

			// Token: 0x0200038A RID: 906
			public enum DeviceType
			{
				// Token: 0x040016B1 RID: 5809
				None,
				// Token: 0x040016B2 RID: 5810
				Gamepad
			}
		}

		// Token: 0x0200038D RID: 909
		[CustomClassObfuscation(renamePrivateMembers = false, renamePubIntMembers = false)]
		[Serializable]
		public sealed class Platform_WindowsWGI : HardwareJoystickMap.Platform_WindowsWGI_Base
		{
			// Token: 0x17000813 RID: 2067
			// (get) Token: 0x06002490 RID: 9360 RVA: 0x00029363 File Offset: 0x00027563
			internal override IList<HardwareJoystickMap.Platform> variants_base
			{
				get
				{
					return this.variants;
				}
			}

			// Token: 0x06002491 RID: 9361 RVA: 0x0009D2C8 File Offset: 0x0009B4C8
			internal override bool Matches(BridgedControllerHWInfo BridgedControllerHWInfo, bool strictMatch, out int variantIndex, out HardwareJoystickMap.Platform platformMap)
			{
				if (base.Matches(BridgedControllerHWInfo, strictMatch, out variantIndex, out platformMap))
				{
					return true;
				}
				if (base.hasVariants)
				{
					for (int i = 0; i < this.variants.Length; i++)
					{
						int num;
						if (this.variants[i] != null && this.variants[i].Matches(BridgedControllerHWInfo, strictMatch, out num, out platformMap))
						{
							variantIndex = i;
							return true;
						}
					}
				}
				return false;
			}

			// Token: 0x06002492 RID: 9362 RVA: 0x0009D324 File Offset: 0x0009B524
			public override object DeepClone()
			{
				HardwareJoystickMap.Platform_WindowsWGI platform_WindowsWGI = new HardwareJoystickMap.Platform_WindowsWGI();
				this.CopyVars(platform_WindowsWGI);
				return platform_WindowsWGI;
			}

			// Token: 0x06002493 RID: 9363 RVA: 0x0009D340 File Offset: 0x0009B540
			internal override void CopyVars(HardwareJoystickMap.Platform destination)
			{
				base.CopyVars(destination);
				HardwareJoystickMap.Platform_WindowsWGI platform_WindowsWGI = destination as HardwareJoystickMap.Platform_WindowsWGI;
				if (platform_WindowsWGI == null)
				{
					return;
				}
				platform_WindowsWGI.variants = MiscTools.DeepClone<HardwareJoystickMap.Platform_WindowsWGI_Base>(this.variants);
			}

			// Token: 0x06002494 RID: 9364 RVA: 0x0009D370 File Offset: 0x0009B570
			internal static HardwareJoystickMap.Platform_WindowsWGI CreateDefaultMap(BridgedControllerHWInfo bridgedController)
			{
				HardwareJoystickMap.Platform_WindowsWGI platform_WindowsWGI = new HardwareJoystickMap.Platform_WindowsWGI();
				ControllerElementIdentifier[] unknownJoystickElementIdentifiers_orig = Consts.unknownJoystickElementIdentifiers_orig;
				platform_WindowsWGI.controllerName = "Unknown Controller";
				platform_WindowsWGI.description = "";
				HardwareJoystickMap.Platform_WindowsWGI_Base.Elements elements = new HardwareJoystickMap.Platform_WindowsWGI_Base.Elements();
				platform_WindowsWGI.elements = elements;
				int num = 32;
				elements.axes = new HardwareJoystickMap.Platform_WindowsWGI_Base.Axis[num];
				for (int i = 0; i < num; i++)
				{
					HardwareJoystickMap.Platform_WindowsWGI_Base.Axis axis = new HardwareJoystickMap.Platform_WindowsWGI_Base.Axis();
					elements.axes[i] = axis;
					axis.axisDeadZone = 0.1f;
					axis.axisInfo = HardwareAxisInfo.Default;
					axis.axisMin = -1f;
					axis.axisMax = 1f;
					axis.axisZero = 0f;
					axis.calibrateAxis = false;
					axis.buttonAxisContribution = Pole.Positive;
					axis.elementIdentifier = i;
					axis.invert = false;
					axis.sourceAxis = i;
					axis.sourceAxisRange = AxisRange.Full;
					axis.sourceType = 1;
				}
				int num2 = 128;
				int num3 = 16 * 8;
				elements.buttons = new HardwareJoystickMap.Platform_WindowsWGI_Base.Button[num2 + num3];
				for (int j = 0; j < num2; j++)
				{
					HardwareJoystickMap.Platform_WindowsWGI_Base.Button button = new HardwareJoystickMap.Platform_WindowsWGI_Base.Button();
					elements.buttons[j] = button;
					button.buttonInfo = new HardwareButtonInfo(false, false);
					button.elementIdentifier = 32 + j;
					button.sourceButton = j;
					button.sourceType = 0;
				}
				int num4 = num2;
				int num5 = 160;
				int num6 = 224;
				for (int k = 0; k < 16; k++)
				{
					for (int l = 0; l < 8; l++)
					{
						bool flag = l % 2 == 0;
						HardwareJoystickMap.Platform_WindowsWGI_Base.Button button2 = new HardwareJoystickMap.Platform_WindowsWGI_Base.Button();
						elements.buttons[num4++] = button2;
						button2.buttonInfo = new HardwareButtonInfo(false, false);
						HardwareJoystickMap.Platform_Custom.Element element = button2;
						int num7;
						if (!flag)
						{
							num6 = (num7 = num6) + 1;
						}
						else
						{
							num5 = (num7 = num5) + 1;
						}
						element.elementIdentifier = num7;
						button2.sourceHat = k;
						button2.sourceType = 2;
						button2.sourceHatDirection = (HatDirection)(flag ? (l / 2) : (4 + l / 2));
					}
				}
				HardwareJoystickMap.Platform_WindowsWGI_Base.MatchingCriteria matchingCriteria = new HardwareJoystickMap.Platform_WindowsWGI_Base.MatchingCriteria();
				platform_WindowsWGI.matchingCriteria = matchingCriteria;
				platform_WindowsWGI.variants = new HardwareJoystickMap.Platform_WindowsWGI_Base[0];
				return platform_WindowsWGI;
			}

			// Token: 0x040016BD RID: 5821
			public HardwareJoystickMap.Platform_WindowsWGI_Base[] variants;
		}
	}
}
