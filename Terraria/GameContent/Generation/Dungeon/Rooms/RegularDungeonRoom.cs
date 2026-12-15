using System;
using Microsoft.Xna.Framework;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000999 RID: 2457
	public class RegularDungeonRoom : DungeonRoom
	{
		// Token: 0x06004ABA RID: 19130 RVA: 0x006A1DAA File Offset: 0x0069FFAA
		public RegularDungeonRoom(DungeonRoomSettings settings) : base(settings)
		{
		}

		// Token: 0x06004ABB RID: 19131 RVA: 0x006A55BC File Offset: 0x006A37BC
		public override void CalculateRoom(DungeonData data)
		{
			this.calculated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.RegularRoom(data, x, y, false);
			this.calculated = true;
		}

		// Token: 0x06004ABC RID: 19132 RVA: 0x006A5604 File Offset: 0x006A3804
		public override bool GenerateRoom(DungeonData data)
		{
			this.generated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.RegularRoom(data, x, y, true);
			this.generated = true;
			return true;
		}

		// Token: 0x06004ABD RID: 19133 RVA: 0x006A564C File Offset: 0x006A384C
		public void RegularRoom(DungeonData data, int i, int j, bool generating)
		{
			UnifiedRandom unifiedRandom = new UnifiedRandom(this.settings.RandomSeed);
			RegularDungeonRoomSettings regularDungeonRoomSettings = (RegularDungeonRoomSettings)this.settings;
			Point center = new Point(i, j);
			if (base.Processed)
			{
				center = this.InnerBounds.Center;
			}
			int num = 6 + unifiedRandom.Next(7);
			int num2 = 8;
			if (regularDungeonRoomSettings.OverrideInnerBoundsSize > 0)
			{
				num = regularDungeonRoomSettings.OverrideInnerBoundsSize;
			}
			if (regularDungeonRoomSettings.OverrideOuterBoundsSize > 0)
			{
				num2 = regularDungeonRoomSettings.OverrideOuterBoundsSize;
			}
			if (base.Processed)
			{
				num = this._innerBoundsSize;
			}
			int totalBoundsSize = num + num2;
			this.InnerBounds.SetBounds(center.X, center.Y, center.X, center.Y);
			this.OuterBounds.SetBounds(center.X, center.Y, center.X, center.Y);
			base.GenerateDungeonSquareRoom(data, this.InnerBounds, this.OuterBounds, center, this.settings.StyleData, num, totalBoundsSize, generating, generating);
			this._innerBoundsSize = num;
			this.InnerBounds.CalculateHitbox();
			this.OuterBounds.CalculateHitbox();
		}

		// Token: 0x04007418 RID: 29720
		public int _innerBoundsSize;
	}
}
