using System;
using Microsoft.Xna.Framework;

namespace Terraria.GameContent.UI
{
	// Token: 0x020005C7 RID: 1479
	public class UIPopupText
	{
		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x060033C6 RID: 13254 RVA: 0x0001705F File Offset: 0x0001525F
		public float TargetScale
		{
			get
			{
				return 1f;
			}
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x005D82C2 File Offset: 0x005D64C2
		public void PrepareDisplayText()
		{
			this.displayText = this.name;
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x005D82D0 File Offset: 0x005D64D0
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

		// Token: 0x060033C9 RID: 13257 RVA: 0x005D85E0 File Offset: 0x005D67E0
		public Vector2 GetTextHitbox()
		{
			string text = this.displayText;
			Vector2 vector = FontAssets.MouseText.Value.MeasureString(text);
			vector *= this.scale;
			vector.Y *= 0.8f;
			return vector;
		}

		// Token: 0x0400639C RID: 25500
		public Vector2 position;

		// Token: 0x0400639D RID: 25501
		public Vector2 velocity;

		// Token: 0x0400639E RID: 25502
		public float alpha;

		// Token: 0x0400639F RID: 25503
		public int alphaDir = 1;

		// Token: 0x040063A0 RID: 25504
		public string name;

		// Token: 0x040063A1 RID: 25505
		public string displayText;

		// Token: 0x040063A2 RID: 25506
		public float scale = 1f;

		// Token: 0x040063A3 RID: 25507
		public float rotation;

		// Token: 0x040063A4 RID: 25508
		public Color color;

		// Token: 0x040063A5 RID: 25509
		public bool active;

		// Token: 0x040063A6 RID: 25510
		public int lifeTime;

		// Token: 0x040063A7 RID: 25511
		public int framesSinceSpawn;

		// Token: 0x040063A8 RID: 25512
		public static int activeTime = 60;

		// Token: 0x040063A9 RID: 25513
		public UIPopupTextContext context;
	}
}
