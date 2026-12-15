using System;
using System.IO;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000A99 RID: 2713
	public class NPCFollowState
	{
		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06004F86 RID: 20358 RVA: 0x006D6599 File Offset: 0x006D4799
		public Vector2 BreadcrumbPosition
		{
			get
			{
				return this._floorBreadcrumb;
			}
		}

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x06004F87 RID: 20359 RVA: 0x006D65A1 File Offset: 0x006D47A1
		public bool IsFollowingPlayer
		{
			get
			{
				return this._playerIndexBeingFollowed != null;
			}
		}

		// Token: 0x170005BF RID: 1471
		// (get) Token: 0x06004F88 RID: 20360 RVA: 0x006D65AE File Offset: 0x006D47AE
		public Player PlayerBeingFollowed
		{
			get
			{
				if (this._playerIndexBeingFollowed != null)
				{
					return Main.player[this._playerIndexBeingFollowed.Value];
				}
				return null;
			}
		}

		// Token: 0x06004F89 RID: 20361 RVA: 0x006D65D0 File Offset: 0x006D47D0
		public void FollowPlayer(int playerIndex)
		{
			this._playerIndexBeingFollowed = new int?(playerIndex);
			this._floorBreadcrumb = Main.player[playerIndex].Bottom;
			this._npc.netUpdate = true;
		}

		// Token: 0x06004F8A RID: 20362 RVA: 0x006D65FC File Offset: 0x006D47FC
		public void StopFollowing()
		{
			this._playerIndexBeingFollowed = null;
			this.MoveNPCBackHome();
			this._npc.netUpdate = true;
		}

		// Token: 0x06004F8B RID: 20363 RVA: 0x006D661C File Offset: 0x006D481C
		public void Clear(NPC npcToBelongTo)
		{
			this._npc = npcToBelongTo;
			this._playerIndexBeingFollowed = null;
			this._floorBreadcrumb = default(Vector2);
		}

		// Token: 0x06004F8C RID: 20364 RVA: 0x006D663D File Offset: 0x006D483D
		private bool ShouldSync()
		{
			return this._npc.isLikeATownNPC;
		}

		// Token: 0x06004F8D RID: 20365 RVA: 0x006D664C File Offset: 0x006D484C
		public void WriteTo(BinaryWriter writer)
		{
			int num = (this._playerIndexBeingFollowed != null) ? this._playerIndexBeingFollowed.Value : -1;
			writer.Write((short)num);
		}

		// Token: 0x06004F8E RID: 20366 RVA: 0x006D6680 File Offset: 0x006D4880
		public void ReadFrom(BinaryReader reader)
		{
			short num = reader.ReadInt16();
			if (Main.player.IndexInRange((int)num))
			{
				this._playerIndexBeingFollowed = new int?((int)num);
			}
		}

		// Token: 0x06004F8F RID: 20367 RVA: 0x006D66B0 File Offset: 0x006D48B0
		private void MoveNPCBackHome()
		{
			this._npc.ai[0] = 20f;
			this._npc.ai[1] = 0f;
			this._npc.ai[2] = 0f;
			this._npc.ai[3] = 0f;
			this._npc.netUpdate = true;
		}

		// Token: 0x06004F90 RID: 20368 RVA: 0x006D6714 File Offset: 0x006D4914
		public void Update()
		{
			if (!this.IsFollowingPlayer)
			{
				return;
			}
			Player playerBeingFollowed = this.PlayerBeingFollowed;
			if (!playerBeingFollowed.active || playerBeingFollowed.dead)
			{
				this.StopFollowing();
				return;
			}
			this.UpdateBreadcrumbs(playerBeingFollowed);
			Dust.QuickDust(this._floorBreadcrumb, Color.Red);
		}

		// Token: 0x06004F91 RID: 20369 RVA: 0x006D6760 File Offset: 0x006D4960
		private void UpdateBreadcrumbs(Player player)
		{
			Vector2? vector = null;
			if (player.velocity.Y == 0f && player.gravDir == 1f)
			{
				vector = new Vector2?(player.Bottom);
			}
			int num = 8;
			if (vector != null && Vector2.Distance(vector.Value, this._floorBreadcrumb) >= (float)num)
			{
				this._floorBreadcrumb = vector.Value;
				this._npc.netUpdate = true;
			}
		}

		// Token: 0x040076C8 RID: 30408
		private NPC _npc;

		// Token: 0x040076C9 RID: 30409
		private int? _playerIndexBeingFollowed;

		// Token: 0x040076CA RID: 30410
		private Vector2 _floorBreadcrumb;
	}
}
