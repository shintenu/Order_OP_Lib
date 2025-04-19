using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class DeleteProductionOrderTypeHandlerShell 
    {
        /// <summary>
        /// 删除生产订单类型
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private DeleteProductionOrderType.Response DeleteProductionOrderTypeHandler(DeleteProductionOrderType command)
        {
            try
            {
                platform.BulkDelete(typeof(IProductionOrderType), command.Ids);

                //响应
                return new DeleteProductionOrderType.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new DeleteProductionOrderType.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
