using System;
using UnityEngine;

// Token: 0x0200006D RID: 109
[ExecuteInEditMode]
public class SGText : MonoBehaviour
{
	// Token: 0x060004AB RID: 1195 RVA: 0x0001E5AB File Offset: 0x0001C7AB
	private void Awake()
	{
		this.m_hTextHandler = SGFW.TextHandler;
		this.m_hSGTextInternal.Refresh(this.text, this.textPreset, base.transform, this.textRectWidth);
	}

	// Token: 0x060004AC RID: 1196 RVA: 0x0001E5DB File Offset: 0x0001C7DB
	private void OnDestroy()
	{
		this.m_hSGTextInternal.ReleaseStringInstance();
	}

	// Token: 0x060004AD RID: 1197 RVA: 0x0001E5E8 File Offset: 0x0001C7E8
	public void SetAlphaScaler(float fAlphaScaler)
	{
		this.m_hSGTextInternal.SetAlphaScaler(fAlphaScaler);
	}

	// Token: 0x060004AE RID: 1198 RVA: 0x0001E5F6 File Offset: 0x0001C7F6
	public void SetColor(Color cColor)
	{
		this.m_hSGTextInternal.SetColor(cColor);
	}

	// Token: 0x060004AF RID: 1199 RVA: 0x0001E604 File Offset: 0x0001C804
	public void SetEmissiveColors(Color cEmissiveColor, Color cEmissiveColor2)
	{
		this.m_hSGTextInternal.SetEmissiveColors(cEmissiveColor, cEmissiveColor2);
	}

	// Token: 0x060004B0 RID: 1200 RVA: 0x0001E614 File Offset: 0x0001C814
	public void Draw(Camera hCamera)
	{
		this.m_hSGTextInternal.Refresh(this.text, this.textPreset, base.transform, this.textRectWidth);
		this.m_hSGTextInternal.UpdateColors(this.textPreset);
		this.m_hSGTextInternal.Draw(hCamera, base.transform, base.gameObject.layer);
	}

	// Token: 0x060004B1 RID: 1201 RVA: 0x0001E672 File Offset: 0x0001C872
	private void OnEnable()
	{
		if (this.m_hTextHandler == null)
		{
			this.m_hTextHandler = SGFW.TextHandler;
		}
		this.m_hTextHandler.AddActiveText(this);
	}

	// Token: 0x060004B2 RID: 1202 RVA: 0x0001E699 File Offset: 0x0001C899
	private void OnDisable()
	{
		this.m_hTextHandler.RemoveActiveText(this);
	}

	// Token: 0x04000675 RID: 1653
	[InlineEditableScriptableObject]
	public TextPreset textPreset;

	// Token: 0x04000676 RID: 1654
	[TextArea]
	public string text;

	// Token: 0x04000677 RID: 1655
	public float textRectWidth = -1f;

	// Token: 0x04000678 RID: 1656
	private SGTextHandler m_hTextHandler;

	// Token: 0x04000679 RID: 1657
	private SGText_Internal m_hSGTextInternal = new SGText_Internal();
}
