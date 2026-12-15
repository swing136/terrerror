using System;
using Microsoft.Xna.Framework;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Shaders
{
	// Token: 0x020005CB RID: 1483
	public class MoonLordScreenShaderData : ScreenShaderData
	{
		// Token: 0x0600337D RID: 13181 RVA: 0x005D6EF4 File Offset: 0x005D50F4
		public MoonLordScreenShaderData(string passName, bool aimAtPlayer) : base(passName)
		{
			this._aimAtPlayer = aimAtPlayer;
		}

		// Token: 0x0600337E RID: 13182 RVA: 0x005D6F04 File Offset: 0x005D5104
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

		// Token: 0x0600337F RID: 13183 RVA: 0x005D70DC File Offset: 0x005D52DC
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

		// Token: 0x040063D4 RID: 25556
		private bool _aimAtPlayer;

		// Token: 0x040063D5 RID: 25557
		public static float LatestFilterStrength = 1f;

		// Token: 0x040063D6 RID: 25558
		private Vector2 _targetPositionInWorld;
	}
}
