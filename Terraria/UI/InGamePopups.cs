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
	// Token: 0x0200027D RID: 637
	public class InGamePopups
	{
		// Token: 0x0200027E RID: 638
		public class AchievementUnlockedPopup : IInGameNotification
		{
			// Token: 0x1700032D RID: 813
			// (get) Token: 0x0600211F RID: 8479 RVA: 0x00539742 File Offset: 0x00537942
			// (set) Token: 0x06002120 RID: 8480 RVA: 0x0053974A File Offset: 0x0053794A
			public bool ShouldBeRemoved { get; private set; }

			// Token: 0x1700032E RID: 814
			// (get) Token: 0x06002121 RID: 8481 RVA: 0x00539753 File Offset: 0x00537953
			// (set) Token: 0x06002122 RID: 8482 RVA: 0x0053975B File Offset: 0x0053795B
			public object CreationObject { get; private set; }

			// Token: 0x06002123 RID: 8483 RVA: 0x00539764 File Offset: 0x00537964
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

			// Token: 0x06002124 RID: 8484 RVA: 0x00539800 File Offset: 0x00537A00
			public void Update()
			{
				this._ingameDisplayTimeLeft--;
				if (this._ingameDisplayTimeLeft < 0)
				{
					this._ingameDisplayTimeLeft = 0;
				}
			}

			// Token: 0x1700032F RID: 815
			// (get) Token: 0x06002125 RID: 8485 RVA: 0x00539820 File Offset: 0x00537A20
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

			// Token: 0x17000330 RID: 816
			// (get) Token: 0x06002126 RID: 8486 RVA: 0x0053988C File Offset: 0x00537A8C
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

			// Token: 0x06002127 RID: 8487 RVA: 0x005398BC File Offset: 0x00537ABC
			public void PushAnchor(ref Vector2 anchorPosition)
			{
				float num = 50f * this.Opacity;
				anchorPosition.Y -= num;
			}

			// Token: 0x06002128 RID: 8488 RVA: 0x005398E4 File Offset: 0x00537AE4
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

			// Token: 0x06002129 RID: 8489 RVA: 0x00539AF0 File Offset: 0x00537CF0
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

			// Token: 0x0600212A RID: 8490 RVA: 0x00539B5E File Offset: 0x00537D5E
			public void DrawInNotificationsArea(SpriteBatch spriteBatch, Rectangle area, ref int gamepadPointLocalIndexTouse)
			{
				Utils.DrawInvBG(spriteBatch, area, Color.Red);
			}

			// Token: 0x04001A83 RID: 6787
			private Achievement _theAchievement;

			// Token: 0x04001A84 RID: 6788
			private Asset<Texture2D> _achievementTexture;

			// Token: 0x04001A85 RID: 6789
			private Asset<Texture2D> _achievementBorderTexture;

			// Token: 0x04001A86 RID: 6790
			private const int _iconSize = 64;

			// Token: 0x04001A87 RID: 6791
			private const int _iconSizeWithSpace = 66;

			// Token: 0x04001A88 RID: 6792
			private const int _iconsPerRow = 8;

			// Token: 0x04001A89 RID: 6793
			private int _iconIndex;

			// Token: 0x04001A8A RID: 6794
			private Rectangle _achievementIconFrame;

			// Token: 0x04001A8B RID: 6795
			private string _title;

			// Token: 0x04001A8C RID: 6796
			private int _ingameDisplayTimeLeft;
		}

		// Token: 0x0200027F RID: 639
		public class PlayerWantsToJoinGamePopup : IInGameNotification
		{
			// Token: 0x17000331 RID: 817
			// (get) Token: 0x0600212B RID: 8491 RVA: 0x00539B6C File Offset: 0x00537D6C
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

			// Token: 0x17000332 RID: 818
			// (get) Token: 0x0600212C RID: 8492 RVA: 0x00539BD8 File Offset: 0x00537DD8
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

			// Token: 0x17000333 RID: 819
			// (get) Token: 0x0600212D RID: 8493 RVA: 0x00539C07 File Offset: 0x00537E07
			// (set) Token: 0x0600212E RID: 8494 RVA: 0x00539C0F File Offset: 0x00537E0F
			public object CreationObject { get; private set; }

			// Token: 0x0600212F RID: 8495 RVA: 0x00539C18 File Offset: 0x00537E18
			public PlayerWantsToJoinGamePopup(UserJoinToServerRequest request)
			{
				this._request = request;
				this.CreationObject = request;
				this._timeLeft = 1800;
			}

			// Token: 0x17000334 RID: 820
			// (get) Token: 0x06002130 RID: 8496 RVA: 0x00539C39 File Offset: 0x00537E39
			public bool ShouldBeRemoved
			{
				get
				{
					return this._timeLeft <= 0;
				}
			}

			// Token: 0x06002131 RID: 8497 RVA: 0x00539C47 File Offset: 0x00537E47
			public void Update()
			{
				this._timeLeft--;
			}

			// Token: 0x06002132 RID: 8498 RVA: 0x00539C58 File Offset: 0x00537E58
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

			// Token: 0x06002133 RID: 8499 RVA: 0x00539FC4 File Offset: 0x005381C4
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

			// Token: 0x06002134 RID: 8500 RVA: 0x0053A020 File Offset: 0x00538220
			public void PushAnchor(ref Vector2 positionAnchorBottom)
			{
				float num = 70f * this.Opacity;
				positionAnchorBottom.Y -= num;
			}

			// Token: 0x06002135 RID: 8501 RVA: 0x0053A048 File Offset: 0x00538248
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

			// Token: 0x04001A8F RID: 6799
			private int _timeLeft;

			// Token: 0x04001A90 RID: 6800
			private const int _timeLeftMax = 1800;

			// Token: 0x04001A91 RID: 6801
			private UserJoinToServerRequest _request;
		}
	}
}
