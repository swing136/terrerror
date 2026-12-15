using System;
using System.Collections.Generic;

namespace Terraria.UI.Gamepad
{
	// Token: 0x0200024C RID: 588
	public class UILinkPage
	{
		// Token: 0x14000020 RID: 32
		// (add) Token: 0x06001EBD RID: 7869 RVA: 0x00520E04 File Offset: 0x0051F004
		// (remove) Token: 0x06001EBE RID: 7870 RVA: 0x00520E3C File Offset: 0x0051F03C
		public event Action<int, int> ReachEndEvent;

		// Token: 0x14000021 RID: 33
		// (add) Token: 0x06001EBF RID: 7871 RVA: 0x00520E74 File Offset: 0x0051F074
		// (remove) Token: 0x06001EC0 RID: 7872 RVA: 0x00520EAC File Offset: 0x0051F0AC
		public event Action TravelEvent;

		// Token: 0x14000022 RID: 34
		// (add) Token: 0x06001EC1 RID: 7873 RVA: 0x00520EE4 File Offset: 0x0051F0E4
		// (remove) Token: 0x06001EC2 RID: 7874 RVA: 0x00520F1C File Offset: 0x0051F11C
		public event Action LeaveEvent;

		// Token: 0x14000023 RID: 35
		// (add) Token: 0x06001EC3 RID: 7875 RVA: 0x00520F54 File Offset: 0x0051F154
		// (remove) Token: 0x06001EC4 RID: 7876 RVA: 0x00520F8C File Offset: 0x0051F18C
		public event Action EnterEvent;

		// Token: 0x14000024 RID: 36
		// (add) Token: 0x06001EC5 RID: 7877 RVA: 0x00520FC4 File Offset: 0x0051F1C4
		// (remove) Token: 0x06001EC6 RID: 7878 RVA: 0x00520FFC File Offset: 0x0051F1FC
		public event Action UpdateEvent;

		// Token: 0x14000025 RID: 37
		// (add) Token: 0x06001EC7 RID: 7879 RVA: 0x00521034 File Offset: 0x0051F234
		// (remove) Token: 0x06001EC8 RID: 7880 RVA: 0x0052106C File Offset: 0x0051F26C
		public event Func<bool> IsValidEvent;

		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06001EC9 RID: 7881 RVA: 0x005210A4 File Offset: 0x0051F2A4
		// (remove) Token: 0x06001ECA RID: 7882 RVA: 0x005210DC File Offset: 0x0051F2DC
		public event Func<bool> CanEnterEvent;

		// Token: 0x14000027 RID: 39
		// (add) Token: 0x06001ECB RID: 7883 RVA: 0x00521114 File Offset: 0x0051F314
		// (remove) Token: 0x06001ECC RID: 7884 RVA: 0x0052114C File Offset: 0x0051F34C
		public event Action<int> OnPageMoveAttempt;

		// Token: 0x06001ECD RID: 7885 RVA: 0x00521181 File Offset: 0x0051F381
		public UILinkPage()
		{
		}

