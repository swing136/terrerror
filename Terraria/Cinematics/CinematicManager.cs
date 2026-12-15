using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Cinematics
{
	// Token: 0x02000AFC RID: 2812
	public class CinematicManager
	{
		// Token: 0x0600516F RID: 20847 RVA: 0x006F9280 File Offset: 0x006F7480
		public void Update(GameTime gameTime)
		{
			if (this._films.Count > 0)
			{
				if (!this._films[0].IsActive)
				{
					this._films[0].OnBegin();
				}
				if (FocusHelper.UpdateVisualEffects && !this._films[0].OnUpdate(gameTime))
				{
					this._films[0].OnEnd();
					this._films.RemoveAt(0);
				}
			}
		}

		// Token: 0x06005170 RID: 20848 RVA: 0x006F92F7 File Offset: 0x006F74F7
		public void PlayFilm(Film film)
		{
			this._films.Add(film);
		}

		// Token: 0x06005171 RID: 20849 RVA: 0x0000B7AA File Offset: 0x000099AA
		public void StopAll()
		{
		}

		// Token: 0x040078B8 RID: 30904
		public static CinematicManager Instance = new CinematicManager();

		// Token: 0x040078B9 RID: 30905
		private List<Film> _films = new List<Film>();
	}
}
