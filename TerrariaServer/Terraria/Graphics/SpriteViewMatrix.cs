using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics
{
	// Token: 0x02000451 RID: 1105
	public class SpriteViewMatrix
	{
		// Token: 0x17000355 RID: 853
		// (get) Token: 0x06002A46 RID: 10822 RVA: 0x0058A684 File Offset: 0x00588884
		// (set) Token: 0x06002A47 RID: 10823 RVA: 0x0058A68C File Offset: 0x0058888C
		public Vector2 Zoom
		{
			get
			{
				return this._zoom;
			}
			set
			{
				if (this._zoom != value)
				{
					this._zoom = value;
					this._needsRebuild = true;
				}
			}
		}

		// Token: 0x17000356 RID: 854
		// (get) Token: 0x06002A48 RID: 10824 RVA: 0x0058A6AA File Offset: 0x005888AA
		public Vector2 Translation
		{
			get
			{
				if (this.ShouldRebuild())
				{
					this.Rebuild();
				}
				return this._translation;
			}
		}

		// Token: 0x17000357 RID: 855
		// (get) Token: 0x06002A49 RID: 10825 RVA: 0x0058A6C0 File Offset: 0x005888C0
		public Matrix ZoomMatrix
		{
			get
			{
				if (this.ShouldRebuild())
				{
					this.Rebuild();
				}
				return this._zoomMatrix;
			}
		}

		// Token: 0x17000358 RID: 856
		// (get) Token: 0x06002A4A RID: 10826 RVA: 0x0058A6D6 File Offset: 0x005888D6
		public Matrix TransformationMatrix
		{
			get
			{
				if (this.ShouldRebuild())
				{
					this.Rebuild();
				}
				return this._transformationMatrix;
			}
		}

		// Token: 0x17000359 RID: 857
		// (get) Token: 0x06002A4B RID: 10827 RVA: 0x0058A6EC File Offset: 0x005888EC
		public Matrix NormalizedTransformationMatrix
		{
			get
			{
				if (this.ShouldRebuild())
				{
					this.Rebuild();
				}
				return this._normalizedTransformationMatrix;
			}
		}

		// Token: 0x1700035A RID: 858
		// (get) Token: 0x06002A4C RID: 10828 RVA: 0x0058A702 File Offset: 0x00588902
		public Vector2 RenderZoom
		{
			get
			{
				return new Vector2(this.ZoomMatrix.M11, this.ZoomMatrix.M22);
			}
		}

		// Token: 0x1700035B RID: 859
		// (get) Token: 0x06002A4D RID: 10829 RVA: 0x0058A71F File Offset: 0x0058891F
		// (set) Token: 0x06002A4E RID: 10830 RVA: 0x0058A727 File Offset: 0x00588927
		public SpriteEffects Effects
		{
			get
			{
				return this._effects;
			}
			set
			{
				if (this._effects != value)
				{
					this._effects = value;
					this._needsRebuild = true;
				}
			}
		}

		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06002A4F RID: 10831 RVA: 0x0058A740 File Offset: 0x00588940
		public Matrix EffectMatrix
		{
			get
			{
				if (this.ShouldRebuild())
				{
					this.Rebuild();
				}
				return this._effectMatrix;
			}
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x0058A758 File Offset: 0x00588958
		public SpriteViewMatrix(GraphicsDevice graphicsDevice)
		{
			this._graphicsDevice = graphicsDevice;
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x0058A7B0 File Offset: 0x005889B0
		private void Rebuild()
		{
			if (!this._overrideSystemViewport)
			{
				this._viewport = this._graphicsDevice.Viewport;
			}
			Vector2 vector = new Vector2((float)this._viewport.Width, (float)this._viewport.Height);
			Matrix matrix = Matrix.Identity;
			if ((this._effects & SpriteEffects.FlipHorizontally) != SpriteEffects.None)
			{
				matrix *= Matrix.CreateScale(-1f, 1f, 1f) * Matrix.CreateTranslation(vector.X, 0f, 0f);
			}
			if ((this._effects & SpriteEffects.FlipVertically) != SpriteEffects.None)
			{
				matrix *= Matrix.CreateScale(1f, -1f, 1f) * Matrix.CreateTranslation(0f, vector.Y, 0f);
			}
			Vector2 vector2 = Utils.Round(this._zoom / 0.0078125f) * 0.0078125f;
			Vector2 value = vector * 0.5f;
			Vector2 vector3 = Utils.Round(value - value / vector2);
			Matrix matrix2 = Matrix.CreateOrthographicOffCenter(0f, vector.X, vector.Y, 0f, 0f, 1f);
			this._translation = vector3;
			this._zoomMatrix = Matrix.CreateTranslation(-vector3.X, -vector3.Y, 0f) * Matrix.CreateScale(vector2.X, vector2.Y, 1f);
			this._effectMatrix = matrix;
			this._transformationMatrix = matrix * this._zoomMatrix;
			Matrix matrix3 = Matrix.CreateTranslation(0.00390625f, 0.00390625f, 0f);
			this._transformationMatrix *= matrix3;
			Matrix matrix4 = Matrix.CreateTranslation(-0.5f, -0.5f, 0f);
			this._normalizedTransformationMatrix = Matrix.Invert(matrix) * this._zoomMatrix * matrix3 * matrix4 * matrix2;
			this._needsRebuild = false;
		}

		// Token: 0x06002A52 RID: 10834 RVA: 0x0058A9A8 File Offset: 0x00588BA8
		public void SetViewportOverride(Viewport viewport)
		{
			this._viewport = viewport;
			this._overrideSystemViewport = true;
		}

		// Token: 0x06002A53 RID: 10835 RVA: 0x0058A9B8 File Offset: 0x00588BB8
		public void ClearViewportOverride()
		{
			this._overrideSystemViewport = false;
		}

		// Token: 0x06002A54 RID: 10836 RVA: 0x0058A9C4 File Offset: 0x00588BC4
		private bool ShouldRebuild()
		{
			return this._needsRebuild || (!this._overrideSystemViewport && !this._graphicsDevice.IsDisposed && (this._graphicsDevice.Viewport.Width != this._viewport.Width || this._graphicsDevice.Viewport.Height != this._viewport.Height));
		}

		// Token: 0x04005B50 RID: 23376
		private Vector2 _zoom = Vector2.One;

		// Token: 0x04005B51 RID: 23377
		private Vector2 _translation = Vector2.Zero;

		// Token: 0x04005B52 RID: 23378
		private Matrix _zoomMatrix = Matrix.Identity;

		// Token: 0x04005B53 RID: 23379
		private Matrix _transformationMatrix = Matrix.Identity;

		// Token: 0x04005B54 RID: 23380
		private Matrix _normalizedTransformationMatrix = Matrix.Identity;

		// Token: 0x04005B55 RID: 23381
		private SpriteEffects _effects;

		// Token: 0x04005B56 RID: 23382
		private Matrix _effectMatrix;

		// Token: 0x04005B57 RID: 23383
		private GraphicsDevice _graphicsDevice;

		// Token: 0x04005B58 RID: 23384
		private Viewport _viewport;

		// Token: 0x04005B59 RID: 23385
		private bool _overrideSystemViewport;

		// Token: 0x04005B5A RID: 23386
		private bool _needsRebuild = true;

		// Token: 0x04005B5B RID: 23387
		private const float PixelPerfectOffset = 0.00390625f;

		// Token: 0x04005B5C RID: 23388
		private const float PixelPerfectSafeZoomLevelStep = 0.0078125f;
	}
}
