
using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.U4DM.OperationalData.Runtime.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AllotPlanWorkOrderPreCheckHandlerShell
    {
        /// <summary>
        /// This is the handler the MES engineer should write
        /// This is the ENTRY POINT for the user in VS IDE
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse AllotPlanWorkOrderPreCheckHandler(AllotPlanWorkOrder command)
        {
            var response = new PreCheckResponse();

            var planWorkOrder = platform.GetEntity<IPlanWorkOrder>(command.Id);
            if (planWorkOrder == null)
            {
                response.SetError(-1, $"生产工单 <{command.Id}> 不存在！");
                return response;
            }

            var qty_allot = command.AllotQty;
            if (qty_allot <= 0)
            {
                response.SetError(-1, $"分配数量不能小于0！");
                return response;
            }

            var flowCards = platform.Query<IWorkOrder>().Include("Facets").Where(o => o.Facets.OfType<IFlowCardFct>().FirstOrDefault().PlanWorkOrderId == planWorkOrder.Id);
            var qty_already = flowCards.Count();
            var qty_able = planWorkOrder.Qty - qty_already;
            if (qty_allot > qty_able)
            {
                response.SetError(-1, $"大于可分配数量 <{qty_able}> ！");
                return response;
            }
            return response;
        }
    }
}
