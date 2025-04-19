using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.ReferenceData.UDM_RF.RFModel.Types;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class UpdatePlanWorkOrderHandlerShell 
    {
        /// <summary>
        /// 更新生产工单
        /// </summary>
        /// <param name="command"></param>
        /// <returns>生产工单</returns>
        [HandlerEntryPoint]
        private UpdatePlanWorkOrder.Response UpdatePlanWorkOrderHandler(UpdatePlanWorkOrder command)
        {
            try
            {
                var CurrentUser = platform.Principal.Identity;

                var planWorkOrder = platform.GetEntity<IPlanWorkOrder>(command.Id);
                if (planWorkOrder == null) return null;
                planWorkOrder.ProductionOrder_Id = command.PlanWorkOrderParameterType.ProductionOrderId;
                planWorkOrder.MaterialNId = command.PlanWorkOrderParameterType.MaterialNId;
                planWorkOrder.Qty = command.PlanWorkOrderParameterType.Qty;
                planWorkOrder.FinishedQty = command.PlanWorkOrderParameterType.FinishedQty;
                planWorkOrder.TeamNId = command.PlanWorkOrderParameterType.TeamNId;
                planWorkOrder.PlanStartDate = command.PlanWorkOrderParameterType.PlanStartDate;
                planWorkOrder.PlanEndDate = command.PlanWorkOrderParameterType.PlanEndDate;
                //planWorkOrder.Creator = CurrentUser.Name;
                //planWorkOrder.CreateDate = DateTime.Now;
                planWorkOrder.Note = command.PlanWorkOrderParameterType.Note;
                //planWorkOrder.Status = new StatusType { StateMachineNId = "PlanWorkOrderLifecycle", StatusNId = "New" };
                platform.Submit(planWorkOrder);
                //响应
                return new UpdatePlanWorkOrder.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new UpdatePlanWorkOrder.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
