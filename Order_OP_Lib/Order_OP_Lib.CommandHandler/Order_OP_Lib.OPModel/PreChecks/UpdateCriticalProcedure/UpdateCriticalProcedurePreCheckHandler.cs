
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
    public partial class UpdateCriticalProcedurePreCheckHandlerShell
    {
        /// <summary>
        /// 更新关键工序验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse UpdateCriticalProcedurePreCheckHandler(UpdateCriticalProcedure command)
        {
            var response = new PreCheckResponse();
            var productionOrder = platform.Query<IProductionOrder>().Where(o => o.No == command.CriticalProcedureParameterType.ProductionOrderNo).FirstOrDefault();
            if (productionOrder == null)
            {
                response.SetError(-1, $"生产订单编号 <{command.CriticalProcedureParameterType.ProductionOrderNo}> 不存在！");
                return response;
            }
            if (string.IsNullOrEmpty(command.CriticalProcedureParameterType.No))
            {
                response.SetError(-1, $"工序号不能为空！");
                return response;
            }
            //var criticalProcedure = platform.Query<ICriticalProcedure>().Where(o => o.No == command.CriticalProcedureParameterType.No).FirstOrDefault();
            //if (criticalProcedure != null && criticalProcedure.Id != command.Id) 
            //{
            //    response.SetError(-1, $"工序号 <{command.CriticalProcedureParameterType.No}> 已存在！");
            //    return response;
            //}
            if (command.CriticalProcedureParameterType.WorkHour < 0) 
            {
                response.SetError(-1, $"工序时长不能低于0！");
                return response;
            }
            return response;
        }
    }
}
