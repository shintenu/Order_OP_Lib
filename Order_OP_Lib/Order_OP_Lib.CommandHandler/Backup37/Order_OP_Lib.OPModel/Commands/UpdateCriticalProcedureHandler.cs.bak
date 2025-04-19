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
    public partial class UpdateCriticalProcedureHandlerShell 
    {
        /// <summary>
        /// 更新关键工序
        /// </summary>
        /// <param name="command"></param>
        /// <returns>关键工序</returns>
        [HandlerEntryPoint]
        private UpdateCriticalProcedure.Response UpdateCriticalProcedureHandler(UpdateCriticalProcedure command)
        {
            try
            {
                var criticalProcedure = platform.GetEntity<ICriticalProcedure>(command.Id);
                if (criticalProcedure == null) return null;
                criticalProcedure.ProductionOrderNo = command.CriticalProcedureParameterType.ProductionOrderNo;
                criticalProcedure.No = command.CriticalProcedureParameterType.No;
                criticalProcedure.Description = command.CriticalProcedureParameterType.Description;
                criticalProcedure.WorkHour = command.CriticalProcedureParameterType.WorkHour;
                criticalProcedure.ControlCode = command.CriticalProcedureParameterType.ControlCode;
                platform.Submit(criticalProcedure);
                //响应

                return new UpdateCriticalProcedure.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new UpdateCriticalProcedure.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
