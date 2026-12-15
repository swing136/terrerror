using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.Graphics;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x020008DC RID: 2268
	public class TileDrawingBase
	{
		// Token: 0x06004666 RID: 18022 RVA: 0x00665B39 File Offset: 0x00663D39
		public void Begin(RasterizerState rasterizer, Matrix transformation)
		{
			this.batchBeginner = new SpriteBatchBeginner(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, rasterizer, null, transformation);
			this.batchBeginner.Begin(Main.tileBatch);
			this.batchBeginner.Begin(Main.spriteBatch);
		}

		// Token: 0x06004667 RID: 18023 RVA: 0x00665B7C File Offset: 0x00663D7C
		public void End()
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			int num = Main.tileBatch.End();
			num += Main.spriteBatch.PendingDrawCallCount();
			Main.spriteBatch.End();
			this.DrawCallLogData.Add(num);
			this.FlushLogData.AddTime(fromTimestamp);
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x00665BCC File Offset: 0x00663DCC
		public void RestartLayeredBatch()
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			int value = Main.tileBatch.Restart();
			this.DrawCallLogData.Add(value);
			this.FlushLogData.AddTime(fromTimestamp);
		}

		// Token: 0x06004669 RID: 18025 RVA: 0x00665C04 File Offset: 0x00663E04
		public void RestartSpriteBatch()
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			int value = Main.spriteBatch.PendingDrawCallCount();
			Main.spriteBatch.End();
			this.batchBeginner.Begin(Main.spriteBatch);
			this.DrawCallLogData.Add(value);
			this.FlushLogData.AddTime(fromTimestamp);
		}

		// Token: 0x0400707D RID: 28797
		public static bool DrawOwnBlacks = true;

		// Token: 0x0400707E RID: 28798
		protected TimeLogger.TimeLogData FlushLogData;

		// Token: 0x0400707F RID: 28799
		protected TimeLogger.TimeLogData DrawCallLogData;

		// Token: 0x04007080 RID: 28800
		private SpriteBatchBeginner batchBeginner;
	}
}
