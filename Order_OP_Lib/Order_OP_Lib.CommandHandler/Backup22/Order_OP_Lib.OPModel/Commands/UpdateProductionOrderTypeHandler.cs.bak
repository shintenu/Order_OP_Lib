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
    public partial class UpdateProductionOrderTypeHandlerShell 
    {
        /// <summary>
        /// 更新生产订单类型
        /// </summary>
        /// <param name="command">生产订单类型</param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private UpdateProductionOrderType.Response UpdateProductionOrderTypeHandler(UpdateProductionOrderType command)
        {
            try
            {
                var productionOrderType = platform.GetEntity<IProductionOrderType>(command.Id);
                if (productionOrderType == null) return null;
                productionOrderType.Name = command.Name;
                productionOrderType.Note = command.Note;
                platform.Submit(productionOrderType);
                //响应
                return new UpdateProductionOrderType.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new UpdateProductionOrderType.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
