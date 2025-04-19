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
    public partial class UpdateBillOfComponentHandlerShell 
    {
        /// <summary>
        /// 更新组件清单
        /// </summary>
        /// <param name="command"></param>
        /// <returns>组件清单</returns>
        [HandlerEntryPoint]
        private UpdateBillOfComponent.Response UpdateBillOfComponentHandler(UpdateBillOfComponent command)
        {
            try
            {
                var billOfComponent = platform.GetEntity<IBillOfComponent>(command.Id);
                if (billOfComponent == null) return null;
                billOfComponent.ProductionOrderNo = command.BillOfComponentParameterType.ProductionOrderNo;
                billOfComponent.MaterialNId = command.BillOfComponentParameterType.MaterialNId;
                billOfComponent.IsFictitious = command.BillOfComponentParameterType.IsFictitious;
                billOfComponent.Qty = command.BillOfComponentParameterType.Qty;
                billOfComponent.WarehouseNId = command.BillOfComponentParameterType.WarehouseNId;
                billOfComponent.Description = command.BillOfComponentParameterType.Description;
                billOfComponent.ProjectNo = command.BillOfComponentParameterType.ProjectNo;
                billOfComponent.IsMarkDeleted = command.BillOfComponentParameterType.IsMarkDeleted;
                billOfComponent.ProjectType = command.BillOfComponentParameterType.ProjectType;
                billOfComponent.ReservNo = command.BillOfComponentParameterType.ReservNo;
                platform.Submit(billOfComponent);
                //响应
                return new UpdateBillOfComponent.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new UpdateBillOfComponent.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
