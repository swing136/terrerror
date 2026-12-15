using System;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria.DataStructures;
using Terraria.Graphics.Shaders;

namespace Terraria.GameContent.Dyes
{
	// Token: 0x020005BF RID: 1471
	public class TwilightDyeShaderData : ArmorShaderData
	{
		// Token: 0x06003352 RID: 13138 RVA: 0x005D5085 File Offset: 0x005D3285
		public TwilightDyeShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
		{
		}

		// Token: 0x06003353 RID: 13139 RVA: 0x005D5090 File Offset: 0x005D3290
		public override void Apply(Entity entity, DrawData? drawData)
		{
			if (drawData != null)
			{
				Player player = entity as Player;
				if (player != null && !player.isDisplayDollOrInanimate && !player.isHatRackDoll)
				{
					base.UseTargetPosition(Main.screenPosition + drawData.Value.position);
				}
				else if (entity is Projectile)
				{
					base.UseTargetPosition(Main.screenPosition + drawData.Value.position);
				}
				else
				{
					base.UseTargetPosition(drawData.Value.position);
				}
			}
			base.Apply(entity, drawData);
		}
	}
}
