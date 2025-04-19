using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.ReferenceData.UDM_RF.RFModel.Types;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class UpdateProductionOrderHandlerShell 
    {
        /// <summary>
        /// 更新生产订单
        /// </summary>
        /// <param name="command"></param>
        /// <returns>生产订单</returns>
        [HandlerEntryPoint]
        private UpdateProductionOrder.Response UpdateProductionOrderHandler(UpdateProductionOrder command)
        {
            try
            {
                var productionOrder = platform.GetEntity<IProductionOrder>(command.Id);
                productionOrder.No = command.ProductionOrderParameterType.No;
                productionOrder.ProductionOrderType_Id = command.ProductionOrderParameterType.ProductionOrderTypeId;
                productionOrder.MaterialNId = command.ProductionOrderParameterType.MaterialNId;
                productionOrder.Qty = command.ProductionOrderParameterType.Qty;
                productionOrder.TurntoPlanWoQty = command.ProductionOrderParameterType.TurntoPlanWoQty;
                productionOrder.MRPController = command.ProductionOrderParameterType.MRPController;
                productionOrder.ProductionManager = command.ProductionOrderParameterType.ProductionManager;
                productionOrder.PlanStartDate = command.ProductionOrderParameterType.PlanStartDate;
                productionOrder.PlanEndDate = command.ProductionOrderParameterType.PlanEndDate;
                productionOrder.ReleaseDate = command.ProductionOrderParameterType.ReleaseDate;
                productionOrder.Creator = command.ProductionOrderParameterType.Creator;
                productionOrder.CreateDate = command.ProductionOrderParameterType.CreateDate;
                productionOrder.LastUpdatePerson = command.ProductionOrderParameterType.LastUpdatePerson;
                productionOrder.UpdateDate = command.ProductionOrderParameterType.UpdateDate;
                productionOrder.WarehouseNId = command.ProductionOrderParameterType.WarehouseNId;
                productionOrder.Note = command.ProductionOrderParameterType.Note;
                productionOrder.IsValid = command.ProductionOrderParameterType.IsValid;
                productionOrder.IsBatch = command.ProductionOrderParameterType.IsBatch;
                productionOrder.IsSerialized = command.ProductionOrderParameterType.IsSerialized;
                productionOrder.CustomerDemand = command.ProductionOrderParameterType.CustomerDemand;
                productionOrder.ModificationOrderNo = command.ProductionOrderParameterType.ModificationOrderNo;
                productionOrder.NationalAllocationCode = command.ProductionOrderParameterType.NationalAllocationCode;
                productionOrder.OverDlvyAlwc = command.ProductionOrderParameterType.OverDlvyAlwc;
                productionOrder.RaiseCode = command.ProductionOrderParameterType.RaiseCode;
                productionOrder.RepairOrderNo = command.ProductionOrderParameterType.RepairOrderNo;
                productionOrder.RepairType = command.ProductionOrderParameterType.RepairType;
                productionOrder.SaleOrderNo = command.ProductionOrderParameterType.SaleOrderNo;
                productionOrder.SaleOrderProjectNo = command.ProductionOrderParameterType.SaleOrderProjectNo;
                productionOrder.Plant = command.ProductionOrderParameterType.Plant;
                platform.Submit(productionOrder);
                //响应
                return new UpdateProductionOrder.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new UpdateProductionOrder.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
