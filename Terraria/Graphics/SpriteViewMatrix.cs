using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Terraria.Graphics
{
	// Token: 0x02000464 RID: 1124
	public class SpriteViewMatrix
	{
		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x06002BC0 RID: 11200 RVA: 0x00597174 File Offset: 0x00595374
		// (set) Token: 0x06002BC1 RID: 11201 RVA: 0x0059717C File Offset: 0x0059537C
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

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06002BC2 RID: 11202 RVA: 0x0059719A File Offset: 0x0059539A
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

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06002BC3 RID: 11203 RVA: 0x005971B0 File Offset: 0x005953B0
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

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06002BC4 RID: 11204 RVA: 0x005971C6 File Offset: 0x005953C6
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

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06002BC5 RID: 11205 RVA: 0x005971DC File Offset: 0x005953DC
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

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06002BC6 RID: 11206 RVA: 0x005971F2 File Offset: 0x005953F2
		public Vector2 RenderZoom
		{
			get
			{
				return new Vector2(this.ZoomMatrix.M11, this.ZoomMatrix.M22);
			}
		}

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x06002BC7 RID: 11207 RVA: 0x0059720F File Offset: 0x0059540F
		// (set) Token: 0x06002BC8 RID: 11208 RVA: 0x00597217 File Offset: 0x00595417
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

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x06002BC9 RID: 11209 RVA: 0x00597230 File Offset: 0x00595430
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

		// Token: 0x06002BCA RID: 11210 RVA: 0x00597248 File Offset: 0x00595448
		public SpriteViewMatrix(GraphicsDevice graphicsDevice)
		{
			this._graphicsDevice = graphicsDevice;
		}

		// Token: 0x06002BCB RID: 11211 RVA: 0x005972A0 File Offset: 0x005954A0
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

		// Token: 0x06002BCC RID: 11212 RVA: 0x00597498 File Offset: 0x00595698
		public void SetViewportOverride(Viewport viewport)
		{
			this._viewport = viewport;
			this._overrideSystemViewport = true;
		}

		// Token: 0x06002BCD RID: 11213 RVA: 0x005974A8 File Offset: 0x005956A8
		public void ClearViewportOverride()
		{
			this._overrideSystemViewport = false;
		}

		// Token: 0x06002BCE RID: 11214 RVA: 0x005974B4 File Offset: 0x005956B4
		private bool ShouldRebuild()
		{
			return this._needsRebuild || (!this._overrideSystemViewport && !this._graphicsDevice.IsDisposed && (this._graphicsDevice.Viewport.Width != this._viewport.Width || this._graphicsDevice.Viewport.Height != this._viewport.Height));
		}

		// Token: 0x04005C55 RID: 23637
		private Vector2 _zoom = Vector2.One;

		// Token: 0x04005C56 RID: 23638
		private Vector2 _translation = Vector2.Zero;

		// Token: 0x04005C57 RID: 23639
		private Matrix _zoomMatrix = Matrix.Identity;

		// Token: 0x04005C58 RID: 23640
		private Matrix _transformationMatrix = Matrix.Identity;

		// Token: 0x04005C59 RID: 23641
		private Matrix _normalizedTransformationMatrix = Matrix.Identity;

		// Token: 0x04005C5A RID: 23642
		private SpriteEffects _effects;

		// Token: 0x04005C5B RID: 23643
		private Matrix _effectMatrix;

		// Token: 0x04005C5C RID: 23644
		private GraphicsDevice _graphicsDevice;

		// Token: 0x04005C5D RID: 23645
		private Viewport _viewport;

		// Token: 0x04005C5E RID: 23646
		private bool _overrideSystemViewport;

		// Token: 0x04005C5F RID: 23647
		private bool _needsRebuild = true;

		// Token: 0x04005C60 RID: 23648
		private const float PixelPerfectOffset = 0.00390625f;

		// Token: 0x04005C61 RID: 23649
		private const float PixelPerfectSafeZoomLevelStep = 0.0078125f;
	}
}
