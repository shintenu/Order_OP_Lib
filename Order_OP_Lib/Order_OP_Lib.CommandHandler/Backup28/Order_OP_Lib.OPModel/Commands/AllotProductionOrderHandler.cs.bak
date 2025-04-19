using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;
using Siemens.SimaticIT.ReferenceData.UDM_RF.RFModel.Types;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AllotProductionOrderHandlerShell 
    {
        /// <summary>
        /// 分配生产订单任务
        /// </summary>
        /// <param name="command"></param>
        /// <returns>生产工单</returns>
        [HandlerEntryPoint]
        private AllotProductionOrder.Response AllotProductionOrderHandler(AllotProductionOrder command)
        {
            try
            {
                var CurrentUser = platform.Principal.Identity;
                //查询生产订单
                var productionOrder = platform.GetEntity<IProductionOrder>(command.Id);
                //创建生产工单
                var planWorkOrder = platform.Create<IPlanWorkOrder>();
                planWorkOrder.No = NumberHelper.GenerateNumber(platform, planWorkOrder);
                planWorkOrder.ProductionOrder_Id = productionOrder.Id;
                planWorkOrder.MaterialNId = productionOrder.MaterialNId;
                planWorkOrder.Qty = command.AllotQty;
                planWorkOrder.TeamNId = command.TeamNId;
                planWorkOrder.TeamNId_QI = command.TeamNId_QI;
                planWorkOrder.PlanStartDate = command.PlanStartDate;
                planWorkOrder.PlanEndDate = command.PlanEndDate;
                planWorkOrder.Note = command.Note;
                planWorkOrder.Creator = CurrentUser.Name;
                planWorkOrder.CreateDate = DateTime.Now;
                planWorkOrder.Status = new StatusType { StateMachineNId = "PlanWorkOrderLifecycle", StatusNId = "NotProduced" };
                //修改生产订单字段【TurntoPlanWoQty】已转工单数量与状态
                productionOrder.TurntoPlanWoQty = productionOrder.TurntoPlanWoQty + command.AllotQty;
                productionOrder.Status = new StatusType { StateMachineNId = "ProductionOrderLifecycle", StatusNId = "Released" };
                //更新生产订单
                platform.Submit(productionOrder);
                //创建生产工单
                platform.Submit(planWorkOrder);
                //响应
                return new AllotProductionOrder.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new AllotProductionOrder.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
