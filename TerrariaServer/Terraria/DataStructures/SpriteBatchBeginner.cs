using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Graphics;

namespace Terraria.DataStructures
{
	// Token: 0x02000ACF RID: 2767
	public struct SpriteBatchBeginner
	{
		// Token: 0x06004FE7 RID: 20455 RVA: 0x006D5402 File Offset: 0x006D3602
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

		// Token: 0x06004FE8 RID: 20456 RVA: 0x006D5439 File Offset: 0x006D3639
		public void Begin(SpriteBatch spriteBatch)
		{
			spriteBatch.Begin(this.sortMode, this.blendState, this.samplerState, this.depthStencilState, this.rasterizerState, this.effect, this.transformMatrix);
		}

		// Token: 0x06004FE9 RID: 20457 RVA: 0x006D546B File Offset: 0x006D366B
		public void Begin(SpriteBatch spriteBatch, SpriteSortMode sortMode)
		{
			spriteBatch.Begin(sortMode, this.blendState, this.samplerState, this.depthStencilState, this.rasterizerState, this.effect, this.transformMatrix);
		}

		// Token: 0x06004FEA RID: 20458 RVA: 0x006D5498 File Offset: 0x006D3698
		public void Begin(TileBatch tileBatch)
		{
			tileBatch.Begin(this.rasterizerState, this.transformMatrix);
		}

		// Token: 0x04007733 RID: 30515
		private SpriteSortMode sortMode;

		// Token: 0x04007734 RID: 30516
		private BlendState blendState;

		// Token: 0x04007735 RID: 30517
		private SamplerState samplerState;

		// Token: 0x04007736 RID: 30518
		private DepthStencilState depthStencilState;

		// Token: 0x04007737 RID: 30519
		private RasterizerState rasterizerState;

		// Token: 0x04007738 RID: 30520
		private Effect effect;

		// Token: 0x04007739 RID: 30521
		public Matrix transformMatrix;
	}
}
