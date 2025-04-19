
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
    public partial class CreateSerialNumberInfoPreCheckHandlerShell
    {
        /// <summary>
        /// 创建序列号信息验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse CreateSerialNumberInfoPreCheckHandler(CreateSerialNumberInfo command)
        {
            var response = new PreCheckResponse();
            var productionOrder = platform.Query<IProductionOrder>().Where(o => o.No == command.ProductionOrderNo).FirstOrDefault();
            if (productionOrder == null)
            {
                response.SetError(-1, $"生产订单编号 <{command.ProductionOrderNo}> 不存在！");
                return response;
            }
            //查询序列号信息表
            //根据生产订单编号筛选查询
            var serialNumberInfos = platform.Query<ISerialNumberInfo>().Where(o => o.ProductionOrderNo == productionOrder.No).ToList();
            if (serialNumberInfos.Count() >= productionOrder.Qty.Value)
            {
                response.SetError(-1, $"序列号数量大于生产订单{productionOrder.No}的计划数量！");
                return response;
            }
            if (string.IsNullOrEmpty(command.No))
            {
                response.SetError(-1, $"序列号不能为空！");
                return response;
            }
            var serialNumberInfo = platform.Query<ISerialNumberInfo>().Where(o => o.No == command.No).FirstOrDefault();
            if (serialNumberInfo != null )
            {
                response.SetError(-1, $"序列号 <{command.No}> 已存在！");
                return response;
            }
            return response;
        }
    }
}
