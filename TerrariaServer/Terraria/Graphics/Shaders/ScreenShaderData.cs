using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x02000460 RID: 1120
	public class ScreenShaderData : ShaderData
	{
		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06002AC9 RID: 10953 RVA: 0x0058D3EC File Offset: 0x0058B5EC
		public float Intensity
		{
			get
			{
				return this._uIntensity;
			}
		}

		// Token: 0x17000363 RID: 867
		// (get) Token: 0x06002ACA RID: 10954 RVA: 0x0058D3F4 File Offset: 0x0058B5F4
		public float CombinedOpacity
		{
			get
			{
				return this._uOpacity * this._globalOpacity;
			}
		}

		// Token: 0x06002ACB RID: 10955 RVA: 0x0058D404 File Offset: 0x0058B604
		public ScreenShaderData(string passName) : base(Main.ScreenShaderRef, passName)
		{
		}

		// Token: 0x06002ACC RID: 10956 RVA: 0x0058D4E0 File Offset: 0x0058B6E0
		public ScreenShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06002ACD RID: 10957 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void Update(GameTime gameTime)
		{
		}

		// Token: 0x17000364 RID: 868
		// (get) Token: 0x06002ACE RID: 10958 RVA: 0x0058D5B8 File Offset: 0x0058B7B8
		public static Vector2 UnscaledScreenPosition
		{
			get
			{
				Matrix effectMatrix = Main.GameViewMatrix.EffectMatrix;
				Matrix transformationMatrix = Main.GameViewMatrix.TransformationMatrix;
				return Main.screenPosition + new Vector2(effectMatrix.M41 - transformationMatrix.M41, effectMatrix.M42 - transformationMatrix.M42) / new Vector2(transformationMatrix.M11, transformationMatrix.M22);
			}
		}

		// Token: 0x17000365 RID: 869
		// (get) Token: 0x06002ACF RID: 10959 RVA: 0x0058D61A File Offset: 0x0058B81A
		public static Vector2 UnscaledScreenSize
		{
			get
			{
				return new Vector2((float)Main.screenWidth, (float)Main.screenHeight) / Main.GameViewMatrix.RenderZoom;
			}
		}

		// Token: 0x06002AD0 RID: 10960 RVA: 0x0058D63C File Offset: 0x0058B83C
		private void CheckCachedParameters()
		{
			if (this._effect != null && this._effect == base.Shader)
			{
				return;
			}
			this._effect = base.Shader;
			this.uColor = base.Shader.GetParameter("uColor");
			this.uOpacity = base.Shader.GetParameter("uOpacity");
			this.uSecondaryColor = base.Shader.GetParameter("uSecondaryColor");
			this.uTime = base.Shader.GetParameter("uTime");
			this.uScreenResolution = base.Shader.GetParameter("uScreenResolution");
			this.uScreenPosition = base.Shader.GetParameter("uScreenPosition");
			this.uTargetPosition = base.Shader.GetParameter("uTargetPosition");
			this.uImageOffset = base.Shader.GetParameter("uImageOffset");
			this.uSceneSize = base.Shader.GetParameter("uSceneSize");
			this.uSceneOffset = base.Shader.GetParameter("uSceneOffset");
			this.uIntensity = base.Shader.GetParameter("uIntensity");
			this.uProgress = base.Shader.GetParameter("uProgress");
			this.uDirection = base.Shader.GetParameter("uDirection");
			this.uZoom = base.Shader.GetParameter("uZoom");
			this.uMultiChunkScene = base.Shader.GetParameter("uMultiChunkScene");
			for (int i = 0; i < this.uImageSize.Length; i++)
			{
				this.uImageSize[i] = base.Shader.GetParameter("uImageSize" + i);
			}
		}

		// Token: 0x06002AD1 RID: 10961 RVA: 0x0058D7EC File Offset: 0x0058B9EC
		public override void Apply()
		{
			this.CheckCachedParameters();
			Vector2 value = new Vector2((float)Main.offScreenRange, (float)Main.offScreenRange);
			this.uColor.SetValue(this._uColor);
			this.uOpacity.SetValue(this.CombinedOpacity);
			this.uSecondaryColor.SetValue(this._uSecondaryColor);
			this.uTime.SetValue(Main.GlobalTimeWrappedHourly);
			this.uScreenResolution.SetValue(ScreenShaderData.UnscaledScreenSize);
			this.uScreenPosition.SetValue(ScreenShaderData.UnscaledScreenPosition - value);
			this.uTargetPosition.SetValue(this._uTargetPosition - value);
			this.uImageOffset.SetValue(this._uImageOffset);
			this.uSceneSize.SetValue(this._uSceneSize);
			this.uSceneOffset.SetValue(this._uSceneOffset);
			this.uIntensity.SetValue(this._uIntensity);
			this.uProgress.SetValue(this._uProgress);
			this.uDirection.SetValue(this._uDirection);
			this.uZoom.SetValue(Main.GameViewMatrix.RenderZoom);
			this.uMultiChunkScene.SetValue(ScreenShaderData.MultiChunkCapture);
			this.uImageSize[0].SetValue(this._uImageSize0);
			for (int i = 0; i < this._uAssetImages.Length; i++)
			{
				Texture2D texture2D = this._uCustomImages[i];
				if (this._uAssetImages[i] != null && this._uAssetImages[i].IsLoaded)
				{
					texture2D = this._uAssetImages[i].Value;
				}
				if (texture2D != null)
				{
					Main.graphics.GraphicsDevice.Textures[i + 1] = texture2D;
					int width = texture2D.Width;
					int height = texture2D.Height;
					if (this._samplerStates[i] != null)
					{
						Main.graphics.GraphicsDevice.SamplerStates[i + 1] = this._samplerStates[i];
					}
					else if (Utils.IsPowerOfTwo(width) && Utils.IsPowerOfTwo(height))
					{
						Main.graphics.GraphicsDevice.SamplerStates[i + 1] = SamplerState.LinearWrap;
					}
					else
					{
						Main.graphics.GraphicsDevice.SamplerStates[i + 1] = SamplerState.AnisotropicClamp;
					}
					this.uImageSize[i + 1].SetValue(new Vector2((float)width, (float)height) * this._imageScales[i]);
				}
			}
			base.Apply();
		}

		// Token: 0x06002AD2 RID: 10962 RVA: 0x0058DA4C File Offset: 0x0058BC4C
		public ScreenShaderData UseImageOffset(Vector2 offset)
		{
			this._uImageOffset = offset;
			return this;
		}

		// Token: 0x06002AD3 RID: 10963 RVA: 0x0058DA56 File Offset: 0x0058BC56
		public ScreenShaderData UseIntensity(float intensity)
		{
			this._uIntensity = intensity;
			return this;
		}

		// Token: 0x06002AD4 RID: 10964 RVA: 0x0058DA60 File Offset: 0x0058BC60
		public ScreenShaderData UseColor(float r, float g, float b)
		{
			return this.UseColor(new Vector3(r, g, b));
		}

		// Token: 0x06002AD5 RID: 10965 RVA: 0x0058DA70 File Offset: 0x0058BC70
		public ScreenShaderData UseProgress(float progress)
		{
			this._uProgress = progress;
			return this;
		}

		// Token: 0x06002AD6 RID: 10966 RVA: 0x0058DA7A File Offset: 0x0058BC7A
		public ScreenShaderData UseImage(Texture2D image, int index = 0, SamplerState samplerState = null)
		{
			this._samplerStates[index] = samplerState;
			this._uAssetImages[index] = null;
			this._uCustomImages[index] = image;
			return this;
		}

		// Token: 0x06002AD7 RID: 10967 RVA: 0x0058DA98 File Offset: 0x0058BC98
		public ScreenShaderData UseImage(string path, int index = 0, SamplerState samplerState = null)
		{
			this._uAssetImages[index] = Main.Assets.Request<Texture2D>(path, 1);
			this._uCustomImages[index] = null;
			this._samplerStates[index] = samplerState;
			return this;
		}

		// Token: 0x06002AD8 RID: 10968 RVA: 0x0058DAC1 File Offset: 0x0058BCC1
		public ScreenShaderData UseSceneSize(Vector2 size)
		{
			this._uSceneSize = size;
			return this;
		}

		// Token: 0x06002AD9 RID: 10969 RVA: 0x0058DACB File Offset: 0x0058BCCB
		public ScreenShaderData UseSceneOffset(Vector2 size)
		{
			this._uSceneOffset = size;
			return this;
		}

		// Token: 0x06002ADA RID: 10970 RVA: 0x0058DAD5 File Offset: 0x0058BCD5
		public ScreenShaderData UseImageSize0(Vector2 size)
		{
			this._uImageSize0 = size;
			return this;
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x0058DADF File Offset: 0x0058BCDF
		public ScreenShaderData UseColor(Color color)
		{
			return this.UseColor(color.ToVector3());
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x0058DAEE File Offset: 0x0058BCEE
		public ScreenShaderData UseColor(Vector3 color)
		{
			this._uColor = color;
			return this;
		}

		// Token: 0x06002ADD RID: 10973 RVA: 0x0058DAF8 File Offset: 0x0058BCF8
		public ScreenShaderData UseDirection(Vector2 direction)
		{
			this._uDirection = direction;
			return this;
		}

		// Token: 0x06002ADE RID: 10974 RVA: 0x0058DB02 File Offset: 0x0058BD02
		public ScreenShaderData UseGlobalOpacity(float opacity)
		{
			this._globalOpacity = opacity;
			return this;
		}

		// Token: 0x06002ADF RID: 10975 RVA: 0x0058DB0C File Offset: 0x0058BD0C
		public ScreenShaderData UseTargetPosition(Vector2 position)
		{
			this._uTargetPosition = position;
			return this;
		}

		// Token: 0x06002AE0 RID: 10976 RVA: 0x0058DB16 File Offset: 0x0058BD16
		public ScreenShaderData UseSecondaryColor(float r, float g, float b)
		{
			return this.UseSecondaryColor(new Vector3(r, g, b));
		}

		// Token: 0x06002AE1 RID: 10977 RVA: 0x0058DB26 File Offset: 0x0058BD26
		public ScreenShaderData UseSecondaryColor(Color color)
		{
			return this.UseSecondaryColor(color.ToVector3());
		}

		// Token: 0x06002AE2 RID: 10978 RVA: 0x0058DB35 File Offset: 0x0058BD35
		public ScreenShaderData UseSecondaryColor(Vector3 color)
		{
			this._uSecondaryColor = color;
			return this;
		}

		// Token: 0x06002AE3 RID: 10979 RVA: 0x0058DB3F File Offset: 0x0058BD3F
		public ScreenShaderData UseOpacity(float opacity)
		{
			this._uOpacity = opacity;
			return this;
		}

		// Token: 0x06002AE4 RID: 10980 RVA: 0x0058DB49 File Offset: 0x0058BD49
		public ScreenShaderData UseImageScale(Vector2 scale, int index = 0)
		{
			this._imageScales[index] = scale;
			return this;
		}

		// Token: 0x06002AE5 RID: 10981 RVA: 0x0058C663 File Offset: 0x0058A863
		public virtual ScreenShaderData GetSecondaryShader(Player player)
		{
			return this;
		}

		// Token: 0x04005BDD RID: 23517
		private Vector3 _uColor = Vector3.One;

		// Token: 0x04005BDE RID: 23518
		private Vector3 _uSecondaryColor = Vector3.One;

		// Token: 0x04005BDF RID: 23519
		private float _uOpacity = 1f;

		// Token: 0x04005BE0 RID: 23520
		private float _globalOpacity = 1f;

		// Token: 0x04005BE1 RID: 23521
		private float _uIntensity = 1f;

		// Token: 0x04005BE2 RID: 23522
		private Vector2 _uTargetPosition = Vector2.One;

		// Token: 0x04005BE3 RID: 23523
		private Vector2 _uDirection = new Vector2(0f, 1f);

		// Token: 0x04005BE4 RID: 23524
		private float _uProgress;

		// Token: 0x04005BE5 RID: 23525
		private Vector2 _uImageOffset = Vector2.Zero;

		// Token: 0x04005BE6 RID: 23526
		private Vector2 _uSceneSize;

		// Token: 0x04005BE7 RID: 23527
		private Vector2 _uSceneOffset;

		// Token: 0x04005BE8 RID: 23528
		private Vector2 _uImageSize0;

		// Token: 0x04005BE9 RID: 23529
		private Asset<Texture2D>[] _uAssetImages = new Asset<Texture2D>[3];

		// Token: 0x04005BEA RID: 23530
		private Texture2D[] _uCustomImages = new Texture2D[3];

		// Token: 0x04005BEB RID: 23531
		private SamplerState[] _samplerStates = new SamplerState[3];

		// Token: 0x04005BEC RID: 23532
		private Vector2[] _imageScales = new Vector2[]
		{
			Vector2.One,
			Vector2.One,
			Vector2.One
		};

		// Token: 0x04005BED RID: 23533
		public static bool MultiChunkCapture;

		// Token: 0x04005BEE RID: 23534
		private Effect _effect;

		// Token: 0x04005BEF RID: 23535
		private ShaderData.EffectParameter<Vector3> uColor;

		// Token: 0x04005BF0 RID: 23536
		private ShaderData.EffectParameter<float> uOpacity;

		// Token: 0x04005BF1 RID: 23537
		private ShaderData.EffectParameter<Vector3> uSecondaryColor;

		// Token: 0x04005BF2 RID: 23538
		private ShaderData.EffectParameter<float> uTime;

		// Token: 0x04005BF3 RID: 23539
		private ShaderData.EffectParameter<Vector2> uScreenResolution;

		// Token: 0x04005BF4 RID: 23540
		private ShaderData.EffectParameter<Vector2> uScreenPosition;

		// Token: 0x04005BF5 RID: 23541
		private ShaderData.EffectParameter<Vector2> uTargetPosition;

		// Token: 0x04005BF6 RID: 23542
		private ShaderData.EffectParameter<Vector2> uImageOffset;

		// Token: 0x04005BF7 RID: 23543
		private ShaderData.EffectParameter<Vector2> uSceneSize;

		// Token: 0x04005BF8 RID: 23544
		private ShaderData.EffectParameter<Vector2> uSceneOffset;

		// Token: 0x04005BF9 RID: 23545
		private ShaderData.EffectParameter<float> uIntensity;

		// Token: 0x04005BFA RID: 23546
		private ShaderData.EffectParameter<float> uProgress;

		// Token: 0x04005BFB RID: 23547
		private ShaderData.EffectParameter<Vector2> uDirection;

		// Token: 0x04005BFC RID: 23548
		private ShaderData.EffectParameter<Vector2> uZoom;

		// Token: 0x04005BFD RID: 23549
		private ShaderData.EffectParameter<Vector2>[] uImageSize = new ShaderData.EffectParameter<Vector2>[4];

		// Token: 0x04005BFE RID: 23550
		private ShaderData.EffectParameter<bool> uMultiChunkScene;
	}
}
