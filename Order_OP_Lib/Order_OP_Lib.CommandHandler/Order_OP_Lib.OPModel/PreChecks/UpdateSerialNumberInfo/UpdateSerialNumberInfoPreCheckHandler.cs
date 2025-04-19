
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
    public partial class UpdateSerialNumberInfoPreCheckHandlerShell
    {
        /// <summary>
        /// 更新序列号信息验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse UpdateSerialNumberInfoPreCheckHandler(UpdateSerialNumberInfo command)
        {
            var response = new PreCheckResponse();
            var productionOrder = platform.Query<IProductionOrder>().Where(o => o.No == command.ProductionOrderNo).FirstOrDefault();
            if (productionOrder == null)
            {
                response.SetError(-1, $"生产订单编号 <{command.ProductionOrderNo}> 不存在！");
                return response;
            }
            if (string.IsNullOrEmpty(command.No))
            {
                response.SetError(-1, $"序列号不能为空！");
                return response;
            }
            var serialNumberInfo = platform.Query<ISerialNumberInfo>().Where(o => o.No == command.No).FirstOrDefault();
            if (serialNumberInfo != null && serialNumberInfo.Id != command.Id) 
            {
                response.SetError(-1, $"序列号 <{command.No}> 已存在！");
                return response;
            }
            return response;
        }
    }
}
