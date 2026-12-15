using System;
using Microsoft.Xna.Framework;
using Terraria.DataStructures;
using Terraria.GameInput;

namespace Terraria.GameContent.ObjectInteractions
{
	// Token: 0x0200061F RID: 1567
	public abstract class AHoverInteractionChecker
	{
		// Token: 0x060034A3 RID: 13475 RVA: 0x005DEDE8 File Offset: 0x005DCFE8
		internal AHoverInteractionChecker.HoverStatus AttemptInteraction(Player player, Rectangle Hitbox)
		{
			Point point = Hitbox.ClosestPointInRect(player.Center).ToTileCoordinates();
			if (!player.IsInTileInteractionRange(point.X, point.Y, TileReachCheckSettings.Simple, 0))
			{
				return AHoverInteractionChecker.HoverStatus.NotSelectable;
			}
			Vector2 v = Main.ReverseGravitySupport(Main.MouseScreen, 0f) + Main.screenPosition;
			bool flag = Hitbox.Contains(v.ToPoint());
			bool flag2 = flag;
			bool? flag3 = this.AttemptOverridingHoverStatus(player, Hitbox);
			if (flag3 != null)
			{
				flag2 = flag3.Value;
			}
			flag2 &= !player.lastMouseInterface;
			bool flag4 = !Main.SmartCursorIsUsed && !PlayerInput.UsingGamepad;
			if (!flag2)
			{
				if (!flag4)
				{
					return AHoverInteractionChecker.HoverStatus.SelectableButNotSelected;
				}
				return AHoverInteractionChecker.HoverStatus.NotSelectable;
			}
			else
			{
				Main.HasInteractableObjectThatIsNotATile = true;
				if (flag)
				{
					this.DoHoverEffect(player, Hitbox);
				}
				if (PlayerInput.UsingGamepad)
				{
					player.GamepadEnableGrappleCooldown();
				}
				bool flag5 = this.ShouldBlockInteraction(player, Hitbox);
				if (Main.mouseRight && Main.mouseRightRelease && !flag5)
				{
					Main.mouseRightRelease = false;
					player.tileInteractAttempted = true;
					player.tileInteractionHappened = true;
					player.releaseUseTile = false;
					this.PerformInteraction(player, Hitbox);
				}
				if (!Main.SmartCursorIsUsed && !PlayerInput.UsingGamepad)
				{
					return AHoverInteractionChecker.HoverStatus.NotSelectable;
				}
				if (!flag4)
				{
					return AHoverInteractionChecker.HoverStatus.Selected;
				}
				return AHoverInteractionChecker.HoverStatus.NotSelectable;
			}
		}

		// Token: 0x060034A4 RID: 13476
		internal abstract bool? AttemptOverridingHoverStatus(Player player, Rectangle rectangle);

		// Token: 0x060034A5 RID: 13477
		internal abstract void DoHoverEffect(Player player, Rectangle hitbox);

		// Token: 0x060034A6 RID: 13478
		internal abstract bool ShouldBlockInteraction(Player player, Rectangle hitbox);

		// Token: 0x060034A7 RID: 13479
		internal abstract void PerformInteraction(Player player, Rectangle hitbox);

		// Token: 0x02000620 RID: 1568
		internal enum HoverStatus
		{
			// Token: 0x040064DA RID: 25818
			NotSelectable,
			// Token: 0x040064DB RID: 25819
			SelectableButNotSelected,
			// Token: 0x040064DC RID: 25820
			Selected
		}
	}
}
