using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.Rendering;

// Token: 0x020001A6 RID: 422
public class MiniGameCalculator : MiniGame
{
	// Token: 0x06001597 RID: 5527 RVA: 0x000B8D40 File Offset: 0x000B6F40
	private static bool DoCalc(double dLeft, double dRight, char cOperator, out double dResult)
	{
		dResult = 0.0;
		if (cOperator == '/' && dRight == 0.0)
		{
			return false;
		}
		switch (cOperator)
		{
		case '*':
			dResult = dLeft * dRight;
			return true;
		case '+':
			dResult = dLeft + dRight;
			return true;
		case '-':
			dResult = dLeft - dRight;
			return true;
		case '/':
			dResult = dLeft / dRight;
			return true;
		}
		return false;
	}

	// Token: 0x06001598 RID: 5528 RVA: 0x000B8DAB File Offset: 0x000B6FAB
	private static bool IsNumberPart(char cCharacter)
	{
		return (cCharacter >= '0' && cCharacter <= '9') || cCharacter == '.';
	}

	// Token: 0x06001599 RID: 5529 RVA: 0x000B8DC0 File Offset: 0x000B6FC0
	private MiniGameCalculator.InputCalcResult ResolveInputCalculation(out double dResult)
	{
		dResult = 0.0;
		this.m_hCalcEntry.Clear();
		if (this.m_nNumInputText == 0 || !MiniGameCalculator.IsNumberPart(this.m_hInputText[this.m_nNumInputText - 1]))
		{
			return MiniGameCalculator.InputCalcResult.Empty;
		}
		int num = 1;
		int num2 = -1;
		for (int i = 0; i < this.m_nNumInputText; i++)
		{
			char c = this.m_hInputText[i];
			if (i == 0 && c == '-')
			{
				this.m_hCalcEntry.Add(new MiniGameCalculator.CalcEntry('0'));
				this.m_hCalcEntry.Add(new MiniGameCalculator.CalcEntry(c));
				num++;
			}
			else if (MiniGameCalculator.IsNumberPart(c))
			{
				if (num2 == -1)
				{
					num2 = i;
				}
				if (i == this.m_nNumInputText - 1)
				{
					int num3 = this.m_nNumInputText - num2;
					ReadOnlySpan<char> readOnlySpan = new ReadOnlySpan<char>(this.m_hInputText, num2, num3);
					this.m_hCalcEntry.Add(new MiniGameCalculator.CalcEntry(double.Parse(readOnlySpan, NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo)));
				}
			}
			else
			{
				if (num2 != -1)
				{
					int num4 = i - num2;
					ReadOnlySpan<char> readOnlySpan2 = new ReadOnlySpan<char>(this.m_hInputText, num2, num4);
					this.m_hCalcEntry.Add(new MiniGameCalculator.CalcEntry(double.Parse(readOnlySpan2, NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo)));
					num2 = -1;
				}
				this.m_hCalcEntry.Add(new MiniGameCalculator.CalcEntry(c));
			}
		}
		if (this.m_hCalcEntry.Count <= num)
		{
			this.m_hCalcEntry.Clear();
			return MiniGameCalculator.InputCalcResult.Empty;
		}
		int j = 0;
		while (j < this.m_hCalcEntry.Count - 2)
		{
			double num5 = 0.0;
			bool flag = false;
			char c2 = this.m_hCalcEntry[j + 1].m_nOperator;
			if (c2 != '*')
			{
				if (c2 == '/')
				{
					flag = true;
					if (!MiniGameCalculator.DoCalc(this.m_hCalcEntry[j].m_dNumber, this.m_hCalcEntry[j + 2].m_dNumber, this.m_hCalcEntry[j + 1].m_nOperator, out num5))
					{
						return MiniGameCalculator.InputCalcResult.DivideByZero;
					}
				}
			}
			else
			{
				MiniGameCalculator.DoCalc(this.m_hCalcEntry[j].m_dNumber, this.m_hCalcEntry[j + 2].m_dNumber, this.m_hCalcEntry[j + 1].m_nOperator, out num5);
				flag = true;
			}
			if (flag)
			{
				this.m_hCalcEntry.RemoveAt(j + 2);
				this.m_hCalcEntry.RemoveAt(j + 1);
				this.m_hCalcEntry[j] = new MiniGameCalculator.CalcEntry(num5);
			}
			else
			{
				j += 2;
			}
		}
		int k = 0;
		while (k < this.m_hCalcEntry.Count - 2)
		{
			double num6 = 0.0;
			char c2 = this.m_hCalcEntry[k + 1].m_nOperator;
			if (c2 != '+')
			{
				if (c2 == '-')
				{
					MiniGameCalculator.DoCalc(this.m_hCalcEntry[k].m_dNumber, this.m_hCalcEntry[k + 2].m_dNumber, this.m_hCalcEntry[k + 1].m_nOperator, out num6);
				}
			}
			else
			{
				MiniGameCalculator.DoCalc(this.m_hCalcEntry[k].m_dNumber, this.m_hCalcEntry[k + 2].m_dNumber, this.m_hCalcEntry[k + 1].m_nOperator, out num6);
			}
			this.m_hCalcEntry.RemoveAt(k + 2);
			this.m_hCalcEntry.RemoveAt(k + 1);
			this.m_hCalcEntry[k] = new MiniGameCalculator.CalcEntry(num6);
		}
		dResult = this.m_hCalcEntry[0].m_dNumber;
		this.m_hCalcEntry.Clear();
		return MiniGameCalculator.InputCalcResult.Valid;
	}

