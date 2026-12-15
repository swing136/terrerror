using System;

namespace Microsoft.Xna.Framework.Graphics
{
	// Token: 0x02000081 RID: 129
	public sealed class EffectAnnotation
	{
		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06001140 RID: 4416 RVA: 0x00027253 File Offset: 0x00025453
		// (set) Token: 0x06001141 RID: 4417 RVA: 0x0002725B File Offset: 0x0002545B
		public string Name { get; private set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06001142 RID: 4418 RVA: 0x00027264 File Offset: 0x00025464
		// (set) Token: 0x06001143 RID: 4419 RVA: 0x0002726C File Offset: 0x0002546C
		public string Semantic { get; private set; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06001144 RID: 4420 RVA: 0x00027275 File Offset: 0x00025475
		// (set) Token: 0x06001145 RID: 4421 RVA: 0x0002727D File Offset: 0x0002547D
		public int RowCount { get; private set; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06001146 RID: 4422 RVA: 0x00027286 File Offset: 0x00025486
		// (set) Token: 0x06001147 RID: 4423 RVA: 0x0002728E File Offset: 0x0002548E
		public int ColumnCount { get; private set; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06001148 RID: 4424 RVA: 0x00027297 File Offset: 0x00025497
		// (set) Token: 0x06001149 RID: 4425 RVA: 0x0002729F File Offset: 0x0002549F
		public EffectParameterClass ParameterClass { get; private set; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x000272A8 File Offset: 0x000254A8
		// (set) Token: 0x0600114B RID: 4427 RVA: 0x000272B0 File Offset: 0x000254B0
		public EffectParameterType ParameterType { get; private set; }

		// Token: 0x0600114C RID: 4428 RVA: 0x000272BC File Offset: 0x000254BC
		internal EffectAnnotation(string name, string semantic, int rowCount, int columnCount, EffectParameterClass parameterClass, EffectParameterType parameterType, IntPtr data)
		{
			this.Name = name;
			this.Semantic = (semantic ?? string.Empty);
			this.RowCount = rowCount;
			this.ColumnCount = columnCount;
			this.ParameterClass = parameterClass;
			this.ParameterType = parameterType;
			this.values = data;
		}

		// Token: 0x0600114D RID: 4429 RVA: 0x00027318 File Offset: 0x00025518
		public unsafe bool GetValueBoolean()
		{
			int* ptr = (int*)((void*)this.values);
			return *ptr != 0;
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x00027338 File Offset: 0x00025538
		public unsafe int GetValueInt32()
		{
			int* ptr = (int*)((void*)this.values);
			return *ptr;
		}

		// Token: 0x0600114F RID: 4431 RVA: 0x00027354 File Offset: 0x00025554
		public unsafe Matrix GetValueMatrix()
		{
			float* ptr = (float*)((void*)this.values);
			return new Matrix(*ptr, ptr[4], ptr[8], ptr[12], ptr[1], ptr[5], ptr[9], ptr[13], ptr[2], ptr[6], ptr[10], ptr[14], ptr[3], ptr[7], ptr[11], ptr[15]);
		}

		// Token: 0x06001150 RID: 4432 RVA: 0x000273E4 File Offset: 0x000255E4
		public unsafe float GetValueSingle()
		{
			float* ptr = (float*)((void*)this.values);
			return *ptr;
		}

		// Token: 0x06001151 RID: 4433 RVA: 0x000273FF File Offset: 0x000255FF
		public string GetValueString()
		{
			return this.cachedString;
		}

		// Token: 0x06001152 RID: 4434 RVA: 0x00027408 File Offset: 0x00025608
		public unsafe Vector2 GetValueVector2()
		{
			float* ptr = (float*)((void*)this.values);
			return new Vector2(*ptr, ptr[1]);
		}

		// Token: 0x06001153 RID: 4435 RVA: 0x0002742C File Offset: 0x0002562C
		public unsafe Vector3 GetValueVector3()
		{
			float* ptr = (float*)((void*)this.values);
			return new Vector3(*ptr, ptr[1], ptr[2]);
		}

		// Token: 0x06001154 RID: 4436 RVA: 0x00027458 File Offset: 0x00025658
		public unsafe Vector4 GetValueVector4()
		{
			float* ptr = (float*)((void*)this.values);
			return new Vector4(*ptr, ptr[1], ptr[2], ptr[3]);
		}

		// Token: 0x040007E6 RID: 2022
		internal string cachedString = string.Empty;

		// Token: 0x040007E7 RID: 2023
		private IntPtr values;
	}
}
