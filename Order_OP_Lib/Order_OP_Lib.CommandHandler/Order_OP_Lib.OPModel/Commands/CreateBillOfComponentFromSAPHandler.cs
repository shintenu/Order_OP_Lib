using System;
using System.Collections.Generic;
using System.Linq;
using Siemens.SimaticIT.Unified.Common;
using Siemens.SimaticIT.Unified.Common.Information;
using Siemens.SimaticIT.Handler;
using Siemens.SimaticIT.Unified;
using System.Threading.Tasks;
using Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.DataModel;
using Siemens.SimaticIT.MasterData.MAT_MS.MSModel.DataModel.ProjectionModel;

namespace Xunsheng.Mom.ZMKG.OperationalData.Order_OP_Lib.OPModel.Commands
{
    /// <summary>
    /// Partial class init
    /// </summary>
    [Handler(HandlerCategory.BasicMethod)]
    public partial class CreateBillOfComponentFromSAPHandlerShell 
    {
        /// <summary>
        /// 集成创建组件清单
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private CreateBillOfComponentFromSAP.Response CreateBillOfComponentFromSAPHandler(CreateBillOfComponentFromSAP command)
        {
            try
            {
                var bill_Id = Guid.Empty;
                //查询组件清单
                //根据行项目号跟生产订单编号查询筛选
                var billOfComponent = platform.Query<IBillOfComponent>().Where(o =>o.ProjectNo==command.BillOfComponentParameterType.ProjectNo && o.ProductionOrderNo == command.BillOfComponentParameterType.ProductionOrderNo).FirstOrDefault();
                var material = platform.ProjectionQuery<IMaterial>().Where(o => o.NId == command.BillOfComponentParameterType.MaterialNId && o.IsCurrent).FirstOrDefault();
                if (material == null)
                    throw new Exception("查询组件清单物料编码失败!【" + command.BillOfComponentParameterType.MaterialNId + "】");
                //不存在创建组件清单
                if (billOfComponent == null)
                {
                    var create_Bill = platform.Create<IBillOfComponent>();
                    create_Bill.ProductionOrderNo = command.BillOfComponentParameterType.ProductionOrderNo;
                    create_Bill.MaterialNId = command.BillOfComponentParameterType.MaterialNId;
                    create_Bill.IsFictitious = command.BillOfComponentParameterType.IsFictitious;
                    create_Bill.Qty = command.BillOfComponentParameterType.Qty;
                    create_Bill.WarehouseNId = command.BillOfComponentParameterType.WarehouseNId;
                    create_Bill.Description = command.BillOfComponentParameterType.Description;
                    create_Bill.ProjectNo = command.BillOfComponentParameterType.ProjectNo;
                    create_Bill.IsMarkDeleted = command.BillOfComponentParameterType.IsMarkDeleted;
                    create_Bill.ProjectType = command.BillOfComponentParameterType.ProjectType;
                    create_Bill.ReservNo = command.BillOfComponentParameterType.ReservNo;
                    create_Bill.ReceivedQty = command.BillOfComponentParameterType.ReceivedQty;
                    platform.Submit(create_Bill);
                    bill_Id = create_Bill.Id;
                }
                //存在则更新
                else
                {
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
                    billOfComponent.ReceivedQty = command.BillOfComponentParameterType.ReceivedQty;
                    platform.Submit(billOfComponent);
                    bill_Id = billOfComponent.Id;
                }
                //响应
                return new CreateBillOfComponentFromSAP.Response() { Id = bill_Id };
            }
            catch (Exception ex)
            {
                //响应
                return new CreateBillOfComponentFromSAP.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
