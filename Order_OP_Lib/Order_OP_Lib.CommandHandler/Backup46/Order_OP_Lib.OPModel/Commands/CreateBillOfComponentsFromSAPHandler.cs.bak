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
    public partial class CreateBillOfComponentsFromSAPHandlerShell 
    {
        /// <summary>
        /// 批量集成创建组件清单
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateBillOfComponentsFromSAP.Response CreateBillOfComponentsFromSAPHandler(CreateBillOfComponentsFromSAP command)
        {
            var CurrentUser = platform.Principal.Identity;
            try
            {
                var respList = new List<CreateBillOfComponentFromSAP.Response>();

                foreach (var paramter in command.BillOfComponentParameterTypes)
                {
                    var resp = platform.CallCommand<CreateBillOfComponentFromSAP, CreateBillOfComponentFromSAP.Response>(new CreateBillOfComponentFromSAP() {  BillOfComponentParameterType = paramter });
                    respList.Add(resp);
                }
                var resp_failed = respList.Where(o => o.Succeeded == false).FirstOrDefault();

                if (resp_failed != null)
                    throw new Exception("集成创建组件清单失败：" + resp_failed.Error.ErrorMessage);


                //响应
                return new CreateBillOfComponentsFromSAP.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateBillOfComponentsFromSAP.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
