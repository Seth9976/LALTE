using System;
using System.Collections.Generic;

namespace UnityEngine.Rendering.PostProcessing
{
	// Token: 0x0200005B RID: 91
	public sealed class PostProcessRenderContext
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600016C RID: 364 RVA: 0x0000D852 File Offset: 0x0000BA52
		// (set) Token: 0x0600016D RID: 365 RVA: 0x0000D85C File Offset: 0x0000BA5C
		public Camera camera
		{
			get
			{
				return this.m_Camera;
			}
			set
			{
				this.m_Camera = value;
				this.width = this.m_Camera.pixelWidth;
				this.height = this.m_Camera.pixelHeight;
				this.m_sourceDescriptor.width = this.width;
				this.m_sourceDescriptor.height = this.height;
				this.screenWidth = this.width;
				this.screenHeight = this.height;
				this.stereoActive = false;
				this.numberOfEyes = 1;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600016E RID: 366 RVA: 0x0000D8DA File Offset: 0x0000BADA
		// (set) Token: 0x0600016F RID: 367 RVA: 0x0000D8E2 File Offset: 0x0000BAE2
		public CommandBuffer command { get; set; }

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000D8EB File Offset: 0x0000BAEB
		// (set) Token: 0x06000171 RID: 369 RVA: 0x0000D8F3 File Offset: 0x0000BAF3
		public RenderTargetIdentifier source { get; set; }

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000172 RID: 370 RVA: 0x0000D8FC File Offset: 0x0000BAFC
		// (set) Token: 0x06000173 RID: 371 RVA: 0x0000D904 File Offset: 0x0000BB04
		public RenderTargetIdentifier destination { get; set; }

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000174 RID: 372 RVA: 0x0000D90D File Offset: 0x0000BB0D
		// (set) Token: 0x06000175 RID: 373 RVA: 0x0000D915 File Offset: 0x0000BB15
		public RenderTextureFormat sourceFormat { get; set; }

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000176 RID: 374 RVA: 0x0000D91E File Offset: 0x0000BB1E
		// (set) Token: 0x06000177 RID: 375 RVA: 0x0000D926 File Offset: 0x0000BB26
		public bool flip { get; set; }

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000178 RID: 376 RVA: 0x0000D92F File Offset: 0x0000BB2F
		// (set) Token: 0x06000179 RID: 377 RVA: 0x0000D937 File Offset: 0x0000BB37
		public PostProcessResources resources { get; internal set; }

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600017A RID: 378 RVA: 0x0000D940 File Offset: 0x0000BB40
		// (set) Token: 0x0600017B RID: 379 RVA: 0x0000D948 File Offset: 0x0000BB48
		public PropertySheetFactory propertySheets { get; internal set; }

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600017C RID: 380 RVA: 0x0000D951 File Offset: 0x0000BB51
		// (set) Token: 0x0600017D RID: 381 RVA: 0x0000D959 File Offset: 0x0000BB59
		public Dictionary<string, object> userData { get; private set; }

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000D962 File Offset: 0x0000BB62
		// (set) Token: 0x0600017F RID: 383 RVA: 0x0000D96A File Offset: 0x0000BB6A
		public PostProcessDebugLayer debugLayer { get; internal set; }

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000180 RID: 384 RVA: 0x0000D973 File Offset: 0x0000BB73
		// (set) Token: 0x06000181 RID: 385 RVA: 0x0000D97B File Offset: 0x0000BB7B
		public int width { get; private set; }

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000182 RID: 386 RVA: 0x0000D984 File Offset: 0x0000BB84
		// (set) Token: 0x06000183 RID: 387 RVA: 0x0000D98C File Offset: 0x0000BB8C
		public int height { get; private set; }

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000184 RID: 388 RVA: 0x0000D995 File Offset: 0x0000BB95
		// (set) Token: 0x06000185 RID: 389 RVA: 0x0000D99D File Offset: 0x0000BB9D
		public bool stereoActive { get; private set; }

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000186 RID: 390 RVA: 0x0000D9A6 File Offset: 0x0000BBA6
		// (set) Token: 0x06000187 RID: 391 RVA: 0x0000D9AE File Offset: 0x0000BBAE
		public int xrActiveEye { get; private set; }

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000188 RID: 392 RVA: 0x0000D9B7 File Offset: 0x0000BBB7
		// (set) Token: 0x06000189 RID: 393 RVA: 0x0000D9BF File Offset: 0x0000BBBF
		public int numberOfEyes { get; private set; }

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x0600018A RID: 394 RVA: 0x0000D9C8 File Offset: 0x0000BBC8
		// (set) Token: 0x0600018B RID: 395 RVA: 0x0000D9D0 File Offset: 0x0000BBD0
		public PostProcessRenderContext.StereoRenderingMode stereoRenderingMode { get; private set; }

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600018C RID: 396 RVA: 0x0000D9D9 File Offset: 0x0000BBD9
		// (set) Token: 0x0600018D RID: 397 RVA: 0x0000D9E1 File Offset: 0x0000BBE1
		public int screenWidth { get; private set; }

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600018E RID: 398 RVA: 0x0000D9EA File Offset: 0x0000BBEA
		// (set) Token: 0x0600018F RID: 399 RVA: 0x0000D9F2 File Offset: 0x0000BBF2
		public int screenHeight { get; private set; }

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x06000190 RID: 400 RVA: 0x0000D9FB File Offset: 0x0000BBFB
		// (set) Token: 0x06000191 RID: 401 RVA: 0x0000DA03 File Offset: 0x0000BC03
		public bool isSceneView { get; internal set; }

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x06000192 RID: 402 RVA: 0x0000DA0C File Offset: 0x0000BC0C
		// (set) Token: 0x06000193 RID: 403 RVA: 0x0000DA14 File Offset: 0x0000BC14
		public PostProcessLayer.Antialiasing antialiasing { get; internal set; }

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000194 RID: 404 RVA: 0x0000DA1D File Offset: 0x0000BC1D
		// (set) Token: 0x06000195 RID: 405 RVA: 0x0000DA25 File Offset: 0x0000BC25
		public TemporalAntialiasing temporalAntialiasing { get; internal set; }

		// Token: 0x06000196 RID: 406 RVA: 0x0000DA30 File Offset: 0x0000BC30
		public void Reset()
		{
			this.m_Camera = null;
			this.width = 0;
			this.height = 0;
			this.m_sourceDescriptor = new RenderTextureDescriptor(0, 0);
			this.physicalCamera = false;
			this.stereoActive = false;
			this.xrActiveEye = 0;
			this.screenWidth = 0;
			this.screenHeight = 0;
			this.command = null;
			this.source = 0;
			this.destination = 0;
			this.sourceFormat = RenderTextureFormat.ARGB32;
			this.flip = false;
			this.resources = null;
			this.propertySheets = null;
			this.debugLayer = null;
			this.isSceneView = false;
			this.antialiasing = PostProcessLayer.Antialiasing.None;
			this.temporalAntialiasing = null;
			this.uberSheet = null;
			this.autoExposureTexture = null;
			this.logLut = null;
			this.autoExposure = null;
			this.bloomBufferNameID = -1;
			if (this.userData == null)
			{
				this.userData = new Dictionary<string, object>();
			}
			this.userData.Clear();
		}

		// Token: 0x06000197 RID: 407 RVA: 0x0000DB1A File Offset: 0x0000BD1A
		public bool IsTemporalAntialiasingActive()
		{
			return this.antialiasing == PostProcessLayer.Antialiasing.TemporalAntialiasing && !this.isSceneView && this.temporalAntialiasing.IsSupported();
		}

		// Token: 0x06000198 RID: 408 RVA: 0x0000DB3A File Offset: 0x0000BD3A
		public bool IsDebugOverlayEnabled(DebugOverlay overlay)
		{
			return this.debugLayer.debugOverlay == overlay;
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000DB4A File Offset: 0x0000BD4A
		public void PushDebugOverlay(CommandBuffer cmd, RenderTargetIdentifier source, PropertySheet sheet, int pass)
		{
			this.debugLayer.PushDebugOverlay(cmd, source, sheet, pass);
		}

		// Token: 0x0600019A RID: 410 RVA: 0x0000DB5C File Offset: 0x0000BD5C
		public RenderTextureDescriptor GetDescriptor(int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default)
		{
			RenderTextureDescriptor sourceDescriptor = this.m_sourceDescriptor;
			sourceDescriptor.depthBufferBits = depthBufferBits;
			if (colorFormat != RenderTextureFormat.Default)
			{
				sourceDescriptor.colorFormat = colorFormat;
			}
			if (readWrite == RenderTextureReadWrite.sRGB)
			{
				sourceDescriptor.sRGB = true;
			}
			else if (readWrite == RenderTextureReadWrite.Linear)
			{
				sourceDescriptor.sRGB = false;
			}
			else if (readWrite == RenderTextureReadWrite.Default)
			{
				sourceDescriptor.sRGB = QualitySettings.activeColorSpace > ColorSpace.Gamma;
			}
			return sourceDescriptor;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x0000DBB4 File Offset: 0x0000BDB4
		public void GetScreenSpaceTemporaryRT(ref RenderTextureDescriptor desc, CommandBuffer cmd, int nameID, FilterMode filter = FilterMode.Bilinear, int widthOverride = 0, int heightOverride = 0)
		{
			if (widthOverride > 0)
			{
				desc.width = widthOverride;
			}
			if (heightOverride > 0)
			{
				desc.height = heightOverride;
			}
			if (this.stereoActive && desc.dimension == TextureDimension.Tex2DArray)
			{
				desc.dimension = TextureDimension.Tex2D;
			}
			cmd.GetTemporaryRT(nameID, desc, filter);
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000DC04 File Offset: 0x0000BE04
		public void GetScreenSpaceTemporaryRT(CommandBuffer cmd, int nameID, int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default, FilterMode filter = FilterMode.Bilinear, int widthOverride = 0, int heightOverride = 0)
		{
			RenderTextureDescriptor descriptor = this.GetDescriptor(depthBufferBits, colorFormat, readWrite);
			if (widthOverride > 0)
			{
				descriptor.width = widthOverride;
			}
			if (heightOverride > 0)
			{
				descriptor.height = heightOverride;
			}
			if (this.stereoActive && descriptor.dimension == TextureDimension.Tex2DArray)
			{
				descriptor.dimension = TextureDimension.Tex2D;
			}
			cmd.GetTemporaryRT(nameID, descriptor, filter);
		}

		// Token: 0x0600019D RID: 413 RVA: 0x0000DC60 File Offset: 0x0000BE60
		public RenderTexture GetScreenSpaceTemporaryRT(int depthBufferBits = 0, RenderTextureFormat colorFormat = RenderTextureFormat.Default, RenderTextureReadWrite readWrite = RenderTextureReadWrite.Default, int widthOverride = 0, int heightOverride = 0)
		{
			RenderTextureDescriptor descriptor = this.GetDescriptor(depthBufferBits, colorFormat, readWrite);
			if (widthOverride > 0)
			{
				descriptor.width = widthOverride;
			}
			if (heightOverride > 0)
			{
				descriptor.height = heightOverride;
			}
			return RenderTexture.GetTemporary(descriptor);
		}

		// Token: 0x0400017C RID: 380
		private Camera m_Camera;

		// Token: 0x04000191 RID: 401
		internal PropertySheet uberSheet;

		// Token: 0x04000192 RID: 402
		internal Texture autoExposureTexture;

		// Token: 0x04000193 RID: 403
		internal LogHistogram logHistogram;

		// Token: 0x04000194 RID: 404
		internal Texture logLut;

		// Token: 0x04000195 RID: 405
		internal AutoExposure autoExposure;

		// Token: 0x04000196 RID: 406
		internal int bloomBufferNameID;

		// Token: 0x04000197 RID: 407
		internal bool physicalCamera;

		// Token: 0x04000198 RID: 408
		private RenderTextureDescriptor m_sourceDescriptor;

		// Token: 0x02000088 RID: 136
		public enum StereoRenderingMode
		{
			// Token: 0x040002D8 RID: 728
			MultiPass,
			// Token: 0x040002D9 RID: 729
			SinglePass,
			// Token: 0x040002DA RID: 730
			SinglePassInstanced,
			// Token: 0x040002DB RID: 731
			SinglePassMultiview
		}
	}
}
