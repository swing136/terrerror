using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;

namespace Terraria.Graphics.Effects
{
	// Token: 0x02000487 RID: 1159
	public abstract class EffectManager<T> where T : GameEffect
	{
		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06002BBA RID: 11194 RVA: 0x0059B4B1 File Offset: 0x005996B1
		public bool IsLoaded
		{
			get
			{
				return this._isLoaded;
			}
		}

		// Token: 0x17000378 RID: 888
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

		// Token: 0x06002BBD RID: 11197 RVA: 0x0059B4EE File Offset: 0x005996EE
		public void Bind(string name, T effect)
		{
			this._effects[name] = effect;
			if (this._isLoaded)
			{
				effect.Load();
			}
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x0059B510 File Offset: 0x00599710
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

		// Token: 0x06002BBF RID: 11199 RVA: 0x0059B57C File Offset: 0x0059977C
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

		// Token: 0x06002BC0 RID: 11200 RVA: 0x0059B5F4 File Offset: 0x005997F4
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

		// Token: 0x06002BC1 RID: 11201 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnActivate(T effect, Vector2 position)
		{
		}

		// Token: 0x06002BC2 RID: 11202 RVA: 0x0001997E File Offset: 0x00017B7E
		public virtual void OnDeactivate(T effect)
		{
		}

		// Token: 0x04005CF9 RID: 23801
		protected bool _isLoaded;

		// Token: 0x04005CFA RID: 23802
		protected Dictionary<string, T> _effects = new Dictionary<string, T>();
	}
}
