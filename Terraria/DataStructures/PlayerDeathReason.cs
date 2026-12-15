using System;
using System.IO;
using Terraria.Localization;

namespace Terraria.DataStructures
{
	// Token: 0x02000AE6 RID: 2790
	public class PlayerDeathReason
	{
		// Token: 0x170005CC RID: 1484
		// (get) Token: 0x06005065 RID: 20581 RVA: 0x006D938C File Offset: 0x006D758C
		public int? SourceOtherIndex
		{
			get
			{
				if (this._sourceOtherIndex >= 0)
				{
					return new int?(this._sourceOtherIndex);
				}
				return null;
			}
		}

		// Token: 0x170005CD RID: 1485
		// (get) Token: 0x06005066 RID: 20582 RVA: 0x006D93B8 File Offset: 0x006D75B8
		public int? SourceProjectileType
		{
			get
			{
				if (this._sourceProjectileLocalIndex >= 0)
				{
					return new int?(this._sourceProjectileType);
				}
				return null;
			}
		}

		// Token: 0x170005CE RID: 1486
		// (get) Token: 0x06005067 RID: 20583 RVA: 0x006D93E3 File Offset: 0x006D75E3
		public string CustomReason
		{
			get
			{
				return this._sourceCustomReason;
			}
		}

		// Token: 0x06005068 RID: 20584 RVA: 0x006D93EC File Offset: 0x006D75EC
		public bool TryGetCausingEntity(out Entity entity)
		{
			entity = null;
			if (Main.npc.IndexInRange(this._sourceNPCIndex))
			{
				entity = Main.npc[this._sourceNPCIndex];
				return true;
			}
			if (Main.projectile.IndexInRange(this._sourceProjectileLocalIndex))
			{
				entity = Main.projectile[this._sourceProjectileLocalIndex];
				return true;
			}
			if (Main.player.IndexInRange(this._sourcePlayerIndex))
			{
				entity = Main.player[this._sourcePlayerIndex];
				return true;
			}
			return false;
		}

		// Token: 0x06005069 RID: 20585 RVA: 0x006D9463 File Offset: 0x006D7663
		public static PlayerDeathReason LegacyDefault()
		{
			return new PlayerDeathReason
			{
				_sourceOtherIndex = 255
			};
		}

		// Token: 0x0600506A RID: 20586 RVA: 0x006D9475 File Offset: 0x006D7675
		public static PlayerDeathReason ByNPC(int index)
		{
			return new PlayerDeathReason
			{
				_sourceNPCIndex = index
			};
		}

		// Token: 0x0600506B RID: 20587 RVA: 0x006D9483 File Offset: 0x006D7683
		public static PlayerDeathReason ByCustomReason(string reasonInEnglish)
		{
			return new PlayerDeathReason
			{
				_sourceCustomReason = reasonInEnglish
			};
		}

		// Token: 0x0600506C RID: 20588 RVA: 0x006D9494 File Offset: 0x006D7694
		public static PlayerDeathReason ByPlayer(int index)
		{
			return new PlayerDeathReason
			{
				_sourcePlayerIndex = index,
				_sourceItemType = Main.player[index].inventory[Main.player[index].selectedItem].type,
				_sourceItemPrefix = (int)Main.player[index].inventory[Main.player[index].selectedItem].prefix
			};
		}

		// Token: 0x0600506D RID: 20589 RVA: 0x006D94F5 File Offset: 0x006D76F5
		public static PlayerDeathReason ByOther(int type)
		{
			return new PlayerDeathReason
			{
				_sourceOtherIndex = type
			};
		}

		// Token: 0x0600506E RID: 20590 RVA: 0x006D9504 File Offset: 0x006D7704
		public static PlayerDeathReason ByProjectile(int playerIndex, int projectileIndex)
		{
			PlayerDeathReason playerDeathReason = new PlayerDeathReason
			{
				_sourcePlayerIndex = playerIndex,
				_sourceProjectileLocalIndex = projectileIndex,
				_sourceProjectileType = Main.projectile[projectileIndex].type
			};
			if (playerIndex >= 0 && playerIndex <= 255)
			{
				playerDeathReason._sourceItemType = Main.player[playerIndex].inventory[Main.player[playerIndex].selectedItem].type;
				playerDeathReason._sourceItemPrefix = (int)Main.player[playerIndex].inventory[Main.player[playerIndex].selectedItem].prefix;
			}
			return playerDeathReason;
		}

