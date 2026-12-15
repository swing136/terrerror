using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.UI
{
	// Token: 0x0200077D RID: 1917
	public class UIPopupText
	{
		// Token: 0x170004AA RID: 1194
		// (get) Token: 0x06003B64 RID: 15204 RVA: 0x000484F3 File Offset: 0x000466F3
		public float TargetScale
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x06003B65 RID: 15205 RVA: 0x006025F6 File Offset: 0x006007F6
		public void PrepareDisplayText()
		{
			this.displayText = this.name;
		}

		// Token: 0x06003B66 RID: 15206 RVA: 0x00602604 File Offset: 0x00600804
		public void Update(int whoAmI, UIPopupTextManager manager)
		{
			if (this.active)
			{
				this.framesSinceSpawn++;
				float targetScale = this.TargetScale;
				this.alpha += (float)this.alphaDir * 0.01f;
				if ((double)this.alpha <= 0.7)
				{
					this.alpha = 0.7f;
					this.alphaDir = 1;
				}
				if (this.alpha >= 1f)
				{
					this.alpha = 1f;
					this.alphaDir = -1;
				}
				bool flag = false;
				Vector2 textHitbox = this.GetTextHitbox();
				Rectangle rectangle = new Rectangle((int)(this.position.X - textHitbox.X / 2f), (int)(this.position.Y - textHitbox.Y / 2f), (int)textHitbox.X, (int)textHitbox.Y);
				for (int i = 0; i < 20; i++)
				{
					UIPopupText uipopupText = manager.popupText[i];
					if (uipopupText.active && i != whoAmI)
					{
						Vector2 textHitbox2 = uipopupText.GetTextHitbox();
						Rectangle value = new Rectangle((int)(uipopupText.position.X - textHitbox2.X / 2f), (int)(uipopupText.position.Y - textHitbox2.Y / 2f), (int)textHitbox2.X, (int)textHitbox2.Y);
						if (rectangle.Intersects(value) && (this.position.Y < uipopupText.position.Y || (this.position.Y == uipopupText.position.Y && whoAmI < i)))
						{
							flag = true;
							int num = manager.numActive;
							if (num > 3)
							{
								num = 3;
							}
							uipopupText.lifeTime = UIPopupText.activeTime + 15 * num;
							this.lifeTime = UIPopupText.activeTime + 15 * num;
						}
					}
				}
				if (!flag)
				{
					if (this.context != UIPopupTextContext.SpecialSeed || (this.scale != targetScale && this.lifeTime > 0))
					{
						this.velocity.Y = this.velocity.Y * 0.86f;
						if (this.scale == targetScale)
						{
							this.velocity.Y = this.velocity.Y * 0.4f;
						}
					}
				}
				else if (this.velocity.Y > -6f)
				{
					this.velocity.Y = this.velocity.Y - 0.2f;
				}
				else
				{
					this.velocity.Y = this.velocity.Y * 0.86f;
				}
				this.velocity.X = this.velocity.X * 0.93f;
				this.position += this.velocity;
				this.lifeTime--;
				if (this.lifeTime <= 0)
				{
					this.scale -= 0.03f * targetScale;
					if ((double)this.scale < 0.1 * (double)targetScale)
					{
						this.active = false;
					}
					this.lifeTime = 0;
					return;
				}
				if (this.scale < targetScale)
				{
					this.scale += 0.1f * targetScale;
				}
				if (this.scale > targetScale)
				{
					this.scale = targetScale;
				}
			}
		}

		// Token: 0x06003B67 RID: 15207 RVA: 0x00602914 File Offset: 0x00600B14
		public Vector2 GetTextHitbox()
		{
			string text = this.displayText;
			Vector2 vector = FontAssets.MouseText.Value.MeasureString(text);
			vector *= this.scale;
			vector.Y *= 0.8f;
			return vector;
		}

		// Token: 0x040067D2 RID: 26578
		public Vector2 position;

		// Token: 0x040067D3 RID: 26579
		public Vector2 velocity;

		// Token: 0x040067D4 RID: 26580
		public float alpha;

		// Token: 0x040067D5 RID: 26581
		public int alphaDir = 1;

		// Token: 0x040067D6 RID: 26582
		public string name;

		// Token: 0x040067D7 RID: 26583
		public string displayText;

		// Token: 0x040067D8 RID: 26584
		public float scale = 1f;

		// Token: 0x040067D9 RID: 26585
		public float rotation;

		// Token: 0x040067DA RID: 26586
		public Color color;

		// Token: 0x040067DB RID: 26587
		public bool active;

		// Token: 0x040067DC RID: 26588
		public int lifeTime;

		// Token: 0x040067DD RID: 26589
		public int framesSinceSpawn;

		// Token: 0x040067DE RID: 26590
		public static int activeTime = 60;

		// Token: 0x040067DF RID: 26591
		public UIPopupTextContext context;
	}
}
