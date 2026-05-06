using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200000B RID: 11
	public sealed class ElementAssignmentInfo
	{
		// Token: 0x1700003D RID: 61
		// (get) Token: 0x060000E1 RID: 225 RVA: 0x000119EC File Offset: 0x0000FBEC
		public Player player
		{
			get
			{
				if (!ReInput.isReady)
				{
					return null;
				}
				if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv == null)
				{
					return null;
				}
				return this.tFsoHCTfHePtKkQJgAyWMLArbiLv.player;
			}
		}

		// Token: 0x1700003E RID: 62
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x00011A0C File Offset: 0x0000FC0C
		public InputAction action
		{
			get
			{
				if (!ReInput.isReady)
				{
					return null;
				}
				return ReInput.mapping.GetAction(this.WGaCwMFnzJIRwKFtVSKYoRxdFCic);
			}
		}

		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000E3 RID: 227 RVA: 0x00011A27 File Offset: 0x0000FC27
		public Controller controller
		{
			get
			{
				if (!ReInput.isReady)
				{
					return null;
				}
				if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv == null)
				{
					return null;
				}
				return ReInput.controllers.GetController(this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType, this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerId);
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000E4 RID: 228 RVA: 0x00011A5C File Offset: 0x0000FC5C
		public ControllerType controllerType
		{
			get
			{
				if (!ReInput.isReady || this.tFsoHCTfHePtKkQJgAyWMLArbiLv == null)
				{
					return ControllerType.Keyboard;
				}
				return this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType;
			}
		}

		// Token: 0x17000041 RID: 65
		// (get) Token: 0x060000E5 RID: 229 RVA: 0x00011A7A File Offset: 0x0000FC7A
		public int controllerId
		{
			get
			{
				if (!ReInput.isReady || this.tFsoHCTfHePtKkQJgAyWMLArbiLv == null)
				{
					return -1;
				}
				return this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerId;
			}
		}

		// Token: 0x17000042 RID: 66
		// (get) Token: 0x060000E6 RID: 230 RVA: 0x00011A98 File Offset: 0x0000FC98
		public ControllerMap controllerMap
		{
			get
			{
				return this.tFsoHCTfHePtKkQJgAyWMLArbiLv;
			}
		}

		// Token: 0x17000043 RID: 67
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00011AA0 File Offset: 0x0000FCA0
		public ControllerElementIdentifier elementIdentifier
		{
			get
			{
				if (this.controller == null)
				{
					return null;
				}
				return this.controller.GetElementIdentifierById(this.GMCfhPDQGHVYePTmYCeGLnrvPnD);
			}
		}

		// Token: 0x17000044 RID: 68
		// (get) Token: 0x060000E8 RID: 232 RVA: 0x00011ABD File Offset: 0x0000FCBD
		public ActionElementMap elementMap
		{
			get
			{
				if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv == null)
				{
					return null;
				}
				return this.tFsoHCTfHePtKkQJgAyWMLArbiLv.GetElementMap(this.cIjuTYDSgaqUwEFynfobeutfZIGV);
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x060000E9 RID: 233 RVA: 0x00011ADA File Offset: 0x0000FCDA
		public ControllerElementType elementType
		{
			get
			{
				return this.QGMouvoHimcMgybItOPcFnXFejRhA;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x060000EA RID: 234 RVA: 0x00011AE2 File Offset: 0x0000FCE2
		public Pole axisContribution
		{
			get
			{
				return this.xuKuVEvEGghCgAAqEAvDbnwloItfb;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x060000EB RID: 235 RVA: 0x00011AEA File Offset: 0x0000FCEA
		public AxisRange axisRange
		{
			get
			{
				return this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x060000EC RID: 236 RVA: 0x00011AF2 File Offset: 0x0000FCF2
		public bool invert
		{
			get
			{
				return this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x060000ED RID: 237 RVA: 0x00011AFA File Offset: 0x0000FCFA
		public KeyCode keyCode
		{
			get
			{
				return this.PIXnREWfYVnOmfJivsZOZaSjoFmV;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060000EE RID: 238 RVA: 0x00011B02 File Offset: 0x0000FD02
		public ModifierKeyFlags modifierKeyFlags
		{
			get
			{
				return this.cXVVZpsycLBDcYvVIuMEUlxUFkep;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060000EF RID: 239 RVA: 0x00037F44 File Offset: 0x00036144
		public string elementDisplayName
		{
			get
			{
				if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv == null)
				{
					return string.Empty;
				}
				if (this.controllerType == ControllerType.Keyboard)
				{
					return Keyboard.GetKeyName(this.keyCode, this.modifierKeyFlags);
				}
				Controller controller = this.controller;
				if (controller == null)
				{
					return string.Empty;
				}
				ControllerElementIdentifier elementIdentifierById = controller.GetElementIdentifierById(this.GMCfhPDQGHVYePTmYCeGLnrvPnD);
				if (elementIdentifierById == null)
				{
					return string.Empty;
				}
				if (this.QGMouvoHimcMgybItOPcFnXFejRhA == ControllerElementType.Axis)
				{
					if (this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA == AxisRange.Full)
					{
						return elementIdentifierById.name;
					}
					if (this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA == AxisRange.Positive)
					{
						return elementIdentifierById.positiveName;
					}
					if (this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA == AxisRange.Negative)
					{
						return elementIdentifierById.negativeName;
					}
				}
				return elementIdentifierById.name;
			}
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00037FDC File Offset: 0x000361DC
		internal ElementAssignmentInfo(ControllerMap A_1, ElementAssignment A_2)
		{
			if (A_1 == null)
			{
				throw new ArgumentNullException("controllerMap");
			}
			this.WGaCwMFnzJIRwKFtVSKYoRxdFCic = A_2.actionId;
			this.tFsoHCTfHePtKkQJgAyWMLArbiLv = A_1;
			this.cIjuTYDSgaqUwEFynfobeutfZIGV = A_2.elementMapId;
			this.GMCfhPDQGHVYePTmYCeGLnrvPnD = A_2.elementIdentifierId;
			this.PIXnREWfYVnOmfJivsZOZaSjoFmV = A_2.keyboardKey;
			this.cXVVZpsycLBDcYvVIuMEUlxUFkep = A_2.modifierKeyFlags;
			this.FnLuBwFLEIgsaUNkPFeMKCFXzRSv = A_2.invert;
			this.QGMouvoHimcMgybItOPcFnXFejRhA = HlJJhrOCNRZFbalBBztYxXocpltn.wOFagOTdPKicYJKEDQMDzvMCwEDgA(A_2.type);
			this.xuKuVEvEGghCgAAqEAvDbnwloItfb = A_2.axisContribution;
			this.eYUkbTMNBQCFaAZGLeDJkyFKtvBBA = A_2.axisRange;
			if (this.tFsoHCTfHePtKkQJgAyWMLArbiLv.controllerType == ControllerType.Keyboard)
			{
				Keyboard.FmseCcIPdizoxfwINfqWorYmITeG(ref this.GMCfhPDQGHVYePTmYCeGLnrvPnD, ref this.PIXnREWfYVnOmfJivsZOZaSjoFmV);
			}
		}

		// Token: 0x0400003D RID: 61
		private readonly ControllerMap tFsoHCTfHePtKkQJgAyWMLArbiLv;

		// Token: 0x0400003E RID: 62
		private readonly ControllerElementType QGMouvoHimcMgybItOPcFnXFejRhA;

		// Token: 0x0400003F RID: 63
		private readonly int cIjuTYDSgaqUwEFynfobeutfZIGV;

		// Token: 0x04000040 RID: 64
		private readonly int GMCfhPDQGHVYePTmYCeGLnrvPnD;

		// Token: 0x04000041 RID: 65
		private readonly AxisRange eYUkbTMNBQCFaAZGLeDJkyFKtvBBA;

		// Token: 0x04000042 RID: 66
		private readonly KeyCode PIXnREWfYVnOmfJivsZOZaSjoFmV;

		// Token: 0x04000043 RID: 67
		private readonly ModifierKeyFlags cXVVZpsycLBDcYvVIuMEUlxUFkep;

		// Token: 0x04000044 RID: 68
		private readonly int WGaCwMFnzJIRwKFtVSKYoRxdFCic;

		// Token: 0x04000045 RID: 69
		private readonly Pole xuKuVEvEGghCgAAqEAvDbnwloItfb;

		// Token: 0x04000046 RID: 70
		private readonly bool FnLuBwFLEIgsaUNkPFeMKCFXzRSv;
	}
}
