using System;
using System.Collections.Generic;
using System.Globalization;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x02000129 RID: 297
	internal abstract class TypeHandlerFactory<T> where T : class
	{
		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000753 RID: 1875
		protected abstract Type AttributeType { get; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000754 RID: 1876
		protected abstract Type GenericType { get; }

		// Token: 0x06000755 RID: 1877 RVA: 0x00025C60 File Offset: 0x00025060
		public List<T> Initialize()
		{
			List<T> list = new List<T>();
			foreach (Type type in new TypeScanner(typeof(T), this.AttributeType, true, null))
			{
				if (type.IsGenericTypeDefinition)
				{
					this.RegisterGenericHandler(type);
				}
				else
				{
					list.Add((T)((object)Activator.CreateInstance(type)));
				}
			}
			return list;
		}

		// Token: 0x06000756 RID: 1878 RVA: 0x00025CEC File Offset: 0x000250EC
		private void RegisterGenericHandler(Type handler)
		{
			Type baseType = handler.BaseType;
			while (!baseType.IsGenericType || baseType.GetGenericTypeDefinition() != this.GenericType)
			{
				baseType = baseType.BaseType;
				if (baseType == null)
				{
					throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.BadGenericTypeHandler, new object[]
					{
						typeof(T).Name,
						handler
					}));
				}
			}
			Type type = baseType.GetGenericArguments()[0];
			if (!type.IsGenericType)
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.BadGenericTypeHandler, new object[]
				{
					typeof(T).Name,
					handler
				}));
			}
			if (!TypeHandlerFactory<T>.TypeArraysAreEqual(handler.GetGenericArguments(), type.GetGenericArguments()))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.BadGenericTypeHandler, new object[]
				{
					typeof(T).Name,
					handler
				}));
			}
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			if (this.genericHandlers.ContainsKey(genericTypeDefinition))
			{
				throw new InvalidOperationException(string.Format(CultureInfo.CurrentCulture, Resources.DuplicateTypeHandler, new object[]
				{
					typeof(T).Name,
					handler.AssemblyQualifiedName,
					this.genericHandlers[genericTypeDefinition].AssemblyQualifiedName,
					genericTypeDefinition
				}));
			}
			this.genericHandlers.Add(genericTypeDefinition, handler);
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00025E68 File Offset: 0x00025268
		private static bool TypeArraysAreEqual(Type[] a, Type[] b)
		{
			if (a.Length != b.Length)
			{
				return false;
			}
			for (int i = 0; i < a.Length; i++)
			{
				if (a[i] != b[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00025EA0 File Offset: 0x000252A0
		protected T CreateHandler(Type type)
		{
			if (type.IsByRef || type.IsPointer)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.BadTypePointerOrReference, new object[]
				{
					type
				}));
			}
			if (type.ContainsGenericParameters)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.BadTypeOpenGeneric, new object[]
				{
					type
				}));
			}
			if (type.IsSubclassOf(typeof(Delegate)))
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, Resources.BadTypeDelegate, new object[]
				{
					type
				}));
			}
			Type type2;
			if (type.IsGenericType && this.genericHandlers.TryGetValue(type.GetGenericTypeDefinition(), out type2))
			{
				Type type3 = type2.MakeGenericType(type.GetGenericArguments());
				return (T)((object)Activator.CreateInstance(type3));
			}
			return default(T);
		}

		// Token: 0x04000385 RID: 901
		private Dictionary<Type, Type> genericHandlers = new Dictionary<Type, Type>();
	}
}
