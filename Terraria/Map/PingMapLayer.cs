using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.UI;

namespace Terraria.Map
{
	// Token: 0x02000399 RID: 921
	public class PingMapLayer : IMapLayer
	{
		// Token: 0x0600294C RID: 10572 RVA: 0x0055F8AC File Offset: 0x0055DAAC
		public void Draw(ref MapOverlayDrawContext context, ref string text)
		{
			SpriteFrame spriteFrame = new SpriteFrame(1, 5);
			DateTime now = DateTime.Now;
			foreach (SlotVector<PingMapLayer.Ping>.ItemPair itemPair in ((IEnumerable<SlotVector<PingMapLayer.Ping>.ItemPair>)this._pings))
			{
				PingMapLayer.Ping value = itemPair.Value;
				double totalSeconds = (now - value.Time).TotalSeconds;
				int num = (int)(totalSeconds * 10.0);
				spriteFrame.CurrentRow = (byte)(num % (int)spriteFrame.RowCount);
				context.Draw(TextureAssets.MapPing.Value, value.Position, spriteFrame, Alignment.Center);
				if (totalSeconds > 15.0)
				{
					this._pings.Remove(itemPair.Id);
				}
			}
		}

		// Token: 0x0600294D RID: 10573 RVA: 0x0055F97C File Offset: 0x0055DB7C
		public void Add(Vector2 position)
		{
			if (this._pings.Count == this._pings.Capacity)
			{
				return;
			}
			this._pings.Add(new PingMapLayer.Ping(position));
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x0055F9A9 File Offset: 0x0055DBA9
		public void Clear()
		{
			this._pings.Clear();
		}

		// Token: 0x0400209E RID: 8350
		private const double PING_DURATION_IN_SECONDS = 15.0;

		// Token: 0x0400209F RID: 8351
		private const double PING_FRAME_RATE = 10.0;

		// Token: 0x040020A0 RID: 8352
		private readonly SlotVector<PingMapLayer.Ping> _pings = new SlotVector<PingMapLayer.Ping>(100);

		// Token: 0x0200039A RID: 922
		private struct Ping
		{
			// Token: 0x06002950 RID: 10576 RVA: 0x0055F9CB File Offset: 0x0055DBCB
			public Ping(Vector2 position)
			{
				this.Position = position;
				this.Time = DateTime.Now;
			}

			// Token: 0x040020A1 RID: 8353
			public readonly Vector2 Position;

			// Token: 0x040020A2 RID: 8354
			public readonly DateTime Time;
		}
	}
}
