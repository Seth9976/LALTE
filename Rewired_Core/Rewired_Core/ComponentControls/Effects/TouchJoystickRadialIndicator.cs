using System;
using System.Collections.Generic;
using Rewired.Utils;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.ComponentControls.Effects
{
	// Token: 0x02000429 RID: 1065
	[RequireComponent(typeof(RectTransform))]
	[ExecuteInEditMode]
	[AddComponentMenu("Rewired/Touch Joystick Radial Indicator")]
	[DisallowMultipleComponent]
	public sealed class TouchJoystickRadialIndicator : MonoBehaviour, IRegistrar<TouchJoystickAngleIndicator>
	{
		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06002A36 RID: 10806 RVA: 0x0002E973 File Offset: 0x0002CB73
		// (set) Token: 0x06002A37 RID: 10807 RVA: 0x0002E97B File Offset: 0x0002CB7B
		public bool scale
		{
			get
			{
				return this._scale;
			}
			set
			{
				if (this._scale == value)
				{
					return;
				}
				this._scale = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06002A38 RID: 10808 RVA: 0x0002E994 File Offset: 0x0002CB94
		// (set) Token: 0x06002A39 RID: 10809 RVA: 0x0002E99C File Offset: 0x0002CB9C
		public bool preserveSpriteAspectRatio
		{
			get
			{
				return this._preserveSpriteAspectRatio;
			}
			set
			{
				if (this._preserveSpriteAspectRatio == value)
				{
					return;
				}
				this._preserveSpriteAspectRatio = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06002A3A RID: 10810 RVA: 0x0002E9B5 File Offset: 0x0002CBB5
		// (set) Token: 0x06002A3B RID: 10811 RVA: 0x0002E9BD File Offset: 0x0002CBBD
		public float scaleRatio
		{
			get
			{
				return this._scaleRatio;
			}
			set
			{
				value = MathTools.Clamp(value, 0.01f, 1f);
				if (this._scaleRatio == value)
				{
					return;
				}
				this._scaleRatio = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x06002A3C RID: 10812 RVA: 0x0002E9E8 File Offset: 0x0002CBE8
		// (set) Token: 0x06002A3D RID: 10813 RVA: 0x0002E9F0 File Offset: 0x0002CBF0
		public float aspectRatioX
		{
			get
			{
				return this._aspectRatioX;
			}
			set
			{
				value = MathTools.Clamp(value, 0.01f, 10f);
				if (this._aspectRatioX == value)
				{
					return;
				}
				this._aspectRatioX = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x06002A3E RID: 10814 RVA: 0x0002EA1B File Offset: 0x0002CC1B
		// (set) Token: 0x06002A3F RID: 10815 RVA: 0x0002EA23 File Offset: 0x0002CC23
		public float aspectRatioY
		{
			get
			{
				return this._aspectRatioY;
			}
			set
			{
				value = MathTools.Clamp(value, 0.01f, 10f);
				if (this._aspectRatioY == value)
				{
					return;
				}
				this._aspectRatioY = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x06002A40 RID: 10816 RVA: 0x0002EA4E File Offset: 0x0002CC4E
		// (set) Token: 0x06002A41 RID: 10817 RVA: 0x0002EA56 File Offset: 0x0002CC56
		public float offset
		{
			get
			{
				return this._offset;
			}
			set
			{
				if (this._offset == value)
				{
					return;
				}
				this._offset = value;
				this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x06002A42 RID: 10818 RVA: 0x000A7A34 File Offset: 0x000A5C34
		private RectTransform qupOcaEKCfrbpCMvCZOOiHnZFwKEA
		{
			get
			{
				RectTransform rectTransform;
				if ((rectTransform = this.LtocQSQZwZpCLTvDlPoCQhXSWloK) == null)
				{
					rectTransform = (this.LtocQSQZwZpCLTvDlPoCQhXSWloK = base.GetComponent<RectTransform>());
				}
				return rectTransform;
			}
		}

		// Token: 0x06002A43 RID: 10819 RVA: 0x0002EA6F File Offset: 0x0002CC6F
		void IRegistrar<TouchJoystickAngleIndicator>.Register(TouchJoystickAngleIndicator registrant)
		{
			if (registrant == null)
			{
				return;
			}
			if (ListTools.AddIfUnique<TouchJoystickAngleIndicator>(this.FNtfBDFVNHscmkUotSHxOmQbzhmOA, registrant))
			{
				if (!base.enabled)
				{
					return;
				}
				this.moTDhKJsKgZYrjCiXBeZAfIyHjSDA(registrant);
			}
		}

		// Token: 0x06002A44 RID: 10820 RVA: 0x0002EA99 File Offset: 0x0002CC99
		void IRegistrar<TouchJoystickAngleIndicator>.Deregister(TouchJoystickAngleIndicator registrant)
		{
			if (registrant == null)
			{
				return;
			}
			this.FNtfBDFVNHscmkUotSHxOmQbzhmOA.Remove(registrant);
		}

		// Token: 0x06002A45 RID: 10821 RVA: 0x0002EAB2 File Offset: 0x0002CCB2
		[CustomObfuscation(rename = false)]
		private void Update()
		{
			this.aWNBrwJPEEZJOOEzsJbYSXClDRzHA();
		}

		// Token: 0x06002A46 RID: 10822 RVA: 0x0002EABA File Offset: 0x0002CCBA
		[CustomObfuscation(rename = false)]
		private void OnValidate()
		{
			if (!base.enabled)
			{
				return;
			}
			this.TyVMHTeoaAhjJimhvOkSdJMVwxTLA();
			this.aWNBrwJPEEZJOOEzsJbYSXClDRzHA();
		}

		// Token: 0x06002A47 RID: 10823 RVA: 0x0002EAB2 File Offset: 0x0002CCB2
		[CustomObfuscation(rename = false)]
		private void OnEnable()
		{
			this.aWNBrwJPEEZJOOEzsJbYSXClDRzHA();
		}

		// Token: 0x06002A48 RID: 10824 RVA: 0x0002EAD1 File Offset: 0x0002CCD1
		[CustomObfuscation(rename = false)]
		private void OnDestroy()
		{
			this.FNtfBDFVNHscmkUotSHxOmQbzhmOA.Clear();
		}

		// Token: 0x06002A49 RID: 10825 RVA: 0x000A7A5C File Offset: 0x000A5C5C
		private void aWNBrwJPEEZJOOEzsJbYSXClDRzHA()
		{
			for (int i = this.FNtfBDFVNHscmkUotSHxOmQbzhmOA.Count - 1; i >= 0; i--)
			{
				TouchJoystickAngleIndicator touchJoystickAngleIndicator = this.FNtfBDFVNHscmkUotSHxOmQbzhmOA[i];
				if (touchJoystickAngleIndicator.NcfVmWRcmJBQbprqYAxMWLhhPnOs.IsNullOrDestroyed())
				{
					this.FNtfBDFVNHscmkUotSHxOmQbzhmOA.RemoveAt(i);
				}
				else
				{
					this.moTDhKJsKgZYrjCiXBeZAfIyHjSDA(touchJoystickAngleIndicator);
				}
			}
		}

		// Token: 0x06002A4A RID: 10826 RVA: 0x000A7AB0 File Offset: 0x000A5CB0
		private void moTDhKJsKgZYrjCiXBeZAfIyHjSDA(TouchJoystickAngleIndicator A_1)
		{
			if (!UnityTools.IsActiveAndEnabled(A_1.NcfVmWRcmJBQbprqYAxMWLhhPnOs))
			{
				return;
			}
			RectTransform rectTransform = A_1.qupOcaEKCfrbpCMvCZOOiHnZFwKEA;
			if (rectTransform == this.qupOcaEKCfrbpCMvCZOOiHnZFwKEA)
			{
				return;
			}
			if (rectTransform == null)
			{
				return;
			}
			Rect rect = this.qupOcaEKCfrbpCMvCZOOiHnZFwKEA.rect;
			if (this._scale)
			{
				float num = this._aspectRatioX / this._aspectRatioY;
				Vector2 vector;
				if (this._preserveSpriteAspectRatio && A_1.zUiHOJtjoFfXouXiSvYdHLGwDjER(out vector))
				{
					num = vector.x / vector.y;
				}
				Vector2 vector2 = new Vector2(rect.height * this._scaleRatio * num, rect.height * this._scaleRatio);
				rectTransform.sizeDelta = vector2;
			}
			float num2 = (rect.height / 2f / rectTransform.rect.height - 1f) * -1f;
			if (rectTransform.anchorMin != TouchJoystickRadialIndicator.XdjGhZDKtLBbSEjfeQxPTgcutaNJB)
			{
				rectTransform.anchorMin = TouchJoystickRadialIndicator.XdjGhZDKtLBbSEjfeQxPTgcutaNJB;
			}
			if (rectTransform.anchorMax != TouchJoystickRadialIndicator.XdjGhZDKtLBbSEjfeQxPTgcutaNJB)
			{
				rectTransform.anchorMax = TouchJoystickRadialIndicator.XdjGhZDKtLBbSEjfeQxPTgcutaNJB;
			}
			Vector2 pivot = rectTransform.pivot;
			pivot.x = 0.5f;
			pivot.y = num2 + this._offset * -1f;
			rectTransform.pivot = pivot;
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x0002EAB2 File Offset: 0x0002CCB2
		private void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
			this.aWNBrwJPEEZJOOEzsJbYSXClDRzHA();
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x000A7BF8 File Offset: 0x000A5DF8
		private void TyVMHTeoaAhjJimhvOkSdJMVwxTLA()
		{
			Transform transform = base.transform;
			this.FNtfBDFVNHscmkUotSHxOmQbzhmOA.Clear();
			int childCount = transform.childCount;
			for (int i = 0; i < childCount; i++)
			{
				TouchJoystickAngleIndicator component = transform.GetChild(i).GetComponent<TouchJoystickAngleIndicator>();
				if (component != null)
				{
					this.FNtfBDFVNHscmkUotSHxOmQbzhmOA.Add(component);
				}
			}
		}

		// Token: 0x04001A0D RID: 6669
		[Tooltip("If enabled, the indicators will be scaled based on the size of the RectTransform.")]
		public bool _scale = true;

		// Token: 0x04001A0E RID: 6670
		[Tooltip("If enabled, the aspect ratio will be determined from the Sprite's texture.")]
		public bool _preserveSpriteAspectRatio;

		// Token: 0x04001A0F RID: 6671
		[Tooltip("The scale ratio of the indicators to the current RectTransform's height. A ratio of 0.1 means the indicator will be 0.1 times the size of the RectTransform's height. This is useful if you need to be able to scale the transform and have the indicators also scale with it.")]
		[Range(0.01f, 1f)]
		public float _scaleRatio = 0.1f;

		// Token: 0x04001A10 RID: 6672
		[Range(0.01f, 10f)]
		[Tooltip("The horizontal component of the desired aspect ratio of the indicator.")]
		public float _aspectRatioX = 1f;

		// Token: 0x04001A11 RID: 6673
		[Range(0.01f, 10f)]
		[Tooltip("The vertical component of the desired aspect ratio of the indicator.")]
		public float _aspectRatioY = 1f;

		// Token: 0x04001A12 RID: 6674
		[Tooltip("Offsets the indicator position up by this proportion of its height. 1.0 = 1 unit high offset.")]
		public float _offset;

		// Token: 0x04001A13 RID: 6675
		private static readonly Vector2 XdjGhZDKtLBbSEjfeQxPTgcutaNJB = new Vector2(0.5f, 0.5f);

		// Token: 0x04001A14 RID: 6676
		private RectTransform LtocQSQZwZpCLTvDlPoCQhXSWloK;

		// Token: 0x04001A15 RID: 6677
		private List<TouchJoystickAngleIndicator> FNtfBDFVNHscmkUotSHxOmQbzhmOA = new List<TouchJoystickAngleIndicator>(8);
	}
}
