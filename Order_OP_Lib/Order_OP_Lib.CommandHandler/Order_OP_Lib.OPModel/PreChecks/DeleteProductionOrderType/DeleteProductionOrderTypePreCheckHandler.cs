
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
    public partial class DeleteProductionOrderTypePreCheckHandlerShell
    {
        /// <summary>
        /// 删除生产订单类型验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse DeleteProductionOrderTypePreCheckHandler(DeleteProductionOrderType command)
        {
            var response = new PreCheckResponse();
            var productionOrderTypes = platform.Query<IProductionOrderType>().Where(o => command.Ids.Contains(o.Id)).ToList();
            if (productionOrderTypes.Count() != command.Ids.Count())
            {
                response.SetError(-1, "Ids中包含了不存在的生产订单类型Id！");
                return response;
            }
            return response;
        }
    }
}
