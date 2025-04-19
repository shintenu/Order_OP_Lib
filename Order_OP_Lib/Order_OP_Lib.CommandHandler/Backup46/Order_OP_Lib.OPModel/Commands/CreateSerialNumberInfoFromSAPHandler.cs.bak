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
    public partial class CreateSerialNumberInfoFromSAPHandlerShell
    {
        /// <summary>
        /// SAP集成序列号信息
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateSerialNumberInfoFromSAP.Response CreateSerialNumberInfoFromSAPHandler(CreateSerialNumberInfoFromSAP command)
        {
            try
            {
                //查询序列号信息是否存在
                var serialNumberInfo = platform.Query<ISerialNumberInfo>().Where(o => o.ProductionOrderNo == command.SerialNumberInfoParameterType.ProductionOrderNo && o.No == command.SerialNumberInfoParameterType.No).FirstOrDefault();
                //不存在则创建
                if (serialNumberInfo == null)
                {
                    var create_Info = platform.Create<ISerialNumberInfo>();
                    create_Info.ProductionOrderNo = command.SerialNumberInfoParameterType.ProductionOrderNo;
                    create_Info.No = command.SerialNumberInfoParameterType.No;
                    create_Info.IsValid = true;
                    platform.Submit(create_Info);
                }
                //响应
                return new CreateSerialNumberInfoFromSAP.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateSerialNumberInfoFromSAP.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
