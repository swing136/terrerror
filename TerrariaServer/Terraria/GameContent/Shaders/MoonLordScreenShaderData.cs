using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Shaders
{
	// Token: 0x020006FC RID: 1788
	public class MoonLordScreenShaderData : ScreenShaderData
	{
		// Token: 0x06003DBE RID: 15806 RVA: 0x0062A13C File Offset: 0x0062833C
		public MoonLordScreenShaderData(string passName, bool aimAtPlayer) : base(passName)
		{
			this._aimAtPlayer = aimAtPlayer;
		}

		// Token: 0x06003DBF RID: 15807 RVA: 0x0062A14C File Offset: 0x0062834C
		private void UpdateMoonLordIndex()
		{
			if (this._aimAtPlayer)
			{
				return;
			}
			Vector2 vector = Vector2.Zero;
			Vector2 value = Vector2.Zero;
			float num = 0f;
			float num2 = 0f;
			for (int i = 0; i < Main.npc.Length; i++)
			{
				if (Main.npc[i].active)
				{
					if (Main.npc[i].type == 398)
					{
						vector = Main.npc[i].Center;
						if (Main.npc[i].ai[0] == -2f)
						{
							num2 = Utils.Remap(Main.npc[i].ai[1], 55f, 60f, 1f, 0f, true);
						}
					}
					if (Main.npc[i].type == 400 && Main.npc[i].ai[0] == 4f)
					{
						float num3 = Main.npc[i].ai[1];
						int j = 0;
						int num4 = 0;
						int[,] moonLordAttacksArray = NPC.MoonLordAttacksArray2;
						while (j < 10)
						{
							float num5 = (float)moonLordAttacksArray[1, j];
							if (num5 + (float)num4 > num3)
							{
								break;
							}
							num4 += (int)num5;
							j++;
						}
						int num6 = (int)num3 - num4;
						float num7 = Utils.Remap((float)num6, 0f, 180f, 0f, 1f, true) * Utils.Remap((float)num6, 340f, 360f, 1f, 0f, true);
						if (num7 > num)
						{
							value = Main.npc[i].Center;
							num = num7;
						}
					}
				}
			}
			this._targetPositionInWorld = vector;
			if (num > 0f)
			{
				this._targetPositionInWorld = Vector2.Lerp(this._targetPositionInWorld, value, num);
			}
			if (num2 > 0f)
			{
				this._targetPositionInWorld = Vector2.Lerp(this._targetPositionInWorld, vector, num2);
			}
		}

		// Token: 0x06003DC0 RID: 15808 RVA: 0x0062A324 File Offset: 0x00628524
		public override void Apply()
		{
			MoonLordScreenShaderData.LatestFilterStrength = 0f;
			this.UpdateMoonLordIndex();
			if (this._aimAtPlayer)
			{
				MoonLordScreenShaderData.LatestFilterStrength = 1f;
				base.UseTargetPosition(Main.SceneMetrics.Center);
			}
			else
			{
				MoonLordScreenShaderData.LatestFilterStrength = Utils.Remap(Vector2.Distance(this._targetPositionInWorld, Main.SceneMetrics.Center), 4000f, 8000f, 1f, 0f, true);
				base.UseTargetPosition(this._targetPositionInWorld);
			}
			base.Apply();
		}

		// Token: 0x04006B97 RID: 27543
		private bool _aimAtPlayer;

		// Token: 0x04006B98 RID: 27544
		public static float LatestFilterStrength = 1f;

		// Token: 0x04006B99 RID: 27545
		private Vector2 _targetPositionInWorld;
	}
}
