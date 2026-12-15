using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameInput;

namespace Terraria.UI
{
	// Token: 0x02000233 RID: 563
	public class GameInterfaceLayer
	{
		// Token: 0x06001FD2 RID: 8146 RVA: 0x0053316F File Offset: 0x0053136F
		public GameInterfaceLayer(string name, InterfaceScaleType scaleType)
		{
			this.Name = name;
			this.ScaleType = scaleType;
		}

		// Token: 0x06001FD3 RID: 8147 RVA: 0x00533188 File Offset: 0x00531388
		public bool Draw()
		{
			Matrix transformMatrix;
			if (this.ScaleType == InterfaceScaleType.Game)
			{
				PlayerInput.SetZoom_World();
				transformMatrix = Main.GameViewMatrix.ZoomMatrix;
			}
			else if (this.ScaleType == InterfaceScaleType.UI)
			{
				PlayerInput.SetZoom_UI();
				transformMatrix = Main.UIScaleMatrix;
			}
			else
			{
				PlayerInput.SetZoom_Unscaled();
				transformMatrix = Matrix.Identity;
			}
			bool result = false;
			Main.spriteBatch.Begin(SpriteSortMode.Deferred, null, null, null, null, null, transformMatrix);
			try
			{
				result = this.DrawSelf();
			}
			catch (Exception e)
			{
				TimeLogger.DrawException(e);
			}
			Main.spriteBatch.End();
			return result;
		}

		// Token: 0x06001FD4 RID: 8148 RVA: 0x0003AE5D File Offset: 0x0003905D
		protected virtual bool DrawSelf()
		{
			return true;
		}

		// Token: 0x040019DA RID: 6618
		public readonly string Name;

		// Token: 0x040019DB RID: 6619
		public InterfaceScaleType ScaleType;
	}
}
