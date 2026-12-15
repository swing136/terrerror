using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using ReLogic.Utilities;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.UI;

namespace Terraria.Map
{
	// Token: 0x0200037A RID: 890
	public class PingMapLayer : IMapLayer
	{
		// Token: 0x0600275A RID: 10074 RVA: 0x00543638 File Offset: 0x00541838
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

		// Token: 0x0600275B RID: 10075 RVA: 0x00543708 File Offset: 0x00541908
		public void Add(Vector2 position)
		{
			if (this._pings.Count == this._pings.Capacity)
			{
				return;
			}
			this._pings.Add(new PingMapLayer.Ping(position));
		}

		// Token: 0x0600275C RID: 10076 RVA: 0x00543735 File Offset: 0x00541935
		public void Clear()
		{
			this._pings.Clear();
		}

		// Token: 0x04001F45 RID: 8005
		private const double PING_DURATION_IN_SECONDS = 15.0;

		// Token: 0x04001F46 RID: 8006
		private const double PING_FRAME_RATE = 10.0;

		// Token: 0x04001F47 RID: 8007
		private readonly SlotVector<PingMapLayer.Ping> _pings = new SlotVector<PingMapLayer.Ping>(100);

		// Token: 0x0200037B RID: 891
		private struct Ping
		{
			// Token: 0x0600275E RID: 10078 RVA: 0x00543757 File Offset: 0x00541957
			public Ping(Vector2 position)
			{
				this.Position = position;
				this.Time = DateTime.Now;
			}

			// Token: 0x04001F48 RID: 8008
			public readonly Vector2 Position;

			// Token: 0x04001F49 RID: 8009
			public readonly DateTime Time;
		}
	}
}
