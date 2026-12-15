using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Cinematics
{
	// Token: 0x02000AFB RID: 2811
	public class CinematicManager
	{
		// Token: 0x06005166 RID: 20838 RVA: 0x006F7550 File Offset: 0x006F5750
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

		// Token: 0x06005167 RID: 20839 RVA: 0x006F75C7 File Offset: 0x006F57C7
		public void PlayFilm(Film film)
		{
			this._films.Add(film);
		}

		// Token: 0x06005168 RID: 20840 RVA: 0x0001997E File Offset: 0x00017B7E
		public void StopAll()
		{
		}

		// Token: 0x040078B1 RID: 30897
		public static CinematicManager Instance = new CinematicManager();

		// Token: 0x040078B2 RID: 30898
		private List<Film> _films = new List<Film>();
	}
}
