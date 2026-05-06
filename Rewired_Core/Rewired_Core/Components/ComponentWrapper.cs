using System;
using UnityEngine;

namespace Rewired.Components
{
	// Token: 0x020003D9 RID: 985
	[AddComponentMenu("")]
	[Serializable]
	public abstract class ComponentWrapper<T> : MonoBehaviour where T : class
	{
		// Token: 0x1700089C RID: 2204
		// (get) Token: 0x0600267A RID: 9850 RVA: 0x0002AE06 File Offset: 0x00029006
		protected T uzgwjpLnNgibHHMgpFXRrWZLSxeDA
		{
			get
			{
				return this.hMLncridNvodxaJbGlkcSYRGdtgb;
			}
		}

		// Token: 0x1700089D RID: 2205
		// (get) Token: 0x0600267B RID: 9851 RVA: 0x0002AE0E File Offset: 0x0002900E
		protected bool gndUKWRWorcSDOnRbQywHuwZeDut
		{
			get
			{
				return this.zMDlmoGYFknBVRzXOncrlyHKBXzV;
			}
		}

		// Token: 0x0600267C RID: 9852 RVA: 0x0002AE16 File Offset: 0x00029016
		[CustomObfuscation(rename = false)]
		private void Awake()
		{
			this.OnAwake();
			this.OnAwakeFinished();
		}

		// Token: 0x0600267D RID: 9853 RVA: 0x0002AE24 File Offset: 0x00029024
		[CustomObfuscation(rename = false)]
		private void Start()
		{
			this.OnStart();
		}

		// Token: 0x0600267E RID: 9854 RVA: 0x0002AE2C File Offset: 0x0002902C
		[CustomObfuscation(rename = false)]
		private void OnEnable()
		{
			this.OnEnabled();
		}

		// Token: 0x0600267F RID: 9855 RVA: 0x0002AE34 File Offset: 0x00029034
		[CustomObfuscation(rename = false)]
		private void OnDisable()
		{
			this.OnDisabled();
		}

		// Token: 0x06002680 RID: 9856 RVA: 0x0002AE3C File Offset: 0x0002903C
		[CustomObfuscation(rename = false)]
		private void OnDestroy()
		{
			this.OnDestroyed();
		}

		// Token: 0x06002681 RID: 9857 RVA: 0x0002AE44 File Offset: 0x00029044
		[CustomObfuscation(rename = false)]
		private void Reset()
		{
			this.OnReset();
		}

		// Token: 0x06002682 RID: 9858 RVA: 0x0002AE4C File Offset: 0x0002904C
		[CustomObfuscation(rename = false)]
		private void OnValidate()
		{
			this.OnValidated();
		}

		// Token: 0x06002683 RID: 9859 RVA: 0x0002AE54 File Offset: 0x00029054
		protected virtual void OnAwake()
		{
			ReInput.InitializedEvent += new Action(this.bVRcBTBhNDRhrnYdGZtQBlVyrjjh);
			this.Initialize();
		}

		// Token: 0x06002684 RID: 9860 RVA: 0x00011D31 File Offset: 0x0000FF31
		protected virtual void OnAwakeFinished()
		{
		}

		// Token: 0x06002685 RID: 9861 RVA: 0x00011D31 File Offset: 0x0000FF31
		protected virtual void OnStart()
		{
		}

		// Token: 0x06002686 RID: 9862 RVA: 0x00011D31 File Offset: 0x0000FF31
		protected virtual void OnEnabled()
		{
		}

		// Token: 0x06002687 RID: 9863 RVA: 0x00011D31 File Offset: 0x0000FF31
		protected virtual void OnDisabled()
		{
		}

		// Token: 0x06002688 RID: 9864 RVA: 0x0002AE6D File Offset: 0x0002906D
		protected virtual void OnDestroyed()
		{
			this.Unsubscribe();
			ReInput.InitializedEvent -= new Action(this.bVRcBTBhNDRhrnYdGZtQBlVyrjjh);
		}

		// Token: 0x06002689 RID: 9865 RVA: 0x00011D31 File Offset: 0x0000FF31
		protected virtual void OnReset()
		{
		}

		// Token: 0x0600268A RID: 9866 RVA: 0x00011D31 File Offset: 0x0000FF31
		protected virtual void OnValidated()
		{
		}

		// Token: 0x0600268B RID: 9867 RVA: 0x0002AE86 File Offset: 0x00029086
		protected virtual void Initialize()
		{
			if (!this.TryInitialize())
			{
				return;
			}
			this.zMDlmoGYFknBVRzXOncrlyHKBXzV = true;
			this.PostInitialize();
		}

		// Token: 0x0600268C RID: 9868 RVA: 0x0002AE9E File Offset: 0x0002909E
		protected virtual bool TryInitialize()
		{
			if (this.zMDlmoGYFknBVRzXOncrlyHKBXzV)
			{
				return false;
			}
			this.hMLncridNvodxaJbGlkcSYRGdtgb = this.CreateSource(this.GetCreateSourceArgs());
			if (this.hMLncridNvodxaJbGlkcSYRGdtgb == null)
			{
				Logger.LogError("Failed to create source object.");
				return false;
			}
			this.zMDlmoGYFknBVRzXOncrlyHKBXzV = true;
			return true;
		}

		// Token: 0x0600268D RID: 9869
		protected abstract T CreateSource(object args);

		// Token: 0x0600268E RID: 9870
		protected abstract object GetCreateSourceArgs();

		// Token: 0x0600268F RID: 9871 RVA: 0x0002AEDD File Offset: 0x000290DD
		protected virtual void PostInitialize()
		{
			this.Subscribe();
		}

		// Token: 0x06002690 RID: 9872 RVA: 0x0002AEE5 File Offset: 0x000290E5
		protected virtual void Deinitialize()
		{
			this.zMDlmoGYFknBVRzXOncrlyHKBXzV = false;
			this.Unsubscribe();
			this.hMLncridNvodxaJbGlkcSYRGdtgb = default(T);
		}

		// Token: 0x06002691 RID: 9873 RVA: 0x0002AF00 File Offset: 0x00029100
		protected virtual void Subscribe()
		{
			this.Unsubscribe();
			ReInput.ShutDownEvent += new Action(this.xwleRkaRgpkKHMKOfakdLPjjHwOSA);
		}

		// Token: 0x06002692 RID: 9874 RVA: 0x0002AF19 File Offset: 0x00029119
		protected virtual void Unsubscribe()
		{
			ReInput.ShutDownEvent -= new Action(this.xwleRkaRgpkKHMKOfakdLPjjHwOSA);
		}

		// Token: 0x06002693 RID: 9875 RVA: 0x0002AF2C File Offset: 0x0002912C
		private void xwleRkaRgpkKHMKOfakdLPjjHwOSA()
		{
			this.Deinitialize();
		}

		// Token: 0x06002694 RID: 9876 RVA: 0x0002AF34 File Offset: 0x00029134
		private void bVRcBTBhNDRhrnYdGZtQBlVyrjjh()
		{
			this.Initialize();
		}

		// Token: 0x04001881 RID: 6273
		[NonSerialized]
		private T hMLncridNvodxaJbGlkcSYRGdtgb;

		// Token: 0x04001882 RID: 6274
		[NonSerialized]
		private bool zMDlmoGYFknBVRzXOncrlyHKBXzV;
	}
}
