using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using System.Threading.Tasks;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateCriticalProceduresFromSAPHandlerShell 
    {
        /// <summary>
        /// SAP集成关键工序（批量）
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateCriticalProceduresFromSAP.Response CreateCriticalProceduresFromSAPHandler(CreateCriticalProceduresFromSAP command)
        {
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var respList = new List<CreateCriticalProcedureFromSAP.Response>();
                foreach (var paramter in command.CriticalProcedureParameterTypes)
                {
                    var resp = platform.CallCommand<CreateCriticalProcedureFromSAP, CreateCriticalProcedureFromSAP.Response>(new CreateCriticalProcedureFromSAP() { CriticalProcedureParameterType = paramter });
                    respList.Add(resp);
                }
                var resp_failed = respList.Where(o => o.Succeeded == false).FirstOrDefault();

                if (resp_failed != null)
                    throw new Exception("集成创建关键工序失败：" + resp_failed.Error.ErrorMessage);


                //响应
                return new CreateCriticalProceduresFromSAP.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateCriticalProceduresFromSAP.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
