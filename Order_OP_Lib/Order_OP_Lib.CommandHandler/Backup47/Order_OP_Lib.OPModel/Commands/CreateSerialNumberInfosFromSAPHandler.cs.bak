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
    public partial class CreateSerialNumberInfosFromSAPHandlerShell 
    {
        /// <summary>
        /// SAP集成序列号信息（批量）
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateSerialNumberInfosFromSAP.Response CreateSerialNumberInfosFromSAPHandler(CreateSerialNumberInfosFromSAP command)
        {
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var respList = new List<CreateSerialNumberInfoFromSAP.Response>();

                foreach (var paramter in command.SerialNumberInfoParameterTypes)
                {
                    var resp = platform.CallCommand<CreateSerialNumberInfoFromSAP, CreateSerialNumberInfoFromSAP.Response>(new CreateSerialNumberInfoFromSAP() { SerialNumberInfoParameterType = paramter });
                    respList.Add(resp);
                }
                var resp_failed = respList.Where(o => o.Succeeded == false).FirstOrDefault();

                if (resp_failed != null)
                    throw new Exception("集成创建序列号失败：" + resp_failed.Error.ErrorMessage);


                //响应
                return new CreateSerialNumberInfosFromSAP.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateSerialNumberInfosFromSAP.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
