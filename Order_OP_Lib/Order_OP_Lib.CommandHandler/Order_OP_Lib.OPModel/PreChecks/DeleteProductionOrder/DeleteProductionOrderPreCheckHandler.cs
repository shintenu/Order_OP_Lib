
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
    public partial class DeleteProductionOrderPreCheckHandlerShell
    {
        /// <summary>
        /// 删除生产订单验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse DeleteProductionOrderPreCheckHandler(DeleteProductionOrder command)
        {
            var response = new PreCheckResponse();
            var productionOrders = platform.Query<IProductionOrder>().Where(o => command.Ids.Contains(o.Id)).ToList();
            if (productionOrders.Count() != command.Ids.Count())
            {
                response.SetError(-1, "Ids中包含了不存在的生产订单Id！");
                return response;
            }
            return response;
        }
    }
}
