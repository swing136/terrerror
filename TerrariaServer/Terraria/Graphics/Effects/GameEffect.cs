using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.Effects
{
	// Token: 0x0200048C RID: 1164
	public abstract class GameEffect
	{
		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06002BD9 RID: 11225 RVA: 0x0059BD0B File Offset: 0x00599F0B
		public bool IsLoaded
		{
			get
			{
				return this._isLoaded;
			}
		}

		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06002BDA RID: 11226 RVA: 0x0059BD13 File Offset: 0x00599F13
		public EffectPriority Priority
		{
			get
			{
				return this._priority;
			}
		}

		// Token: 0x06002BDB RID: 11227 RVA: 0x0059BD1B File Offset: 0x00599F1B
		public void Load()
		{
			if (this._isLoaded)
			{
				return;
			}
			this._isLoaded = true;
			this.OnLoad();
		}

		// Token: 0x06002BDC RID: 11228 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnLoad()
		{
		}

		// Token: 0x06002BDD RID: 11229
		public abstract bool IsVisible();

		// Token: 0x06002BDE RID: 11230
		public abstract void Activate(Vector2 position, params object[] args);

		// Token: 0x06002BDF RID: 11231
		public abstract void Deactivate(params object[] args);

		// Token: 0x04005D0B RID: 23819
		public float Opacity;

		// Token: 0x04005D0C RID: 23820
		protected bool _isLoaded;

		// Token: 0x04005D0D RID: 23821
		protected EffectPriority _priority;
	}
}
