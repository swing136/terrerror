using System;
using System.Collections.Generic;

namespace Terraria.UI.Gamepad
{
	// Token: 0x0200029F RID: 671
	public class UILinkPage
	{
		// Token: 0x14000029 RID: 41
		// (add) Token: 0x06002271 RID: 8817 RVA: 0x00548548 File Offset: 0x00546748
		// (remove) Token: 0x06002272 RID: 8818 RVA: 0x00548580 File Offset: 0x00546780
		public event Action<int, int> ReachEndEvent;

		// Token: 0x1400002A RID: 42
		// (add) Token: 0x06002273 RID: 8819 RVA: 0x005485B8 File Offset: 0x005467B8
		// (remove) Token: 0x06002274 RID: 8820 RVA: 0x005485F0 File Offset: 0x005467F0
		public event Action TravelEvent;

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06002275 RID: 8821 RVA: 0x00548628 File Offset: 0x00546828
		// (remove) Token: 0x06002276 RID: 8822 RVA: 0x00548660 File Offset: 0x00546860
		public event Action LeaveEvent;

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x06002277 RID: 8823 RVA: 0x00548698 File Offset: 0x00546898
		// (remove) Token: 0x06002278 RID: 8824 RVA: 0x005486D0 File Offset: 0x005468D0
		public event Action EnterEvent;

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x06002279 RID: 8825 RVA: 0x00548708 File Offset: 0x00546908
		// (remove) Token: 0x0600227A RID: 8826 RVA: 0x00548740 File Offset: 0x00546940
		public event Action UpdateEvent;

		// Token: 0x1400002E RID: 46
		// (add) Token: 0x0600227B RID: 8827 RVA: 0x00548778 File Offset: 0x00546978
		// (remove) Token: 0x0600227C RID: 8828 RVA: 0x005487B0 File Offset: 0x005469B0
		public event Func<bool> IsValidEvent;

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x0600227D RID: 8829 RVA: 0x005487E8 File Offset: 0x005469E8
		// (remove) Token: 0x0600227E RID: 8830 RVA: 0x00548820 File Offset: 0x00546A20
		public event Func<bool> CanEnterEvent;

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x0600227F RID: 8831 RVA: 0x00548858 File Offset: 0x00546A58
		// (remove) Token: 0x06002280 RID: 8832 RVA: 0x00548890 File Offset: 0x00546A90
		public event Action<int> OnPageMoveAttempt;

		// Token: 0x06002281 RID: 8833 RVA: 0x005488C5 File Offset: 0x00546AC5
		public UILinkPage()
		{
		}

		// Token: 0x06002282 RID: 8834 RVA: 0x005488E6 File Offset: 0x00546AE6
		public UILinkPage(int id)
		{
			this.ID = id;
		}

		// Token: 0x06002283 RID: 8835 RVA: 0x0054890E File Offset: 0x00546B0E
		public void Update()
		{
			if (this.UpdateEvent != null)
			{
				this.UpdateEvent();
			}
		}

		// Token: 0x06002284 RID: 8836 RVA: 0x00548923 File Offset: 0x00546B23
		public void Leave()
		{
			if (this.LeaveEvent != null)
			{
				this.LeaveEvent();
			}
		}

		// Token: 0x06002285 RID: 8837 RVA: 0x00548938 File Offset: 0x00546B38
		public void Enter()
		{
			if (this.EnterEvent != null)
			{
				this.EnterEvent();
			}
		}

		// Token: 0x06002286 RID: 8838 RVA: 0x0054894D File Offset: 0x00546B4D
		public bool IsValid()
		{
			return this.IsValidEvent == null || this.IsValidEvent();
		}

		// Token: 0x06002287 RID: 8839 RVA: 0x00548964 File Offset: 0x00546B64
		public bool CanEnter()
		{
			return this.CanEnterEvent == null || this.CanEnterEvent();
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x0054897B File Offset: 0x00546B7B
		public void TravelUp()
		{
			this.Travel(this.LinkMap[this.CurrentPoint].Up);
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x00548999 File Offset: 0x00546B99
		public void TravelDown()
		{
			this.Travel(this.LinkMap[this.CurrentPoint].Down);
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x005489B7 File Offset: 0x00546BB7
		public void TravelLeft()
		{
			this.Travel(this.LinkMap[this.CurrentPoint].Left);
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x005489D5 File Offset: 0x00546BD5
		public void TravelRight()
		{
			this.Travel(this.LinkMap[this.CurrentPoint].Right);
		}

		// Token: 0x0600228C RID: 8844 RVA: 0x005489F3 File Offset: 0x00546BF3
		public void SwapPageLeft()
		{
			if (this.OnPageMoveAttempt != null)
			{
				this.OnPageMoveAttempt(-1);
			}
			UILinkPointNavigator.ChangePage(this.PageOnLeft);
		}

		// Token: 0x0600228D RID: 8845 RVA: 0x00548A14 File Offset: 0x00546C14
		public void SwapPageRight()
		{
			if (this.OnPageMoveAttempt != null)
			{
				this.OnPageMoveAttempt(1);
			}
			UILinkPointNavigator.ChangePage(this.PageOnRight);
		}

		// Token: 0x0600228E RID: 8846 RVA: 0x00548A38 File Offset: 0x00546C38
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

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x0600228F RID: 8847 RVA: 0x00548A90 File Offset: 0x00546C90
		// (remove) Token: 0x06002290 RID: 8848 RVA: 0x00548AC8 File Offset: 0x00546CC8
		public event Func<string> OnSpecialInteracts;

		// Token: 0x06002291 RID: 8849 RVA: 0x00548AFD File Offset: 0x00546CFD
		public string SpecialInteractions()
		{
			if (this.OnSpecialInteracts != null)
			{
				return this.OnSpecialInteracts();
			}
			return string.Empty;
		}

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x06002292 RID: 8850 RVA: 0x00548B18 File Offset: 0x00546D18
		// (remove) Token: 0x06002293 RID: 8851 RVA: 0x00548B50 File Offset: 0x00546D50
		public event Func<string> OnSpecialInteractsLate;

		// Token: 0x06002294 RID: 8852 RVA: 0x00548B85 File Offset: 0x00546D85
		public string SpecialInteractionsLate()
		{
			if (this.OnSpecialInteractsLate != null)
			{
				return this.OnSpecialInteractsLate();
			}
			return string.Empty;
		}

		// Token: 0x04001C7E RID: 7294
		public int ID;

		// Token: 0x04001C7F RID: 7295
		public int PageOnLeft = -1;

		// Token: 0x04001C80 RID: 7296
		public int PageOnRight = -1;

		// Token: 0x04001C81 RID: 7297
		public int DefaultPoint;

		// Token: 0x04001C82 RID: 7298
		public int CurrentPoint;

		// Token: 0x04001C83 RID: 7299
		public Dictionary<int, UILinkPoint> LinkMap = new Dictionary<int, UILinkPoint>();
	}
}
