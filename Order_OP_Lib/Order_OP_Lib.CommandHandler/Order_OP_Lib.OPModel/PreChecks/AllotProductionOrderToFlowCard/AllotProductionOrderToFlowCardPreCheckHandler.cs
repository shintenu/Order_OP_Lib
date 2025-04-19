
using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class AllotProductionOrderToFlowCardPreCheckHandlerShell
    {
        /// <summary>
        /// 分配生产订单任务验证----流转卡
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse AllotProductionOrderToFlowCardPreCheckHandler(AllotProductionOrderToFlowCard command)
        {
            var response = new PreCheckResponse();
            var productionOrder = platform.GetEntity<IProductionOrder>(command.Id);
            if (productionOrder == null)
            {
                response.SetError(-1, $"生产订单 <{command.Id}> 不存在！");
                return response;
            }

            if(productionOrder.TurntoPlanWoQty + command.AllotQty >productionOrder.Qty)
            {
                response.SetError(-1, $"超出生产订单可转数量！");
                return response;
            }

            //if (productionOrder.Status.StatusNId == "Released" && productionOrder.Qty == productionOrder.TurntoPlanWoQty)
            //{
            //    response.SetError(-1, $"生产订单 <{productionOrder.No}> 已分配完成！");
            //    return response;
            //}
            //if (command.AllotQty <= 0)
            //{
            //    response.SetError(-1, $"当前分配数量不能小于0！");
            //    return response;
            //}
            ////计算订单可分配数量
            //var qty = productionOrder.Qty - productionOrder.TurntoPlanWoQty;
            //if (command.AllotQty > qty)
            //{
            //    response.SetError(-1, $"当前分配数量大于订单可分配数量！");
            //    return response;
            //}
            return response;
        }
    }
}
