using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.Types;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AllotPlanWorkOrderHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private AllotPlanWorkOrder.Response AllotPlanWorkOrderHandler(AllotPlanWorkOrder command)
        {
            try
            {
                var CurrentUser = platform.Principal.Identity;
                //查询生产工单
                var planWorkOrder = platform.Query<IPlanWorkOrder>().Include("ProductionOrder").Where(o => o.Id == command.Id).FirstOrDefault();
                //创建流转卡
                //CreateWorkOrderAsFlowCardsFromAsPlannedBOP cmd = new CreateWorkOrderAsFlowCardsFromAsPlannedBOP();
                CreateFlowCards cmd = new CreateFlowCards();
                cmd.BaselineUId = command.BaselineUId;
                cmd.PlanWorkOrderId = command.Id;
                cmd.ProductionTypeNId = command.ProductionTypeNId;
                cmd.ERPOrder = planWorkOrder.ProductionOrder.No;
                cmd.Qty = command.AllotQty;
                cmd.Users = command.Users;
                cmd.TeamNId = planWorkOrder.TeamNId;
                cmd.DueDate = command.DueDate;
                cmd.EstimatedStartTime = command.EstimatedStartTime;
                cmd.EstimatedEndTime = command.EstimatedEndTime;
                cmd.TeamNId = planWorkOrder.TeamNId;
                cmd.TeamNId_QI = planWorkOrder.TeamNId_QI;
                cmd.WorkOrdersData = new List<AsPlannedWorkOrder>();
                cmd.SerialNumberCodes = command.SerialNumberCodes;

                var resp = platform.CallCommand<CreateFlowCards, CreateFlowCards.Response>(cmd);
                if (!resp.Succeeded)
                    throw new Exception(resp.Error.ErrorMessage);

                //响应
                return new AllotPlanWorkOrder.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new AllotPlanWorkOrder.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
