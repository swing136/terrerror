using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;

namespace Terraria.GameContent
{
	// Token: 0x02000550 RID: 1360
	public class PlayerHeadDrawRenderTargetContent : AnOutlinedDrawRenderTargetContent
	{
		// Token: 0x060030C2 RID: 12482 RVA: 0x005BCF3A File Offset: 0x005BB13A
		public void UsePlayer(Player player)
		{
			this._player = player;
		}

		// Token: 0x060030C3 RID: 12483 RVA: 0x005BCF44 File Offset: 0x005BB144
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

		// Token: 0x040060AA RID: 24746
		private Player _player;

		// Token: 0x040060AB RID: 24747
		private readonly List<DrawData> _drawData = new List<DrawData>();

		// Token: 0x040060AC RID: 24748
		private readonly List<int> _dust = new List<int>();

		// Token: 0x040060AD RID: 24749
		private readonly List<int> _gore = new List<int>();
	}
}
