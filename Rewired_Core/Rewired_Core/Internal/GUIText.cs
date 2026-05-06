using System;
using System.ComponentModel;
using Rewired.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Rewired.Internal
{
	// Token: 0x02000433 RID: 1075
	[Browsable(false)]
	[EditorBrowsable(1)]
	[AddComponentMenu("")]
	public class GUIText : MonoBehaviour
	{
		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06002A8D RID: 10893 RVA: 0x0002EEAD File Offset: 0x0002D0AD
		// (set) Token: 0x06002A8E RID: 10894 RVA: 0x0002EEB5 File Offset: 0x0002D0B5
		public string text
		{
			get
			{
				return this.iWpmopIMvAAdMuTvsEQoXLZNvTBK;
			}
			set
			{
				this.iWpmopIMvAAdMuTvsEQoXLZNvTBK = value;
			}
		}

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06002A8F RID: 10895 RVA: 0x0002EEBE File Offset: 0x0002D0BE
		// (set) Token: 0x06002A90 RID: 10896 RVA: 0x0002EEC6 File Offset: 0x0002D0C6
		public TextAnchor anchor
		{
			get
			{
				return this.njURsHBhlujRjhOBUFzcuzAKOnxY;
			}
			set
			{
				this.njURsHBhlujRjhOBUFzcuzAKOnxY = value;
				this.QhTPtxVCtCMraDCpWtmWZkzBaGHFA = true;
				if (this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA == null)
				{
					return;
				}
				this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.alignment = value;
			}
		}

		// Token: 0x170009A1 RID: 2465
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x0002EEEB File Offset: 0x0002D0EB
		// (set) Token: 0x06002A92 RID: 10898 RVA: 0x0002EEF3 File Offset: 0x0002D0F3
		public TextAlignment alignment
		{
			get
			{
				return this.amLidBUvRlSSWXKNwzHnkaqVduay;
			}
			set
			{
				this.amLidBUvRlSSWXKNwzHnkaqVduay = value;
				this.pUhEqmbsckQgPGraKIzWdLMwQayrB = true;
			}
		}

		// Token: 0x170009A2 RID: 2466
		// (get) Token: 0x06002A93 RID: 10899 RVA: 0x0002EF03 File Offset: 0x0002D103
		// (set) Token: 0x06002A94 RID: 10900 RVA: 0x0002EF0B File Offset: 0x0002D10B
		public float lineSpacing
		{
			get
			{
				return this.ayzMUCQsVXrbpDrUFhOQfsIjGBLg;
			}
			set
			{
				this.ayzMUCQsVXrbpDrUFhOQfsIjGBLg = value;
				this.vjGHqlUXAQCAaGSupoUDkBfIhHiR = true;
				GUIStyle xexzYsvCdzPJXwozBbJrbIZfoQLHA = this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA;
			}
		}

		// Token: 0x170009A3 RID: 2467
		// (get) Token: 0x06002A95 RID: 10901 RVA: 0x0002EF22 File Offset: 0x0002D122
		// (set) Token: 0x06002A96 RID: 10902 RVA: 0x0002EF2A File Offset: 0x0002D12A
		public Font font
		{
			get
			{
				return this.siZslVNOCPzcHImRThSKXbQOYLmo;
			}
			set
			{
				this.DWcEEhgUovdjUhLofNEUjYcVNjAiB = true;
				this.siZslVNOCPzcHImRThSKXbQOYLmo = value;
				if (this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA == null)
				{
					return;
				}
				this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.font = value;
			}
		}

		// Token: 0x170009A4 RID: 2468
		// (get) Token: 0x06002A97 RID: 10903 RVA: 0x0002EF4F File Offset: 0x0002D14F
		// (set) Token: 0x06002A98 RID: 10904 RVA: 0x0002EF57 File Offset: 0x0002D157
		public int fontSize
		{
			get
			{
				return this.QOCppCqLRYmYItEDgfcDpnWIcwLaA;
			}
			set
			{
				this.QOCppCqLRYmYItEDgfcDpnWIcwLaA = value;
				this.BqmJRRbLTOPEOTRRRrAwDWDDfdFF = true;
				if (this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA == null)
				{
					return;
				}
				this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.fontSize = value;
			}
		}

		// Token: 0x170009A5 RID: 2469
		// (get) Token: 0x06002A99 RID: 10905 RVA: 0x0002EF7C File Offset: 0x0002D17C
		// (set) Token: 0x06002A9A RID: 10906 RVA: 0x0002EF84 File Offset: 0x0002D184
		public FontStyle fontStyle
		{
			get
			{
				return this.KHgfNqBvbFmetjhTmTNBlifFWRuI;
			}
			set
			{
				this.KHgfNqBvbFmetjhTmTNBlifFWRuI = value;
				this.NuArGStewsBbmeVMUazkkKbNPNpF = true;
				if (this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA == null)
				{
					return;
				}
				this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.fontStyle = value;
			}
		}

		// Token: 0x170009A6 RID: 2470
		// (get) Token: 0x06002A9B RID: 10907 RVA: 0x0002EFA9 File Offset: 0x0002D1A9
		// (set) Token: 0x06002A9C RID: 10908 RVA: 0x0002EFB1 File Offset: 0x0002D1B1
		public Color color
		{
			get
			{
				return this.QZGuZDVtGqBmAzrNsFwGNMnhBNpZ;
			}
			set
			{
				this.QZGuZDVtGqBmAzrNsFwGNMnhBNpZ = value;
				this.PMkIqFTzuZstWjLciGSmtnRnZvRo = true;
				if (this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA == null)
				{
					return;
				}
				this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.normal.textColor = value;
			}
		}

		// Token: 0x170009A7 RID: 2471
		// (get) Token: 0x06002A9D RID: 10909 RVA: 0x0002EFDB File Offset: 0x0002D1DB
		// (set) Token: 0x06002A9E RID: 10910 RVA: 0x0002EFE3 File Offset: 0x0002D1E3
		public Vector2 pixelOffset
		{
			get
			{
				return this._pixelOffset;
			}
			set
			{
				this._pixelOffset = value;
			}
		}

		// Token: 0x170009A8 RID: 2472
		// (get) Token: 0x06002A9F RID: 10911 RVA: 0x0002EFEC File Offset: 0x0002D1EC
		// (set) Token: 0x06002AA0 RID: 10912 RVA: 0x0002EFF4 File Offset: 0x0002D1F4
		public bool useUnityUI
		{
			get
			{
				return this._useUnityUI;
			}
			set
			{
				if (this._useUnityUI == value)
				{
					return;
				}
				this._useUnityUI = value;
				this.jDzTFmylYvLVQJJkxpWonBwFstYO = value;
				if (value)
				{
					this.IODpiYQFNNXJMrHhMWwnUemehjqj();
					return;
				}
				this.TXziKgKqgDTSQIdsFZoUQdwcUuZD();
			}
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x0002F01E File Offset: 0x0002D21E
		[CustomObfuscation(rename = false)]
		private void Awake()
		{
			this.EYZEFdKAVaOERyegHkNiEjWfShzvA = true;
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x0002F027 File Offset: 0x0002D227
		[CustomObfuscation(rename = false)]
		private void Start()
		{
			this.jDzTFmylYvLVQJJkxpWonBwFstYO = this._useUnityUI;
			if (this._useUnityUI)
			{
				this.IODpiYQFNNXJMrHhMWwnUemehjqj();
			}
		}

		// Token: 0x06002AA3 RID: 10915 RVA: 0x000A80B8 File Offset: 0x000A62B8
		[CustomObfuscation(rename = false)]
		private void OnGUI()
		{
			if (this._useUnityUI)
			{
				return;
			}
			if (this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA == null)
			{
				this.tVkGvDXrVCYFLRilibJXLGYXecyAA();
			}
			if (!string.IsNullOrEmpty(this.iWpmopIMvAAdMuTvsEQoXLZNvTBK))
			{
				Vector2 vector = base.transform.localPosition;
				GUI.Label(new Rect(vector.x * (float)Screen.width + this._pixelOffset.x, vector.y * (float)Screen.height + this._pixelOffset.y, MathTools.Clamp((float)Screen.width - vector.x * (float)Screen.width, 0f, float.MaxValue), MathTools.Clamp((float)Screen.height - vector.y * (float)Screen.height, 0f, float.MaxValue)), this.iWpmopIMvAAdMuTvsEQoXLZNvTBK, this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA);
			}
		}

		// Token: 0x06002AA4 RID: 10916 RVA: 0x000A818C File Offset: 0x000A638C
		[CustomObfuscation(rename = false)]
		private void Update()
		{
			if (!this._useUnityUI)
			{
				return;
			}
			if (this.zNopZOhGRFSdSYEhVhIXRTWijzdk == null)
			{
				Logger.LogError("Text component has been deleted.");
				return;
			}
			RectTransform component = this.zNopZOhGRFSdSYEhVhIXRTWijzdk.GetComponent<RectTransform>();
			if (component.anchoredPosition != this._pixelOffset)
			{
				component.anchoredPosition = this._pixelOffset;
			}
			this.zNopZOhGRFSdSYEhVhIXRTWijzdk.text = this.iWpmopIMvAAdMuTvsEQoXLZNvTBK;
		}

		// Token: 0x06002AA5 RID: 10917 RVA: 0x0002F043 File Offset: 0x0002D243
		[CustomObfuscation(rename = false)]
		private void OnValidate()
		{
			if (!this.EYZEFdKAVaOERyegHkNiEjWfShzvA)
			{
				return;
			}
			if (this._useUnityUI != this.jDzTFmylYvLVQJJkxpWonBwFstYO)
			{
				this.jDzTFmylYvLVQJJkxpWonBwFstYO = this._useUnityUI;
				if (this._useUnityUI)
				{
					this.IODpiYQFNNXJMrHhMWwnUemehjqj();
					return;
				}
				this.TXziKgKqgDTSQIdsFZoUQdwcUuZD();
			}
		}

		// Token: 0x06002AA6 RID: 10918 RVA: 0x000A81F8 File Offset: 0x000A63F8
		private void IODpiYQFNNXJMrHhMWwnUemehjqj()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			if (UnityTools.GetComponentInSelfOrParents<Canvas>(base.transform) == null)
			{
				GameObject gameObject;
				if (base.transform.root == base.transform)
				{
					gameObject = new GameObject("Canvas");
					base.transform.SetParent(gameObject.transform, true);
				}
				else
				{
					gameObject = base.transform.root.gameObject;
				}
				gameObject.AddComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
				if (!(gameObject.GetComponent<CanvasScaler>() != null))
				{
					gameObject.AddComponent<CanvasScaler>();
				}
				else
				{
					gameObject.GetComponent<CanvasScaler>();
				}
			}
			this.zNopZOhGRFSdSYEhVhIXRTWijzdk = base.GetComponent<Text>();
			if (this.zNopZOhGRFSdSYEhVhIXRTWijzdk == null)
			{
				RectTransform rectTransform = base.gameObject.AddComponent<RectTransform>();
				rectTransform.anchorMax = new Vector2(1f, 1f);
				rectTransform.anchorMin = new Vector2(0f, 0f);
				rectTransform.localPosition = Vector2.zero;
				rectTransform.anchoredPosition = Vector2.zero;
				rectTransform.sizeDelta = Vector3.zero;
				this.zNopZOhGRFSdSYEhVhIXRTWijzdk = base.gameObject.AddComponent<Text>();
				this.zNopZOhGRFSdSYEhVhIXRTWijzdk.color = Color.white;
				if (this._useUnityUI)
				{
					try
					{
						this.zNopZOhGRFSdSYEhVhIXRTWijzdk.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
					}
					catch
					{
						try
						{
							this.zNopZOhGRFSdSYEhVhIXRTWijzdk.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
						}
						catch
						{
							Logger.LogError("No default font found for GUIText.");
						}
					}
				}
				this.zNopZOhGRFSdSYEhVhIXRTWijzdk.fontSize = 13;
				if (this.QhTPtxVCtCMraDCpWtmWZkzBaGHFA)
				{
					this.zNopZOhGRFSdSYEhVhIXRTWijzdk.alignment = this.njURsHBhlujRjhOBUFzcuzAKOnxY;
				}
				else
				{
					this.njURsHBhlujRjhOBUFzcuzAKOnxY = this.zNopZOhGRFSdSYEhVhIXRTWijzdk.alignment;
				}
				if (this.DWcEEhgUovdjUhLofNEUjYcVNjAiB)
				{
					this.zNopZOhGRFSdSYEhVhIXRTWijzdk.font = this.siZslVNOCPzcHImRThSKXbQOYLmo;
				}
				else
				{
					this.siZslVNOCPzcHImRThSKXbQOYLmo = this.zNopZOhGRFSdSYEhVhIXRTWijzdk.font;
				}
				if (this.BqmJRRbLTOPEOTRRRrAwDWDDfdFF)
				{
					this.zNopZOhGRFSdSYEhVhIXRTWijzdk.fontSize = this.QOCppCqLRYmYItEDgfcDpnWIcwLaA;
				}
				else
				{
					this.QOCppCqLRYmYItEDgfcDpnWIcwLaA = this.zNopZOhGRFSdSYEhVhIXRTWijzdk.fontSize;
				}
				if (this.NuArGStewsBbmeVMUazkkKbNPNpF)
				{
					this.zNopZOhGRFSdSYEhVhIXRTWijzdk.fontStyle = this.KHgfNqBvbFmetjhTmTNBlifFWRuI;
				}
				else
				{
					this.KHgfNqBvbFmetjhTmTNBlifFWRuI = this.zNopZOhGRFSdSYEhVhIXRTWijzdk.fontStyle;
				}
				if (this.PMkIqFTzuZstWjLciGSmtnRnZvRo)
				{
					this.zNopZOhGRFSdSYEhVhIXRTWijzdk.color = this.QZGuZDVtGqBmAzrNsFwGNMnhBNpZ;
					return;
				}
				this.QZGuZDVtGqBmAzrNsFwGNMnhBNpZ = this.zNopZOhGRFSdSYEhVhIXRTWijzdk.color;
			}
		}

		// Token: 0x06002AA7 RID: 10919 RVA: 0x0002F07D File Offset: 0x0002D27D
		private void TXziKgKqgDTSQIdsFZoUQdwcUuZD()
		{
			if (!Application.isPlaying)
			{
				return;
			}
			if (this.zNopZOhGRFSdSYEhVhIXRTWijzdk != null)
			{
				this.zNopZOhGRFSdSYEhVhIXRTWijzdk.text = string.Empty;
			}
			this.zNopZOhGRFSdSYEhVhIXRTWijzdk = null;
		}

		// Token: 0x06002AA8 RID: 10920 RVA: 0x000A847C File Offset: 0x000A667C
		private void tVkGvDXrVCYFLRilibJXLGYXecyAA()
		{
			this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA = new GUIStyle(GUI.skin.label);
			if (this.QhTPtxVCtCMraDCpWtmWZkzBaGHFA)
			{
				this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.alignment = this.njURsHBhlujRjhOBUFzcuzAKOnxY;
			}
			else
			{
				this.njURsHBhlujRjhOBUFzcuzAKOnxY = this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.alignment;
			}
			if (this.DWcEEhgUovdjUhLofNEUjYcVNjAiB)
			{
				this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.font = this.siZslVNOCPzcHImRThSKXbQOYLmo;
			}
			else
			{
				this.siZslVNOCPzcHImRThSKXbQOYLmo = this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.font;
			}
			if (this.BqmJRRbLTOPEOTRRRrAwDWDDfdFF)
			{
				this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.fontSize = this.QOCppCqLRYmYItEDgfcDpnWIcwLaA;
			}
			else
			{
				this.QOCppCqLRYmYItEDgfcDpnWIcwLaA = this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.fontSize;
			}
			if (this.NuArGStewsBbmeVMUazkkKbNPNpF)
			{
				this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.fontStyle = this.KHgfNqBvbFmetjhTmTNBlifFWRuI;
			}
			else
			{
				this.KHgfNqBvbFmetjhTmTNBlifFWRuI = this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.fontStyle;
			}
			if (this.PMkIqFTzuZstWjLciGSmtnRnZvRo)
			{
				this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.normal.textColor = this.QZGuZDVtGqBmAzrNsFwGNMnhBNpZ;
				return;
			}
			this.QZGuZDVtGqBmAzrNsFwGNMnhBNpZ = this.XEXzYsvCdzPJXwozBbJrbIZfoQLHA.normal.textColor;
		}

		// Token: 0x06002AA9 RID: 10921 RVA: 0x000A8584 File Offset: 0x000A6784
		[CustomObfuscation(rename = false)]
		internal static GUIText GetOrAddComponent(GameObject gameObject)
		{
			if (gameObject == null)
			{
				return null;
			}
			GUIText guitext = gameObject.GetComponent<GUIText>();
			if (guitext == null)
			{
				guitext = gameObject.AddComponent<GUIText>();
			}
			return guitext;
		}

		// Token: 0x06002AAA RID: 10922 RVA: 0x0002F0AC File Offset: 0x0002D2AC
		[CustomObfuscation(rename = false)]
		internal static GUIText CreateLogger(GameObject gameObject)
		{
			if (gameObject == null)
			{
				return null;
			}
			GUIText orAddComponent = GUIText.GetOrAddComponent(gameObject);
			orAddComponent.anchor = TextAnchor.LowerLeft;
			return orAddComponent;
		}

		// Token: 0x04001A38 RID: 6712
		private string iWpmopIMvAAdMuTvsEQoXLZNvTBK;

		// Token: 0x04001A39 RID: 6713
		private GUIStyle XEXzYsvCdzPJXwozBbJrbIZfoQLHA;

		// Token: 0x04001A3A RID: 6714
		private TextAnchor njURsHBhlujRjhOBUFzcuzAKOnxY;

		// Token: 0x04001A3B RID: 6715
		private TextAlignment amLidBUvRlSSWXKNwzHnkaqVduay;

		// Token: 0x04001A3C RID: 6716
		private float ayzMUCQsVXrbpDrUFhOQfsIjGBLg;

		// Token: 0x04001A3D RID: 6717
		private Font siZslVNOCPzcHImRThSKXbQOYLmo;

		// Token: 0x04001A3E RID: 6718
		private int QOCppCqLRYmYItEDgfcDpnWIcwLaA = -1;

		// Token: 0x04001A3F RID: 6719
		private FontStyle KHgfNqBvbFmetjhTmTNBlifFWRuI;

		// Token: 0x04001A40 RID: 6720
		private Color QZGuZDVtGqBmAzrNsFwGNMnhBNpZ = Color.white;

		// Token: 0x04001A41 RID: 6721
		[SerializeField]
		[CustomObfuscation(rename = false)]
		private Vector2 _pixelOffset;

		// Token: 0x04001A42 RID: 6722
		[CustomObfuscation(rename = false)]
		[SerializeField]
		private bool _useUnityUI;

		// Token: 0x04001A43 RID: 6723
		private bool QhTPtxVCtCMraDCpWtmWZkzBaGHFA;

		// Token: 0x04001A44 RID: 6724
		private bool pUhEqmbsckQgPGraKIzWdLMwQayrB;

		// Token: 0x04001A45 RID: 6725
		private bool vjGHqlUXAQCAaGSupoUDkBfIhHiR;

		// Token: 0x04001A46 RID: 6726
		private bool DWcEEhgUovdjUhLofNEUjYcVNjAiB;

		// Token: 0x04001A47 RID: 6727
		private bool BqmJRRbLTOPEOTRRRrAwDWDDfdFF;

		// Token: 0x04001A48 RID: 6728
		private bool NuArGStewsBbmeVMUazkkKbNPNpF;

		// Token: 0x04001A49 RID: 6729
		private bool PMkIqFTzuZstWjLciGSmtnRnZvRo;

		// Token: 0x04001A4A RID: 6730
		private Text zNopZOhGRFSdSYEhVhIXRTWijzdk;

		// Token: 0x04001A4B RID: 6731
		private bool jDzTFmylYvLVQJJkxpWonBwFstYO;

		// Token: 0x04001A4C RID: 6732
		private bool EYZEFdKAVaOERyegHkNiEjWfShzvA;
	}
}
