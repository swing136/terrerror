using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.Achievements;
using Terraria.GameContent;
using Terraria.GameInput;
using Terraria.Social.Base;

namespace Terraria.UI
{
	// Token: 0x020001E5 RID: 485
	public class InGamePopups
	{
		// Token: 0x020001E6 RID: 486
		public class AchievementUnlockedPopup : IInGameNotification
		{
			// Token: 0x170002A1 RID: 673
			// (get) Token: 0x06001C5C RID: 7260 RVA: 0x0050EB2E File Offset: 0x0050CD2E
			// (set) Token: 0x06001C5D RID: 7261 RVA: 0x0050EB36 File Offset: 0x0050CD36
			public bool ShouldBeRemoved { get; private set; }

			// Token: 0x170002A2 RID: 674
			// (get) Token: 0x06001C5E RID: 7262 RVA: 0x0050EB3F File Offset: 0x0050CD3F
			// (set) Token: 0x06001C5F RID: 7263 RVA: 0x0050EB47 File Offset: 0x0050CD47
			public object CreationObject { get; private set; }

			// Token: 0x06001C60 RID: 7264 RVA: 0x0050EB50 File Offset: 0x0050CD50
			public AchievementUnlockedPopup(Achievement achievement)
			{
				this.CreationObject = achievement;
				this._ingameDisplayTimeLeft = 300;
				this._theAchievement = achievement;
				this._title = achievement.FriendlyName.Value;
				int iconIndex = Main.Achievements.GetIconIndex(achievement.Name);
				this._iconIndex = iconIndex;
				this._achievementIconFrame = new Rectangle(iconIndex % 8 * 66, iconIndex / 8 * 66, 64, 64);
				this._achievementTexture = Main.Assets.Request<Texture2D>("Images/UI/Achievements", 2);
				this._achievementBorderTexture = Main.Assets.Request<Texture2D>("Images/UI/Achievement_Borders", 2);
			}

			// Token: 0x06001C61 RID: 7265 RVA: 0x0050EBEC File Offset: 0x0050CDEC
			public void Update()
			{
				this._ingameDisplayTimeLeft--;
				if (this._ingameDisplayTimeLeft < 0)
				{
					this._ingameDisplayTimeLeft = 0;
				}
			}

			// Token: 0x170002A3 RID: 675
			// (get) Token: 0x06001C62 RID: 7266 RVA: 0x0050EC0C File Offset: 0x0050CE0C
			private float Scale
			{
				get
				{
					if (this._ingameDisplayTimeLeft < 30)
					{
						return MathHelper.Lerp(0f, 1f, (float)this._ingameDisplayTimeLeft / 30f);
					}
					if (this._ingameDisplayTimeLeft > 285)
					{
						return MathHelper.Lerp(1f, 0f, ((float)this._ingameDisplayTimeLeft - 285f) / 15f);
					}
					return 1f;
				}
			}

			// Token: 0x170002A4 RID: 676
			// (get) Token: 0x06001C63 RID: 7267 RVA: 0x0050EC78 File Offset: 0x0050CE78
			private float Opacity
			{
				get
				{
					float scale = this.Scale;
					if (scale <= 0.5f)
					{
						return 0f;
					}
					return (scale - 0.5f) / 0.5f;
				}
			}

			// Token: 0x06001C64 RID: 7268 RVA: 0x0050ECA8 File Offset: 0x0050CEA8
			public void PushAnchor(ref Vector2 anchorPosition)
			{
				float num = 50f * this.Opacity;
				anchorPosition.Y -= num;
			}

