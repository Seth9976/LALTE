using System;
using UnityEngine;

namespace Rewired
{
	// Token: 0x0200000A RID: 10
	public struct ElementAssignment
	{
		// Token: 0x060000C8 RID: 200 RVA: 0x00037A44 File Offset: 0x00035C44
		public ElementAssignment(ElementAssignmentType A_1, int A_2, AxisRange A_3, KeyCode A_4, ModifierKeyFlags A_5, int A_6, Pole A_7, bool A_8, int A_9)
		{
			this.type = A_1;
			this.elementIdentifierId = A_2;
			this.axisRange = A_3;
			this.keyboardKey = A_4;
			this.modifierKeyFlags = A_5;
			this.actionId = A_6;
			this.axisContribution = A_7;
			this.invert = A_8;
			this.elementMapId = A_9;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00037A98 File Offset: 0x00035C98
		public ElementAssignment(ControllerType A_1, ControllerElementType A_2, int A_3, AxisRange A_4, KeyCode A_5, ModifierKeyFlags A_6, int A_7, Pole A_8, bool A_9, int A_10)
		{
			this.type = HlJJhrOCNRZFbalBBztYxXocpltn.VJBKpXXCsapLiwsTIsZwSwamhpmA(A_1, A_2, A_4);
			this.elementIdentifierId = A_3;
			this.axisRange = A_4;
			this.keyboardKey = A_5;
			this.modifierKeyFlags = A_6;
			this.actionId = A_7;
			this.axisContribution = A_8;
			this.invert = A_9;
			this.elementMapId = A_10;
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00037AF4 File Offset: 0x00035CF4
		public ElementAssignment(ElementAssignmentType A_1, int A_2, AxisRange A_3, KeyCode A_4, ModifierKeyFlags A_5, int A_6, Pole A_7, bool A_8)
		{
			this.type = A_1;
			this.elementIdentifierId = A_2;
			this.axisRange = A_3;
			this.keyboardKey = A_4;
			this.modifierKeyFlags = A_5;
			this.actionId = A_6;
			this.axisContribution = A_7;
			this.invert = A_8;
			this.elementMapId = -1;
		}

		// Token: 0x060000CB RID: 203 RVA: 0x00037B48 File Offset: 0x00035D48
		public ElementAssignment(ControllerType A_1, ControllerElementType A_2, int A_3, AxisRange A_4, KeyCode A_5, ModifierKeyFlags A_6, int A_7, Pole A_8, bool A_9)
		{
			this.type = HlJJhrOCNRZFbalBBztYxXocpltn.VJBKpXXCsapLiwsTIsZwSwamhpmA(A_1, A_2, A_4);
			this.elementIdentifierId = A_3;
			this.axisRange = A_4;
			this.keyboardKey = A_5;
			this.modifierKeyFlags = A_6;
			this.actionId = A_7;
			this.axisContribution = A_8;
			this.invert = A_9;
			this.elementMapId = -1;
		}

		// Token: 0x060000CC RID: 204 RVA: 0x00037BA4 File Offset: 0x00035DA4
		public ElementAssignment(int A_1, int A_2, bool A_3)
		{
			this.type = ElementAssignmentType.FullAxis;
			this.elementIdentifierId = A_1;
			this.axisRange = AxisRange.Full;
			this.keyboardKey = KeyCode.None;
			this.modifierKeyFlags = ModifierKeyFlags.None;
			this.actionId = A_2;
			this.axisContribution = Pole.Positive;
			this.invert = A_3;
			this.elementMapId = -1;
		}

		// Token: 0x060000CD RID: 205 RVA: 0x00037BF0 File Offset: 0x00035DF0
		public ElementAssignment(int A_1, int A_2, bool A_3, int A_4)
		{
			this.type = ElementAssignmentType.FullAxis;
			this.elementIdentifierId = A_1;
			this.axisRange = AxisRange.Full;
			this.keyboardKey = KeyCode.None;
			this.modifierKeyFlags = ModifierKeyFlags.None;
			this.actionId = A_2;
			this.axisContribution = Pole.Positive;
			this.invert = A_3;
			this.elementMapId = A_4;
		}

		// Token: 0x060000CE RID: 206 RVA: 0x00037C40 File Offset: 0x00035E40
		public ElementAssignment(int A_1, AxisRange A_2, int A_3, Pole A_4)
		{
			this.type = ElementAssignmentType.SplitAxis;
			this.elementIdentifierId = A_1;
			this.axisRange = A_2;
			this.keyboardKey = KeyCode.None;
			this.modifierKeyFlags = ModifierKeyFlags.None;
			this.actionId = A_3;
			this.axisContribution = A_4;
			this.invert = false;
			this.elementMapId = -1;
		}

		// Token: 0x060000CF RID: 207 RVA: 0x00037C90 File Offset: 0x00035E90
		public ElementAssignment(int A_1, AxisRange A_2, int A_3, Pole A_4, int A_5)
		{
			this.type = ElementAssignmentType.SplitAxis;
			this.elementIdentifierId = A_1;
			this.axisRange = A_2;
			this.keyboardKey = KeyCode.None;
			this.modifierKeyFlags = ModifierKeyFlags.None;
			this.actionId = A_3;
			this.axisContribution = A_4;
			this.invert = false;
			this.elementMapId = A_5;
		}

		// Token: 0x060000D0 RID: 208 RVA: 0x00037CE0 File Offset: 0x00035EE0
		public ElementAssignment(int A_1, int A_2, Pole A_3)
		{
			this.type = ElementAssignmentType.Button;
			this.elementIdentifierId = A_1;
			this.axisRange = AxisRange.Positive;
			this.keyboardKey = KeyCode.None;
			this.modifierKeyFlags = ModifierKeyFlags.None;
			this.actionId = A_2;
			this.axisContribution = A_3;
			this.invert = false;
			this.elementMapId = -1;
		}

		// Token: 0x060000D1 RID: 209 RVA: 0x00037D2C File Offset: 0x00035F2C
		public ElementAssignment(int A_1, int A_2, Pole A_3, int A_4)
		{
			this.type = ElementAssignmentType.Button;
			this.elementIdentifierId = A_1;
			this.axisRange = AxisRange.Positive;
			this.keyboardKey = KeyCode.None;
			this.modifierKeyFlags = ModifierKeyFlags.None;
			this.actionId = A_2;
			this.axisContribution = A_3;
			this.invert = false;
			this.elementMapId = A_4;
		}

		// Token: 0x060000D2 RID: 210 RVA: 0x00037D7C File Offset: 0x00035F7C
		public ElementAssignment(KeyCode A_1, ModifierKeyFlags A_2, int A_3, Pole A_4)
		{
			this.type = ElementAssignmentType.KeyboardKey;
			this.elementIdentifierId = Keyboard.nYAUwyzKSOBogojfrfatIEaFoBriA(Keyboard.yLePueYInNJLKeVfeqjUgcZQNYyE(A_1));
			this.axisRange = AxisRange.Positive;
			this.keyboardKey = A_1;
			this.modifierKeyFlags = A_2;
			this.actionId = A_3;
			this.axisContribution = A_4;
			this.invert = false;
			this.elementMapId = -1;
		}

		// Token: 0x060000D3 RID: 211 RVA: 0x00037DD4 File Offset: 0x00035FD4
		public ElementAssignment(KeyCode A_1, ModifierKeyFlags A_2, int A_3, Pole A_4, int A_5)
		{
			this.type = ElementAssignmentType.KeyboardKey;
			this.elementIdentifierId = Keyboard.nYAUwyzKSOBogojfrfatIEaFoBriA(Keyboard.yLePueYInNJLKeVfeqjUgcZQNYyE(A_1));
			this.axisRange = AxisRange.Positive;
			this.keyboardKey = A_1;
			this.modifierKeyFlags = A_2;
			this.actionId = A_3;
			this.axisContribution = A_4;
			this.invert = false;
			this.elementMapId = A_5;
		}

		// Token: 0x060000D4 RID: 212 RVA: 0x00037E2C File Offset: 0x0003602C
		public static ElementAssignment CompleteAssignment(ElementAssignmentType elementAssignmentType, int elementIdentifierId, AxisRange axisRange, KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, bool invert, int elementMapId)
		{
			return new ElementAssignment(elementAssignmentType, elementIdentifierId, axisRange, keyboardKey, modifierKeyFlags, actionId, axisContribution, invert, elementMapId);
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00037E4C File Offset: 0x0003604C
		public static ElementAssignment CompleteAssignment(ControllerType controllerType, ControllerElementType elementType, int elementIdentifierId, AxisRange axisRange, KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, bool invert, int elementMapId)
		{
			return new ElementAssignment(controllerType, elementType, elementIdentifierId, axisRange, keyboardKey, modifierKeyFlags, actionId, axisContribution, invert, elementMapId);
		}

		// Token: 0x060000D6 RID: 214 RVA: 0x0001197F File Offset: 0x0000FB7F
		public static ElementAssignment CompleteAssignment(ElementAssignmentType elementAssignmentType, int elementIdentifierId, AxisRange axisRange, KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, bool invert)
		{
			return new ElementAssignment(elementAssignmentType, elementIdentifierId, axisRange, keyboardKey, modifierKeyFlags, actionId, axisContribution, invert);
		}

		// Token: 0x060000D7 RID: 215 RVA: 0x00037E70 File Offset: 0x00036070
		public static ElementAssignment CompleteAssignment(ControllerType controllerType, ControllerElementType elementType, int elementIdentifierId, AxisRange axisRange, KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, bool invert)
		{
			return new ElementAssignment(controllerType, elementType, elementIdentifierId, axisRange, keyboardKey, modifierKeyFlags, actionId, axisContribution, invert);
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x00011992 File Offset: 0x0000FB92
		public static ElementAssignment FullAxisAssignment(int elementIdentifierId, int actionId, bool invert)
		{
			return new ElementAssignment(elementIdentifierId, actionId, invert);
		}

		// Token: 0x060000D9 RID: 217 RVA: 0x0001199C File Offset: 0x0000FB9C
		public static ElementAssignment FullAxisAssignment(int elementIdentifierId, int actionId, bool invert, int elementMapId)
		{
			return new ElementAssignment(elementIdentifierId, actionId, invert, elementMapId);
		}

		// Token: 0x060000DA RID: 218 RVA: 0x000119A7 File Offset: 0x0000FBA7
		public static ElementAssignment SplitAxisAssignment(int elementIdentifierId, AxisRange axisRange, int actionId, Pole axisContribution)
		{
			return new ElementAssignment(elementIdentifierId, axisRange, actionId, axisContribution);
		}

		// Token: 0x060000DB RID: 219 RVA: 0x000119B2 File Offset: 0x0000FBB2
		public static ElementAssignment SplitAxisAssignment(int elementIdentifierId, AxisRange axisRange, int actionId, Pole axisContribution, int elementMapId)
		{
			return new ElementAssignment(elementIdentifierId, axisRange, actionId, axisContribution, elementMapId);
		}

		// Token: 0x060000DC RID: 220 RVA: 0x000119BF File Offset: 0x0000FBBF
		public static ElementAssignment ButtonAssignment(int elementIdentifierId, int actionId, Pole axisContribution)
		{
			return new ElementAssignment(elementIdentifierId, actionId, axisContribution);
		}

		// Token: 0x060000DD RID: 221 RVA: 0x000119C9 File Offset: 0x0000FBC9
		public static ElementAssignment ButtonAssignment(int elementIdentifierId, int actionId, Pole axisContribution, int elementMapId)
		{
			return new ElementAssignment(elementIdentifierId, actionId, axisContribution, elementMapId);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x000119D4 File Offset: 0x0000FBD4
		public static ElementAssignment KeyboardKeyAssignment(KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution)
		{
			return new ElementAssignment(keyboardKey, modifierKeyFlags, actionId, axisContribution);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x000119DF File Offset: 0x0000FBDF
		public static ElementAssignment KeyboardKeyAssignment(KeyCode keyboardKey, ModifierKeyFlags modifierKeyFlags, int actionId, Pole axisContribution, int elementMapId)
		{
			return new ElementAssignment(keyboardKey, modifierKeyFlags, actionId, axisContribution, elementMapId);
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00037E90 File Offset: 0x00036090
		public ElementAssignmentConflictCheck ToElementAssignmentConflictCheck()
		{
			return new ElementAssignmentConflictCheck
			{
				playerId = -1,
				controllerType = ControllerType.Keyboard,
				controllerId = -1,
				controllerMapId = -1,
				controllerMapCategoryId = -1,
				elementAssignmentType = this.type,
				elementIdentifierId = this.elementIdentifierId,
				axisRange = this.axisRange,
				keyboardKey = this.keyboardKey,
				modifierKeyFlags = this.modifierKeyFlags,
				actionId = this.actionId,
				axisContribution = this.axisContribution,
				invert = this.invert,
				elementMapId = this.elementMapId
			};
		}

		// Token: 0x04000034 RID: 52
		public ElementAssignmentType type;

		// Token: 0x04000035 RID: 53
		public int elementMapId;

		// Token: 0x04000036 RID: 54
		public int elementIdentifierId;

		// Token: 0x04000037 RID: 55
		public AxisRange axisRange;

		// Token: 0x04000038 RID: 56
		public KeyCode keyboardKey;

		// Token: 0x04000039 RID: 57
		public ModifierKeyFlags modifierKeyFlags;

		// Token: 0x0400003A RID: 58
		public int actionId;

		// Token: 0x0400003B RID: 59
		public Pole axisContribution;

		// Token: 0x0400003C RID: 60
		public bool invert;
	}
}
