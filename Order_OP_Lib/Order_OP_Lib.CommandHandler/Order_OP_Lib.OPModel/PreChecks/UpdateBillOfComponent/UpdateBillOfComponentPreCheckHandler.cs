
using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Xunsheng.Mom.ZMKG.MasterData.Warehouse_MS_Lib.MSModel.DataModel.ProjectionModel;
using Siemens.SimaticIT.MasterData.MAT_MS.MSModel.DataModel.ProjectionModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class UpdateBillOfComponentPreCheckHandlerShell
    {
        /// <summary>
        /// 更新组件清单验证
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private PreCheckResponse UpdateBillOfComponentPreCheckHandler(UpdateBillOfComponent command)
        {
            var response = new PreCheckResponse();
            var bill = platform.GetEntity<IBillOfComponent>(command.Id);
            if (bill == null)
            {
                response.SetError(-1, $"组件清单 <{command.Id}> 不存在！");
                return response;
            }
            if (command.BillOfComponentParameterType.Qty < bill.ReceivedQty)
            {
                response.SetError(-1, $"数量不能低于当前物料已接收数量！");
                return response;
            }
            var productionOrder = platform.Query<IProductionOrder>().Where(o => o.No == command.BillOfComponentParameterType.ProductionOrderNo).FirstOrDefault();
            if (productionOrder == null)
            {
                response.SetError(-1, $"生产订单编号 <{command.BillOfComponentParameterType.ProductionOrderNo}> 不存在！");
                return response;
            }
            if (string.IsNullOrEmpty(command.BillOfComponentParameterType.ProjectNo))
            {
                response.SetError(-1, $"项目号不能为空！");
                return response;
            }
            var material = platform.ProjectionQuery<IMaterial>().Where(o => o.NId == command.BillOfComponentParameterType.MaterialNId && o.IsCurrent).FirstOrDefault(); ;
            if (material == null)
            {
                response.SetError(-1, $"物料 <{command.BillOfComponentParameterType.MaterialNId}> 不存在！");
                return response;
            }
            if (string.IsNullOrEmpty(command.BillOfComponentParameterType.WarehouseNId))
            {
                response.SetError(-1, $"库存地点不能为空！");
                return response;
            }
            var warehouse = platform.ProjectionQuery<IWarehouse>().Where(o => o.NId == command.BillOfComponentParameterType.WarehouseNId).FirstOrDefault(); ;
            if (warehouse == null)
            {
                response.SetError(-1, $" 库存<{command.BillOfComponentParameterType.WarehouseNId}> 不存在！");
                return response;
            }
            return response;
        }
    }
}
