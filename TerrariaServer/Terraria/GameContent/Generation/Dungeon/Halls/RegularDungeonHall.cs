using System;
using System.Collections.Generic;
using ReLogic.Utilities;
using Terraria.GameContent.Generation.Dungeon.Rooms;
using Terraria.Utilities;

namespace Terraria.GameContent.Generation.Dungeon.Halls
{
	// Token: 0x020008A9 RID: 2217
	public class RegularDungeonHall : DungeonHall
	{
		// Token: 0x0600451D RID: 17693 RVA: 0x0065ADA2 File Offset: 0x00658FA2
		public RegularDungeonHall(DungeonHallSettings settings) : base(settings)
		{
		}

		// Token: 0x0600451E RID: 17694 RVA: 0x0065B298 File Offset: 0x00659498
		public override void CalculatePlatformsAndDoors(DungeonData data)
		{
			if (!base.Processed)
			{
				return;
			}
			DungeonUtils.CalculatePlatformAndDoorsOnHallway(data, this.StartPosition, this.StartDirection.Y, this.settings.ForceStyleForDoorsAndPlatforms ? this.settings.StyleData : null, 0.1);
			DungeonUtils.CalculatePlatformAndDoorsOnHallway(data, this.EndPosition, this.EndDirection.Y, this.settings.ForceStyleForDoorsAndPlatforms ? this.settings.StyleData : null, 0.1);
			base.AddExtraPlatformsIfNeeded(data);
		}

		// Token: 0x0600451F RID: 17695 RVA: 0x0065B32B File Offset: 0x0065952B
		public override void CalculateHall(DungeonData data, Vector2D startPoint, Vector2D endPoint)
		{
			this.calculated = false;
			this.RegularHall(data, startPoint, endPoint, false);
			this.calculated = true;
		}

		// Token: 0x06004520 RID: 17696 RVA: 0x0065B345 File Offset: 0x00659545
		public override void GenerateHall(DungeonData data)
		{
			this.generated = false;
			this.RegularHall(data, this.StartPosition, this.EndPosition, true);
			this.generated = true;
		}

		// Token: 0x06004521 RID: 17697 RVA: 0x0065B36C File Offset: 0x0065956C
		public void RegularHall(DungeonData data, Vector2D startPoint, Vector2D endPoint, bool generating = false)
		{
			RegularDungeonHallSettings regularDungeonHallSettings = (RegularDungeonHallSettings)this.settings;
			UnifiedRandom unifiedRandom = new UnifiedRandom(regularDungeonHallSettings.RandomSeed);
			Vector2D vector2D = startPoint;
			bool flag = false;
			if (regularDungeonHallSettings.CrackedBrickChance > 0.0)
			{
				flag = (unifiedRandom.NextDouble() <= regularDungeonHallSettings.CrackedBrickChance);
			}
			int num = 3;
			int num2 = 8;
			if (regularDungeonHallSettings.OverrideInnerBoundsSize > 0)
			{
				num = regularDungeonHallSettings.OverrideInnerBoundsSize;
			}
			if (regularDungeonHallSettings.OverrideOuterBoundsSize > 0)
			{
				num2 = regularDungeonHallSettings.OverrideOuterBoundsSize;
			}
			int num3 = num + num2;
			Vector2D v = endPoint - startPoint;
			Vector2D vector2D2 = v.SafeNormalize(Vector2D.UnitX);
			int num4 = (int)Math.Ceiling(v.Length() / vector2D2.Length());
			this.Bounds.SetBounds((int)startPoint.X, (int)startPoint.Y, (int)startPoint.X, (int)startPoint.Y);
			DungeonRoomSearchSettings settings = new DungeonRoomSearchSettings
			{
				Fluff = num3
			};
			List<DungeonRoom> allRoomsInSpots = DungeonUtils.GetAllRoomsInSpots(data.dungeonRooms, startPoint, endPoint, settings);
			Vector2D vector2D3 = vector2D2;
			while (num4 > 0 && WorldGen.InWorld((int)(vector2D.X + vector2D2.X), (int)(vector2D.Y + vector2D2.Y), 10))
			{
				if (!base.Processed)
				{
					data.dungeonBounds.UpdateBounds((int)vector2D.X - num3, (int)vector2D.Y - num3, (int)vector2D.Y + num3, (int)vector2D.Y + num3);
					this.Bounds.UpdateBounds((int)vector2D.X - num3, (int)vector2D.Y - num3, (int)vector2D.Y + num3, (int)vector2D.Y + num3);
				}
				if (generating)
				{
					base.GenerateDungeonSquareHall(data, allRoomsInSpots, vector2D, this.settings.StyleData, num, num2, regularDungeonHallSettings.PlaceOverProtectedBricks, flag, false);
				}
				vector2D += vector2D2;
				num4--;
			}
			data.genVars.generatingDungeonPositionX = (int)endPoint.X;
			data.genVars.generatingDungeonPositionY = (int)endPoint.Y;
			this.StartPosition = startPoint;
			this.EndPosition = endPoint;
			this.StartDirection = new Vector2D(vector2D3.X, vector2D3.Y);
			this.EndDirection = new Vector2D(vector2D2.X, vector2D2.Y);
			this.CrackedBrick = flag;
			this.Bounds.CalculateHitbox();
		}
	}
}
