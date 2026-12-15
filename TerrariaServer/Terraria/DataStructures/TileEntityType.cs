using System;

namespace Terraria.DataStructures
{
	// Token: 0x02000AF7 RID: 2807
	public abstract class TileEntityType<T> : TileEntity where T : TileEntity, new()
	{
		// Token: 0x0600511E RID: 20766 RVA: 0x006F694A File Offset: 0x006F4B4A
		public override void RegisterTileEntityID(int assignedID)
		{
			TileEntityType<T>.EntityTypeID = (byte)assignedID;
		}

		// Token: 0x0600511F RID: 20767 RVA: 0x006F6953 File Offset: 0x006F4B53
		public override TileEntity GenerateInstance()
		{
			return Activator.CreateInstance<T>();
		}

		// Token: 0x06005120 RID: 20768 RVA: 0x006F6960 File Offset: 0x006F4B60
		public override void NetPlaceEntityAttempt(int x, int y)
		{
			int number = TileEntityType<T>.Place(x, y);
			NetMessage.SendData(86, -1, -1, null, number, (float)x, (float)y, 0f, 0, 0, 0);
		}

		// Token: 0x06005121 RID: 20769 RVA: 0x006F698C File Offset: 0x006F4B8C
		public static int Place(int x, int y)
		{
			return TileEntity.Place(x, y, (int)TileEntityType<T>.EntityTypeID);
		}

		// Token: 0x06005122 RID: 20770 RVA: 0x006F699A File Offset: 0x006F4B9A
		public static void Kill(int x, int y)
		{
			TileEntity.Kill(x, y, (int)TileEntityType<T>.EntityTypeID);
		}

		// Token: 0x06005123 RID: 20771 RVA: 0x006F69A8 File Offset: 0x006F4BA8
		public static int Find(int x, int y)
		{
			T t;
			if (!TileEntity.TryGetAt<T>(x, y, out t))
			{
				return -1;
			}
			return t.ID;
		}

		// Token: 0x0400788C RID: 30860
		protected static byte EntityTypeID;
	}
}
