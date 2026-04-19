using System;
using SistemaPedidos.ApiRest.Models;

namespace SistemaPedidos.ApiRest.Repositories;

public class CustomerRepository
{
    private readonly List<Customer> _customers;

    public CustomerRepository(ILogger<CustomerRepository> logger)
    {
        _customers = new List<Customer>();
        logger.LogInformation("Se invocó al constructor de la clase CustomerRepository");
    }

    public List<Customer> List()
    {
        return _customers;
    }

    public void Add(Customer customer)
    {
        customer.Id = _customers.Count + 1;
        _customers.Add(customer);
    }

    public void Clean()
    {
        _customers.Clear();
    }
}