			// Token: 0x06001C65 RID: 7269 RVA: 0x0050ECD0 File Offset: 0x0050CED0
			public void DrawInGame(SpriteBatch sb, Vector2 bottomAnchorPosition)
			{
				float opacity = this.Opacity;
				if (opacity > 0f)
				{
					float num = this.Scale * 1.1f;
					Vector2 vector = (FontAssets.ItemStack.Value.MeasureString(this._title) + new Vector2(58f, 10f)) * num;
					Rectangle r = Utils.CenteredRectangle(bottomAnchorPosition + new Vector2(0f, -vector.Y * 0.5f), vector);
					Vector2 mouseScreen = Main.MouseScreen;
					bool flag = r.Contains(mouseScreen.ToPoint());
					Color c = flag ? (new Color(64, 109, 164) * 0.75f) : (new Color(64, 109, 164) * 0.5f);
					Utils.DrawInvBG(sb, r, c);
					float num2 = num * 0.3f;
					Vector2 vector2 = r.Right() - Vector2.UnitX * num * (12f + num2 * (float)this._achievementIconFrame.Width);
					sb.Draw(this._achievementTexture.Value, vector2, new Rectangle?(this._achievementIconFrame), Color.White * opacity, 0f, new Vector2(0f, (float)(this._achievementIconFrame.Height / 2)), num2, SpriteEffects.None, 0f);
					sb.Draw(this._achievementBorderTexture.Value, vector2, null, Color.White * opacity, 0f, new Vector2(4f, (float)(this._achievementBorderTexture.Height() / 2)), num2, SpriteEffects.None, 0f);
					Color value = new Color((int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)(Main.mouseTextColor / 5), (int)Main.mouseTextColor);
					Utils.DrawBorderString(sb, this._title, vector2 - Vector2.UnitX * 10f, value * opacity, num * 0.9f, 1f, 0.4f, -1);
					if (flag)
					{
						this.OnMouseOver();
					}
				}
			}

			// Token: 0x06001C66 RID: 7270 RVA: 0x0050EEDC File Offset: 0x0050D0DC
			private void OnMouseOver()
			{
				if (PlayerInput.IgnoreMouseInterface)
				{
					return;
				}
				Main.player[Main.myPlayer].mouseInterface = true;
				if (Main.mouseLeft && Main.mouseLeftRelease)
				{
					Main.mouseLeftRelease = false;
					if (Main.gameMenu)
					{
						if (Main.menuMode == 0)
						{
							IngameFancyUI.OpenAchievementsAndGoto(this._theAchievement);
						}
					}
					else
					{
						IngameFancyUI.OpenAchievementsAndGoto(this._theAchievement);
					}
					this._ingameDisplayTimeLeft = 0;
					this.ShouldBeRemoved = true;
				}
			}

			// Token: 0x06001C67 RID: 7271 RVA: 0x0050EF4A File Offset: 0x0050D14A
			public void DrawInNotificationsArea(SpriteBatch spriteBatch, Rectangle area, ref int gamepadPointLocalIndexTouse)
			{
				Utils.DrawInvBG(spriteBatch, area, Color.Red);
			}

			// Token: 0x0400177F RID: 6015
			private Achievement _theAchievement;

			// Token: 0x04001780 RID: 6016
			private Asset<Texture2D> _achievementTexture;

			// Token: 0x04001781 RID: 6017
			private Asset<Texture2D> _achievementBorderTexture;

			// Token: 0x04001782 RID: 6018
			private const int _iconSize = 64;

			// Token: 0x04001783 RID: 6019
			private const int _iconSizeWithSpace = 66;

			// Token: 0x04001784 RID: 6020
			private const int _iconsPerRow = 8;

			// Token: 0x04001785 RID: 6021
			private int _iconIndex;

			// Token: 0x04001786 RID: 6022
			private Rectangle _achievementIconFrame;

			// Token: 0x04001787 RID: 6023
			private string _title;

			// Token: 0x04001788 RID: 6024
			private int _ingameDisplayTimeLeft;
		}

		// Token: 0x020001E7 RID: 487
		public class PlayerWantsToJoinGamePopup : IInGameNotification
		{
			// Token: 0x170002A5 RID: 677
			// (get) Token: 0x06001C68 RID: 7272 RVA: 0x0050EF58 File Offset: 0x0050D158
			private float Scale
			{
				get
				{
					if (this._timeLeft < 30)
					{
						return MathHelper.Lerp(0f, 1f, (float)this._timeLeft / 30f);
					}
					if (this._timeLeft > 1785)
					{
						return MathHelper.Lerp(1f, 0f, ((float)this._timeLeft - 1785f) / 15f);
					}
					return 1f;
				}
			}

