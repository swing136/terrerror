using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Xna.Framework.Graphics;
using Terraria.Audio;
using Terraria.GameInput;
using Terraria.UI;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF8 RID: 2808
	public abstract class TileEntity
	{
		// Token: 0x06005125 RID: 20773 RVA: 0x006F69CD File Offset: 0x006F4BCD
		public static int AssignNewID()
		{
			return TileEntity.TileEntitiesNextID++;
		}

		// Token: 0x1400005B RID: 91
		// (add) Token: 0x06005126 RID: 20774 RVA: 0x006F69DC File Offset: 0x006F4BDC
		// (remove) Token: 0x06005127 RID: 20775 RVA: 0x006F6A10 File Offset: 0x006F4C10
		public static event Action _UpdateStart;

		// Token: 0x1400005C RID: 92
		// (add) Token: 0x06005128 RID: 20776 RVA: 0x006F6A44 File Offset: 0x006F4C44
		// (remove) Token: 0x06005129 RID: 20777 RVA: 0x006F6A78 File Offset: 0x006F4C78
		public static event Action _UpdateEnd;

		// Token: 0x0600512A RID: 20778 RVA: 0x006F6AAB File Offset: 0x006F4CAB
		public static void Clear()
		{
			TileEntity.ByID.Clear();
			TileEntity.ByPosition.Clear();
			TileEntity.UpdateEntities.Clear();
			TileEntity.TileEntitiesNextID = 0;
		}

		// Token: 0x0600512B RID: 20779 RVA: 0x006F6AD4 File Offset: 0x006F4CD4
		public static void PerformUpdates()
		{
			TileEntity.UpdateStart();
			foreach (TileEntity tileEntity in TileEntity.UpdateEntities)
			{
				tileEntity.Update();
			}
			TileEntity.UpdateEnd();
		}

		// Token: 0x0600512C RID: 20780 RVA: 0x006F6B30 File Offset: 0x006F4D30
		private static void UpdateStart()
		{
			if (TileEntity._UpdateStart != null)
			{
				TileEntity._UpdateStart();
			}
		}

		// Token: 0x0600512D RID: 20781 RVA: 0x006F6B43 File Offset: 0x006F4D43
		private static void UpdateEnd()
		{
			if (TileEntity._UpdateEnd != null)
			{
				TileEntity._UpdateEnd();
			}
		}

		// Token: 0x0600512E RID: 20782 RVA: 0x006F6B58 File Offset: 0x006F4D58
		public static void Add(TileEntity ent)
		{
			object entityCreationLock = TileEntity.EntityCreationLock;
			lock (entityCreationLock)
			{
				TileEntity.ByID[ent.ID] = ent;
				TileEntity.ByPosition[ent.Position] = ent;
				if (ent.RequiresUpdates)
				{
					TileEntity.UpdateEntities.Add(ent);
				}
			}
		}

		// Token: 0x0600512F RID: 20783 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnPlaced()
		{
		}

		// Token: 0x06005130 RID: 20784 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnRemoved()
		{
		}

		// Token: 0x06005131 RID: 20785 RVA: 0x006F6BC8 File Offset: 0x006F4DC8
		protected static int Place(int x, int y, int type)
		{
			TileEntity tileEntity = TileEntity.manager.GenerateInstance(type);
			tileEntity.Position = new Point16(x, y);
			tileEntity.ID = TileEntity.AssignNewID();
			tileEntity.type = (byte)type;
			TileEntity.Add(tileEntity);
			tileEntity.OnPlaced();
			return tileEntity.ID;
		}

		// Token: 0x06005132 RID: 20786 RVA: 0x006F6C08 File Offset: 0x006F4E08
		public static void Kill(int x, int y, int type)
		{
			TileEntity tileEntity;
			if (TileEntity.ByPosition.TryGetValue(new Point16(x, y), out tileEntity) && (int)tileEntity.type == type)
			{
				TileEntity.Remove(tileEntity, false);
			}
		}

		// Token: 0x06005133 RID: 20787 RVA: 0x006F6C3C File Offset: 0x006F4E3C
		public static void Remove(TileEntity entity, bool ignorePosition = false)
		{
			object entityCreationLock = TileEntity.EntityCreationLock;
			lock (entityCreationLock)
			{
				if (entity.RequiresUpdates)
				{
					TileEntity.UpdateEntities.Remove(entity);
				}
				TileEntity.ByID.Remove(entity.ID);
				if (!ignorePosition)
				{
					TileEntity.ByPosition.Remove(entity.Position);
				}
			}
			entity.OnRemoved();
		}

		// Token: 0x06005134 RID: 20788 RVA: 0x006F6CB4 File Offset: 0x006F4EB4
		public static void InitializeAll()
		{
			TileEntity.manager = new TileEntitiesManager();
			TileEntity.manager.RegisterAll();
		}

		// Token: 0x06005135 RID: 20789 RVA: 0x006F6CCA File Offset: 0x006F4ECA
		public static void PlaceEntityNet(int x, int y, int type)
		{
			if (!WorldGen.InWorld(x, y, 0))
			{
				return;
			}
			if (TileEntity.ByPosition.ContainsKey(new Point16(x, y)))
			{
				return;
			}
			TileEntity.manager.NetPlaceEntity(type, x, y);
		}

		// Token: 0x06005136 RID: 20790 RVA: 0x006F6CF8 File Offset: 0x006F4EF8
		public static bool TryGetAt<T>(int x, int y, out T result) where T : TileEntity
		{
			result = default(T);
			TileEntity tileEntity;
			if (TileEntity.ByPosition.TryGetValue(new Point16(x, y), out tileEntity))
			{
				result = (tileEntity as T);
			}
			return result != null;
		}

		// Token: 0x06005137 RID: 20791 RVA: 0x006F6D40 File Offset: 0x006F4F40
		public static bool TryGet<T>(int id, out T result) where T : TileEntity
		{
			result = default(T);
			TileEntity tileEntity;
			if (TileEntity.ByID.TryGetValue(id, out tileEntity))
			{
				result = (tileEntity as T);
			}
			return result != null;
		}

		// Token: 0x06005138 RID: 20792 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void Update()
		{
		}

		// Token: 0x06005139 RID: 20793 RVA: 0x006F6D82 File Offset: 0x006F4F82
		public static void Write(BinaryWriter writer, TileEntity ent, bool networkSend = false)
		{
			writer.Write(ent.type);
			ent.WriteInner(writer, networkSend);
		}

		// Token: 0x0600513A RID: 20794 RVA: 0x006F6D98 File Offset: 0x006F4F98
		public static TileEntity Read(BinaryReader reader, int gameVersion, bool networkSend = false)
		{
			byte id = reader.ReadByte();
			TileEntity tileEntity = TileEntity.manager.GenerateInstance((int)id);
			tileEntity.type = id;
			tileEntity.ReadInner(reader, gameVersion, networkSend);
			return tileEntity;
		}

		// Token: 0x0600513B RID: 20795 RVA: 0x006F6DC7 File Offset: 0x006F4FC7
		private void WriteInner(BinaryWriter writer, bool networkSend)
		{
			if (!networkSend)
			{
				writer.Write(this.ID);
			}
			writer.Write(this.Position.X);
			writer.Write(this.Position.Y);
			this.WriteExtraData(writer, networkSend);
		}

		// Token: 0x0600513C RID: 20796 RVA: 0x006F6E02 File Offset: 0x006F5002
		private void ReadInner(BinaryReader reader, int gameVersion, bool networkSend)
		{
			if (!networkSend)
			{
				this.ID = reader.ReadInt32();
			}
			this.Position = new Point16(reader.ReadInt16(), reader.ReadInt16());
			this.ReadExtraData(reader, gameVersion, networkSend);
		}

		// Token: 0x0600513D RID: 20797 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void WriteExtraData(BinaryWriter writer, bool networkSend)
		{
		}

		// Token: 0x0600513E RID: 20798 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void ReadExtraData(BinaryReader reader, int gameVersion, bool networkSend)
		{
		}

		// Token: 0x0600513F RID: 20799 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnPlayerUpdate(Player player)
		{
		}

		// Token: 0x06005140 RID: 20800 RVA: 0x006F6E34 File Offset: 0x006F5034
		public static bool IsOccupied(int id, out int interactingPlayer)
		{
			interactingPlayer = -1;
			for (int i = 0; i < 255; i++)
			{
				Player player = Main.player[i];
				if (player.active && !player.dead && player.tileEntityAnchor.interactEntityID == id)
				{
					interactingPlayer = i;
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005141 RID: 20801 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnInventoryDraw(Player player, SpriteBatch spriteBatch)
		{
		}

		// Token: 0x06005142 RID: 20802 RVA: 0x006F6E80 File Offset: 0x006F5080
		public virtual ItemSlot.AlternateClickAction? GetShiftClickAction(Item[] inv, int context = 0, int slot = 0)
		{
			return null;
		}

		// Token: 0x06005143 RID: 20803 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public virtual bool PerformShiftClickAction(Item[] inv, int context = 0, int slot = 0)
		{
			return false;
		}

		// Token: 0x06005144 RID: 20804 RVA: 0x006F6E98 File Offset: 0x006F5098
		public static void BasicOpenCloseInteraction(Player player, int x, int y, int id)
		{
			player.CloseSign(false);
			if (Main.netMode != 1)
			{
				Main.stackSplit = 600;
				player.GamepadEnableGrappleCooldown();
				int num;
				if (!TileEntity.IsOccupied(id, out num))
				{
					TileEntity.SetInteractionAnchor(player, x, y, id);
					return;
				}
				if (num == player.whoAmI)
				{
					SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
					player.tileEntityAnchor.Clear();
					return;
				}
			}
			else
			{
				Main.stackSplit = 600;
				player.GamepadEnableGrappleCooldown();
				int num;
				if (TileEntity.IsOccupied(id, out num))
				{
					if (num == player.whoAmI)
					{
						SoundEngine.PlaySound(11, -1, -1, 1, 1f, 0f);
						player.tileEntityAnchor.Clear();
						NetMessage.SendData(122, -1, -1, null, -1, (float)Main.myPlayer, 0f, 0f, 0, 0, 0);
						return;
					}
				}
				else
				{
					NetMessage.SendData(122, -1, -1, null, id, (float)Main.myPlayer, 0f, 0f, 0, 0, 0);
				}
			}
		}

		// Token: 0x06005145 RID: 20805 RVA: 0x006F6F88 File Offset: 0x006F5188
		public static void SetInteractionAnchor(Player player, int x, int y, int id)
		{
			player.chest = -1;
			player.SetTalkNPC(-1);
			if (player.whoAmI == Main.myPlayer)
			{
				bool flag = player.tileEntityAnchor.interactEntityID == -1;
				IngameUIWindows.CloseAll(true);
				Main.playerInventory = true;
				Main.PipsUseGrid = false;
				if (PlayerInput.GrappleAndInteractAreShared)
				{
					PlayerInput.Triggers.JustPressed.Grapple = false;
				}
				if (!flag)
				{
					SoundEngine.PlaySound(12, -1, -1, 1, 1f, 0f);
				}
				else
				{
					SoundEngine.PlaySound(10, -1, -1, 1, 1f, 0f);
				}
			}
			player.tileEntityAnchor.Set(id, x, y);
		}

		// Token: 0x06005146 RID: 20806 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void RegisterTileEntityID(int assignedID)
		{
		}

		// Token: 0x06005147 RID: 20807 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void NetPlaceEntityAttempt(int x, int y)
		{
		}

		// Token: 0x06005148 RID: 20808 RVA: 0x001D13AB File Offset: 0x001CF5AB
		public virtual bool IsTileValidForEntity(int x, int y)
		{
			return false;
		}

		// Token: 0x06005149 RID: 20809 RVA: 0x00323B1B File Offset: 0x00321D1B
		public virtual TileEntity GenerateInstance()
		{
			return null;
		}

		// Token: 0x0600514A RID: 20810 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnWorldLoaded()
		{
		}

		// Token: 0x0400788D RID: 30861
		public static TileEntitiesManager manager;

		// Token: 0x0400788E RID: 30862
		public const int MaxEntitiesPerChunk = 1000;

		// Token: 0x0400788F RID: 30863
		public static object EntityCreationLock = new object();

		// Token: 0x04007890 RID: 30864
		public static List<TileEntity> UpdateEntities = new List<TileEntity>();

		// Token: 0x04007891 RID: 30865
		public static Dictionary<int, TileEntity> ByID = new Dictionary<int, TileEntity>();

		// Token: 0x04007892 RID: 30866
		public static Dictionary<Point16, TileEntity> ByPosition = new Dictionary<Point16, TileEntity>();

		// Token: 0x04007893 RID: 30867
		public static int TileEntitiesNextID;

		// Token: 0x04007896 RID: 30870
		public int ID;

		// Token: 0x04007897 RID: 30871
		public Point16 Position;

		// Token: 0x04007898 RID: 30872
		public byte type;

		// Token: 0x04007899 RID: 30873
		public bool RequiresUpdates;
	}
}
