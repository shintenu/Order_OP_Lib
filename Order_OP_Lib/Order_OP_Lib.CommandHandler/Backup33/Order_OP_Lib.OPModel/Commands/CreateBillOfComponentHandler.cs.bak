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
    public partial class CreateBillOfComponentHandlerShell 
    {
        /// <summary>
        /// 创建组件清单
        /// </summary>
        /// <param name="command"></param>
        /// <returns>组件清单</returns>
        [HandlerEntryPoint]
        private CreateBillOfComponent.Response CreateBillOfComponentHandler(CreateBillOfComponent command)
        {
            try
            {
                var bill_Id = Guid.Empty;
                //查询组件清单
                //根据物料编码，生产订单编号筛选查询
                var billOfComponent = platform.Query<IBillOfComponent>().Where(o => o.MaterialNId == command.BillOfComponentParameterType.MaterialNId && o.ProductionOrderNo == command.BillOfComponentParameterType.ProductionOrderNo).FirstOrDefault();
                //不存在创建组件清单
                if (billOfComponent == null)
                {
                    var bill = platform.Create<IBillOfComponent>();
                    bill.ProductionOrderNo = command.BillOfComponentParameterType.ProductionOrderNo;
                    bill.MaterialNId = command.BillOfComponentParameterType.MaterialNId;
                    //是否虚拟默认给---false
                    bill.IsFictitious = command.BillOfComponentParameterType.IsFictitious;
                    bill.Qty = command.BillOfComponentParameterType.Qty;
                    bill.WarehouseNId = command.BillOfComponentParameterType.WarehouseNId;
                    bill.Description = command.BillOfComponentParameterType.Description;
                    bill.ProjectNo = command.BillOfComponentParameterType.ProjectNo;
                    bill.IsMarkDeleted = command.BillOfComponentParameterType.IsMarkDeleted;
                    bill.ProjectType = command.BillOfComponentParameterType.ProjectType;
                    bill.ReservNo = command.BillOfComponentParameterType.ReservNo;
                    platform.Submit(bill);
                    bill_Id = bill.Id;
                }
                //存在则累加组件清单数量
                else
                {
                    billOfComponent.Qty = billOfComponent.Qty + command.BillOfComponentParameterType.Qty;
                    platform.Submit(billOfComponent);
                    bill_Id = billOfComponent.Id;
                }
               
                //响应

                return new CreateBillOfComponent.Response() { Id = bill_Id };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateBillOfComponent.Response { Error = new ExecutionError(-999, ex.Message + ex.StackTrace) };
            }
        }
    }
}