			// Token: 0x170002A6 RID: 678
			// (get) Token: 0x06001C69 RID: 7273 RVA: 0x0050EFC4 File Offset: 0x0050D1C4
			private float Opacity
			{
				get
				{
					float scale = this.Scale;
					if (scale <= 0.5f)
					{
						return 0f;
					}
					return (scale - 0.5f) / 0.5f;
				}
			}

			// Token: 0x170002A7 RID: 679
			// (get) Token: 0x06001C6A RID: 7274 RVA: 0x0050EFF3 File Offset: 0x0050D1F3
			// (set) Token: 0x06001C6B RID: 7275 RVA: 0x0050EFFB File Offset: 0x0050D1FB
			public object CreationObject { get; private set; }

			// Token: 0x06001C6C RID: 7276 RVA: 0x0050F004 File Offset: 0x0050D204
			public PlayerWantsToJoinGamePopup(UserJoinToServerRequest request)
			{
				this._request = request;
				this.CreationObject = request;
				this._timeLeft = 1800;
			}

			// Token: 0x170002A8 RID: 680
			// (get) Token: 0x06001C6D RID: 7277 RVA: 0x0050F025 File Offset: 0x0050D225
			public bool ShouldBeRemoved
			{
				get
				{
					return this._timeLeft <= 0;
				}
			}

			// Token: 0x06001C6E RID: 7278 RVA: 0x0050F033 File Offset: 0x0050D233
			public void Update()
			{
				this._timeLeft--;
			}

			// Token: 0x06001C6F RID: 7279 RVA: 0x0050F044 File Offset: 0x0050D244
			public void DrawInGame(SpriteBatch spriteBatch, Vector2 bottomAnchorPosition)
			{
				float opacity = this.Opacity;
				if (opacity > 0f)
				{
					string text = Utils.FormatWith(this._request.GetUserWrapperText(), new
					{
						DisplayName = this._request.UserDisplayName,
						FullId = this._request.UserFullIdentifier
					});
					float num = this.Scale * 1.1f;
					Vector2 vector = (FontAssets.ItemStack.Value.MeasureString(text) + new Vector2(58f, 10f)) * num;
					Rectangle r = Utils.CenteredRectangle(bottomAnchorPosition + new Vector2(0f, -vector.Y * 0.5f), vector);
					Vector2 mouseScreen = Main.MouseScreen;
					Color c = r.Contains(mouseScreen.ToPoint()) ? (new Color(64, 109, 164) * 0.75f) : (new Color(64, 109, 164) * 0.5f);
					Utils.DrawInvBG(spriteBatch, r, c);
					Vector2 vector2 = new Vector2((float)r.Left, (float)r.Center.Y);
					vector2.X += 32f;
					Texture2D value = Main.Assets.Request<Texture2D>("Images/UI/ButtonPlay", 1).Value;
					Vector2 vector3 = new Vector2((float)(r.Left + 7), MathHelper.Lerp((float)r.Top, (float)r.Bottom, 0.5f) - (float)(value.Height / 2) - 1f);
					bool flag = Utils.CenteredRectangle(vector3 + new Vector2((float)(value.Width / 2), 0f), value.Size()).Contains(mouseScreen.ToPoint());
					spriteBatch.Draw(value, vector3, null, Color.White * (flag ? 1f : 0.5f), 0f, new Vector2(0f, 0.5f) * value.Size(), 1f, SpriteEffects.None, 0f);
					if (flag)
					{
						this.OnMouseOver(false);
					}
					value = Main.Assets.Request<Texture2D>("Images/UI/ButtonDelete", 1).Value;
					vector3 = new Vector2((float)(r.Left + 7), MathHelper.Lerp((float)r.Top, (float)r.Bottom, 0.5f) + (float)(value.Height / 2) + 1f);
					flag = Utils.CenteredRectangle(vector3 + new Vector2((float)(value.Width / 2), 0f), value.Size()).Contains(mouseScreen.ToPoint());
					spriteBatch.Draw(value, vector3, null, Color.White * (flag ? 1f : 0.5f), 0f, new Vector2(0f, 0.5f) * value.Size(), 1f, SpriteEffects.None, 0f);
					if (flag)
					{
						this.OnMouseOver(true);
					}
					Color value2 = new Color((int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)(Main.mouseTextColor / 5), (int)Main.mouseTextColor);
					Utils.DrawBorderString(spriteBatch, text, r.Center.ToVector2() + new Vector2(10f, 0f), value2 * opacity, num * 0.9f, 0.5f, 0.4f, -1);
				}
			}

