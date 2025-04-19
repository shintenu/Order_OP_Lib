using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;
using Siemens.SimaticIT.ReferenceData.UDM_RF.RFModel.Types;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreatePlanWorkOrderHandlerShell 
    {
        /// <summary>
        /// 创建生产工单
        /// </summary>
        /// <param name="command"></param>
        /// <returns>生产工单</returns>
        [HandlerEntryPoint]
        private CreatePlanWorkOrder.Response CreatePlanWorkOrderHandler(CreatePlanWorkOrder command)
        {
            try
            {
                var CurrentUser = platform.Principal.Identity;

                var planWorkOrder = platform.Create<IPlanWorkOrder>();
                planWorkOrder.No = NumberHelper.GenerateNumber(platform, planWorkOrder);
                planWorkOrder.ProductionOrder_Id = command.PlanWorkOrderParameterType.ProductionOrderId;
                planWorkOrder.MaterialNId = command.PlanWorkOrderParameterType.MaterialNId;
                planWorkOrder.Qty = command.PlanWorkOrderParameterType.Qty;
                planWorkOrder.FinishedQty = command.PlanWorkOrderParameterType.FinishedQty;
                planWorkOrder.TeamNId = command.PlanWorkOrderParameterType.TeamNId;
                planWorkOrder.PlanStartDate = command.PlanWorkOrderParameterType.PlanStartDate;
                planWorkOrder.PlanEndDate = command.PlanWorkOrderParameterType.PlanEndDate;
                planWorkOrder.Creator = CurrentUser.Name;
                planWorkOrder.CreateDate = DateTime.Now;
                planWorkOrder.Note = command.PlanWorkOrderParameterType.Note;
                planWorkOrder.Status = new StatusType { StateMachineNId = "PlanWorkOrderLifecycle", StatusNId = "NotProduced" };
                platform.Submit(planWorkOrder);
                //响应
                return new CreatePlanWorkOrder.Response() { Id = planWorkOrder.Id };
            }
            catch (Exception ex)
            {
                //响应
                return new CreatePlanWorkOrder.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
