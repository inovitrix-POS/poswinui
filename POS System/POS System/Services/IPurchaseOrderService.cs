using System.Collections.Generic;
using System.Threading.Tasks;
using POS_System.Data.Entities;

namespace POS_System.Services;

public interface IPurchaseOrderService
{
    Task<IEnumerable<PurchaseOrder>> GetAllPurchaseOrdersAsync();
    Task<PurchaseOrder?> GetPurchaseOrderByIdAsync(int id);
    Task<PurchaseOrder> CreatePurchaseOrderAsync(PurchaseOrder purchaseOrder);
    Task<PurchaseOrder> UpdatePurchaseOrderAsync(PurchaseOrder purchaseOrder);
    Task<bool> DeletePurchaseOrderAsync(int id);
    Task<string> GenerateOrderNumberAsync();
    Task<PurchaseOrder> ReceiveGoodsAsync(int purchaseOrderId, Dictionary<int, int> receivedQuantities);
    Task<IEnumerable<PurchaseOrder>> GetPurchaseOrdersBySupplierAsync(int supplierId);
}