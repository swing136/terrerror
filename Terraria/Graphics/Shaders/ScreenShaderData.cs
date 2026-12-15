using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;

namespace Terraria.Graphics.Shaders
{
	// Token: 0x02000482 RID: 1154
	public class ScreenShaderData : ShaderData
	{
		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06002C95 RID: 11413 RVA: 0x0059DEEC File Offset: 0x0059C0EC
		public float Intensity
		{
			get
			{
				return this._uIntensity;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06002C96 RID: 11414 RVA: 0x0059DEF4 File Offset: 0x0059C0F4
		public float CombinedOpacity
		{
			get
			{
				return this._uOpacity * this._globalOpacity;
			}
		}

		// Token: 0x06002C97 RID: 11415 RVA: 0x0059DF04 File Offset: 0x0059C104
		public ScreenShaderData(string passName) : base(Main.ScreenShaderRef, passName)
		{
		}

		// Token: 0x06002C98 RID: 11416 RVA: 0x0059DFE0 File Offset: 0x0059C1E0
		public ScreenShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06002C99 RID: 11417 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void Update(GameTime gameTime)
		{
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06002C9A RID: 11418 RVA: 0x0059E0B8 File Offset: 0x0059C2B8
		public static Vector2 UnscaledScreenPosition
		{
			get
			{
				Matrix effectMatrix = Main.GameViewMatrix.EffectMatrix;
				Matrix transformationMatrix = Main.GameViewMatrix.TransformationMatrix;
				return Main.screenPosition + new Vector2(effectMatrix.M41 - transformationMatrix.M41, effectMatrix.M42 - transformationMatrix.M42) / new Vector2(transformationMatrix.M11, transformationMatrix.M22);
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06002C9B RID: 11419 RVA: 0x0059E11A File Offset: 0x0059C31A
		public static Vector2 UnscaledScreenSize
		{
			get
			{
				return new Vector2((float)Main.screenWidth, (float)Main.screenHeight) / Main.GameViewMatrix.RenderZoom;
			}
		}

		// Token: 0x06002C9C RID: 11420 RVA: 0x0059E13C File Offset: 0x0059C33C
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

		// Token: 0x06002C9D RID: 11421 RVA: 0x0059E2EC File Offset: 0x0059C4EC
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

		// Token: 0x06002C9E RID: 11422 RVA: 0x0059E54C File Offset: 0x0059C74C
		public ScreenShaderData UseImageOffset(Vector2 offset)
		{
			this._uImageOffset = offset;
			return this;
		}

		// Token: 0x06002C9F RID: 11423 RVA: 0x0059E556 File Offset: 0x0059C756
		public ScreenShaderData UseIntensity(float intensity)
		{
			this._uIntensity = intensity;
			return this;
		}

		// Token: 0x06002CA0 RID: 11424 RVA: 0x0059E560 File Offset: 0x0059C760
		public ScreenShaderData UseColor(float r, float g, float b)
		{
			return this.UseColor(new Vector3(r, g, b));
		}

		// Token: 0x06002CA1 RID: 11425 RVA: 0x0059E570 File Offset: 0x0059C770
		public ScreenShaderData UseProgress(float progress)
		{
			this._uProgress = progress;
			return this;
		}

		// Token: 0x06002CA2 RID: 11426 RVA: 0x0059E57A File Offset: 0x0059C77A
		public ScreenShaderData UseImage(Texture2D image, int index = 0, SamplerState samplerState = null)
		{
			this._samplerStates[index] = samplerState;
			this._uAssetImages[index] = null;
			this._uCustomImages[index] = image;
			return this;
		}

		// Token: 0x06002CA3 RID: 11427 RVA: 0x0059E598 File Offset: 0x0059C798
		public ScreenShaderData UseImage(string path, int index = 0, SamplerState samplerState = null)
		{
			this._uAssetImages[index] = Main.Assets.Request<Texture2D>(path, 1);
			this._uCustomImages[index] = null;
			this._samplerStates[index] = samplerState;
			return this;
		}

		// Token: 0x06002CA4 RID: 11428 RVA: 0x0059E5C1 File Offset: 0x0059C7C1
		public ScreenShaderData UseSceneSize(Vector2 size)
		{
			this._uSceneSize = size;
			return this;
		}

		// Token: 0x06002CA5 RID: 11429 RVA: 0x0059E5CB File Offset: 0x0059C7CB
		public ScreenShaderData UseSceneOffset(Vector2 size)
		{
			this._uSceneOffset = size;
			return this;
		}

		// Token: 0x06002CA6 RID: 11430 RVA: 0x0059E5D5 File Offset: 0x0059C7D5
		public ScreenShaderData UseImageSize0(Vector2 size)
		{
			this._uImageSize0 = size;
			return this;
		}

		// Token: 0x06002CA7 RID: 11431 RVA: 0x0059E5DF File Offset: 0x0059C7DF
		public ScreenShaderData UseColor(Color color)
		{
			return this.UseColor(color.ToVector3());
		}

		// Token: 0x06002CA8 RID: 11432 RVA: 0x0059E5EE File Offset: 0x0059C7EE
		public ScreenShaderData UseColor(Vector3 color)
		{
			this._uColor = color;
			return this;
		}

		// Token: 0x06002CA9 RID: 11433 RVA: 0x0059E5F8 File Offset: 0x0059C7F8
		public ScreenShaderData UseDirection(Vector2 direction)
		{
			this._uDirection = direction;
			return this;
		}

		// Token: 0x06002CAA RID: 11434 RVA: 0x0059E602 File Offset: 0x0059C802
		public ScreenShaderData UseGlobalOpacity(float opacity)
		{
			this._globalOpacity = opacity;
			return this;
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x0059E60C File Offset: 0x0059C80C
		public ScreenShaderData UseTargetPosition(Vector2 position)
		{
			this._uTargetPosition = position;
			return this;
		}

		// Token: 0x06002CAC RID: 11436 RVA: 0x0059E616 File Offset: 0x0059C816
		public ScreenShaderData UseSecondaryColor(float r, float g, float b)
		{
			return this.UseSecondaryColor(new Vector3(r, g, b));
		}

		// Token: 0x06002CAD RID: 11437 RVA: 0x0059E626 File Offset: 0x0059C826
		public ScreenShaderData UseSecondaryColor(Color color)
		{
			return this.UseSecondaryColor(color.ToVector3());
		}

		// Token: 0x06002CAE RID: 11438 RVA: 0x0059E635 File Offset: 0x0059C835
		public ScreenShaderData UseSecondaryColor(Vector3 color)
		{
			this._uSecondaryColor = color;
			return this;
		}

		// Token: 0x06002CAF RID: 11439 RVA: 0x0059E63F File Offset: 0x0059C83F
		public ScreenShaderData UseOpacity(float opacity)
		{
			this._uOpacity = opacity;
			return this;
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x0059E649 File Offset: 0x0059C849
		public ScreenShaderData UseImageScale(Vector2 scale, int index = 0)
		{
			this._imageScales[index] = scale;
			return this;
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x0059DB02 File Offset: 0x0059BD02
		public virtual ScreenShaderData GetSecondaryShader(Player player)
		{
			return this;
		}

		// Token: 0x04005D3A RID: 23866
		private Vector3 _uColor = Vector3.One;

		// Token: 0x04005D3B RID: 23867
		private Vector3 _uSecondaryColor = Vector3.One;

		// Token: 0x04005D3C RID: 23868
		private float _uOpacity = 1f;

		// Token: 0x04005D3D RID: 23869
		private float _globalOpacity = 1f;

		// Token: 0x04005D3E RID: 23870
		private float _uIntensity = 1f;

		// Token: 0x04005D3F RID: 23871
		private Vector2 _uTargetPosition = Vector2.One;

		// Token: 0x04005D40 RID: 23872
		private Vector2 _uDirection = new Vector2(0f, 1f);

		// Token: 0x04005D41 RID: 23873
		private float _uProgress;

		// Token: 0x04005D42 RID: 23874
		private Vector2 _uImageOffset = Vector2.Zero;

		// Token: 0x04005D43 RID: 23875
		private Vector2 _uSceneSize;

		// Token: 0x04005D44 RID: 23876
		private Vector2 _uSceneOffset;

		// Token: 0x04005D45 RID: 23877
		private Vector2 _uImageSize0;

		// Token: 0x04005D46 RID: 23878
		private Asset<Texture2D>[] _uAssetImages = new Asset<Texture2D>[3];

		// Token: 0x04005D47 RID: 23879
		private Texture2D[] _uCustomImages = new Texture2D[3];

		// Token: 0x04005D48 RID: 23880
		private SamplerState[] _samplerStates = new SamplerState[3];

		// Token: 0x04005D49 RID: 23881
		private Vector2[] _imageScales = new Vector2[]
		{
			Vector2.One,
			Vector2.One,
			Vector2.One
		};

		// Token: 0x04005D4A RID: 23882
		public static bool MultiChunkCapture;

		// Token: 0x04005D4B RID: 23883
		private Effect _effect;

		// Token: 0x04005D4C RID: 23884
		private ShaderData.EffectParameter<Vector3> uColor;

		// Token: 0x04005D4D RID: 23885
		private ShaderData.EffectParameter<float> uOpacity;

		// Token: 0x04005D4E RID: 23886
		private ShaderData.EffectParameter<Vector3> uSecondaryColor;

		// Token: 0x04005D4F RID: 23887
		private ShaderData.EffectParameter<float> uTime;

		// Token: 0x04005D50 RID: 23888
		private ShaderData.EffectParameter<Vector2> uScreenResolution;

		// Token: 0x04005D51 RID: 23889
		private ShaderData.EffectParameter<Vector2> uScreenPosition;

		// Token: 0x04005D52 RID: 23890
		private ShaderData.EffectParameter<Vector2> uTargetPosition;

		// Token: 0x04005D53 RID: 23891
		private ShaderData.EffectParameter<Vector2> uImageOffset;

		// Token: 0x04005D54 RID: 23892
		private ShaderData.EffectParameter<Vector2> uSceneSize;

		// Token: 0x04005D55 RID: 23893
		private ShaderData.EffectParameter<Vector2> uSceneOffset;

		// Token: 0x04005D56 RID: 23894
		private ShaderData.EffectParameter<float> uIntensity;

		// Token: 0x04005D57 RID: 23895
		private ShaderData.EffectParameter<float> uProgress;

		// Token: 0x04005D58 RID: 23896
		private ShaderData.EffectParameter<Vector2> uDirection;

		// Token: 0x04005D59 RID: 23897
		private ShaderData.EffectParameter<Vector2> uZoom;

		// Token: 0x04005D5A RID: 23898
		private ShaderData.EffectParameter<Vector2>[] uImageSize = new ShaderData.EffectParameter<Vector2>[4];

		// Token: 0x04005D5B RID: 23899
		private ShaderData.EffectParameter<bool> uMultiChunkScene;
	}
}