	// Token: 0x0600159A RID: 5530 RVA: 0x000B9159 File Offset: 0x000B7359
	public override void OnInit()
	{
		this.m_hCommandBuffer = new CommandBuffer();
		this.m_hNavigator.SetNumOptions(5, 4);
	}

	// Token: 0x0600159B RID: 5531 RVA: 0x000B9174 File Offset: 0x000B7374
	public override void OnActivate()
	{
		this.ClearCalculator();
		this.m_hBackgroundLoop.audioPreset = this.config.backgroundLoop;
		this.m_hBackgroundLoop.PrepareDedicated(true, SGGameAudio.CHANNEL.ID.InteractUI, false);
		this.m_hBackgroundLoop.PlayDedicated(0f, 0f);
		this.m_nLastInput = MiniGameCalculator.CalculatorInput.None;
		this.m_nLastValidInput = MiniGameCalculator.CalculatorInput.None;
		this.m_bQuit = false;
		this.m_hNavigator.SetSelected(4, 0);
		base.gameObject.SetActive(true);
		this.gameCamera.AddCommandBuffer(CameraEvent.AfterForwardAlpha, this.m_hCommandBuffer);
	}

	// Token: 0x0600159C RID: 5532 RVA: 0x000B9209 File Offset: 0x000B7409
	public override void OnDeactivate()
	{
		this.gameCamera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, this.m_hCommandBuffer);
		base.gameObject.SetActive(false);
	}

	// Token: 0x0600159D RID: 5533 RVA: 0x000B922A File Offset: 0x000B742A
	public void OnDisable()
	{
		this.m_hBackgroundLoop.Stop(true, 0.1f, false);
		if (this.m_hCommandBuffer != null)
		{
			this.gameCamera.RemoveCommandBuffer(CameraEvent.AfterForwardAlpha, this.m_hCommandBuffer);
		}
	}

	// Token: 0x0600159E RID: 5534 RVA: 0x000B925C File Offset: 0x000B745C
	public override void OnUpdate(float fDeltaTime)
	{
		this.m_hCommandBuffer.Clear();
		int selectedIndex = this.m_hNavigator.GetSelectedIndex();
		int selectedIndex2 = this.m_hNavigator.GetSelectedIndex();
		SGMenuNavigator.INPUTDIR inputdir;
		if (this.m_hNavigator.Update(fDeltaTime, out inputdir))
		{
			if (MiniGameCalculator.l_hCalculatorInput[this.m_hNavigator.GetSelectedIndex()] == MiniGameCalculator.CalculatorInput.None)
			{
				Vector2Int selected = this.m_hNavigator.GetSelected();
				switch (inputdir)
				{
				case SGMenuNavigator.INPUTDIR.RIGHT:
				{
					int i = selected.x;
					int optionCountX = this.m_hNavigator.GetOptionCountX();
					while (i < optionCountX)
					{
						this.m_hNavigator.SetSelected(i, selected.y);
						if (MiniGameCalculator.l_hCalculatorInput[this.m_hNavigator.GetSelectedIndex()] != MiniGameCalculator.CalculatorInput.None)
						{
							break;
						}
						i++;
					}
					if (MiniGameCalculator.l_hCalculatorInput[this.m_hNavigator.GetSelectedIndex()] == MiniGameCalculator.CalculatorInput.None)
					{
						this.m_hNavigator.SetSelectedIndex(selectedIndex);
					}
					break;
				}
				case SGMenuNavigator.INPUTDIR.DOWN:
					if (selected.x == 1)
					{
						this.m_hNavigator.SetSelected(0, selected.y);
					}
					else
					{
						this.m_hNavigator.SetSelected(3, selected.y);
					}
					break;
				case SGMenuNavigator.INPUTDIR.LEFT:
				{
					for (int j = selected.x; j >= 0; j--)
					{
						this.m_hNavigator.SetSelected(j, selected.y);
						if (MiniGameCalculator.l_hCalculatorInput[this.m_hNavigator.GetSelectedIndex()] != MiniGameCalculator.CalculatorInput.None)
						{
							break;
						}
					}
					if (MiniGameCalculator.l_hCalculatorInput[this.m_hNavigator.GetSelectedIndex()] == MiniGameCalculator.CalculatorInput.None)
					{
						this.m_hNavigator.SetSelectedIndex(selectedIndex);
					}
					break;
				}
				}
			}
			if (selectedIndex2 != this.m_hNavigator.GetSelectedIndex())
			{
				SGScriptAudio.PlayOnce(this.config.changeSelection, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			}
		}
		else if (FuzzyGameState.LoreleiState.l_hLoreleiInput.GetActionDown(LoreleiInput.Action.Interact))
		{
			this.OnInput(MiniGameCalculator.l_hCalculatorInput[this.m_hNavigator.GetSelectedIndex()]);
		}
		this.m_mParentTransform = base.transform.localToWorldMatrix;
		MaterialPropertyBlock shared = SGHelpers.Rendering.TempMaterialBlock.GetShared();
		this.DrawCalculation(this.config.calculationPos.x, this.config.calculationPos.y, shared);
		if (this.m_fLastInputHighlightTime > 0f)
		{
			this.m_fLastInputHighlightTime -= fDeltaTime;
		}
		int k = 0;
		int num = MiniGameCalculator.l_hCalculatorInput.Length;
		while (k < num)
		{
			int num2 = k % 5;
			int num3 = k / 5;
			this.DrawCalculatorInput(MiniGameCalculator.l_hCalculatorInput[k], num2, num3, shared);
			k++;
		}
	}

	// Token: 0x0600159F RID: 5535 RVA: 0x000B94EC File Offset: 0x000B76EC
	private int DrawNumberChar(char cChar, int nPosX, int nPosY, int nNumberWidth, int nDotWidth, MaterialPropertyBlock hSharedBlock)
	{
		if (cChar == '.')
		{
			nPosY += 4;
			nNumberWidth = nDotWidth;
		}
		if (cChar >= '0' && cChar <= '9')
		{
			MiniGameCalculator.l_hTempSprite.spriteSheet = this.config.buttonFirstNumber.spriteSheet;
			MiniGameCalculator.l_hTempSprite.spriteIndex = this.config.buttonFirstNumber.spriteIndex + (int)(cChar - '0');
			this.DrawTopLeftAlignedSprite(MiniGameCalculator.l_hTempSprite, nPosX, nPosY, hSharedBlock);
			nPosX += nNumberWidth;
		}
		else
		{
			MiniGameCalculator.CalculatorInput calculatorInput = MiniGameCalculator.CalculatorInput.None;
			switch (cChar)
			{
			case '*':
				calculatorInput = MiniGameCalculator.CalculatorInput.Multiply;
				break;
			case '+':
				calculatorInput = MiniGameCalculator.CalculatorInput.Plus;
				break;
			case ',':
				break;
			case '-':
				calculatorInput = MiniGameCalculator.CalculatorInput.Minus;
				break;
			case '.':
				calculatorInput = MiniGameCalculator.CalculatorInput.Dot;
				break;
			case '/':
				calculatorInput = MiniGameCalculator.CalculatorInput.Divide;
				break;
			default:
				if (cChar == '=')
				{
					calculatorInput = MiniGameCalculator.CalculatorInput.Equal;
				}
				break;
			}
			if (calculatorInput != MiniGameCalculator.CalculatorInput.None)
			{
				int num = 0;
				if (calculatorInput == MiniGameCalculator.CalculatorInput.Dot)
				{
					num = 2;
				}
				this.DrawTopLeftAlignedSprite(this.GetSpriteFromInput(calculatorInput), nPosX + num, nPosY, hSharedBlock);
				nPosX += nNumberWidth;
			}
		}
		return nPosX;
	}

	// Token: 0x060015A0 RID: 5536 RVA: 0x000B95D8 File Offset: 0x000B77D8
	private int DrawNumberString(char[] sString, int nStringLength, int nPosX, int nPosY, bool bRightAligned, MaterialPropertyBlock hSharedBlock)
	{
		if (nStringLength == 0)
		{
			nStringLength = 1;
			sString = MiniGameCalculator.l_cZeroCharArray;
		}
		int num = 0;
		if (this.m_bDumbCalculator)
		{
			int i = nStringLength - 1;
			while (i > 0)
			{
				if (this.IsOperator(sString[i]))
				{
					if (i + 1 < nStringLength)
					{
						num = i + 1;
						break;
					}
					nStringLength = i;
					break;
				}
				else
				{
					i--;
				}
			}
		}
		if (nStringLength > 0)
		{
			int num2 = (int)this.config.buttonFirstNumber.GetWidth();
			int num3 = 4;
			if (bRightAligned)
			{
				num2 = -num2;
				num3 = -num3;
				if (sString[nStringLength - 1] == '.')
				{
					nPosX += num3;
				}
				else
				{
					nPosX += num2;
				}
			}
			if (bRightAligned)
			{
				for (int j = nStringLength - 1; j >= num; j--)
				{
					nPosX = this.DrawNumberChar(sString[j], nPosX, nPosY, num2, num3, hSharedBlock);
				}
			}
			else
			{
				for (int k = num; k < nStringLength; k++)
				{
					nPosX = this.DrawNumberChar(sString[k], nPosX, nPosY, num2, num3, hSharedBlock);
				}
			}
		}
		return nPosX;
	}

	// Token: 0x060015A1 RID: 5537 RVA: 0x000B96B0 File Offset: 0x000B78B0
	private int DrawNumberString(string sString, int nPosX, int nPosY, bool bRightAligned, MaterialPropertyBlock hSharedBlock)
	{
		int num = sString.Length;
		if (num == 0)
		{
			num = 1;
			sString = MiniGameCalculator.l_sZeroString;
		}
		int num2 = 0;
		if (this.m_bDumbCalculator)
		{
			int i = num - 1;
			while (i >= 0)
			{
				if (this.IsOperator(sString[i]))
				{
					if (i + 1 < num)
					{
						num2 = i + 1;
						break;
					}
					num = i;
					break;
				}
				else
				{
					i--;
				}
			}
		}
		if (num > 0)
		{
			int num3 = (int)this.config.buttonFirstNumber.GetWidth();
			int num4 = 4;
			if (bRightAligned)
			{
				num3 = -num3;
				num4 = -num4;
				if (sString[num - 1] == '.')
				{
					nPosX += num4;
				}
				else
				{
					nPosX += num3;
				}
			}
			if (bRightAligned)
			{
				for (int j = num - 1; j >= num2; j--)
				{
					nPosX = this.DrawNumberChar(sString[j], nPosX, nPosY, num3, num4, hSharedBlock);
				}
			}
			else
			{
				for (int k = num2; k < num; k++)
				{
					nPosX = this.DrawNumberChar(sString[k], nPosX, nPosY, num3, num4, hSharedBlock);
				}
			}
		}
		return nPosX;
	}

	// Token: 0x060015A2 RID: 5538 RVA: 0x000B97A0 File Offset: 0x000B79A0
	private void DrawCalculation(int nPosX, int nPosY, MaterialPropertyBlock hPropertyBlock)
	{
		hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, this.config.colorFrameNormal);
		hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, this.config.colorFrameNormal);
		this.DrawTopLeftAlignedSprite(this.config.frameResult, nPosX, nPosY, hPropertyBlock);
		hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, this.config.colorText);
		hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, this.config.colorText);
		nPosX += (int)this.config.frameResult.GetWidth() - 5;
		nPosY += this.config.offsetInputFrameNumbersY;
		if (this.m_bHasError)
		{
			this.DrawTopLeftAlignedSprite(this.config.error, nPosX - (int)this.config.error.GetWidth(), nPosY, hPropertyBlock);
			return;
		}
		this.DrawNumberString(this.m_hInputText, this.m_nNumInputText, nPosX, nPosY, true, hPropertyBlock);
	}

	// Token: 0x060015A3 RID: 5539 RVA: 0x000B9888 File Offset: 0x000B7A88
	private SGSprite GetSpriteFromInput(MiniGameCalculator.CalculatorInput nInput)
	{
		SGSprite sgsprite = null;
		if (nInput >= MiniGameCalculator.CalculatorInput.Num0 && nInput <= MiniGameCalculator.CalculatorInput.Num9)
		{
			MiniGameCalculator.l_hTempSprite.spriteSheet = this.config.buttonFirstNumber.spriteSheet;
			MiniGameCalculator.l_hTempSprite.spriteIndex = this.config.buttonFirstNumber.spriteIndex + (nInput - MiniGameCalculator.CalculatorInput.Num0);
			sgsprite = MiniGameCalculator.l_hTempSprite;
		}
		else
		{
			switch (nInput)
			{
			case MiniGameCalculator.CalculatorInput.Dot:
				sgsprite = this.config.buttonDot;
				break;
			case MiniGameCalculator.CalculatorInput.Backspace:
				sgsprite = this.config.buttonBackspace;
				break;
			case MiniGameCalculator.CalculatorInput.Plus:
				sgsprite = this.config.buttonPlus;
				break;
			case MiniGameCalculator.CalculatorInput.Minus:
				sgsprite = this.config.buttonMinus;
				break;
			case MiniGameCalculator.CalculatorInput.Multiply:
				sgsprite = this.config.buttonMultiply;
				break;
			case MiniGameCalculator.CalculatorInput.Divide:
				sgsprite = this.config.buttonDivide;
				break;
			case MiniGameCalculator.CalculatorInput.Equal:
				sgsprite = this.config.buttonEqual;
				break;
			case MiniGameCalculator.CalculatorInput.Clear:
				sgsprite = this.config.buttonClear;
				break;
			default:
				if (nInput == MiniGameCalculator.CalculatorInput.Quit)
				{
					sgsprite = this.config.buttonQuit;
				}
				break;
			}
		}
		return sgsprite;
	}

	// Token: 0x060015A4 RID: 5540 RVA: 0x000B9994 File Offset: 0x000B7B94
	private void DrawCalculatorInput(MiniGameCalculator.CalculatorInput nInput, int nSlotX, int nSlotY, MaterialPropertyBlock hPropertyBlock)
	{
		SGSprite spriteFromInput = this.GetSpriteFromInput(nInput);
		if (spriteFromInput != null)
		{
			int num = this.config.inputButtonPos.x + nSlotX * this.config.inputButtonSize.x;
			int num2 = this.config.inputButtonPos.y + nSlotY * this.config.inputButtonSize.y;
			hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, this.config.colorFrameNormal);
			hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, this.config.colorFrameNormal);
			if (nInput == MiniGameCalculator.l_hCalculatorInput[this.m_hNavigator.GetSelectedIndex()])
			{
				hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, this.config.colorFrameSelected);
				hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, this.config.colorFrameSelected);
			}
			SGSprite sgsprite = this.config.frameInputSmall;
			Vector2Int vector2Int = this.config.offsetStandard;
			if (nInput != MiniGameCalculator.CalculatorInput.Num0 && nInput != MiniGameCalculator.CalculatorInput.Equal)
			{
				if (nInput == MiniGameCalculator.CalculatorInput.Quit)
				{
					sgsprite = this.config.frameOff;
					vector2Int = this.config.offsetOffButton;
				}
			}
			else
			{
				sgsprite = this.config.frameInputLarge;
				vector2Int = this.config.offsetLarge;
			}
			this.DrawTopLeftAlignedSprite(sgsprite, num, num2, hPropertyBlock);
			if (this.m_fLastInputHighlightTime > 0f && this.m_nLastInput == nInput)
			{
				hPropertyBlock.SetTexture(SGShaderParam.MainTex, SGHelpers.Rendering.Textures.GetBlackTextureFullAlpha());
				hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, this.config.colorActiveButton);
				hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, this.config.colorActiveButton);
				Vector3 one = Vector3.one;
				sgsprite.GetSize(out one.x, out one.y);
				Vector3 zero = Vector3.zero;
				zero.x = (float)(num + 2);
				zero.y = (float)(-(float)(num2 + 2));
				one.x -= 4f;
				one.y -= 4f;
				this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMeshTopLeft(), this.m_mParentTransform * Matrix4x4.TRS(zero, Quaternion.identity, one), this.config.material, 0, 0, hPropertyBlock);
			}
			hPropertyBlock.SetColor(SGShaderParam.EmissiveColor, this.config.colorText);
			hPropertyBlock.SetColor(SGShaderParam.EmissiveColor2, this.config.colorText);
			this.DrawTopLeftAlignedSprite(spriteFromInput, num + vector2Int.x, num2 + vector2Int.y, hPropertyBlock);
			hPropertyBlock.Clear();
		}
	}

	// Token: 0x060015A5 RID: 5541 RVA: 0x000B9C10 File Offset: 0x000B7E10
	private void DrawTopLeftAlignedSprite(SGSprite hSprite, int nOffsetX, int nOffsetY, MaterialPropertyBlock hSharedBlock)
	{
		if (hSprite == null)
		{
			return;
		}
		float num;
		float num2;
		hSprite.GetSize(out num, out num2);
		hSprite.ApplyToBlock(hSharedBlock);
		Vector3 vector = new Vector3(num, num2, 1f);
		Vector3 zero = Vector3.zero;
		zero.x = (float)nOffsetX;
		zero.y = (float)(-(float)nOffsetY);
		this.m_hCommandBuffer.DrawMesh(SGHelpers.Rendering.Meshes.GetImageMeshTopLeft(), this.m_mParentTransform * Matrix4x4.TRS(zero, Quaternion.identity, vector), this.config.material, 0, 0, hSharedBlock);
	}

	// Token: 0x060015A6 RID: 5542 RVA: 0x000B9C90 File Offset: 0x000B7E90
	private double GetInputNumber()
	{
		if (this.m_nNumInputText == 0 || (this.m_nNumInputText == 1 && this.m_hInputText[0] == '.'))
		{
			return 0.0;
		}
		return double.Parse(new ReadOnlySpan<char>(this.m_hInputText, 0, this.m_nNumInputText), NumberStyles.AllowDecimalPoint, NumberFormatInfo.InvariantInfo);
	}

	// Token: 0x060015A7 RID: 5543 RVA: 0x000B9CE2 File Offset: 0x000B7EE2
	private static string GetDoubleAsString(double dInput)
	{
		return dInput.ToString("0.##########", CultureInfo.InvariantCulture);
	}

	// Token: 0x060015A8 RID: 5544 RVA: 0x000B9CF8 File Offset: 0x000B7EF8
	private void UpdateCurrentNumber()
	{
		double num;
		this.m_nLastCalcResult = this.ResolveInputCalculation(out num);
		switch (this.m_nLastCalcResult)
		{
		case MiniGameCalculator.InputCalcResult.Empty:
			this.m_sCalcString = string.Empty;
			return;
		case MiniGameCalculator.InputCalcResult.Invalid:
		case MiniGameCalculator.InputCalcResult.DivideByZero:
			this.m_sCalcString = "ERR";
			return;
		case MiniGameCalculator.InputCalcResult.Valid:
		{
			if (num > 9999999999999.0)
			{
				this.m_nLastCalcResult = MiniGameCalculator.InputCalcResult.DivideByZero;
				return;
			}
			string text = MiniGameCalculator.GetDoubleAsString(num);
			if (text.Length >= 13)
			{
				if (text.IndexOf('.') >= 13)
				{
					this.m_sCalcString = "ERR";
					this.m_nLastCalcResult = MiniGameCalculator.InputCalcResult.Overflow;
					return;
				}
				text = text.Substring(0, 13);
			}
			this.m_sCalcString = text;
			return;
		}
		default:
			return;
		}
	}

	// Token: 0x060015A9 RID: 5545 RVA: 0x000B9DA0 File Offset: 0x000B7FA0
	private int CurrentInputCount()
	{
		if (!this.m_bDumbCalculator)
		{
			return this.m_nNumInputText;
		}
		for (int i = this.m_nNumInputText - 1; i >= 0; i--)
		{
			if (this.IsOperator(this.m_hInputText[i]))
			{
				return this.m_nNumInputText - (i + 1);
			}
		}
		return this.m_nNumInputText;
	}

	// Token: 0x060015AA RID: 5546 RVA: 0x000B9DF0 File Offset: 0x000B7FF0
	private bool CurrentInputIsZero()
	{
		bool flag = false;
		int i = this.m_nNumInputText - 1;
		while (i >= 0)
		{
			char c = this.m_hInputText[i];
			if (c == '0')
			{
				flag = true;
				i--;
			}
			else
			{
				if (!this.IsOperator(c))
				{
					return false;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x060015AB RID: 5547 RVA: 0x000B9E30 File Offset: 0x000B8030
	private bool CurrentInputHasDecimal()
	{
		for (int i = this.m_nNumInputText - 1; i >= 0; i--)
		{
			char c = this.m_hInputText[i];
			if (c == '.')
			{
				return true;
			}
			if (this.IsOperator(c))
			{
				return false;
			}
		}
		return false;
	}

	// Token: 0x060015AC RID: 5548 RVA: 0x000B9E6C File Offset: 0x000B806C
	private bool IsOperator(char cCharacter)
	{
		return cCharacter == '+' || cCharacter == '-' || cCharacter == '*' || cCharacter == '/';
	}

	// Token: 0x060015AD RID: 5549 RVA: 0x000B9E84 File Offset: 0x000B8084
	private bool DoEqual()
	{
		if (this.m_nLastCalcResult == MiniGameCalculator.InputCalcResult.Valid)
		{
			this.m_nLastCalcResult = MiniGameCalculator.InputCalcResult.Empty;
			this.m_nNumInputText = this.m_sCalcString.Length;
			for (int i = 0; i < this.m_nNumInputText; i++)
			{
				char c = this.m_sCalcString[i];
				if (c == ',')
				{
					c = '.';
				}
				this.m_hInputText[i] = c;
			}
			this.m_sCalcString = string.Empty;
			return true;
		}
		if (this.m_nLastCalcResult == MiniGameCalculator.InputCalcResult.DivideByZero || this.m_nLastCalcResult == MiniGameCalculator.InputCalcResult.Overflow)
		{
			this.m_sCalcString = "ERR";
			this.m_bHasError = true;
		}
		return false;
	}

	// Token: 0x060015AE RID: 5550 RVA: 0x000B9F14 File Offset: 0x000B8114
	private void OnInput(MiniGameCalculator.CalculatorInput nInput)
	{
		this.m_fLastInputHighlightTime = this.config.inputHighlightTime;
		this.m_nLastInput = nInput;
		if (this.m_bHasError && nInput != MiniGameCalculator.CalculatorInput.Clear && nInput != MiniGameCalculator.CalculatorInput.Quit)
		{
			SGScriptAudio.PlayOnce(this.config.confirmFail, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
			return;
		}
		AudioPreset audioPreset = this.config.confirm;
		if (nInput >= MiniGameCalculator.CalculatorInput.Num0 && nInput <= MiniGameCalculator.CalculatorInput.Num9)
		{
			if (this.m_nLastValidInput == MiniGameCalculator.CalculatorInput.Equal)
			{
				this.m_nNumInputText = 0;
			}
			if (this.CurrentInputIsZero())
			{
				this.m_nNumInputText--;
			}
			if (this.CurrentInputCount() >= 13)
			{
				SGScriptAudio.PlayOnce(this.config.confirmFail, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				return;
			}
			char[] hInputText = this.m_hInputText;
			int num = this.m_nNumInputText;
			this.m_nNumInputText = num + 1;
			hInputText[num] = 48 + (ushort)nInput;
			this.UpdateCurrentNumber();
		}
		else
		{
			switch (nInput)
			{
			case MiniGameCalculator.CalculatorInput.Dot:
				if (this.m_nLastValidInput == MiniGameCalculator.CalculatorInput.Equal)
				{
					this.m_nNumInputText = 0;
				}
				if (this.CurrentInputCount() >= 13)
				{
					SGScriptAudio.PlayOnce(this.config.confirmFail, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				if (!this.CurrentInputHasDecimal())
				{
					int num;
					if (this.m_nNumInputText == 0 || this.IsOperator(this.m_hInputText[this.m_nNumInputText - 1]))
					{
						char[] hInputText2 = this.m_hInputText;
						num = this.m_nNumInputText;
						this.m_nNumInputText = num + 1;
						hInputText2[num] = 48;
					}
					char[] hInputText3 = this.m_hInputText;
					num = this.m_nNumInputText;
					this.m_nNumInputText = num + 1;
					hInputText3[num] = 46;
					this.UpdateCurrentNumber();
				}
				break;
			case MiniGameCalculator.CalculatorInput.Backspace:
				if (this.m_nLastValidInput == MiniGameCalculator.CalculatorInput.Equal)
				{
					this.m_nNumInputText = 0;
				}
				if (this.m_nNumInputText > 0)
				{
					this.m_nNumInputText--;
					this.UpdateCurrentNumber();
				}
				break;
			case MiniGameCalculator.CalculatorInput.Plus:
			case MiniGameCalculator.CalculatorInput.Minus:
			case MiniGameCalculator.CalculatorInput.Multiply:
			case MiniGameCalculator.CalculatorInput.Divide:
			{
				char c = this.OperatorCharFromInput(nInput);
				int num;
				if (this.m_nNumInputText == 0)
				{
					char[] hInputText4 = this.m_hInputText;
					num = this.m_nNumInputText;
					this.m_nNumInputText = num + 1;
					hInputText4[num] = 48;
				}
				if (this.IsOperator(this.m_hInputText[this.m_nNumInputText - 1]))
				{
					this.m_nNumInputText--;
				}
				if (this.m_bDumbCalculator && this.GetNumOperators() == 1 && this.m_nNumInputText > 0 && !this.IsOperator(this.m_hInputText[this.m_nNumInputText - 1]))
				{
					if (!this.DoEqual())
					{
						SGScriptAudio.PlayOnce(this.config.confirmFail, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
						return;
					}
					this.m_nLastValidInput = MiniGameCalculator.CalculatorInput.Equal;
				}
				if (!this.m_bDumbCalculator && this.CurrentInputCount() >= 13)
				{
					SGScriptAudio.PlayOnce(this.config.confirmFail, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
					return;
				}
				char[] hInputText5 = this.m_hInputText;
				num = this.m_nNumInputText;
				this.m_nNumInputText = num + 1;
				hInputText5[num] = c;
				break;
			}
			case MiniGameCalculator.CalculatorInput.Equal:
				break;
			case MiniGameCalculator.CalculatorInput.Clear:
				this.ClearCalculator();
				audioPreset = this.config.confirmClear;
				break;
			default:
				if (nInput == MiniGameCalculator.CalculatorInput.Quit)
				{
					this.m_bQuit = true;
					audioPreset = this.config.confirmOff;
				}
				break;
			}
			if (nInput == MiniGameCalculator.CalculatorInput.Equal && !this.DoEqual())
			{
				SGScriptAudio.PlayOnce(this.config.confirmFail, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
				return;
			}
		}
		SGScriptAudio.PlayOnce(audioPreset, SGGameAudio.CHANNEL.ID.InteractUI, null, 0f, 1f, null, 0f, 0f);
		this.m_nLastValidInput = nInput;
	}

	// Token: 0x060015AF RID: 5551 RVA: 0x000BA2F8 File Offset: 0x000B84F8
	private int GetNumOperators()
	{
		int num = 0;
		for (int i = 1; i < this.m_nNumInputText; i++)
		{
			if (this.IsOperator(this.m_hInputText[i]))
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060015B0 RID: 5552 RVA: 0x000BA32D File Offset: 0x000B852D
	private char OperatorCharFromInput(MiniGameCalculator.CalculatorInput nInput)
	{
		switch (nInput)
		{
		case MiniGameCalculator.CalculatorInput.Plus:
			return '+';
		case MiniGameCalculator.CalculatorInput.Minus:
			return '-';
		case MiniGameCalculator.CalculatorInput.Multiply:
			return '*';
		case MiniGameCalculator.CalculatorInput.Divide:
			return '/';
		default:
			return '\0';
		}
	}

	// Token: 0x060015B1 RID: 5553 RVA: 0x000BA357 File Offset: 0x000B8557
	private void ClearCalculator()
	{
		this.m_bHasError = false;
		this.m_nNumInputText = 0;
		this.m_nLastCalcResult = MiniGameCalculator.InputCalcResult.Empty;
	}

	// Token: 0x060015B2 RID: 5554 RVA: 0x000BA36E File Offset: 0x000B856E
	public override bool IsFinished()
	{
		return this.m_bQuit;
	}

	// Token: 0x060015B3 RID: 5555 RVA: 0x000BA376 File Offset: 0x000B8576
	public void OnDestroy()
	{
		if (this.m_hCommandBuffer != null)
		{
			this.m_hCommandBuffer.Dispose();
			this.m_hCommandBuffer = null;
		}
	}

	// Token: 0x040019D2 RID: 6610
	public Camera gameCamera;

	// Token: 0x040019D3 RID: 6611
	public MiniGameCalculatorConfig config;

	// Token: 0x040019D4 RID: 6612
	private CommandBuffer m_hCommandBuffer;

	// Token: 0x040019D5 RID: 6613
	private SGScriptAudio m_hBackgroundLoop = new SGScriptAudio();

	// Token: 0x040019D6 RID: 6614
	private const int SLOTS_X = 5;

	// Token: 0x040019D7 RID: 6615
	private const int SLOTS_Y = 4;

	// Token: 0x040019D8 RID: 6616
	private static readonly MiniGameCalculator.CalculatorInput[] l_hCalculatorInput = new MiniGameCalculator.CalculatorInput[]
	{
		MiniGameCalculator.CalculatorInput.Num7,
		MiniGameCalculator.CalculatorInput.Num8,
		MiniGameCalculator.CalculatorInput.Num9,
		MiniGameCalculator.CalculatorInput.Clear,
		MiniGameCalculator.CalculatorInput.Quit,
		MiniGameCalculator.CalculatorInput.Num4,
		MiniGameCalculator.CalculatorInput.Num5,
		MiniGameCalculator.CalculatorInput.Num6,
		MiniGameCalculator.CalculatorInput.Divide,
		MiniGameCalculator.CalculatorInput.Minus,
		MiniGameCalculator.CalculatorInput.Num1,
		MiniGameCalculator.CalculatorInput.Num2,
		MiniGameCalculator.CalculatorInput.Num3,
		MiniGameCalculator.CalculatorInput.Multiply,
		MiniGameCalculator.CalculatorInput.Plus,
		MiniGameCalculator.CalculatorInput.Num0,
		MiniGameCalculator.CalculatorInput.None,
		MiniGameCalculator.CalculatorInput.Dot,
		MiniGameCalculator.CalculatorInput.Equal,
		MiniGameCalculator.CalculatorInput.None
	};

	// Token: 0x040019D9 RID: 6617
	private char[] m_hInputText = new char[128];

	// Token: 0x040019DA RID: 6618
	private int m_nNumInputText;

	// Token: 0x040019DB RID: 6619
	private float m_fLastInputHighlightTime = -1f;

	// Token: 0x040019DC RID: 6620
	private MiniGameCalculator.CalculatorInput m_nLastInput = MiniGameCalculator.CalculatorInput.None;

	// Token: 0x040019DD RID: 6621
	private MiniGameCalculator.CalculatorInput m_nLastValidInput = MiniGameCalculator.CalculatorInput.None;

	// Token: 0x040019DE RID: 6622
	private MiniGameCalculator.InputCalcResult m_nLastCalcResult;

	// Token: 0x040019DF RID: 6623
	private bool m_bHasError;

	// Token: 0x040019E0 RID: 6624
	private SGMenuNavigator m_hNavigator = new SGMenuNavigator(SGMenuNavigator.SelectionWrapMode.Clamp);

	// Token: 0x040019E1 RID: 6625
	private Matrix4x4 m_mParentTransform = Matrix4x4.identity;

	// Token: 0x040019E2 RID: 6626
	private bool m_bQuit;

	// Token: 0x040019E3 RID: 6627
	private List<MiniGameCalculator.CalcEntry> m_hCalcEntry = new List<MiniGameCalculator.CalcEntry>(64);

	// Token: 0x040019E4 RID: 6628
	private string m_sCalcString = "";

	// Token: 0x040019E5 RID: 6629
	private static SGSprite l_hTempSprite = new SGSprite();

	// Token: 0x040019E6 RID: 6630
	private static char[] l_cZeroCharArray = new char[] { '0' };

	// Token: 0x040019E7 RID: 6631
	private static string l_sZeroString = "0";

	// Token: 0x040019E8 RID: 6632
	private bool m_bDumbCalculator = true;

	// Token: 0x040019E9 RID: 6633
	private const int MAX_CHAR = 13;

	// Token: 0x02000469 RID: 1129
	private enum CalculatorInput
	{
		// Token: 0x04002C01 RID: 11265
		Num0,
		// Token: 0x04002C02 RID: 11266
		Num1,
		// Token: 0x04002C03 RID: 11267
		Num2,
		// Token: 0x04002C04 RID: 11268
		Num3,
		// Token: 0x04002C05 RID: 11269
		Num4,
		// Token: 0x04002C06 RID: 11270
		Num5,
		// Token: 0x04002C07 RID: 11271
		Num6,
		// Token: 0x04002C08 RID: 11272
		Num7,
		// Token: 0x04002C09 RID: 11273
		Num8,
		// Token: 0x04002C0A RID: 11274
		Num9,
		// Token: 0x04002C0B RID: 11275
		Dot,
		// Token: 0x04002C0C RID: 11276
		Backspace,
		// Token: 0x04002C0D RID: 11277
		Plus,
		// Token: 0x04002C0E RID: 11278
		Minus,
		// Token: 0x04002C0F RID: 11279
		Multiply,
		// Token: 0x04002C10 RID: 11280
		Divide,
		// Token: 0x04002C11 RID: 11281
		Equal,
		// Token: 0x04002C12 RID: 11282
		Clear,
		// Token: 0x04002C13 RID: 11283
		Quit = 999,
		// Token: 0x04002C14 RID: 11284
		None
	}

	// Token: 0x0200046A RID: 1130
	private struct CalcEntry
	{
		// Token: 0x06002031 RID: 8241 RVA: 0x000F82FF File Offset: 0x000F64FF
		public CalcEntry(double dNumber)
		{
			this.m_dNumber = dNumber;
			this.m_nOperator = '\0';
		}

		// Token: 0x06002032 RID: 8242 RVA: 0x000F830F File Offset: 0x000F650F
		public CalcEntry(char cOperator)
		{
			this.m_dNumber = 0.0;
			this.m_nOperator = cOperator;
		}

		// Token: 0x04002C15 RID: 11285
		public readonly double m_dNumber;

		// Token: 0x04002C16 RID: 11286
		public readonly char m_nOperator;
	}

	// Token: 0x0200046B RID: 1131
	private enum InputCalcResult
	{
		// Token: 0x04002C18 RID: 11288
		Empty,
		// Token: 0x04002C19 RID: 11289
		Invalid,
		// Token: 0x04002C1A RID: 11290
		Valid,
		// Token: 0x04002C1B RID: 11291
		DivideByZero,
		// Token: 0x04002C1C RID: 11292
		Overflow
	}
}
