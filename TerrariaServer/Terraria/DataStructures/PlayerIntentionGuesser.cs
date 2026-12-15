using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent;

namespace Terraria.DataStructures
{
	// Token: 0x02000A9C RID: 2716
	public class PlayerIntentionGuesser
	{
		// Token: 0x06004F7A RID: 20346 RVA: 0x006D46DC File Offset: 0x006D28DC
		public void Track(Player player, int x, int y, GuessedPlayerIntention intention)
		{
			if (this.PlayerActiveActionTimeLeft == 0)
			{
				return;
			}
			this.LastX = x;
			this.LastY = y;
			this.Intention = intention;
			this.LastPosition = player.position;
			this.LastCenter = player.Center;
			this.LastDirection = player.direction;
			this.LastWidth = player.width;
			this.LastMouse = Main.MouseWorld;
		}

		// Token: 0x06004F7B RID: 20347 RVA: 0x006D4743 File Offset: 0x006D2943
		public void AllowTracking(int time = 60)
		{
			this.PlayerActiveActionTimeLeft = time;
		}

		// Token: 0x06004F7C RID: 20348 RVA: 0x006D474C File Offset: 0x006D294C
		public void Update(Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return;
			}
			this.TimeWithIntention++;
			if (this.PlayerActiveActionTimeLeft > 0)
			{
				this.PlayerActiveActionTimeLeft--;
			}
			if (this.Intention == GuessedPlayerIntention.None)
			{
				return;
			}
			float num = player.Center.Distance(this.LastCenter);
			bool flag = false;
			if (num > 80f)
			{
				flag = true;
			}
			if (player.controlJump)
			{
				flag = true;
			}
			bool usingOrReusingItem = player.UsingOrReusingItem;
			if (usingOrReusingItem && this.Intention == GuessedPlayerIntention.HarvestTreasure && player.HeldItem.pick <= 0)
			{
				flag = true;
			}
			if (usingOrReusingItem && this.Intention == GuessedPlayerIntention.HarvestTrees && player.HeldItem.axe <= 0)
			{
				flag = true;
			}
			if (this.TimeWithIntention >= 480)
			{
				flag = true;
			}
			if (player.dead)
			{
				flag = true;
			}
			if (flag)
			{
				this.Intention = GuessedPlayerIntention.None;
				this.TimeWithIntention = 0;
				return;
			}
		}

		// Token: 0x06004F7D RID: 20349 RVA: 0x006D4824 File Offset: 0x006D2A24
		public void PrepareUsageProxy(Player player, int itemType, int areaInflateWidth, int areaInflateHeight)
		{
			this.UsageProxy.player = player;
			if (this.UsageProxy.item == null)
			{
				this.UsageProxy.item = new Item();
			}
			this.UsageProxy.item.SetDefaults(itemType, null);
			this.UsageProxy.position = this.LastPosition;
			this.UsageProxy.Center = this.LastCenter;
			this.UsageProxy.mouse = this.LastMouse;
			this.UsageProxy.screenTargetX = this.LastX;
			this.UsageProxy.screenTargetY = this.LastY;
			this.UsageProxy.screenTargetX = Utils.Clamp<int>(this.UsageProxy.screenTargetX, 10, Main.maxTilesX - 10);
			this.UsageProxy.screenTargetY = Utils.Clamp<int>(this.UsageProxy.screenTargetY, 10, Main.maxTilesY - 10);
			Rectangle value = new Rectangle(this.LastX, this.LastY, 1, 1);
			value.Inflate(areaInflateWidth, areaInflateHeight);
			Rectangle value2 = new Rectangle(0, 0, Main.maxTilesX, Main.maxTilesY);
			value2.Inflate(-10, -10);
			Rectangle rectangle = default(Rectangle);
			rectangle = Rectangle.Intersect(value, value2);
			this.UsageProxy.reachableStartX = rectangle.Left;
			this.UsageProxy.reachableStartY = rectangle.Top;
			this.UsageProxy.reachableEndX = rectangle.Right;
			this.UsageProxy.reachableEndY = rectangle.Bottom;
		}

		// Token: 0x040076DC RID: 30428
		public int LastX;

		// Token: 0x040076DD RID: 30429
		public int LastY;

		// Token: 0x040076DE RID: 30430
		public Vector2 LastPosition;

		// Token: 0x040076DF RID: 30431
		public Vector2 LastCenter;

		// Token: 0x040076E0 RID: 30432
		public Vector2 LastMouse;

		// Token: 0x040076E1 RID: 30433
		public int LastDirection;

		// Token: 0x040076E2 RID: 30434
		public int LastWidth;

		// Token: 0x040076E3 RID: 30435
		public GuessedPlayerIntention Intention;

		// Token: 0x040076E4 RID: 30436
		public SmartCursorHelper.SmartCursorUsageInfo UsageProxy = new SmartCursorHelper.SmartCursorUsageInfo();

		// Token: 0x040076E5 RID: 30437
		public int TimeWithIntention;

		// Token: 0x040076E6 RID: 30438
		public int PlayerActiveActionTimeLeft;
	}
}
