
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
    public partial class DeleteBillOfComponentPreCheckHandlerShell
    {
        /// <summary>
        /// 删除组件清单验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse DeleteBillOfComponentPreCheckHandler(DeleteBillOfComponent command)
        {
            var response = new PreCheckResponse();
            var billOfComponents = platform.Query<IBillOfComponent>().Where(o => command.Ids.Contains(o.Id)).ToList();
            if (billOfComponents.Count() != command.Ids.Count())
            {
                response.SetError(-1, "Ids中包含了不存在的组件清单Id！");
                return response;
            }
            return response;
        }
    }
}
