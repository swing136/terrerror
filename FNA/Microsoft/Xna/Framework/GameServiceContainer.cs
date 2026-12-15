using System;
using System.Collections.Generic;

namespace Microsoft.Xna.Framework
{
	// Token: 0x02000021 RID: 33
	public class GameServiceContainer : IServiceProvider
	{
		// Token: 0x06000BCD RID: 3021 RVA: 0x000136F0 File Offset: 0x000118F0
		public GameServiceContainer()
		{
			this.services = new Dictionary<Type, object>();
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00013704 File Offset: 0x00011904
		public void AddService(Type type, object provider)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (provider == null)
			{
				throw new ArgumentNullException("provider");
			}
			if (!type.IsAssignableFrom(provider.GetType()))
			{
				throw new ArgumentException("The provider does not match the specified service type!");
			}
			this.services.Add(type, provider);
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x0001375C File Offset: 0x0001195C
		public object GetService(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			object result;
			if (this.services.TryGetValue(type, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06000BD0 RID: 3024 RVA: 0x00013790 File Offset: 0x00011990
		public void RemoveService(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			this.services.Remove(type);
		}

		// Token: 0x04000565 RID: 1381
		private Dictionary<Type, object> services;
	}
}
