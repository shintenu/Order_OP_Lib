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
    public partial class DeleteProductionOrderHandlerShell
    {
        /// <summary>
        /// 删除生产订单
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        [HandlerEntryPoint]
        private DeleteProductionOrder.Response DeleteProductionOrderHandler(DeleteProductionOrder command)
        {
            try
            {
                //生产订单----序列号信息----关键工序-----组件清单
                //查询生产订单信息
                var productionOrders = platform.Query<IProductionOrder>().Where(o => command.Ids.Contains(o.Id));
                var productionNos = productionOrders.Select(o => o.No).ToList();
                //查询组件清单-------根据生产订单编号查询组件清单
                var bills = platform.Query<IBillOfComponent>().Where(o => productionNos.Contains(o.ProductionOrderNo));
                //查询序列号信息-------根据生产订单编号查询序列号信息
                var serialNumberInfos = platform.Query<ISerialNumberInfo>().Where(o => productionNos.Contains(o.ProductionOrderNo));
                //查询关键工序-------根据生产订单编号查询关键工序
                var criticalProcedures = platform.Query<ICriticalProcedure>().Where(o => productionNos.Contains(o.ProductionOrderNo));
                foreach (var order in productionOrders)
                {
                    if (bills.Count() > 0)
                    {
                        //删除组件清单信息
                        var bill_Ids = bills.Where(o => o.ProductionOrderNo == order.No).Select(o => o.Id).ToList();
                        platform.BulkDelete(typeof(IBillOfComponent), bill_Ids);
                    }

                    if (serialNumberInfos.Count() > 0)
                    {
                        //删除序列号信息
                        var serialNumberInfo_Ids = serialNumberInfos.Where(o => o.ProductionOrderNo == order.No).Select(o => o.Id).ToList();
                        platform.BulkDelete(typeof(ISerialNumberInfo), serialNumberInfo_Ids);
                    }

                    if (criticalProcedures.Count() > 0)
                    {
                        //删除关键工序
                        var criticalProcedure_Ids = criticalProcedures.Where(o => o.ProductionOrderNo == order.No).Select(o => o.Id).ToList();
                        platform.BulkDelete(typeof(ICriticalProcedure), criticalProcedure_Ids);
                    }

                    //删除生产订单
                    platform.Delete(order);
                }

                //响应
                return new DeleteProductionOrder.Response() { };
            }
            catch (Exception ex)
            {
                //响应
                return new DeleteProductionOrder.Response { Error = new ExecutionError(-999, ex.Message) };
            }
        }
    }
}
