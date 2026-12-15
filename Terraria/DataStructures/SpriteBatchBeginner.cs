using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics;

namespace Terraria.DataStructures
{
	// Token: 0x02000AA4 RID: 2724
	public struct SpriteBatchBeginner
	{
		// Token: 0x06004FBC RID: 20412 RVA: 0x006D6C94 File Offset: 0x006D4E94
		public SpriteBatchBeginner(SpriteSortMode sortMode, BlendState blendState, SamplerState samplerState, DepthStencilState depthStencilState, RasterizerState rasterizerState, Effect effect, Matrix transformMatrix)
		{
			this.sortMode = sortMode;
			this.blendState = blendState;
			this.samplerState = samplerState;
			this.depthStencilState = depthStencilState;
			this.rasterizerState = rasterizerState;
			this.effect = effect;
			this.transformMatrix = transformMatrix;
		}

		// Token: 0x06004FBD RID: 20413 RVA: 0x006D6CCB File Offset: 0x006D4ECB
		public void Begin(SpriteBatch spriteBatch)
		{
			spriteBatch.Begin(this.sortMode, this.blendState, this.samplerState, this.depthStencilState, this.rasterizerState, this.effect, this.transformMatrix);
		}

		// Token: 0x06004FBE RID: 20414 RVA: 0x006D6CFD File Offset: 0x006D4EFD
		public void Begin(SpriteBatch spriteBatch, SpriteSortMode sortMode)
		{
			spriteBatch.Begin(sortMode, this.blendState, this.samplerState, this.depthStencilState, this.rasterizerState, this.effect, this.transformMatrix);
		}

		// Token: 0x06004FBF RID: 20415 RVA: 0x006D6D2A File Offset: 0x006D4F2A
		public void Begin(TileBatch tileBatch)
		{
			tileBatch.Begin(this.rasterizerState, this.transformMatrix);
		}

		// Token: 0x040076E5 RID: 30437
		private SpriteSortMode sortMode;

		// Token: 0x040076E6 RID: 30438
		private BlendState blendState;

		// Token: 0x040076E7 RID: 30439
		private SamplerState samplerState;

		// Token: 0x040076E8 RID: 30440
		private DepthStencilState depthStencilState;

		// Token: 0x040076E9 RID: 30441
		private RasterizerState rasterizerState;

		// Token: 0x040076EA RID: 30442
		private Effect effect;

		// Token: 0x040076EB RID: 30443
		public Matrix transformMatrix;
	}
}
