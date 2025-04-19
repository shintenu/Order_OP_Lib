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
    public partial class CreateProductionOrderTypeHandlerShell 
    {
        /// <summary>
        /// 创建生产订单类型
        /// </summary>
        /// <param name="command"></param>
        /// <returns>生产订单类型</returns>
        [HandlerEntryPoint]
        private CreateProductionOrderType.Response CreateProductionOrderTypeHandler(CreateProductionOrderType command)
        {
            try
            {
                var productionOrderType = platform.Create<IProductionOrderType>();
                productionOrderType.Name = command.Name;
                productionOrderType.Note = command.Note;
                platform.Submit(productionOrderType);
                //响应
                return new CreateProductionOrderType.Response() { Id = productionOrderType.Id };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateProductionOrderType.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
