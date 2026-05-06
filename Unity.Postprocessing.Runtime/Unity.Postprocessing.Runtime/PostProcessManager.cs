using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000059 RID: 89
	public sealed class PostProcessManager
	{
		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600014E RID: 334 RVA: 0x0000CA9B File Offset: 0x0000AC9B
		public static PostProcessManager instance
		{
			get
			{
				if (PostProcessManager.s_Instance == null)
				{
					PostProcessManager.s_Instance = new PostProcessManager();
				}
				return PostProcessManager.s_Instance;
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x0000CAB4 File Offset: 0x0000ACB4
		private PostProcessManager()
		{
			this.m_SortedVolumes = new Dictionary<int, List<PostProcessVolume>>();
			this.m_Volumes = new List<PostProcessVolume>();
			this.m_SortNeeded = new Dictionary<int, bool>();
			this.m_BaseSettings = new List<PostProcessEffectSettings>();
			this.m_TempColliders = new List<Collider>(5);
			this.settingsTypes = new Dictionary<Type, PostProcessAttribute>();
			this.ReloadBaseTypes();
		}

		// Token: 0x06000150 RID: 336 RVA: 0x0000CB10 File Offset: 0x0000AD10
		private void CleanBaseTypes()
		{
			this.settingsTypes.Clear();
			foreach (PostProcessEffectSettings postProcessEffectSettings in this.m_BaseSettings)
			{
				RuntimeUtilities.Destroy(postProcessEffectSettings);
			}
			this.m_BaseSettings.Clear();
		}

		// Token: 0x06000151 RID: 337 RVA: 0x0000CB78 File Offset: 0x0000AD78
		private void ReloadBaseTypes()
		{
			this.CleanBaseTypes();
			foreach (Type type in from t in RuntimeUtilities.GetAllAssemblyTypes()
				where t.IsSubclassOf(typeof(PostProcessEffectSettings)) && t.IsDefined(typeof(PostProcessAttribute), false) && !t.IsAbstract
				select t)
			{
				if (!(type == typeof(AmbientOcclusion)) && !(type == typeof(AutoExposure)) && !(type == typeof(DepthOfField)) && !(type == typeof(ChromaticAberration)) && !(type == typeof(ColorGrading)) && !(type == typeof(FastApproximateAntialiasing)) && !(type == typeof(Fog)) && !(type == typeof(Grain)) && !(type == typeof(LensDistortion)) && !(type == typeof(MotionBlur)) && !(type == typeof(MultiScaleVO)) && !(type == typeof(ScreenSpaceReflections)) && !(type == typeof(SubpixelMorphologicalAntialiasing)) && !(type == typeof(TemporalAntialiasing)))
				{
					this.settingsTypes.Add(type, type.GetAttribute<PostProcessAttribute>());
					PostProcessEffectSettings postProcessEffectSettings = (PostProcessEffectSettings)ScriptableObject.CreateInstance(type);
					postProcessEffectSettings.SetAllOverridesTo(true, false);
					this.m_BaseSettings.Add(postProcessEffectSettings);
				}
			}
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000CD44 File Offset: 0x0000AF44
		public void GetActiveVolumes(PostProcessLayer layer, List<PostProcessVolume> results, bool skipDisabled = true, bool skipZeroWeight = true)
		{
			int value = layer.volumeLayer.value;
			Transform volumeTrigger = layer.volumeTrigger;
			bool flag = volumeTrigger == null;
			Vector3 vector = (flag ? Vector3.zero : volumeTrigger.position);
			foreach (PostProcessVolume postProcessVolume in this.GrabVolumes(value))
			{
				if ((!skipDisabled || postProcessVolume.enabled) && !(postProcessVolume.profileRef == null) && (!skipZeroWeight || postProcessVolume.weight > 0f))
				{
					if (postProcessVolume.isGlobal)
					{
						results.Add(postProcessVolume);
					}
					else if (!flag)
					{
						List<Collider> tempColliders = this.m_TempColliders;
						postProcessVolume.GetComponents<Collider>(tempColliders);
						if (tempColliders.Count != 0)
						{
							float num = float.PositiveInfinity;
							foreach (Collider collider in tempColliders)
							{
								if (collider.enabled)
								{
									float sqrMagnitude = ((collider.ClosestPoint(vector) - vector) / 2f).sqrMagnitude;
									if (sqrMagnitude < num)
									{
										num = sqrMagnitude;
									}
								}
							}
							tempColliders.Clear();
							float num2 = postProcessVolume.blendDistance * postProcessVolume.blendDistance;
							if (num <= num2)
							{
								results.Add(postProcessVolume);
							}
						}
					}
				}
			}
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000CEF0 File Offset: 0x0000B0F0
		public PostProcessVolume GetHighestPriorityVolume(PostProcessLayer layer)
		{
			if (layer == null)
			{
				throw new ArgumentNullException("layer");
			}
			return this.GetHighestPriorityVolume(layer.volumeLayer);
		}

		// Token: 0x06000154 RID: 340 RVA: 0x0000CF14 File Offset: 0x0000B114
		public PostProcessVolume GetHighestPriorityVolume(LayerMask mask)
		{
			float num = float.NegativeInfinity;
			PostProcessVolume postProcessVolume = null;
			List<PostProcessVolume> list;
			if (this.m_SortedVolumes.TryGetValue(mask, out list))
			{
				foreach (PostProcessVolume postProcessVolume2 in list)
				{
					if (postProcessVolume2.priority > num)
					{
						num = postProcessVolume2.priority;
						postProcessVolume = postProcessVolume2;
					}
				}
			}
			return postProcessVolume;
		}

		// Token: 0x06000155 RID: 341 RVA: 0x0000CF90 File Offset: 0x0000B190
		public PostProcessVolume QuickVolume(int layer, float priority, params PostProcessEffectSettings[] settings)
		{
			PostProcessVolume postProcessVolume = new GameObject
			{
				name = "Quick Volume",
				layer = layer,
				hideFlags = HideFlags.HideAndDontSave
			}.AddComponent<PostProcessVolume>();
			postProcessVolume.priority = priority;
			postProcessVolume.isGlobal = true;
			PostProcessProfile profile = postProcessVolume.profile;
			foreach (PostProcessEffectSettings postProcessEffectSettings in settings)
			{
				profile.AddSettings(postProcessEffectSettings);
			}
			return postProcessVolume;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x0000CFF8 File Offset: 0x0000B1F8
		internal void SetLayerDirty(int layer)
		{
			foreach (KeyValuePair<int, List<PostProcessVolume>> keyValuePair in this.m_SortedVolumes)
			{
				int key = keyValuePair.Key;
				if ((key & (1 << layer)) != 0)
				{
					this.m_SortNeeded[key] = true;
				}
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000D064 File Offset: 0x0000B264
		internal void UpdateVolumeLayer(PostProcessVolume volume, int prevLayer, int newLayer)
		{
			this.Unregister(volume, prevLayer);
			this.Register(volume, newLayer);
		}

		// Token: 0x06000158 RID: 344 RVA: 0x0000D078 File Offset: 0x0000B278
		private void Register(PostProcessVolume volume, int layer)
		{
			this.m_Volumes.Add(volume);
			foreach (KeyValuePair<int, List<PostProcessVolume>> keyValuePair in this.m_SortedVolumes)
			{
				if ((keyValuePair.Key & (1 << layer)) != 0)
				{
					keyValuePair.Value.Add(volume);
				}
			}
			this.SetLayerDirty(layer);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x0000D0F4 File Offset: 0x0000B2F4
		internal void Register(PostProcessVolume volume)
		{
			int layer = volume.gameObject.layer;
			this.Register(volume, layer);
		}

		// Token: 0x0600015A RID: 346 RVA: 0x0000D118 File Offset: 0x0000B318
		private void Unregister(PostProcessVolume volume, int layer)
		{
			this.m_Volumes.Remove(volume);
			foreach (KeyValuePair<int, List<PostProcessVolume>> keyValuePair in this.m_SortedVolumes)
			{
				if ((keyValuePair.Key & (1 << layer)) != 0)
				{
					keyValuePair.Value.Remove(volume);
				}
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x0000D190 File Offset: 0x0000B390
		internal void Unregister(PostProcessVolume volume)
		{
			int layer = volume.gameObject.layer;
			this.Unregister(volume, layer);
		}

		// Token: 0x0600015C RID: 348 RVA: 0x0000D1B4 File Offset: 0x0000B3B4
		private void ReplaceData(PostProcessLayer postProcessLayer)
		{
			foreach (PostProcessEffectSettings postProcessEffectSettings in this.m_BaseSettings)
			{
				PostProcessEffectSettings settings = postProcessLayer.GetBundle(postProcessEffectSettings.GetType()).settings;
				int count = postProcessEffectSettings.parameters.Count;
				for (int i = 0; i < count; i++)
				{
					settings.parameters[i].SetValue(postProcessEffectSettings.parameters[i]);
				}
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x0000D250 File Offset: 0x0000B450
		internal void UpdateSettings(PostProcessLayer postProcessLayer, Camera camera)
		{
			this.ReplaceData(postProcessLayer);
			int value = postProcessLayer.volumeLayer.value;
			Transform volumeTrigger = postProcessLayer.volumeTrigger;
			bool flag = volumeTrigger == null;
			Vector3 vector = (flag ? Vector3.zero : volumeTrigger.position);
			foreach (PostProcessVolume postProcessVolume in this.GrabVolumes(value))
			{
				if (postProcessVolume.enabled && !(postProcessVolume.profileRef == null) && postProcessVolume.weight > 0f)
				{
					List<PostProcessEffectSettings> settings = postProcessVolume.profileRef.settings;
					if (postProcessVolume.isGlobal)
					{
						postProcessLayer.OverrideSettings(settings, Mathf.Clamp01(postProcessVolume.weight));
					}
					else if (!flag)
					{
						List<Collider> tempColliders = this.m_TempColliders;
						postProcessVolume.GetComponents<Collider>(tempColliders);
						if (tempColliders.Count != 0)
						{
							float num = float.PositiveInfinity;
							foreach (Collider collider in tempColliders)
							{
								if (collider.enabled)
								{
									float sqrMagnitude = ((collider.ClosestPoint(vector) - vector) / 2f).sqrMagnitude;
									if (sqrMagnitude < num)
									{
										num = sqrMagnitude;
									}
								}
							}
							tempColliders.Clear();
							float num2 = postProcessVolume.blendDistance * postProcessVolume.blendDistance;
							if (num <= num2)
							{
								float num3 = 1f;
								if (num2 > 0f)
								{
									num3 = 1f - num / num2;
								}
								postProcessLayer.OverrideSettings(settings, num3 * Mathf.Clamp01(postProcessVolume.weight));
							}
						}
					}
				}
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x0000D440 File Offset: 0x0000B640
		private List<PostProcessVolume> GrabVolumes(LayerMask mask)
		{
			List<PostProcessVolume> list;
			if (!this.m_SortedVolumes.TryGetValue(mask, out list))
			{
				list = new List<PostProcessVolume>();
				foreach (PostProcessVolume postProcessVolume in this.m_Volumes)
				{
					if ((mask & (1 << postProcessVolume.gameObject.layer)) != 0)
					{
						list.Add(postProcessVolume);
						this.m_SortNeeded[mask] = true;
					}
				}
				this.m_SortedVolumes.Add(mask, list);
			}
			bool flag;
			if (this.m_SortNeeded.TryGetValue(mask, out flag) && flag)
			{
				this.m_SortNeeded[mask] = false;
				PostProcessManager.SortByPriority(list);
			}
			return list;
		}

		// Token: 0x0600015F RID: 351 RVA: 0x0000D51C File Offset: 0x0000B71C
		private static void SortByPriority(List<PostProcessVolume> volumes)
		{
			for (int i = 1; i < volumes.Count; i++)
			{
				PostProcessVolume postProcessVolume = volumes[i];
				int num = i - 1;
				while (num >= 0 && volumes[num].priority > postProcessVolume.priority)
				{
					volumes[num + 1] = volumes[num];
					num--;
				}
				volumes[num + 1] = postProcessVolume;
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x0000D57E File Offset: 0x0000B77E
		private static bool IsVolumeRenderedByCamera(PostProcessVolume volume, Camera camera)
		{
			return true;
		}

		// Token: 0x04000172 RID: 370
		private static PostProcessManager s_Instance;

		// Token: 0x04000173 RID: 371
		private const int k_MaxLayerCount = 32;

		// Token: 0x04000174 RID: 372
		private readonly Dictionary<int, List<PostProcessVolume>> m_SortedVolumes;

		// Token: 0x04000175 RID: 373
		private readonly List<PostProcessVolume> m_Volumes;

		// Token: 0x04000176 RID: 374
		private readonly Dictionary<int, bool> m_SortNeeded;

		// Token: 0x04000177 RID: 375
		private readonly List<PostProcessEffectSettings> m_BaseSettings;

		// Token: 0x04000178 RID: 376
		private readonly List<Collider> m_TempColliders;

		// Token: 0x04000179 RID: 377
		public readonly Dictionary<Type, PostProcessAttribute> settingsTypes;
	}
}
