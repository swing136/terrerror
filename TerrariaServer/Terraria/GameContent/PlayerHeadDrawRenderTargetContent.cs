using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;

namespace Terraria.GameContent
{
	// Token: 0x020004F4 RID: 1268
	public class PlayerHeadDrawRenderTargetContent : AnOutlinedDrawRenderTargetContent
	{
		// Token: 0x06002F17 RID: 12055 RVA: 0x005B37A2 File Offset: 0x005B19A2
		public void UsePlayer(Player player)
		{
			this._player = player;
		}

		// Token: 0x06002F18 RID: 12056 RVA: 0x005B37AC File Offset: 0x005B19AC
		internal override void DrawTheContent(SpriteBatch spriteBatch)
		{
			if (this._player == null)
			{
				return;
			}
			if (this._player.ShouldNotDraw)
			{
				return;
			}
			this._drawData.Clear();
			this._dust.Clear();
			this._gore.Clear();
			PlayerDrawHeadSet playerDrawHeadSet = default(PlayerDrawHeadSet);
			playerDrawHeadSet.BoringSetup(this._player, this._drawData, this._dust, this._gore, (float)(this.width / 2), (float)(this.height / 2), 1f, 1f);
			PlayerDrawHeadLayers.DrawPlayer_00_BackHelmet(ref playerDrawHeadSet);
			PlayerDrawHeadLayers.DrawPlayer_01_FaceSkin(ref playerDrawHeadSet);
			PlayerDrawHeadLayers.DrawPlayer_02_DrawArmorWithFullHair(ref playerDrawHeadSet);
			PlayerDrawHeadLayers.DrawPlayer_03_HelmetHair(ref playerDrawHeadSet);
			PlayerDrawHeadLayers.DrawPlayer_04_HatsWithFullHair(ref playerDrawHeadSet);
			PlayerDrawHeadLayers.DrawPlayer_05_TallHats(ref playerDrawHeadSet);
			PlayerDrawHeadLayers.DrawPlayer_06_NormalHats(ref playerDrawHeadSet);
			PlayerDrawHeadLayers.DrawPlayer_07_JustHair(ref playerDrawHeadSet);
			PlayerDrawHeadLayers.DrawPlayer_08_FaceAcc(ref playerDrawHeadSet);
			PlayerDrawHeadLayers.DrawPlayer_RenderAllLayers(ref playerDrawHeadSet);
		}

		// Token: 0x04005F85 RID: 24453
		private Player _player;

		// Token: 0x04005F86 RID: 24454
		private readonly List<DrawData> _drawData = new List<DrawData>();

		// Token: 0x04005F87 RID: 24455
		private readonly List<int> _dust = new List<int>();

		// Token: 0x04005F88 RID: 24456
		private readonly List<int> _gore = new List<int>();
	}
}
