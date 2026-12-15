using System;
using System.IO;
using Microsoft.Xna.Framework;

namespace Terraria.DataStructures
{
	// Token: 0x02000A95 RID: 2709
	public class NPCFollowState
	{
		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06004F65 RID: 20325 RVA: 0x006D43C1 File Offset: 0x006D25C1
		public Vector2 BreadcrumbPosition
		{
			get
			{
				return this._floorBreadcrumb;
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06004F66 RID: 20326 RVA: 0x006D43C9 File Offset: 0x006D25C9
		public bool IsFollowingPlayer
		{
			get
			{
				return this._playerIndexBeingFollowed != null;
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06004F67 RID: 20327 RVA: 0x006D43D6 File Offset: 0x006D25D6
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

		// Token: 0x06004F68 RID: 20328 RVA: 0x006D43F8 File Offset: 0x006D25F8
		public void FollowPlayer(int playerIndex)
		{
			this._playerIndexBeingFollowed = new int?(playerIndex);
			this._floorBreadcrumb = Main.player[playerIndex].Bottom;
			this._npc.netUpdate = true;
		}

		// Token: 0x06004F69 RID: 20329 RVA: 0x006D4424 File Offset: 0x006D2624
		public void StopFollowing()
		{
			this._playerIndexBeingFollowed = null;
			this.MoveNPCBackHome();
			this._npc.netUpdate = true;
		}

		// Token: 0x06004F6A RID: 20330 RVA: 0x006D4444 File Offset: 0x006D2644
		public void Clear(NPC npcToBelongTo)
		{
			this._npc = npcToBelongTo;
			this._playerIndexBeingFollowed = null;
			this._floorBreadcrumb = default(Vector2);
		}

		// Token: 0x06004F6B RID: 20331 RVA: 0x006D4465 File Offset: 0x006D2665
		private bool ShouldSync()
		{
			return this._npc.isLikeATownNPC;
		}

		// Token: 0x06004F6C RID: 20332 RVA: 0x006D4474 File Offset: 0x006D2674
		public void WriteTo(BinaryWriter writer)
		{
			int num = (this._playerIndexBeingFollowed != null) ? this._playerIndexBeingFollowed.Value : -1;
			writer.Write((short)num);
		}

		// Token: 0x06004F6D RID: 20333 RVA: 0x006D44A8 File Offset: 0x006D26A8
		public void ReadFrom(BinaryReader reader)
		{
			short num = reader.ReadInt16();
			if (Main.player.IndexInRange((int)num))
			{
				this._playerIndexBeingFollowed = new int?((int)num);
			}
		}

		// Token: 0x06004F6E RID: 20334 RVA: 0x006D44D8 File Offset: 0x006D26D8
		private void MoveNPCBackHome()
		{
			this._npc.ai[0] = 20f;
			this._npc.ai[1] = 0f;
			this._npc.ai[2] = 0f;
			this._npc.ai[3] = 0f;
			this._npc.netUpdate = true;
		}

		// Token: 0x06004F6F RID: 20335 RVA: 0x006D453C File Offset: 0x006D273C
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

		// Token: 0x06004F70 RID: 20336 RVA: 0x006D4588 File Offset: 0x006D2788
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

		// Token: 0x040076B0 RID: 30384
		private NPC _npc;

		// Token: 0x040076B1 RID: 30385
		private int? _playerIndexBeingFollowed;

		// Token: 0x040076B2 RID: 30386
		private Vector2 _floorBreadcrumb;
	}
}
