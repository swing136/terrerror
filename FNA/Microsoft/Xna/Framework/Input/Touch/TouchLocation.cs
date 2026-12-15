using System;

namespace Microsoft.Xna.Framework.Input.Touch
{
	// Token: 0x02000072 RID: 114
	public struct TouchLocation : IEquatable<TouchLocation>
	{
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060010DB RID: 4315 RVA: 0x000246F0 File Offset: 0x000228F0
		// (set) Token: 0x060010DC RID: 4316 RVA: 0x000246F8 File Offset: 0x000228F8
		public int Id { get; private set; }

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060010DD RID: 4317 RVA: 0x00024701 File Offset: 0x00022901
		// (set) Token: 0x060010DE RID: 4318 RVA: 0x00024709 File Offset: 0x00022909
		public Vector2 Position { get; private set; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x060010DF RID: 4319 RVA: 0x00024712 File Offset: 0x00022912
		// (set) Token: 0x060010E0 RID: 4320 RVA: 0x0002471A File Offset: 0x0002291A
		public TouchLocationState State { get; private set; }

		// Token: 0x060010E1 RID: 4321 RVA: 0x00024723 File Offset: 0x00022923
		public TouchLocation(int id, TouchLocationState state, Vector2 position)
		{
			this = default(TouchLocation);
			this.Id = id;
			this.State = state;
			this.Position = position;
			this.prevState = TouchLocationState.Invalid;
			this.prevPosition = Vector2.Zero;
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x00024753 File Offset: 0x00022953
		public TouchLocation(int id, TouchLocationState state, Vector2 position, TouchLocationState previousState, Vector2 previousPosition)
		{
			this = default(TouchLocation);
			this.Id = id;
			this.State = state;
			this.Position = position;
			this.prevState = previousState;
			this.prevPosition = previousPosition;
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x00024784 File Offset: 0x00022984
		public bool Equals(TouchLocation other)
		{
			return this.Id == other.Id && this.Position == other.Position && this.State == other.State && this.prevPosition == other.prevPosition && this.prevState == other.prevState;
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x000247E6 File Offset: 0x000229E6
		public override bool Equals(object obj)
		{
			return obj is TouchLocation && this.Equals((TouchLocation)obj);
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x00024800 File Offset: 0x00022A00
		public override int GetHashCode()
		{
			return this.Id.GetHashCode() + this.Position.GetHashCode();
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x00024830 File Offset: 0x00022A30
		public override string ToString()
		{
			return "{Position:" + this.Position.ToString() + "}";
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x00024860 File Offset: 0x00022A60
		public bool TryGetPreviousLocation(out TouchLocation previousLocation)
		{
			previousLocation = new TouchLocation(this.Id, this.prevState, this.prevPosition);
			return previousLocation.State > TouchLocationState.Invalid;
		}

		// Token: 0x060010E8 RID: 4328 RVA: 0x00024888 File Offset: 0x00022A88
		public static bool operator ==(TouchLocation value1, TouchLocation value2)
		{
			return value1.Equals(value2);
		}

		// Token: 0x060010E9 RID: 4329 RVA: 0x00024892 File Offset: 0x00022A92
		public static bool operator !=(TouchLocation value1, TouchLocation value2)
		{
			return !value1.Equals(value2);
		}

		// Token: 0x04000799 RID: 1945
		private Vector2 prevPosition;

		// Token: 0x0400079A RID: 1946
		private TouchLocationState prevState;
	}
}
