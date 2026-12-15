using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.DataStructures;
using Terraria.GameContent;
using Terraria.ID;

namespace Terraria.Graphics.Renderers
{
	// Token: 0x020004C4 RID: 1220
	public class MapHeadRenderer : INeedRenderTargetContent
	{
		// Token: 0x06002E1B RID: 11803 RVA: 0x005AEC6C File Offset: 0x005ACE6C
		public MapHeadRenderer()
		{
			for (int i = 0; i < this._playerRenders.Length; i++)
			{
				this._playerRenders[i] = new PlayerHeadDrawRenderTargetContent();
			}
		}

		// Token: 0x06002E1C RID: 11804 RVA: 0x005AECBC File Offset: 0x005ACEBC
		public void Reset()
		{
			this._anyDirty = false;
			this._drawData.Clear();
			for (int i = 0; i < this._playerRenders.Length; i++)
			{
				this._playerRenders[i].Reset();
			}
		}

		// Token: 0x06002E1D RID: 11805 RVA: 0x005AECFC File Offset: 0x005ACEFC
		public void DrawPlayerHead(Camera camera, Player drawPlayer, Vector2 position, float alpha = 1f, float scale = 1f, Color borderColor = default(Color))
		{
			PlayerHeadDrawRenderTargetContent playerHeadDrawRenderTargetContent = this._playerRenders[drawPlayer.whoAmI];
			playerHeadDrawRenderTargetContent.UsePlayer(drawPlayer);
			playerHeadDrawRenderTargetContent.UseColor(borderColor);
			playerHeadDrawRenderTargetContent.Request();
			this._anyDirty = true;
			this._drawData.Clear();
			if (playerHeadDrawRenderTargetContent.IsReady)
			{
				RenderTarget2D target = playerHeadDrawRenderTargetContent.GetTarget();
				this._drawData.Add(new DrawData(target, position, null, Color.White, 0f, target.Size() / 2f, scale, SpriteEffects.None, 0f));
				this.RenderDrawData(drawPlayer);
			}
		}

		// Token: 0x06002E1E RID: 11806 RVA: 0x005AED94 File Offset: 0x005ACF94
		private void RenderDrawData(Player drawPlayer)
		{
			Effect pixelShader = Main.pixelShader;
			SpriteBatch spriteBatch = Main.spriteBatch;
			for (int i = 0; i < this._drawData.Count; i++)
			{
				DrawData drawData = this._drawData[i];
				if (drawData.sourceRect == null)
				{
					drawData.sourceRect = new Rectangle?(drawData.texture.Frame(1, 1, 0, 0, 0, 0));
				}
				PlayerDrawHelper.SetShaderForData(drawPlayer, drawPlayer.cHead, ref drawData);
				if (drawData.texture != null)
				{
					drawData.Draw(spriteBatch);
				}
			}
			pixelShader.CurrentTechnique.Passes[0].Apply();
		}

		// Token: 0x170003EB RID: 1003
		// (get) Token: 0x06002E1F RID: 11807 RVA: 0x005AEE2F File Offset: 0x005AD02F
		public bool IsReady
		{
			get
			{
				return !this._anyDirty;
			}
		}

		// Token: 0x06002E20 RID: 11808 RVA: 0x005AEE3C File Offset: 0x005AD03C
		public void PrepareRenderTarget(GraphicsDevice device, SpriteBatch spriteBatch)
		{
			if (!this._anyDirty)
			{
				return;
			}
			for (int i = 0; i < this._playerRenders.Length; i++)
			{
				this._playerRenders[i].PrepareRenderTarget(device, spriteBatch);
			}
			this._anyDirty = false;
		}

		// Token: 0x06002E21 RID: 11809 RVA: 0x005AEE7C File Offset: 0x005AD07C
		private void CreateOutlines(float alpha, float scale, Color borderColor)
		{
			if (borderColor != Color.Transparent)
			{
				List<DrawData> collection = new List<DrawData>(this._drawData);
				List<DrawData> list = new List<DrawData>(this._drawData);
				this._drawData.Clear();
				float num = 2f * scale;
				Color color = borderColor * (alpha * alpha);
				Color color2 = Color.Black;
				color2 *= alpha * alpha;
				int colorOnlyShaderIndex = ContentSamples.DyeShaderIDs.ColorOnlyShaderIndex;
				for (int i = 0; i < list.Count; i++)
				{
					DrawData value = list[i];
					value.shader = colorOnlyShaderIndex;
					value.color = color2;
					list[i] = value;
				}
				int num2 = 2;
				Vector2 zero;
				for (int j = -num2; j <= num2; j++)
				{
					for (int k = -num2; k <= num2; k++)
					{
						if (Math.Abs(j) + Math.Abs(k) == num2)
						{
							zero = new Vector2((float)j * num, (float)k * num);
							for (int l = 0; l < list.Count; l++)
							{
								DrawData item = list[l];
								item.position += zero;
								this._drawData.Add(item);
							}
						}
					}
				}
				for (int m = 0; m < list.Count; m++)
				{
					DrawData value2 = list[m];
					value2.shader = colorOnlyShaderIndex;
					value2.color = color;
					list[m] = value2;
				}
				zero = Vector2.Zero;
				num2 = 1;
				for (int n = -num2; n <= num2; n++)
				{
					for (int num3 = -num2; num3 <= num2; num3++)
					{
						if (Math.Abs(n) + Math.Abs(num3) == num2)
						{
							zero = new Vector2((float)n * num, (float)num3 * num);
							for (int num4 = 0; num4 < list.Count; num4++)
							{
								DrawData item2 = list[num4];
								item2.position += zero;
								this._drawData.Add(item2);
							}
						}
					}
				}
				this._drawData.AddRange(collection);
			}
		}

		// Token: 0x04005EDA RID: 24282
		private bool _anyDirty;

		// Token: 0x04005EDB RID: 24283
		private PlayerHeadDrawRenderTargetContent[] _playerRenders = new PlayerHeadDrawRenderTargetContent[255];

		// Token: 0x04005EDC RID: 24284
		private readonly List<DrawData> _drawData = new List<DrawData>();
	}
}
