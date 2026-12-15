using System;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.Effects
{
	// Token: 0x02000490 RID: 1168
	public abstract class GameEffect
	{
		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06002D00 RID: 11520 RVA: 0x0059F99B File Offset: 0x0059DB9B
		public bool IsLoaded
		{
			get
			{
				return this._isLoaded;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06002D01 RID: 11521 RVA: 0x0059F9A3 File Offset: 0x0059DBA3
		public EffectPriority Priority
		{
			get
			{
				return this._priority;
			}
		}

		// Token: 0x06002D02 RID: 11522 RVA: 0x0059F9AB File Offset: 0x0059DBAB
		public void Load()
		{
			if (this._isLoaded)
			{
				return;
			}
			this._isLoaded = true;
			this.OnLoad();
		}

		// Token: 0x06002D03 RID: 11523 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnLoad()
		{
		}

		// Token: 0x06002D04 RID: 11524
		public abstract bool IsVisible();

		// Token: 0x06002D05 RID: 11525
		public abstract void Activate(Vector2 position, params object[] args);

		// Token: 0x06002D06 RID: 11526
		public abstract void Deactivate(params object[] args);

		// Token: 0x04005D9C RID: 23964
		public float Opacity;

		// Token: 0x04005D9D RID: 23965
		protected bool _isLoaded;

		// Token: 0x04005D9E RID: 23966
		protected EffectPriority _priority;
	}
}
