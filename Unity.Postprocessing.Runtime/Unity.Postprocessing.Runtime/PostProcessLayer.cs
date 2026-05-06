using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x02000058 RID: 88
	[ExecuteAlways]
	[DisallowMultipleComponent]
	[AddComponentMenu("Rendering/Post-process Layer", 1000)]
	[RequireComponent(typeof(Camera))]
	public sealed class PostProcessLayer : MonoBehaviour
	{
		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000123 RID: 291 RVA: 0x0000AC3B File Offset: 0x00008E3B
		// (set) Token: 0x06000124 RID: 292 RVA: 0x0000AC43 File Offset: 0x00008E43
		public Dictionary<PostProcessEvent, List<PostProcessLayer.SerializedBundleRef>> sortedBundles { get; private set; }

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000125 RID: 293 RVA: 0x0000AC4C File Offset: 0x00008E4C
		// (set) Token: 0x06000126 RID: 294 RVA: 0x0000AC54 File Offset: 0x00008E54
		public DepthTextureMode cameraDepthFlags { get; private set; }

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000127 RID: 295 RVA: 0x0000AC5D File Offset: 0x00008E5D
		// (set) Token: 0x06000128 RID: 296 RVA: 0x0000AC65 File Offset: 0x00008E65
		public bool haveBundlesBeenInited { get; private set; }

		// Token: 0x06000129 RID: 297 RVA: 0x0000AC70 File Offset: 0x00008E70
		private void OnEnable()
		{
			this.Init(null);
			base.TryGetComponent<IBlitOverride>(out this.m_hBlitOverride);
			if (!this.haveBundlesBeenInited)
			{
				this.InitBundles();
			}
			this.m_LogHistogram = new LogHistogram();
			this.m_PropertySheetFactory = new PropertySheetFactory();
			this.m_TargetPool = new TargetPool();
			this.debugLayer.OnEnable();
			if (RuntimeUtilities.scriptableRenderPipelineActive)
			{
				return;
			}
			this.InitLegacy();
		}

		// Token: 0x0600012A RID: 298 RVA: 0x0000ACDC File Offset: 0x00008EDC
		private void InitLegacy()
		{
			this.m_LegacyCmdBufferBeforeReflections = new CommandBuffer
			{
				name = "Deferred Ambient Occlusion"
			};
			this.m_LegacyCmdBufferBeforeLighting = new CommandBuffer
			{
				name = "Deferred Ambient Occlusion"
			};
			this.m_LegacyCmdBufferOpaque = new CommandBuffer
			{
				name = "Opaque Only Post-processing"
			};
			this.m_LegacyCmdBuffer = new CommandBuffer
			{
				name = "Post-processing"
			};
			this.m_Camera = base.GetComponent<Camera>();
			this.m_Camera.AddCommandBuffer(CameraEvent.BeforeReflections, this.m_LegacyCmdBufferBeforeReflections);
			this.m_Camera.AddCommandBuffer(CameraEvent.BeforeLighting, this.m_LegacyCmdBufferBeforeLighting);
			this.m_Camera.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m_LegacyCmdBufferOpaque);
			this.m_Camera.AddCommandBuffer(CameraEvent.BeforeImageEffects, this.m_LegacyCmdBuffer);
			this.m_CurrentContext = new PostProcessRenderContext();
		}

		// Token: 0x0600012B RID: 299 RVA: 0x0000ADA3 File Offset: 0x00008FA3
		[ImageEffectUsesCommandBuffer]
		private void OnRenderImage(RenderTexture src, RenderTexture dst)
		{
			if (this.finalBlitToCameraTarget)
			{
				RenderTexture.active = dst;
				return;
			}
			if (this.m_hBlitOverride != null)
			{
				this.m_hBlitOverride.Blit(src, dst);
				return;
			}
			Graphics.Blit(src, dst);
		}

		// Token: 0x0600012C RID: 300 RVA: 0x0000ADD4 File Offset: 0x00008FD4
		public void Init(PostProcessResources resources)
		{
			if (resources != null)
			{
				this.m_Resources = resources;
			}
			RuntimeUtilities.CreateIfNull<TemporalAntialiasing>(ref this.temporalAntialiasing);
			RuntimeUtilities.CreateIfNull<SubpixelMorphologicalAntialiasing>(ref this.subpixelMorphologicalAntialiasing);
			RuntimeUtilities.CreateIfNull<FastApproximateAntialiasing>(ref this.fastApproximateAntialiasing);
			RuntimeUtilities.CreateIfNull<Dithering>(ref this.dithering);
			RuntimeUtilities.CreateIfNull<Fog>(ref this.fog);
			RuntimeUtilities.CreateIfNull<PostProcessDebugLayer>(ref this.debugLayer);
		}

		// Token: 0x0600012D RID: 301 RVA: 0x0000AE34 File Offset: 0x00009034
		public void InitBundles()
		{
			if (this.haveBundlesBeenInited)
			{
				return;
			}
			RuntimeUtilities.CreateIfNull<List<PostProcessLayer.SerializedBundleRef>>(ref this.m_BeforeTransparentBundles);
			RuntimeUtilities.CreateIfNull<List<PostProcessLayer.SerializedBundleRef>>(ref this.m_BeforeStackBundles);
			RuntimeUtilities.CreateIfNull<List<PostProcessLayer.SerializedBundleRef>>(ref this.m_AfterStackBundles);
			this.m_Bundles = new Dictionary<Type, PostProcessBundle>();
			foreach (Type type in PostProcessManager.instance.settingsTypes.Keys)
			{
				PostProcessBundle postProcessBundle = new PostProcessBundle((PostProcessEffectSettings)ScriptableObject.CreateInstance(type));
				this.m_Bundles.Add(type, postProcessBundle);
			}
			this.UpdateBundleSortList(this.m_BeforeTransparentBundles, PostProcessEvent.BeforeTransparent);
			this.UpdateBundleSortList(this.m_BeforeStackBundles, PostProcessEvent.BeforeStack);
			this.UpdateBundleSortList(this.m_AfterStackBundles, PostProcessEvent.AfterStack);
			this.sortedBundles = new Dictionary<PostProcessEvent, List<PostProcessLayer.SerializedBundleRef>>(default(PostProcessEventComparer))
			{
				{
					PostProcessEvent.BeforeTransparent,
					this.m_BeforeTransparentBundles
				},
				{
					PostProcessEvent.BeforeStack,
					this.m_BeforeStackBundles
				},
				{
					PostProcessEvent.AfterStack,
					this.m_AfterStackBundles
				}
			};
			this.haveBundlesBeenInited = true;
		}

		// Token: 0x0600012E RID: 302 RVA: 0x0000AF4C File Offset: 0x0000914C
		private void UpdateBundleSortList(List<PostProcessLayer.SerializedBundleRef> sortedList, PostProcessEvent evt)
		{
			List<PostProcessBundle> effects = (from kvp in this.m_Bundles
				where kvp.Value.attribute.eventType == evt && !kvp.Value.attribute.builtinEffect
				select kvp.Value).ToList<PostProcessBundle>();
			sortedList.RemoveAll(delegate(PostProcessLayer.SerializedBundleRef x)
			{
				string searchStr = x.assemblyQualifiedName;
				return !effects.Exists((PostProcessBundle b) => b.settings.GetType().AssemblyQualifiedName == searchStr);
			});
			foreach (PostProcessBundle postProcessBundle in effects)
			{
				string typeName2 = postProcessBundle.settings.GetType().AssemblyQualifiedName;
				if (!sortedList.Exists((PostProcessLayer.SerializedBundleRef b) => b.assemblyQualifiedName == typeName2))
				{
					PostProcessLayer.SerializedBundleRef serializedBundleRef = new PostProcessLayer.SerializedBundleRef
					{
						assemblyQualifiedName = typeName2
					};
					sortedList.Add(serializedBundleRef);
				}
			}
			foreach (PostProcessLayer.SerializedBundleRef serializedBundleRef2 in sortedList)
			{
				string typeName = serializedBundleRef2.assemblyQualifiedName;
				PostProcessBundle postProcessBundle2 = effects.Find((PostProcessBundle b) => b.settings.GetType().AssemblyQualifiedName == typeName);
				serializedBundleRef2.bundle = postProcessBundle2;
			}
		}

		// Token: 0x0600012F RID: 303 RVA: 0x0000B0BC File Offset: 0x000092BC
		private void OnDisable()
		{
			this.m_hBlitOverride = null;
			if (this.m_Camera != null)
			{
				if (this.m_LegacyCmdBufferBeforeReflections != null)
				{
					this.m_Camera.RemoveCommandBuffer(CameraEvent.BeforeReflections, this.m_LegacyCmdBufferBeforeReflections);
				}
				if (this.m_LegacyCmdBufferBeforeLighting != null)
				{
					this.m_Camera.RemoveCommandBuffer(CameraEvent.BeforeLighting, this.m_LegacyCmdBufferBeforeLighting);
				}
				if (this.m_LegacyCmdBufferOpaque != null)
				{
					this.m_Camera.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m_LegacyCmdBufferOpaque);
				}
				if (this.m_LegacyCmdBuffer != null)
				{
					this.m_Camera.RemoveCommandBuffer(CameraEvent.BeforeImageEffects, this.m_LegacyCmdBuffer);
				}
			}
			this.temporalAntialiasing.Release();
			this.m_LogHistogram.Release();
			foreach (PostProcessBundle postProcessBundle in this.m_Bundles.Values)
			{
				postProcessBundle.Release();
			}
			this.m_Bundles.Clear();
			this.m_PropertySheetFactory.Release();
			if (this.debugLayer != null)
			{
				this.debugLayer.OnDisable();
			}
			TextureLerper.instance.Clear();
			this.haveBundlesBeenInited = false;
		}

		// Token: 0x06000130 RID: 304 RVA: 0x0000B1E4 File Offset: 0x000093E4
		private void Reset()
		{
			this.volumeTrigger = base.transform;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x0000B1F4 File Offset: 0x000093F4
		private void OnPreCull()
		{
			if (!this.haveBundlesBeenInited)
			{
				return;
			}
			if (RuntimeUtilities.scriptableRenderPipelineActive)
			{
				return;
			}
			if (this.m_Camera == null || this.m_CurrentContext == null)
			{
				this.InitLegacy();
			}
			if (SystemInfo.usesLoadStoreActions)
			{
				Rect rect = this.m_Camera.rect;
				if (Mathf.Abs(rect.x) > 1E-06f || Mathf.Abs(rect.y) > 1E-06f || Mathf.Abs(1f - rect.width) > 1E-06f || Mathf.Abs(1f - rect.height) > 1E-06f)
				{
					Debug.LogWarning("When used with builtin render pipeline, Postprocessing package expects to be used on a fullscreen Camera.\nPlease note that using Camera viewport may result in visual artefacts or some things not working.", this.m_Camera);
				}
			}
			if (!this.m_Camera.usePhysicalProperties)
			{
				this.m_Camera.ResetProjectionMatrix();
			}
			this.m_Camera.nonJitteredProjectionMatrix = this.m_Camera.projectionMatrix;
			Shader.SetGlobalFloat(ShaderIDs.RenderViewportScaleFactor, 1f);
			this.BuildCommandBuffers();
		}

		// Token: 0x06000132 RID: 306 RVA: 0x0000B2EC File Offset: 0x000094EC
		private void OnPreRender()
		{
			if (!this.haveBundlesBeenInited)
			{
				return;
			}
			if (RuntimeUtilities.scriptableRenderPipelineActive || this.m_Camera.stereoActiveEye != Camera.MonoOrStereoscopicEye.Right)
			{
				return;
			}
			this.BuildCommandBuffers();
		}

		// Token: 0x06000133 RID: 307 RVA: 0x0000B313 File Offset: 0x00009513
		private static bool RequiresInitialBlit(Camera camera, PostProcessRenderContext context, bool finalBlitToCameraTarget)
		{
			return camera.allowMSAA || RuntimeUtilities.scriptableRenderPipelineActive;
		}

		// Token: 0x06000134 RID: 308 RVA: 0x0000B32C File Offset: 0x0000952C
		private void UpdateSrcDstForOpaqueOnly(ref int src, ref int dst, PostProcessRenderContext context, RenderTargetIdentifier cameraTarget, int opaqueOnlyEffectsRemaining)
		{
			if (src > -1)
			{
				context.command.ReleaseTemporaryRT(src);
			}
			context.source = context.destination;
			src = dst;
			if (opaqueOnlyEffectsRemaining == 1)
			{
				context.destination = cameraTarget;
				return;
			}
			dst = this.m_TargetPool.Get();
			context.destination = dst;
			context.GetScreenSpaceTemporaryRT(context.command, dst, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
		}

		// Token: 0x06000135 RID: 309 RVA: 0x0000B39C File Offset: 0x0000959C
		private void BuildCommandBuffers()
		{
			PostProcessRenderContext currentContext = this.m_CurrentContext;
			RenderTextureFormat renderTextureFormat = (this.m_Camera.allowHDR ? RuntimeUtilities.defaultHDRRenderTextureFormat : RenderTextureFormat.Default);
			if (!RuntimeUtilities.isFloatingPointFormat(renderTextureFormat))
			{
				this.m_NaNKilled = true;
			}
			currentContext.Reset();
			currentContext.camera = this.m_Camera;
			currentContext.sourceFormat = renderTextureFormat;
			this.m_LegacyCmdBufferBeforeReflections.Clear();
			this.m_LegacyCmdBufferBeforeLighting.Clear();
			this.m_LegacyCmdBufferOpaque.Clear();
			this.m_LegacyCmdBuffer.Clear();
			this.SetupContext(currentContext);
			currentContext.command = this.m_LegacyCmdBufferOpaque;
			TextureLerper.instance.BeginFrame(currentContext);
			this.UpdateVolumeSystem(currentContext.camera, currentContext.command);
			PostProcessBundle postProcessBundle;
			bool flag = this.TryGetBundle<AmbientOcclusion>(out postProcessBundle);
			bool flag2 = false;
			bool flag3 = false;
			AmbientOcclusionRenderer ambientOcclusionRenderer = null;
			if (flag)
			{
				PostProcessEffectSettings postProcessEffectSettings = postProcessBundle.CastSettings<AmbientOcclusion>();
				ambientOcclusionRenderer = postProcessBundle.CastRenderer<AmbientOcclusionRenderer>();
				flag2 = postProcessEffectSettings.IsEnabledAndSupported(currentContext);
				flag3 = ambientOcclusionRenderer.IsAmbientOnly(currentContext);
			}
			bool flag4 = flag2 && flag3;
			bool flag5 = flag2 && !flag3;
			PostProcessBundle postProcessBundle2;
			bool flag6 = this.TryGetBundle<ScreenSpaceReflections>(out postProcessBundle2);
			bool flag7 = false;
			PostProcessEffectRenderer postProcessEffectRenderer = null;
			if (flag6)
			{
				postProcessEffectRenderer = postProcessBundle2.renderer;
				flag7 = postProcessBundle2.settings.IsEnabledAndSupported(currentContext);
			}
			if (flag4)
			{
				IAmbientOcclusionMethod ambientOcclusionMethod = ambientOcclusionRenderer.Get();
				currentContext.command = this.m_LegacyCmdBufferBeforeReflections;
				ambientOcclusionMethod.RenderAmbientOnly(currentContext);
				currentContext.command = this.m_LegacyCmdBufferBeforeLighting;
				ambientOcclusionMethod.CompositeAmbientOnly(currentContext);
			}
			else if (flag5)
			{
				currentContext.command = this.m_LegacyCmdBufferOpaque;
				ambientOcclusionRenderer.Get().RenderAfterOpaque(currentContext);
			}
			bool flag8 = this.fog.IsEnabledAndSupported(currentContext);
			bool flag9 = this.HasOpaqueOnlyEffects(currentContext);
			int num = 0;
			num += (flag7 ? 1 : 0);
			num += (flag8 ? 1 : 0);
			num += (flag9 ? 1 : 0);
			RenderTargetIdentifier renderTargetIdentifier = new RenderTargetIdentifier(BuiltinRenderTextureType.CameraTarget);
			if (num > 0)
			{
				CommandBuffer legacyCmdBufferOpaque = this.m_LegacyCmdBufferOpaque;
				currentContext.command = legacyCmdBufferOpaque;
				currentContext.source = renderTargetIdentifier;
				currentContext.destination = renderTargetIdentifier;
				int num2 = -1;
				int num3 = -1;
				this.UpdateSrcDstForOpaqueOnly(ref num2, ref num3, currentContext, renderTargetIdentifier, num + 1);
				if (PostProcessLayer.RequiresInitialBlit(this.m_Camera, currentContext, this.finalBlitToCameraTarget) || num == 1)
				{
					legacyCmdBufferOpaque.BuiltinBlit(currentContext.source, currentContext.destination, RuntimeUtilities.copyStdMaterial, this.stopNaNPropagation ? 1 : 0);
					this.UpdateSrcDstForOpaqueOnly(ref num2, ref num3, currentContext, renderTargetIdentifier, num);
				}
				if (flag7)
				{
					postProcessEffectRenderer.Render(currentContext);
					num--;
					this.UpdateSrcDstForOpaqueOnly(ref num2, ref num3, currentContext, renderTargetIdentifier, num);
				}
				if (flag8)
				{
					this.fog.Render(currentContext);
					num--;
					this.UpdateSrcDstForOpaqueOnly(ref num2, ref num3, currentContext, renderTargetIdentifier, num);
				}
				if (flag9)
				{
					this.RenderOpaqueOnly(currentContext);
				}
				legacyCmdBufferOpaque.ReleaseTemporaryRT(num2);
			}
			int num4 = -1;
			bool flag10 = !this.m_NaNKilled && this.stopNaNPropagation && RuntimeUtilities.isFloatingPointFormat(renderTextureFormat);
			if (PostProcessLayer.RequiresInitialBlit(this.m_Camera, currentContext, this.finalBlitToCameraTarget) || flag10)
			{
				this.m_LegacyCmdBuffer.BeginSample(flag10 ? "Stop NaN Propagation" : "InitialBlit");
				num4 = this.m_TargetPool.Get();
				currentContext.GetScreenSpaceTemporaryRT(this.m_LegacyCmdBuffer, num4, 0, renderTextureFormat, RenderTextureReadWrite.sRGB, FilterMode.Bilinear, 0, 0);
				this.m_LegacyCmdBuffer.BuiltinBlit(renderTargetIdentifier, num4, RuntimeUtilities.copyStdMaterial, this.stopNaNPropagation ? 1 : 0);
				if (!this.m_NaNKilled)
				{
					this.m_NaNKilled = this.stopNaNPropagation;
				}
				currentContext.source = num4;
				this.m_LegacyCmdBuffer.EndSample(flag10 ? "Stop NaN Propagation" : "InitialBlit");
			}
			else
			{
				currentContext.source = renderTargetIdentifier;
			}
			currentContext.destination = renderTargetIdentifier;
			if (this.finalBlitToCameraTarget && !RuntimeUtilities.scriptableRenderPipelineActive)
			{
				if (this.m_Camera.targetTexture)
				{
					currentContext.destination = this.m_Camera.targetTexture.colorBuffer;
				}
				else
				{
					currentContext.flip = true;
					currentContext.destination = Display.main.colorBuffer;
				}
			}
			currentContext.command = this.m_LegacyCmdBuffer;
			this.Render(currentContext);
			if (num4 > -1)
			{
				this.m_LegacyCmdBuffer.ReleaseTemporaryRT(num4);
			}
		}

		// Token: 0x06000136 RID: 310 RVA: 0x0000B79C File Offset: 0x0000999C
		private void OnPostRender()
		{
			if (!this.haveBundlesBeenInited)
			{
				return;
			}
			if (RuntimeUtilities.scriptableRenderPipelineActive)
			{
				return;
			}
			if (this.m_CurrentContext.IsTemporalAntialiasingActive())
			{
				if (this.m_CurrentContext.physicalCamera)
				{
					this.m_Camera.usePhysicalProperties = true;
				}
				else
				{
					this.m_Camera.ResetProjectionMatrix();
				}
				if (this.m_CurrentContext.stereoActive && (RuntimeUtilities.isSinglePassStereoEnabled || this.m_Camera.stereoActiveEye == Camera.MonoOrStereoscopicEye.Right))
				{
					this.m_Camera.ResetStereoProjectionMatrices();
				}
			}
		}

		// Token: 0x06000137 RID: 311 RVA: 0x0000B81A File Offset: 0x00009A1A
		public PostProcessBundle GetBundle<T>() where T : PostProcessEffectSettings
		{
			return this.GetBundle(typeof(T));
		}

		// Token: 0x06000138 RID: 312 RVA: 0x0000B82C File Offset: 0x00009A2C
		public PostProcessBundle GetBundle(Type settingsType)
		{
			return this.m_Bundles[settingsType];
		}

		// Token: 0x06000139 RID: 313 RVA: 0x0000B83A File Offset: 0x00009A3A
		public bool TryGetBundle<T>(out PostProcessBundle hBundle) where T : PostProcessEffectSettings
		{
			return this.m_Bundles.TryGetValue(typeof(T), out hBundle);
		}

		// Token: 0x0600013A RID: 314 RVA: 0x0000B852 File Offset: 0x00009A52
		public T GetSettings<T>() where T : PostProcessEffectSettings
		{
			return this.GetBundle<T>().CastSettings<T>();
		}

		// Token: 0x0600013B RID: 315 RVA: 0x0000B85F File Offset: 0x00009A5F
		public void BakeMSVOMap(CommandBuffer cmd, Camera camera, RenderTargetIdentifier destination, RenderTargetIdentifier? depthMap, bool invert, bool isMSAA = false)
		{
			MultiScaleVO multiScaleVO = this.GetBundle<AmbientOcclusion>().CastRenderer<AmbientOcclusionRenderer>().GetMultiScaleVO();
			multiScaleVO.SetResources(this.m_Resources);
			multiScaleVO.GenerateAOMap(cmd, camera, destination, depthMap, invert, isMSAA);
		}

		// Token: 0x0600013C RID: 316 RVA: 0x0000B88C File Offset: 0x00009A8C
		internal void OverrideSettings(List<PostProcessEffectSettings> baseSettings, float interpFactor)
		{
			if (interpFactor == 1f)
			{
				using (List<PostProcessEffectSettings>.Enumerator enumerator = baseSettings.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						PostProcessEffectSettings postProcessEffectSettings = enumerator.Current;
						if (postProcessEffectSettings.active)
						{
							PostProcessEffectSettings settings = this.GetBundle(postProcessEffectSettings.GetType()).settings;
							int count = postProcessEffectSettings.parameters.Count;
							for (int i = 0; i < count; i++)
							{
								ParameterOverride parameterOverride = postProcessEffectSettings.parameters[i];
								if (parameterOverride.overrideState)
								{
									settings.parameters[i].SetValue(parameterOverride);
								}
							}
						}
					}
					return;
				}
			}
			foreach (PostProcessEffectSettings postProcessEffectSettings2 in baseSettings)
			{
				if (postProcessEffectSettings2.active)
				{
					PostProcessEffectSettings settings2 = this.GetBundle(postProcessEffectSettings2.GetType()).settings;
					int count2 = postProcessEffectSettings2.parameters.Count;
					for (int j = 0; j < count2; j++)
					{
						ParameterOverride parameterOverride2 = postProcessEffectSettings2.parameters[j];
						if (parameterOverride2.overrideState)
						{
							ParameterOverride parameterOverride3 = settings2.parameters[j];
							parameterOverride3.Interp(parameterOverride3, parameterOverride2, interpFactor);
						}
					}
				}
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x0000B9E8 File Offset: 0x00009BE8
		private void SetLegacyCameraFlags(PostProcessRenderContext context)
		{
			DepthTextureMode depthTextureMode = DepthTextureMode.None;
			foreach (KeyValuePair<Type, PostProcessBundle> keyValuePair in this.m_Bundles)
			{
				if (keyValuePair.Value.settings.IsEnabledAndSupported(context))
				{
					depthTextureMode |= keyValuePair.Value.renderer.GetCameraFlags();
				}
			}
			if (context.IsTemporalAntialiasingActive())
			{
				depthTextureMode |= this.temporalAntialiasing.GetCameraFlags();
			}
			if (this.fog.IsEnabledAndSupported(context))
			{
				depthTextureMode |= this.fog.GetCameraFlags();
			}
			if (this.debugLayer.debugOverlay != DebugOverlay.None)
			{
				depthTextureMode |= this.debugLayer.GetCameraFlags();
			}
			context.camera.depthTextureMode |= depthTextureMode;
			this.cameraDepthFlags = depthTextureMode;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x0000BAC8 File Offset: 0x00009CC8
		public void ResetHistory()
		{
			foreach (KeyValuePair<Type, PostProcessBundle> keyValuePair in this.m_Bundles)
			{
				keyValuePair.Value.ResetHistory();
			}
			this.temporalAntialiasing.ResetHistory();
		}

		// Token: 0x0600013F RID: 319 RVA: 0x0000BB2C File Offset: 0x00009D2C
		public bool HasOpaqueOnlyEffects(PostProcessRenderContext context)
		{
			return this.HasActiveEffects(PostProcessEvent.BeforeTransparent, context);
		}

		// Token: 0x06000140 RID: 320 RVA: 0x0000BB38 File Offset: 0x00009D38
		public bool HasActiveEffects(PostProcessEvent evt, PostProcessRenderContext context)
		{
			foreach (PostProcessLayer.SerializedBundleRef serializedBundleRef in this.sortedBundles[evt])
			{
				bool flag = serializedBundleRef.bundle.settings.IsEnabledAndSupported(context);
				if (context.isSceneView)
				{
					if (serializedBundleRef.bundle.attribute.allowInSceneView && flag)
					{
						return true;
					}
				}
				else if (flag)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000141 RID: 321 RVA: 0x0000BBC8 File Offset: 0x00009DC8
		private void SetupContext(PostProcessRenderContext context)
		{
			RuntimeUtilities.UpdateResources(this.m_Resources);
			this.m_IsRenderingInSceneView = context.camera.cameraType == CameraType.SceneView;
			context.isSceneView = this.m_IsRenderingInSceneView;
			context.resources = this.m_Resources;
			context.propertySheets = this.m_PropertySheetFactory;
			context.debugLayer = this.debugLayer;
			context.antialiasing = this.antialiasingMode;
			context.temporalAntialiasing = this.temporalAntialiasing;
			context.logHistogram = this.m_LogHistogram;
			context.physicalCamera = context.camera.usePhysicalProperties;
			this.SetLegacyCameraFlags(context);
			this.debugLayer.SetFrameSize(context.width, context.height);
			this.m_CurrentContext = context;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000BC80 File Offset: 0x00009E80
		public void UpdateVolumeSystem(Camera cam, CommandBuffer cmd)
		{
			if (this.m_SettingsUpdateNeeded)
			{
				cmd.BeginSample("VolumeBlending");
				PostProcessManager.instance.UpdateSettings(this, cam);
				cmd.EndSample("VolumeBlending");
				this.m_TargetPool.Reset();
				if (RuntimeUtilities.scriptableRenderPipelineActive)
				{
					Shader.SetGlobalFloat(ShaderIDs.RenderViewportScaleFactor, 1f);
				}
			}
			this.m_SettingsUpdateNeeded = false;
		}

		// Token: 0x06000143 RID: 323 RVA: 0x0000BCE0 File Offset: 0x00009EE0
		public void RenderOpaqueOnly(PostProcessRenderContext context)
		{
			if (RuntimeUtilities.scriptableRenderPipelineActive)
			{
				this.SetupContext(context);
			}
			TextureLerper.instance.BeginFrame(context);
			this.UpdateVolumeSystem(context.camera, context.command);
			this.RenderList(this.sortedBundles[PostProcessEvent.BeforeTransparent], context, "OpaqueOnly");
		}

		// Token: 0x06000144 RID: 324 RVA: 0x0000BD30 File Offset: 0x00009F30
		public void Render(PostProcessRenderContext context)
		{
			if (RuntimeUtilities.scriptableRenderPipelineActive)
			{
				this.SetupContext(context);
			}
			TextureLerper.instance.BeginFrame(context);
			CommandBuffer command = context.command;
			this.UpdateVolumeSystem(context.camera, context.command);
			int num = -1;
			RenderTargetIdentifier source = context.source;
			if (context.stereoActive && context.numberOfEyes > 1 && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePass)
			{
				command.SetSinglePassStereo(SinglePassStereoMode.None);
				command.DisableShaderKeyword("UNITY_SINGLE_PASS_STEREO");
			}
			for (int i = 0; i < context.numberOfEyes; i++)
			{
				bool flag = false;
				if (this.stopNaNPropagation && !this.m_NaNKilled)
				{
					num = this.m_TargetPool.Get();
					context.GetScreenSpaceTemporaryRT(command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
					if (context.stereoActive && context.numberOfEyes > 1)
					{
						if (context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePassInstanced)
						{
							command.BlitFullscreenTriangleFromTexArray(context.source, num, RuntimeUtilities.copyFromTexArraySheet, 1, false, i);
							flag = true;
						}
						else if (context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePass)
						{
							command.BlitFullscreenTriangleFromDoubleWide(context.source, num, RuntimeUtilities.copyStdFromDoubleWideMaterial, 1, i);
							flag = true;
						}
					}
					else
					{
						command.BlitFullscreenTriangle(context.source, num, RuntimeUtilities.copySheet, 1, false, null);
					}
					context.source = num;
					this.m_NaNKilled = true;
				}
				if (!flag && context.numberOfEyes > 1)
				{
					num = this.m_TargetPool.Get();
					context.GetScreenSpaceTemporaryRT(command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
					if (context.stereoActive)
					{
						if (context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePassInstanced)
						{
							command.BlitFullscreenTriangleFromTexArray(context.source, num, RuntimeUtilities.copyFromTexArraySheet, 1, false, i);
						}
						else if (context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePass)
						{
							command.BlitFullscreenTriangleFromDoubleWide(context.source, num, RuntimeUtilities.copyStdFromDoubleWideMaterial, this.stopNaNPropagation ? 1 : 0, i);
						}
					}
					context.source = num;
				}
				if (context.IsTemporalAntialiasingActive())
				{
					if (!RuntimeUtilities.scriptableRenderPipelineActive)
					{
						if (context.stereoActive)
						{
							if (context.camera.stereoActiveEye != Camera.MonoOrStereoscopicEye.Right)
							{
								this.temporalAntialiasing.ConfigureStereoJitteredProjectionMatrices(context);
							}
						}
						else
						{
							this.temporalAntialiasing.ConfigureJitteredProjectionMatrix(context);
						}
					}
					int num2 = this.m_TargetPool.Get();
					RenderTargetIdentifier destination = context.destination;
					context.GetScreenSpaceTemporaryRT(command, num2, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
					context.destination = num2;
					this.temporalAntialiasing.Render(context);
					context.source = num2;
					context.destination = destination;
					if (num > -1)
					{
						command.ReleaseTemporaryRT(num);
					}
					num = num2;
				}
				bool flag2 = this.antialiasingMode == PostProcessLayer.Antialiasing.FastApproximateAntialiasing || (this.antialiasingMode == PostProcessLayer.Antialiasing.SubpixelMorphologicalAntialiasing && this.subpixelMorphologicalAntialiasing.IsSupported());
				bool flag3 = this.HasActiveEffects(PostProcessEvent.BeforeStack, context);
				bool flag4 = this.HasActiveEffects(PostProcessEvent.AfterStack, context) && !this.breakBeforeColorGrading;
				bool flag5 = (flag4 || flag2) && !this.breakBeforeColorGrading;
				if (flag3)
				{
					num = this.RenderInjectionPoint(PostProcessEvent.BeforeStack, context, "BeforeStack", num);
				}
				num = this.RenderBuiltins(context, !flag5, num, i);
				bool flag6 = false;
				if (flag4)
				{
					bool flag7 = true;
					List<PostProcessLayer.SerializedBundleRef> list;
					if (this.sortedBundles.TryGetValue(PostProcessEvent.AfterStack, out list) && Application.isPlaying && !flag2 && list.Count == 1 && list[0].bundle.CastSettings<SGPostProcessingBlur>() != null)
					{
						flag6 = true;
						flag7 = false;
						this.RenderList(list, context, "AfterStack [Modified SGBlur Final Pass]");
						if (num > -1)
						{
							command.ReleaseTemporaryRT(num);
							num = -1;
						}
					}
					if (flag7)
					{
						num = this.RenderInjectionPoint(PostProcessEvent.AfterStack, context, "AfterStack", num);
					}
				}
				if (!flag6 && flag5)
				{
					this.RenderFinalPass(context, num, i);
				}
				if (context.stereoActive)
				{
					context.source = source;
				}
			}
			if (context.stereoActive && context.numberOfEyes > 1 && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePass)
			{
				command.SetSinglePassStereo(SinglePassStereoMode.SideBySide);
				command.EnableShaderKeyword("UNITY_SINGLE_PASS_STEREO");
			}
			this.debugLayer.RenderSpecialOverlays(context);
			this.debugLayer.RenderMonitors(context);
			TextureLerper.instance.EndFrame();
			this.debugLayer.EndFrame();
			this.m_SettingsUpdateNeeded = true;
			this.m_NaNKilled = false;
		}

		// Token: 0x06000145 RID: 325 RVA: 0x0000C150 File Offset: 0x0000A350
		private int RenderInjectionPoint(PostProcessEvent evt, PostProcessRenderContext context, string marker, int releaseTargetAfterUse = -1)
		{
			int num = this.m_TargetPool.Get();
			RenderTargetIdentifier destination = context.destination;
			CommandBuffer command = context.command;
			context.GetScreenSpaceTemporaryRT(command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
			context.destination = num;
			this.RenderList(this.sortedBundles[evt], context, marker);
			context.source = num;
			context.destination = destination;
			if (releaseTargetAfterUse > -1)
			{
				command.ReleaseTemporaryRT(releaseTargetAfterUse);
			}
			return num;
		}

		// Token: 0x06000146 RID: 326 RVA: 0x0000C1CC File Offset: 0x0000A3CC
		private void RenderList(List<PostProcessLayer.SerializedBundleRef> list, PostProcessRenderContext context, string marker)
		{
			CommandBuffer command = context.command;
			command.BeginSample(marker);
			this.m_ActiveEffects.Clear();
			for (int i = 0; i < list.Count; i++)
			{
				PostProcessBundle bundle = list[i].bundle;
				if (bundle.settings.IsEnabledAndSupported(context) && (!context.isSceneView || (context.isSceneView && bundle.attribute.allowInSceneView)))
				{
					this.m_ActiveEffects.Add(bundle.renderer);
				}
			}
			int count = this.m_ActiveEffects.Count;
			if (count == 1)
			{
				this.m_ActiveEffects[0].Render(context);
			}
			else
			{
				this.m_Targets.Clear();
				this.m_Targets.Add(context.source);
				int num = this.m_TargetPool.Get();
				int num2 = this.m_TargetPool.Get();
				for (int j = 0; j < count - 1; j++)
				{
					this.m_Targets.Add((j % 2 == 0) ? num : num2);
				}
				this.m_Targets.Add(context.destination);
				context.GetScreenSpaceTemporaryRT(command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
				if (count > 2)
				{
					context.GetScreenSpaceTemporaryRT(command, num2, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
				}
				for (int k = 0; k < count; k++)
				{
					context.source = this.m_Targets[k];
					context.destination = this.m_Targets[k + 1];
					this.m_ActiveEffects[k].Render(context);
				}
				command.ReleaseTemporaryRT(num);
				if (count > 2)
				{
					command.ReleaseTemporaryRT(num2);
				}
			}
			command.EndSample(marker);
		}

		// Token: 0x06000147 RID: 327 RVA: 0x0000C37A File Offset: 0x0000A57A
		private void ApplyFlip(PostProcessRenderContext context, MaterialPropertyBlock properties)
		{
			if (context.flip && !context.isSceneView)
			{
				properties.SetVector(ShaderIDs.UVTransform, new Vector4(1f, 1f, 0f, 0f));
				return;
			}
			this.ApplyDefaultFlip(properties);
		}

		// Token: 0x06000148 RID: 328 RVA: 0x0000C3B8 File Offset: 0x0000A5B8
		private void ApplyDefaultFlip(MaterialPropertyBlock properties)
		{
			properties.SetVector(ShaderIDs.UVTransform, SystemInfo.graphicsUVStartsAtTop ? new Vector4(1f, -1f, 0f, 1f) : new Vector4(1f, 1f, 0f, 0f));
		}

		// Token: 0x06000149 RID: 329 RVA: 0x0000C40C File Offset: 0x0000A60C
		private int RenderBuiltins(PostProcessRenderContext context, bool isFinalPass, int releaseTargetAfterUse = -1, int eye = -1)
		{
			PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.uber);
			propertySheet.ClearKeywords();
			propertySheet.properties.Clear();
			context.uberSheet = propertySheet;
			context.autoExposureTexture = RuntimeUtilities.whiteTexture;
			context.bloomBufferNameID = -1;
			if (isFinalPass && context.stereoActive && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePassInstanced)
			{
				propertySheet.EnableKeyword("STEREO_INSTANCING_ENABLED");
			}
			CommandBuffer command = context.command;
			command.BeginSample("BuiltinStack");
			int num = -1;
			RenderTargetIdentifier destination = context.destination;
			if (!isFinalPass)
			{
				num = this.m_TargetPool.Get();
				RenderTextureFormat renderTextureFormat = (SGOverrides.m_bNoForcedHighPrecision ? context.sourceFormat : RenderTextureFormat.ARGBHalf);
				context.GetScreenSpaceTemporaryRT(command, num, 0, renderTextureFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
				context.destination = num;
				if (this.antialiasingMode == PostProcessLayer.Antialiasing.FastApproximateAntialiasing && !this.fastApproximateAntialiasing.keepAlpha)
				{
					propertySheet.properties.SetFloat(ShaderIDs.LumaInAlpha, 1f);
				}
			}
			int num2 = this.RenderEffect<DepthOfField>(context, true);
			int num3 = this.RenderEffect<MotionBlur>(context, true);
			if (this.ShouldGenerateLogHistogram(context))
			{
				this.m_LogHistogram.Generate(context);
			}
			this.RenderEffect<AutoExposure>(context, false);
			propertySheet.properties.SetTexture(ShaderIDs.AutoExposureTex, context.autoExposureTexture);
			this.RenderEffect<LensDistortion>(context, false);
			this.RenderEffect<ChromaticAberration>(context, false);
			this.RenderEffect<Bloom>(context, false);
			this.RenderEffect<Vignette>(context, false);
			this.RenderEffect<Grain>(context, false);
			if (!this.breakBeforeColorGrading)
			{
				this.RenderEffect<ColorGrading>(context, false);
			}
			if (isFinalPass || SGOverrides.m_bNoForcedHighPrecision)
			{
				propertySheet.EnableKeyword("FINALPASS");
				this.dithering.Render(context);
				this.ApplyFlip(context, propertySheet.properties);
			}
			else
			{
				this.ApplyDefaultFlip(propertySheet.properties);
			}
			command.BeginSample("Uber");
			if (context.stereoActive && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePassInstanced)
			{
				propertySheet.properties.SetFloat(ShaderIDs.DepthSlice, (float)eye);
				command.BlitFullscreenTriangleToTexArray(context.source, context.destination, propertySheet, 0, false, eye);
			}
			else if (isFinalPass && context.stereoActive && context.numberOfEyes > 1 && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePass)
			{
				command.BlitFullscreenTriangleToDoubleWide(context.source, context.destination, propertySheet, 0, eye);
			}
			else
			{
				command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
			}
			command.EndSample("Uber");
			context.source = context.destination;
			context.destination = destination;
			if (releaseTargetAfterUse > -1)
			{
				command.ReleaseTemporaryRT(releaseTargetAfterUse);
			}
			if (num3 > -1)
			{
				command.ReleaseTemporaryRT(num3);
			}
			if (num2 > -1)
			{
				command.ReleaseTemporaryRT(num2);
			}
			if (context.bloomBufferNameID > -1)
			{
				command.ReleaseTemporaryRT(context.bloomBufferNameID);
			}
			command.EndSample("BuiltinStack");
			return num;
		}

		// Token: 0x0600014A RID: 330 RVA: 0x0000C6C4 File Offset: 0x0000A8C4
		private void RenderFinalPass(PostProcessRenderContext context, int releaseTargetAfterUse = -1, int eye = -1)
		{
			CommandBuffer command = context.command;
			command.BeginSample("FinalPass");
			if (this.breakBeforeColorGrading)
			{
				PropertySheet propertySheet = context.propertySheets.Get(context.resources.shaders.discardAlpha);
				if (context.stereoActive && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePassInstanced)
				{
					propertySheet.EnableKeyword("STEREO_INSTANCING_ENABLED");
				}
				if (context.stereoActive && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePassInstanced)
				{
					propertySheet.properties.SetFloat(ShaderIDs.DepthSlice, (float)eye);
					command.BlitFullscreenTriangleToTexArray(context.source, context.destination, propertySheet, 0, false, eye);
				}
				else if (context.stereoActive && context.numberOfEyes > 1 && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePass)
				{
					command.BlitFullscreenTriangleToDoubleWide(context.source, context.destination, propertySheet, 0, eye);
				}
				else
				{
					command.BlitFullscreenTriangle(context.source, context.destination, propertySheet, 0, false, null);
				}
			}
			else
			{
				PropertySheet propertySheet2 = context.propertySheets.Get(context.resources.shaders.finalPass);
				propertySheet2.ClearKeywords();
				propertySheet2.properties.Clear();
				context.uberSheet = propertySheet2;
				int num = -1;
				if (context.stereoActive && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePassInstanced)
				{
					propertySheet2.EnableKeyword("STEREO_INSTANCING_ENABLED");
				}
				if (this.antialiasingMode == PostProcessLayer.Antialiasing.FastApproximateAntialiasing)
				{
					propertySheet2.EnableKeyword(this.fastApproximateAntialiasing.fastMode ? "FXAA_LOW" : "FXAA");
					if (this.fastApproximateAntialiasing.keepAlpha)
					{
						propertySheet2.EnableKeyword("FXAA_KEEP_ALPHA");
					}
				}
				else if (this.antialiasingMode == PostProcessLayer.Antialiasing.SubpixelMorphologicalAntialiasing && this.subpixelMorphologicalAntialiasing.IsSupported())
				{
					num = this.m_TargetPool.Get();
					RenderTargetIdentifier destination = context.destination;
					context.GetScreenSpaceTemporaryRT(context.command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
					context.destination = num;
					this.subpixelMorphologicalAntialiasing.Render(context);
					context.source = num;
					context.destination = destination;
				}
				this.dithering.Render(context);
				this.ApplyFlip(context, propertySheet2.properties);
				if (context.stereoActive && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePassInstanced)
				{
					propertySheet2.properties.SetFloat(ShaderIDs.DepthSlice, (float)eye);
					command.BlitFullscreenTriangleToTexArray(context.source, context.destination, propertySheet2, 0, false, eye);
				}
				else if (context.stereoActive && context.numberOfEyes > 1 && context.stereoRenderingMode == PostProcessRenderContext.StereoRenderingMode.SinglePass)
				{
					command.BlitFullscreenTriangleToDoubleWide(context.source, context.destination, propertySheet2, 0, eye);
				}
				else
				{
					command.BlitFullscreenTriangle(context.source, context.destination, propertySheet2, 0, false, null);
				}
				if (num > -1)
				{
					command.ReleaseTemporaryRT(num);
				}
			}
			if (releaseTargetAfterUse > -1)
			{
				command.ReleaseTemporaryRT(releaseTargetAfterUse);
			}
			command.EndSample("FinalPass");
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000C988 File Offset: 0x0000AB88
		private int RenderEffect<T>(PostProcessRenderContext context, bool useTempTarget = false) where T : PostProcessEffectSettings
		{
			PostProcessBundle postProcessBundle;
			if (!this.TryGetBundle<T>(out postProcessBundle))
			{
				return -1;
			}
			if (!postProcessBundle.settings.IsEnabledAndSupported(context))
			{
				return -1;
			}
			if (this.m_IsRenderingInSceneView && !postProcessBundle.attribute.allowInSceneView)
			{
				return -1;
			}
			if (!useTempTarget)
			{
				postProcessBundle.renderer.Render(context);
				return -1;
			}
			RenderTargetIdentifier destination = context.destination;
			int num = this.m_TargetPool.Get();
			context.GetScreenSpaceTemporaryRT(context.command, num, 0, context.sourceFormat, RenderTextureReadWrite.Default, FilterMode.Bilinear, 0, 0);
			context.destination = num;
			postProcessBundle.renderer.Render(context);
			context.source = num;
			context.destination = destination;
			return num;
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000CA34 File Offset: 0x0000AC34
		private bool ShouldGenerateLogHistogram(PostProcessRenderContext context)
		{
			bool flag = false;
			PostProcessBundle postProcessBundle;
			if (this.TryGetBundle<AutoExposure>(out postProcessBundle))
			{
				flag = postProcessBundle.settings.IsEnabledAndSupported(context);
			}
			bool flag2 = this.debugLayer.lightMeter.IsRequestedAndSupported(context);
			return flag || flag2;
		}

		// Token: 0x0400014D RID: 333
		public Transform volumeTrigger;

		// Token: 0x0400014E RID: 334
		public LayerMask volumeLayer;

		// Token: 0x0400014F RID: 335
		public bool stopNaNPropagation = true;

		// Token: 0x04000150 RID: 336
		public bool finalBlitToCameraTarget;

		// Token: 0x04000151 RID: 337
		public PostProcessLayer.Antialiasing antialiasingMode;

		// Token: 0x04000152 RID: 338
		public TemporalAntialiasing temporalAntialiasing;

		// Token: 0x04000153 RID: 339
		public SubpixelMorphologicalAntialiasing subpixelMorphologicalAntialiasing;

		// Token: 0x04000154 RID: 340
		public FastApproximateAntialiasing fastApproximateAntialiasing;

		// Token: 0x04000155 RID: 341
		public Fog fog;

		// Token: 0x04000156 RID: 342
		private Dithering dithering;

		// Token: 0x04000157 RID: 343
		public PostProcessDebugLayer debugLayer;

		// Token: 0x04000158 RID: 344
		[SerializeField]
		private PostProcessResources m_Resources;

		// Token: 0x04000159 RID: 345
		[Preserve]
		[SerializeField]
		private bool m_ShowToolkit;

		// Token: 0x0400015A RID: 346
		[Preserve]
		[SerializeField]
		private bool m_ShowCustomSorter;

		// Token: 0x0400015B RID: 347
		public bool breakBeforeColorGrading;

		// Token: 0x0400015C RID: 348
		[SerializeField]
		private List<PostProcessLayer.SerializedBundleRef> m_BeforeTransparentBundles;

		// Token: 0x0400015D RID: 349
		[SerializeField]
		private List<PostProcessLayer.SerializedBundleRef> m_BeforeStackBundles;

		// Token: 0x0400015E RID: 350
		[SerializeField]
		private List<PostProcessLayer.SerializedBundleRef> m_AfterStackBundles;

		// Token: 0x04000162 RID: 354
		private Dictionary<Type, PostProcessBundle> m_Bundles;

		// Token: 0x04000163 RID: 355
		private PropertySheetFactory m_PropertySheetFactory;

		// Token: 0x04000164 RID: 356
		private CommandBuffer m_LegacyCmdBufferBeforeReflections;

		// Token: 0x04000165 RID: 357
		private CommandBuffer m_LegacyCmdBufferBeforeLighting;

		// Token: 0x04000166 RID: 358
		private CommandBuffer m_LegacyCmdBufferOpaque;

		// Token: 0x04000167 RID: 359
		private CommandBuffer m_LegacyCmdBuffer;

		// Token: 0x04000168 RID: 360
		private Camera m_Camera;

		// Token: 0x04000169 RID: 361
		private PostProcessRenderContext m_CurrentContext;

		// Token: 0x0400016A RID: 362
		private LogHistogram m_LogHistogram;

		// Token: 0x0400016B RID: 363
		private bool m_SettingsUpdateNeeded = true;

		// Token: 0x0400016C RID: 364
		private bool m_IsRenderingInSceneView;

		// Token: 0x0400016D RID: 365
		private TargetPool m_TargetPool;

		// Token: 0x0400016E RID: 366
		private bool m_NaNKilled;

		// Token: 0x0400016F RID: 367
		private readonly List<PostProcessEffectRenderer> m_ActiveEffects = new List<PostProcessEffectRenderer>();

		// Token: 0x04000170 RID: 368
		private readonly List<RenderTargetIdentifier> m_Targets = new List<RenderTargetIdentifier>();

		// Token: 0x04000171 RID: 369
		private IBlitOverride m_hBlitOverride;

		// Token: 0x0200007F RID: 127
		public enum Antialiasing
		{
			// Token: 0x040002C6 RID: 710
			None,
			// Token: 0x040002C7 RID: 711
			FastApproximateAntialiasing,
			// Token: 0x040002C8 RID: 712
			SubpixelMorphologicalAntialiasing,
			// Token: 0x040002C9 RID: 713
			TemporalAntialiasing
		}

		// Token: 0x02000080 RID: 128
		[Serializable]
		public sealed class SerializedBundleRef
		{
			// Token: 0x040002CA RID: 714
			public string assemblyQualifiedName;

			// Token: 0x040002CB RID: 715
			public PostProcessBundle bundle;
		}
	}
}
