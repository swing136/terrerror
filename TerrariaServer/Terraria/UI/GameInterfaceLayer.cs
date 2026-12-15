using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria.GameInput;

namespace Terraria.UI
{
	// Token: 0x020001E2 RID: 482
	public class GameInterfaceLayer
	{
		// Token: 0x06001C47 RID: 7239 RVA: 0x0050E817 File Offset: 0x0050CA17
		public GameInterfaceLayer(string name, InterfaceScaleType scaleType)
		{
			this.Name = name;
			this.ScaleType = scaleType;
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x0050E830 File Offset: 0x0050CA30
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

		// Token: 0x06001C49 RID: 7241 RVA: 0x0012871C File Offset: 0x0012691C
		protected virtual bool DrawSelf()
		{
			return true;
		}

		// Token: 0x0400177C RID: 6012
		public readonly string Name;

		// Token: 0x0400177D RID: 6013
		public InterfaceScaleType ScaleType;
	}
}
