using System;
using Microsoft.Xna.Framework;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Rooms
{
	// Token: 0x02000892 RID: 2194
	public class RegularDungeonRoom : DungeonRoom
	{
		// Token: 0x060044AF RID: 17583 RVA: 0x00655E31 File Offset: 0x00654031
		public RegularDungeonRoom(DungeonRoomSettings settings) : base(settings)
		{
		}

		// Token: 0x060044B0 RID: 17584 RVA: 0x00656BE0 File Offset: 0x00654DE0
		public override void CalculateRoom(DungeonData data)
		{
			this.calculated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.RegularRoom(data, x, y, false);
			this.calculated = true;
		}

		// Token: 0x060044B1 RID: 17585 RVA: 0x00656C28 File Offset: 0x00654E28
		public override bool GenerateRoom(DungeonData data)
		{
			this.generated = false;
			int x = this.settings.RoomPosition.X;
			int y = this.settings.RoomPosition.Y;
			this.RegularRoom(data, x, y, true);
			this.generated = true;
			return true;
		}

		// Token: 0x060044B2 RID: 17586 RVA: 0x00656C70 File Offset: 0x00654E70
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

		// Token: 0x04007001 RID: 28673
		public int _innerBoundsSize;
	}
}
