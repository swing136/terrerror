using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.Graphics;

namespace Terraria.GameContent.Drawing
{
	// Token: 0x02000906 RID: 2310
	public class TileDrawingBase
	{
		// Token: 0x06004752 RID: 18258 RVA: 0x006841C9 File Offset: 0x006823C9
		public void Begin(RasterizerState rasterizer, Matrix transformation)
		{
			this.batchBeginner = new SpriteBatchBeginner(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState, DepthStencilState.None, rasterizer, null, transformation);
			this.batchBeginner.Begin(Main.tileBatch);
			this.batchBeginner.Begin(Main.spriteBatch);
		}

		// Token: 0x06004753 RID: 18259 RVA: 0x0068420C File Offset: 0x0068240C
		public void End()
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			int num = Main.tileBatch.End();
			num += Main.spriteBatch.PendingDrawCallCount();
			Main.spriteBatch.End();
			this.DrawCallLogData.Add(num);
			this.FlushLogData.AddTime(fromTimestamp);
		}

		// Token: 0x06004754 RID: 18260 RVA: 0x0068425C File Offset: 0x0068245C
		public void RestartLayeredBatch()
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			int value = Main.tileBatch.Restart();
			this.DrawCallLogData.Add(value);
			this.FlushLogData.AddTime(fromTimestamp);
		}

		// Token: 0x06004755 RID: 18261 RVA: 0x00684294 File Offset: 0x00682494
		public void RestartSpriteBatch()
		{
			TimeLogger.StartTimestamp fromTimestamp = TimeLogger.Start();
			int value = Main.spriteBatch.PendingDrawCallCount();
			Main.spriteBatch.End();
			this.batchBeginner.Begin(Main.spriteBatch);
			this.DrawCallLogData.Add(value);
			this.FlushLogData.AddTime(fromTimestamp);
		}

		// Token: 0x040071C0 RID: 29120
		public static bool DrawOwnBlacks = true;

		// Token: 0x040071C1 RID: 29121
		protected TimeLogger.TimeLogData FlushLogData;

		// Token: 0x040071C2 RID: 29122
		protected TimeLogger.TimeLogData DrawCallLogData;

		// Token: 0x040071C3 RID: 29123
		private SpriteBatchBeginner batchBeginner;
	}
}
