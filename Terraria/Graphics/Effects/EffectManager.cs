using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.Effects
{
	// Token: 0x0200048B RID: 1163
	public abstract class EffectManager<T> where T : GameEffect
	{
		// Token: 0x170003CB RID: 971
		// (get) Token: 0x06002CE1 RID: 11489 RVA: 0x0059F143 File Offset: 0x0059D343
		public bool IsLoaded
		{
			get
			{
				return this._isLoaded;
			}
		}

		// Token: 0x170003CC RID: 972
		public T this[string key]
		{
			get
			{
				T result;
				if (this._effects.TryGetValue(key, out result))
				{
					return result;
				}
				return default(T);
			}
			set
			{
				this.Bind(key, value);
			}
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x0059F17E File Offset: 0x0059D37E
		public void Bind(string name, T effect)
		{
			this._effects[name] = effect;
			if (this._isLoaded)
			{
				effect.Load();
			}
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x0059F1A0 File Offset: 0x0059D3A0
		public void Load()
		{
			if (this._isLoaded)
			{
				return;
			}
			this._isLoaded = true;
			foreach (T t in this._effects.Values)
			{
				t.Load();
			}
		}

		// Token: 0x06002CE6 RID: 11494 RVA: 0x0059F20C File Offset: 0x0059D40C
		public T Activate(string name, Vector2 position = default(Vector2), params object[] args)
		{
			if (!this._effects.ContainsKey(name))
			{
				throw new MissingEffectException(string.Concat(new object[]
				{
					"Unable to find effect named: ",
					name,
					". Type: ",
					typeof(T),
					"."
				}));
			}
			T t = this._effects[name];
			this.OnActivate(t, position);
			t.Activate(position, args);
			return t;
		}

		// Token: 0x06002CE7 RID: 11495 RVA: 0x0059F284 File Offset: 0x0059D484
		public void Deactivate(string name, params object[] args)
		{
			if (!this._effects.ContainsKey(name))
			{
				throw new MissingEffectException(string.Concat(new object[]
				{
					"Unable to find effect named: ",
					name,
					". Type: ",
					typeof(T),
					"."
				}));
			}
			T t = this._effects[name];
			this.OnDeactivate(t);
			t.Deactivate(args);
		}

		// Token: 0x06002CE8 RID: 11496 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnActivate(T effect, Vector2 position)
		{
		}

		// Token: 0x06002CE9 RID: 11497 RVA: 0x0000B7AA File Offset: 0x000099AA
		public virtual void OnDeactivate(T effect)
		{
		}

		// Token: 0x04005D8A RID: 23946
		protected bool _isLoaded;

		// Token: 0x04005D8B RID: 23947
		protected Dictionary<string, T> _effects = new Dictionary<string, T>();
	}
}