		// Token: 0x06001ECE RID: 7886 RVA: 0x005211A2 File Offset: 0x0051F3A2
		public UILinkPage(int id)
		{
			this.ID = id;
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x005211CA File Offset: 0x0051F3CA
		public void Update()
		{
			if (this.UpdateEvent != null)
			{
				this.UpdateEvent();
			}
		}

		// Token: 0x06001ED0 RID: 7888 RVA: 0x005211DF File Offset: 0x0051F3DF
		public void Leave()
		{
			if (this.LeaveEvent != null)
			{
				this.LeaveEvent();
			}
		}

		// Token: 0x06001ED1 RID: 7889 RVA: 0x005211F4 File Offset: 0x0051F3F4
		public void Enter()
		{
			if (this.EnterEvent != null)
			{
				this.EnterEvent();
			}
		}

		// Token: 0x06001ED2 RID: 7890 RVA: 0x00521209 File Offset: 0x0051F409
		public bool IsValid()
		{
			return this.IsValidEvent == null || this.IsValidEvent();
		}

		// Token: 0x06001ED3 RID: 7891 RVA: 0x00521220 File Offset: 0x0051F420
		public bool CanEnter()
		{
			return this.CanEnterEvent == null || this.CanEnterEvent();
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x00521237 File Offset: 0x0051F437
		public void TravelUp()
		{
			this.Travel(this.LinkMap[this.CurrentPoint].Up);
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x00521255 File Offset: 0x0051F455
		public void TravelDown()
		{
			this.Travel(this.LinkMap[this.CurrentPoint].Down);
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x00521273 File Offset: 0x0051F473
		public void TravelLeft()
		{
			this.Travel(this.LinkMap[this.CurrentPoint].Left);
		}

		// Token: 0x06001ED7 RID: 7895 RVA: 0x00521291 File Offset: 0x0051F491
		public void TravelRight()
		{
			this.Travel(this.LinkMap[this.CurrentPoint].Right);
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x005212AF File Offset: 0x0051F4AF
		public void SwapPageLeft()
		{
			if (this.OnPageMoveAttempt != null)
			{
				this.OnPageMoveAttempt(-1);
			}
			UILinkPointNavigator.ChangePage(this.PageOnLeft);
		}

		// Token: 0x06001ED9 RID: 7897 RVA: 0x005212D0 File Offset: 0x0051F4D0
		public void SwapPageRight()
		{
			if (this.OnPageMoveAttempt != null)
			{
				this.OnPageMoveAttempt(1);
			}
			UILinkPointNavigator.ChangePage(this.PageOnRight);
		}

		// Token: 0x06001EDA RID: 7898 RVA: 0x005212F4 File Offset: 0x0051F4F4
		private void Travel(int next)
		{
			if (next < 0)
			{
				if (this.ReachEndEvent != null)
				{
					this.ReachEndEvent(this.CurrentPoint, next);
					if (this.TravelEvent != null)
					{
						this.TravelEvent();
						return;
					}
				}
			}
			else
			{
				UILinkPointNavigator.ChangePoint(next);
				if (this.TravelEvent != null)
				{
					this.TravelEvent();
				}
			}
		}

		// Token: 0x14000028 RID: 40
		// (add) Token: 0x06001EDB RID: 7899 RVA: 0x0052134C File Offset: 0x0051F54C
		// (remove) Token: 0x06001EDC RID: 7900 RVA: 0x00521384 File Offset: 0x0051F584
		public event Func<string> OnSpecialInteracts;

		// Token: 0x06001EDD RID: 7901 RVA: 0x005213B9 File Offset: 0x0051F5B9
		public string SpecialInteractions()
		{
			if (this.OnSpecialInteracts != null)
			{
				return this.OnSpecialInteracts();
			}
			return string.Empty;
		}

		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06001EDE RID: 7902 RVA: 0x005213D4 File Offset: 0x0051F5D4
		// (remove) Token: 0x06001EDF RID: 7903 RVA: 0x0052140C File Offset: 0x0051F60C
		public event Func<string> OnSpecialInteractsLate;

		// Token: 0x06001EE0 RID: 7904 RVA: 0x00521441 File Offset: 0x0051F641
		public string SpecialInteractionsLate()
		{
			if (this.OnSpecialInteractsLate != null)
			{
				return this.OnSpecialInteractsLate();
			}
			return string.Empty;
		}

		// Token: 0x04001A0B RID: 6667
		public int ID;

		// Token: 0x04001A0C RID: 6668
		public int PageOnLeft = -1;

		// Token: 0x04001A0D RID: 6669
		public int PageOnRight = -1;

		// Token: 0x04001A0E RID: 6670
		public int DefaultPoint;

		// Token: 0x04001A0F RID: 6671
		public int CurrentPoint;

		// Token: 0x04001A10 RID: 6672
		public Dictionary<int, UILinkPoint> LinkMap = new Dictionary<int, UILinkPoint>();
	}
}
