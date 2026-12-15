using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000097 RID: 151
	internal class SpriteEffect : Effect
	{
		// Token: 0x060012A9 RID: 4777 RVA: 0x0002BFB4 File Offset: 0x0002A1B4
		public SpriteEffect(GraphicsDevice device) : base(device, Resources.SpriteEffect)
		{
			this.CacheEffectParameters();
		}

		// Token: 0x060012AA RID: 4778 RVA: 0x0002BFC8 File Offset: 0x0002A1C8
		protected SpriteEffect(SpriteEffect cloneSource) : base(cloneSource)
		{
			this.CacheEffectParameters();
		}

		// Token: 0x060012AB RID: 4779 RVA: 0x0002BFD7 File Offset: 0x0002A1D7
		public override Effect Clone()
		{
			return new SpriteEffect(this);
		}

		// Token: 0x060012AC RID: 4780 RVA: 0x0002BFDF File Offset: 0x0002A1DF
		private void CacheEffectParameters()
		{
			this.matrixParam = base.Parameters["MatrixTransform"];
		}

		// Token: 0x060012AD RID: 4781 RVA: 0x0002BFF8 File Offset: 0x0002A1F8
		protected internal override void OnApply()
		{
			Viewport viewport = base.GraphicsDevice.Viewport;
			Matrix matrix = Matrix.CreateOrthographicOffCenter(0f, (float)viewport.Width, (float)viewport.Height, 0f, 0f, 1f);
			Matrix matrix2 = Matrix.CreateTranslation(-0.5f, -0.5f, 0f);
			this.matrixParam.SetValue(matrix2 * matrix);
		}

		// Token: 0x040008B1 RID: 2225
		private EffectParameter matrixParam;
	}
}
