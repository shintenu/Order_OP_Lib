using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using System.Threading.Tasks;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateCriticalProcedureFromSAPHandlerShell 
    {
        /// <summary>
        /// SAP集成关键工序
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateCriticalProcedureFromSAP.Response CreateCriticalProcedureFromSAPHandler(CreateCriticalProcedureFromSAP command)
        {
            try
            {
                //查询关键工序是否存在（生产订单号，关键工序号，工序控制码）
                var criticalProcedure = platform.Query<ICriticalProcedure>().Where(o => o.ProductionOrderNo == command.CriticalProcedureParameterType.ProductionOrderNo && o.No == command.CriticalProcedureParameterType.No && o.ControlCode==command.CriticalProcedureParameterType.ControlCode).FirstOrDefault();
                //不存在创建关键工序
                if (criticalProcedure == null)
                {
                    var create_Procedure = platform.Create<ICriticalProcedure>();
                    create_Procedure.ProductionOrderNo = command.CriticalProcedureParameterType.ProductionOrderNo;
                    create_Procedure.No = command.CriticalProcedureParameterType.No;
                    create_Procedure.Description = command.CriticalProcedureParameterType.Description;
                    create_Procedure.WorkHour = command.CriticalProcedureParameterType.WorkHour;
                    create_Procedure.ControlCode = command.CriticalProcedureParameterType.ControlCode;
                    platform.Submit(create_Procedure);
                }
                //存在则更新
                else
                {
                    criticalProcedure.Description = command.CriticalProcedureParameterType.Description;
                    criticalProcedure.WorkHour = command.CriticalProcedureParameterType.WorkHour;
                    platform.Submit(criticalProcedure);
                }
                
                //响应
                return new CreateCriticalProcedureFromSAP.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateCriticalProcedureFromSAP.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
