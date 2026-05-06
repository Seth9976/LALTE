using System;
using System.Collections;
using System.Collections.Generic;
using Rewired.Utils;
using Rewired.Utils.Interfaces;
using UnityEngine;

namespace Rewired.ComponentControls
{
	// Token: 0x020003E4 RID: 996
	[DisallowMultipleComponent]
	[Serializable]
	public abstract class ComponentController : MonoBehaviour, IRegistrar<IComponentControl>, IComponentController
	{
		// Token: 0x170008C9 RID: 2249
		// (get) Token: 0x0600272E RID: 10030 RVA: 0x0002B87A File Offset: 0x00029A7A
		internal bool gndUKWRWorcSDOnRbQywHuwZeDut
		{
			get
			{
				return this.zMDlmoGYFknBVRzXOncrlyHKBXzV;
			}
		}

		// Token: 0x0600272F RID: 10031 RVA: 0x0002B882 File Offset: 0x00029A82
		[CustomObfuscation(rename = false)]
		internal ComponentController()
		{
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x0002B897 File Offset: 0x00029A97
		[CustomObfuscation(rename = false)]
		internal virtual void Awake()
		{
			this.CTxlvuBJHLxgeqFoieegoWekMUbq = true;
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x000A1E50 File Offset: 0x000A0050
		[CustomObfuscation(rename = false)]
		internal virtual void Update()
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			for (int i = this._controls.Count - 1; i >= 0; i--)
			{
				IComponentControl componentControl = this._controls[i];
				if (componentControl.IsNullOrDestroyed())
				{
					this._controls.RemoveAt(i);
				}
				else
				{
					componentControl.Update();
				}
			}
		}

		// Token: 0x06002732 RID: 10034 RVA: 0x0002B8A0 File Offset: 0x00029AA0
		[CustomObfuscation(rename = false)]
		internal virtual void OnEnable()
		{
			if (!this.CTxlvuBJHLxgeqFoieegoWekMUbq)
			{
				base.StartCoroutine(this.swOvMjChxeVbOUeMcPKiupSimhyc());
				this.CTxlvuBJHLxgeqFoieegoWekMUbq = true;
				return;
			}
			this.vuAZzJBCgKcPdEtucwJhbvMqMsJaA();
		}

		// Token: 0x06002733 RID: 10035 RVA: 0x0002B8C5 File Offset: 0x00029AC5
		[CustomObfuscation(rename = false)]
		internal virtual void OnDisable()
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			this.UoLSJoiBIheYPTxGTPWfzYvWsanT();
		}

		// Token: 0x06002734 RID: 10036 RVA: 0x0002B8D6 File Offset: 0x00029AD6
		[CustomObfuscation(rename = false)]
		internal virtual void OnValidate()
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			this.YngCBAaNfZjTnyNlzZFwpadhnERSA();
		}

		// Token: 0x06002735 RID: 10037 RVA: 0x0002B8E7 File Offset: 0x00029AE7
		[CustomObfuscation(rename = false)]
		internal virtual void OnDestroy()
		{
			this._controls.Clear();
		}

		// Token: 0x06002736 RID: 10038 RVA: 0x0001301E File Offset: 0x0001121E
		internal virtual bool qDaaaoaIPjqPYtzbSvUjpVUseEGuA()
		{
			return true;
		}

		// Token: 0x06002737 RID: 10039 RVA: 0x0002B8F4 File Offset: 0x00029AF4
		internal virtual void pTenyXLBTjpRqwpCEsqjEcNOYEcP()
		{
			this.UoLSJoiBIheYPTxGTPWfzYvWsanT();
		}

		// Token: 0x06002738 RID: 10040 RVA: 0x00011D31 File Offset: 0x0000FF31
		internal virtual void UoLSJoiBIheYPTxGTPWfzYvWsanT()
		{
		}

		// Token: 0x06002739 RID: 10041 RVA: 0x0002B8FC File Offset: 0x00029AFC
		void IRegistrar<IComponentControl>.Register(IComponentControl control)
		{
			if (control.IsNullOrDestroyed())
			{
				return;
			}
			ListTools.AddIfUnique<IComponentControl>(this._controls, control);
		}

		// Token: 0x0600273A RID: 10042 RVA: 0x0002B914 File Offset: 0x00029B14
		void IRegistrar<IComponentControl>.Deregister(IComponentControl control)
		{
			if (control.IsNullOrDestroyed())
			{
				return;
			}
			this._controls.Remove(control);
		}

		// Token: 0x0600273B RID: 10043 RVA: 0x000A1EA8 File Offset: 0x000A00A8
		public virtual void ClearControlValues()
		{
			if (!this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return;
			}
			for (int i = this._controls.Count - 1; i >= 0; i--)
			{
				if (this._controls[i].IsNullOrDestroyed())
				{
					this._controls.RemoveAt(i);
				}
				else
				{
					this._controls[i].ClearValue();
				}
			}
		}

		// Token: 0x0600273C RID: 10044 RVA: 0x0002B92C File Offset: 0x00029B2C
		private void vuAZzJBCgKcPdEtucwJhbvMqMsJaA()
		{
			if (!this.qDaaaoaIPjqPYtzbSvUjpVUseEGuA())
			{
				return;
			}
			this.zMDlmoGYFknBVRzXOncrlyHKBXzV = true;
			this.pTenyXLBTjpRqwpCEsqjEcNOYEcP();
		}

		// Token: 0x0600273D RID: 10045 RVA: 0x0002B944 File Offset: 0x00029B44
		private void YngCBAaNfZjTnyNlzZFwpadhnERSA()
		{
			this.gndUKWRWorcSDOnRbQywHuwZeDut;
		}

		// Token: 0x0600273E RID: 10046 RVA: 0x0002B94D File Offset: 0x00029B4D
		private IEnumerator swOvMjChxeVbOUeMcPKiupSimhyc()
		{
			yield return null;
			this.vuAZzJBCgKcPdEtucwJhbvMqMsJaA();
			yield break;
		}

		// Token: 0x040018A2 RID: 6306
		[NonSerialized]
		private bool zMDlmoGYFknBVRzXOncrlyHKBXzV;

		// Token: 0x040018A3 RID: 6307
		[NonSerialized]
		private bool CTxlvuBJHLxgeqFoieegoWekMUbq;

		// Token: 0x040018A4 RID: 6308
		private List<IComponentControl> _controls = new List<IComponentControl>(10);
	}
}