			// Token: 0x06001C70 RID: 7280 RVA: 0x0050F3B0 File Offset: 0x0050D5B0
			private void OnMouseOver(bool reject = false)
			{
				if (PlayerInput.IgnoreMouseInterface)
				{
					return;
				}
				Main.player[Main.myPlayer].mouseInterface = true;
				if (Main.mouseLeft && Main.mouseLeftRelease)
				{
					Main.mouseLeftRelease = false;
					this._timeLeft = 0;
					if (reject)
					{
						this._request.Reject();
						return;
					}
					this._request.Accept();
				}
			}

			// Token: 0x06001C71 RID: 7281 RVA: 0x0050F40C File Offset: 0x0050D60C
			public void PushAnchor(ref Vector2 positionAnchorBottom)
			{
				float num = 70f * this.Opacity;
				positionAnchorBottom.Y -= num;
			}

			// Token: 0x06001C72 RID: 7282 RVA: 0x0050F434 File Offset: 0x0050D634
			public void DrawInNotificationsArea(SpriteBatch spriteBatch, Rectangle area, ref int gamepadPointLocalIndexTouse)
			{
				string userWrapperText = this._request.GetUserWrapperText();
				string userDisplayName = this._request.UserDisplayName;
				Utils.TrimTextIfNeeded(ref userDisplayName, FontAssets.MouseText.Value, 0.9f, (float)(area.Width / 4));
				string text = Utils.FormatWith(userWrapperText, new
				{
					DisplayName = userDisplayName,
					FullId = this._request.UserFullIdentifier
				});
				Vector2 mouseScreen = Main.MouseScreen;
				Color c = area.Contains(mouseScreen.ToPoint()) ? (new Color(64, 109, 164) * 0.75f) : (new Color(64, 109, 164) * 0.5f);
				Utils.DrawInvBG(spriteBatch, area, c);
				Vector2 pos = new Vector2((float)area.Left, (float)area.Center.Y);
				pos.X += 32f;
				Texture2D value = Main.Assets.Request<Texture2D>("Images/UI/ButtonPlay", 1).Value;
				Vector2 vector = new Vector2((float)(area.Left + 7), MathHelper.Lerp((float)area.Top, (float)area.Bottom, 0.5f) - (float)(value.Height / 2) - 1f);
				bool flag = Utils.CenteredRectangle(vector + new Vector2((float)(value.Width / 2), 0f), value.Size()).Contains(mouseScreen.ToPoint());
				spriteBatch.Draw(value, vector, null, Color.White * (flag ? 1f : 0.5f), 0f, new Vector2(0f, 0.5f) * value.Size(), 1f, SpriteEffects.None, 0f);
				if (flag)
				{
					this.OnMouseOver(false);
				}
				value = Main.Assets.Request<Texture2D>("Images/UI/ButtonDelete", 1).Value;
				vector = new Vector2((float)(area.Left + 7), MathHelper.Lerp((float)area.Top, (float)area.Bottom, 0.5f) + (float)(value.Height / 2) + 1f);
				flag = Utils.CenteredRectangle(vector + new Vector2((float)(value.Width / 2), 0f), value.Size()).Contains(mouseScreen.ToPoint());
				spriteBatch.Draw(value, vector, null, Color.White * (flag ? 1f : 0.5f), 0f, new Vector2(0f, 0.5f) * value.Size(), 1f, SpriteEffects.None, 0f);
				if (flag)
				{
					this.OnMouseOver(true);
				}
				pos.X += 6f;
				Color color = new Color((int)Main.mouseTextColor, (int)Main.mouseTextColor, (int)(Main.mouseTextColor / 5), (int)Main.mouseTextColor);
				Utils.DrawBorderString(spriteBatch, text, pos, color, 0.9f, 0f, 0.4f, -1);
			}

			// Token: 0x0400178B RID: 6027
			private int _timeLeft;

			// Token: 0x0400178C RID: 6028
			private const int _timeLeftMax = 1800;

			// Token: 0x0400178D RID: 6029
			private UserJoinToServerRequest _request;
		}
	}
}