		// Token: 0x0600506F RID: 20591 RVA: 0x006D958C File Offset: 0x006D778C
		public NetworkText GetDeathText(string deadPlayerName)
		{
			if (this._sourceCustomReason != null)
			{
				return NetworkText.FromLiteral(this._sourceCustomReason);
			}
			return Lang.CreateDeathMessage(deadPlayerName, this._sourcePlayerIndex, this._sourceNPCIndex, this._sourceProjectileLocalIndex, this._sourceOtherIndex, this._sourceProjectileType, this._sourceItemType);
		}

		// Token: 0x06005070 RID: 20592 RVA: 0x006D95CC File Offset: 0x006D77CC
		public void WriteSelfTo(BinaryWriter writer)
		{
			BitsByte bb = 0;
			bb[0] = (this._sourcePlayerIndex != -1);
			bb[1] = (this._sourceNPCIndex != -1);
			bb[2] = (this._sourceProjectileLocalIndex != -1);
			bb[3] = (this._sourceOtherIndex != -1);
			bb[4] = (this._sourceProjectileType != 0);
			bb[5] = (this._sourceItemType != 0);
			bb[6] = (this._sourceItemPrefix != 0);
			bb[7] = (this._sourceCustomReason != null);
			writer.Write(bb);
			if (bb[0])
			{
				writer.Write((short)this._sourcePlayerIndex);
			}
			if (bb[1])
			{
				writer.Write((short)this._sourceNPCIndex);
			}
			if (bb[2])
			{
				writer.Write((short)this._sourceProjectileLocalIndex);
			}
			if (bb[3])
			{
				writer.Write((byte)this._sourceOtherIndex);
			}
			if (bb[4])
			{
				writer.Write((short)this._sourceProjectileType);
			}
			if (bb[5])
			{
				writer.Write((short)this._sourceItemType);
			}
			if (bb[6])
			{
				writer.Write((byte)this._sourceItemPrefix);
			}
			if (bb[7])
			{
				writer.Write(this._sourceCustomReason);
			}
		}

		// Token: 0x06005071 RID: 20593 RVA: 0x006D9738 File Offset: 0x006D7938
		public static PlayerDeathReason FromReader(BinaryReader reader)
		{
			PlayerDeathReason playerDeathReason = new PlayerDeathReason();
			BitsByte bitsByte = reader.ReadByte();
			if (bitsByte[0])
			{
				playerDeathReason._sourcePlayerIndex = (int)reader.ReadInt16();
			}
			if (bitsByte[1])
			{
				playerDeathReason._sourceNPCIndex = (int)reader.ReadInt16();
			}
			if (bitsByte[2])
			{
				playerDeathReason._sourceProjectileLocalIndex = (int)reader.ReadInt16();
			}
			if (bitsByte[3])
			{
				playerDeathReason._sourceOtherIndex = (int)reader.ReadByte();
			}
			if (bitsByte[4])
			{
				playerDeathReason._sourceProjectileType = (int)reader.ReadInt16();
			}
			if (bitsByte[5])
			{
				playerDeathReason._sourceItemType = (int)reader.ReadInt16();
			}
			if (bitsByte[6])
			{
				playerDeathReason._sourceItemPrefix = (int)reader.ReadByte();
			}
			if (bitsByte[7])
			{
				playerDeathReason._sourceCustomReason = reader.ReadString();
			}
			return playerDeathReason;
		}

		// Token: 0x040077AD RID: 30637
		private int _sourcePlayerIndex = -1;

		// Token: 0x040077AE RID: 30638
		private int _sourceNPCIndex = -1;

		// Token: 0x040077AF RID: 30639
		private int _sourceProjectileLocalIndex = -1;

		// Token: 0x040077B0 RID: 30640
		private int _sourceOtherIndex = -1;

		// Token: 0x040077B1 RID: 30641
		private int _sourceProjectileType;

		// Token: 0x040077B2 RID: 30642
		private int _sourceItemType;

		// Token: 0x040077B3 RID: 30643
		private int _sourceItemPrefix;

		// Token: 0x040077B4 RID: 30644
		private string _sourceCustomReason;
	}
}
