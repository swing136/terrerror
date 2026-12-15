using System;
using Microsoft.Xna.Framework;
using Terraria.GameContent;

namespace Terraria.DataStructures
{
	// Token: 0x02000A76 RID: 2678
	public class PlayerIntentionGuesser
	{
		// Token: 0x06004F19 RID: 20249 RVA: 0x006D5030 File Offset: 0x006D3230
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

		// Token: 0x06004F1A RID: 20250 RVA: 0x006D5097 File Offset: 0x006D3297
		public void AllowTracking(int time = 60)
		{
			this.PlayerActiveActionTimeLeft = time;
		}

		// Token: 0x06004F1B RID: 20251 RVA: 0x006D50A0 File Offset: 0x006D32A0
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

		// Token: 0x06004F1C RID: 20252 RVA: 0x006D5178 File Offset: 0x006D3378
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

		// Token: 0x04007673 RID: 30323
		public int LastX;

		// Token: 0x04007674 RID: 30324
		public int LastY;

		// Token: 0x04007675 RID: 30325
		public Vector2 LastPosition;

		// Token: 0x04007676 RID: 30326
		public Vector2 LastCenter;

		// Token: 0x04007677 RID: 30327
		public Vector2 LastMouse;

		// Token: 0x04007678 RID: 30328
		public int LastDirection;

		// Token: 0x04007679 RID: 30329
		public int LastWidth;

		// Token: 0x0400767A RID: 30330
		public GuessedPlayerIntention Intention;

		// Token: 0x0400767B RID: 30331
		public SmartCursorHelper.SmartCursorUsageInfo UsageProxy = new SmartCursorHelper.SmartCursorUsageInfo();

		// Token: 0x0400767C RID: 30332
		public int TimeWithIntention;

		// Token: 0x0400767D RID: 30333
		public int PlayerActiveActionTimeLeft;
	}
}
