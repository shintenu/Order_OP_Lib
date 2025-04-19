using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.Order_OP_Lib.CommandHandler.Order_OP_Lib.OPModel.MyUtility;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateCriticalProcedureHandlerShell 
    {
        /// <summary>
        /// 创建关键工序信息
        /// </summary>
        /// <param name="command"></param>
        /// <returns>关键工序</returns>
        [HandlerEntryPoint]
        private CreateCriticalProcedure.Response CreateCriticalProcedureHandler(CreateCriticalProcedure command)
        {
            try
            {
                var criticalProcedure = platform.Create<ICriticalProcedure>();
                criticalProcedure.ProductionOrderNo = command.CriticalProcedureParameterType.ProductionOrderNo;
                criticalProcedure.No = command.CriticalProcedureParameterType.No;
                criticalProcedure.Description = command.CriticalProcedureParameterType.Description;
                criticalProcedure.WorkHour = command.CriticalProcedureParameterType.WorkHour;
                criticalProcedure.ControlCode = command.CriticalProcedureParameterType.ControlCode;
                platform.Submit(criticalProcedure);
                //响应

                return new CreateCriticalProcedure.Response() { Id = criticalProcedure.Id };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateCriticalProcedure.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
