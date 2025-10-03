using Azure;
using Azure.Data.Tables;
using Icetask2CLoud.Models;

namespace Icetask2CLoud.Services
{
    public class TableStorageService
    {
        private readonly TableClient _customerTable;

        public TableStorageService(string connectionString)
        {
            _customerTable = new TableClient(connectionString, "Customers");
            _customerTable.CreateIfNotExists();
        }


        public async Task<List<CustomerEntity>> GetAllCustomersAsync()
        {
            var customers = new List<CustomerEntity>();
            await foreach (var customer in _customerTable.QueryAsync<CustomerEntity>())
            {
                customers.Add((CustomerEntity)customer);
            }
            return customers;
        }

        public async Task<CustomerEntity?> GetCustomerAsync(string partitionKey, string rowKey)
        {
            try
            {
                var response = await _customerTable.GetEntityAsync<CustomerEntity>(partitionKey, rowKey);
                return response.Value;
            }
            catch (RequestFailedException ex) when (ex.Status == 404)
            {
                return null;
            }
        }

        public async Task AddCustomerAsync(CustomerEntity customer)
        {
            if (string.IsNullOrEmpty(customer.PartitionKey) || string.IsNullOrEmpty(customer.RowKey))
                throw new ArgumentException("PartitionKey and RowKey must be set.");

            await _customerTable.AddEntityAsync(customer);
        }

        public async Task UpdateCustomerAsync(CustomerEntity customer)
        {
            await _customerTable.UpdateEntityAsync(customer, ETag.All, TableUpdateMode.Replace);
        }

        public async Task DeleteCustomerAsync(string partitionKey, string rowKey)
        {
            await _customerTable.DeleteEntityAsync(partitionKey, rowKey);
        }
    }
}