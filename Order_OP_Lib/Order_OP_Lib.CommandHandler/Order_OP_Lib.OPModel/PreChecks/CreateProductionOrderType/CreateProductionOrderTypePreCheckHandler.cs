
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
    public partial class CreateProductionOrderTypePreCheckHandlerShell
    {
        /// <summary>
        /// 创建生产订单类型验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse CreateProductionOrderTypePreCheckHandler(CreateProductionOrderType command)
        {
            var response = new PreCheckResponse();
            if (string.IsNullOrEmpty(command.Name))
            {
                response.SetError(-1, $"生产订单类型名称不能为空！");
                return response;
            }
            var productionOrderType = platform.Query<IProductionOrderType>().Where(o => o.Name == command.Name).FirstOrDefault();
            if (productionOrderType != null)
            {
                response.SetError(-1, $"生产订单类型 <{command.Name}> 已存在！");
                return response;
            }
            return response;
        }
    }
}
