using System;

namespace Microsoft.Xna.Framework.Content.Pipeline.Interop
{
	// Token: 0x02000036 RID: 54
	internal class AssignmentInitializer
	{
		// Token: 0x06000098 RID: 152 RVA: 0x000023E0 File Offset: 0x000017E0
		public AssignmentInitializer(int techniqueIndex, uint passOrParameterIndex, uint elementIndex, uint assignmentIndex, AssignmentType assignmentType, object assignment)
		{
			this.TechniqueIndex = techniqueIndex;
			this.PassOrParameterIndex = passOrParameterIndex;
			this.ElementIndex = elementIndex;
			this.AssignmentIndex = assignmentIndex;
			this.AssignmentType = assignmentType;
			this.Assignment = assignment;
		}

		// Token: 0x0400009A RID: 154
		public int TechniqueIndex;

		// Token: 0x0400009B RID: 155
		public uint PassOrParameterIndex;

		// Token: 0x0400009C RID: 156
		public uint ElementIndex;

		// Token: 0x0400009D RID: 157
		public uint AssignmentIndex;

		// Token: 0x0400009E RID: 158
		public AssignmentType AssignmentType;

		// Token: 0x0400009F RID: 159
		public object Assignment;
	}
}
