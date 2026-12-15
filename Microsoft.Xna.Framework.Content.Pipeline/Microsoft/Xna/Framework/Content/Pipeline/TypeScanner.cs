using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;

namespace Microsoft.Xna.Framework.Content.Pipeline
{
	// Token: 0x020001B9 RID: 441
	internal class TypeScanner : IEnumerable<Type>, IEnumerable
	{
		// Token: 0x0600097D RID: 2429 RVA: 0x0002E2D0 File Offset: 0x0002D6D0
		public TypeScanner(Type baseType, Type attributeType, bool includeGenericDefinitions, Action<Exception> customErrorHandler)
		{
			if (baseType == null)
			{
				throw new ArgumentNullException("baseType");
			}
			if (attributeType == null)
			{
				throw new ArgumentNullException("attributeType");
			}
			this.baseType = baseType;
			this.attributeType = attributeType;
			this.includeGenericDefinitions = includeGenericDefinitions;
			this.customErrorHandler = customErrorHandler;
		}

		// Token: 0x0600097E RID: 2430 RVA: 0x0002E328 File Offset: 0x0002D728
		public IEnumerator<Type> GetEnumerator()
		{
			IEnumerable<Type> types;
			if (WorkerAppDomain.InsideWorkerDomain)
			{
				types = AssemblyScanner.GetSearchAssemblyTypes();
			}
			else
			{
				types = this.GetAllLoadedTypes();
			}
			foreach (Type type in types)
			{
				try
				{
					if (!type.IsDefined(this.attributeType, false))
					{
						continue;
					}
					if (!this.IsSuitableType(type))
					{
						throw new PipelineException(Resources.TypeScannerError, new object[]
						{
							this.attributeType,
							type,
							this.baseType
						});
					}
				}
				catch (Exception obj)
				{
					if (this.customErrorHandler != null)
					{
						this.customErrorHandler(obj);
						continue;
					}
					throw;
				}
				yield return type;
			}
			yield break;
		}

		// Token: 0x0600097F RID: 2431 RVA: 0x0002E344 File Offset: 0x0002D744
		private IEnumerable<Type> GetAllLoadedTypes()
		{
			foreach (Assembly assembly in new AssemblyScanner(true))
			{
				Type[] types;
				try
				{
					types = assembly.GetTypes();
				}
				catch
				{
					continue;
				}
				foreach (Type type in types)
				{
					yield return type;
				}
			}
			yield break;
		}

		// Token: 0x06000980 RID: 2432 RVA: 0x0002E364 File Offset: 0x0002D764
		private bool IsSuitableType(Type type)
		{
			if (!type.IsClass)
			{
				return false;
			}
			if (type.IsAbstract)
			{
				return false;
			}
			if (!this.includeGenericDefinitions && type.IsGenericTypeDefinition)
			{
				return false;
			}
			if (type.GetConstructor(Type.EmptyTypes) == null)
			{
				return false;
			}
			if (this.baseType.IsGenericTypeDefinition)
			{
				Type type2 = type.BaseType;
				while (type2 != null && (!type2.IsGenericType || type2.GetGenericTypeDefinition() != this.baseType))
				{
					type2 = type2.BaseType;
				}
				return type2 != null;
			}
			return this.baseType.IsAssignableFrom(type);
		}

		// Token: 0x06000981 RID: 2433 RVA: 0x0002E404 File Offset: 0x0002D804
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x040003E2 RID: 994
		private Type baseType;

		// Token: 0x040003E3 RID: 995
		private Type attributeType;

		// Token: 0x040003E4 RID: 996
		private bool includeGenericDefinitions;

		// Token: 0x040003E5 RID: 997
		private Action<Exception> customErrorHandler;
	}
}
