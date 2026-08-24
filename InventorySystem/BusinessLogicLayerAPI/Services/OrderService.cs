using AutoMapper;
using BusinessLogicLayerAPI.Models;
using DataAccessLayerAPI.EF.Tables;
using DataAccessLayerAPI.Repositoy;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;


namespace BusinessLogicLayerAPI.Services
{
    public class OrderService
    {
        OrderRepo orepo;
        ProductOrderRepo porepo;
        IMapper mapper;
        public OrderService(OrderRepo orepo, ProductOrderRepo porepo, IMapper mapper)
        {
            this.orepo = orepo;
            this.porepo = porepo;
            this.mapper = mapper;
        }
        public bool PlaceOrder(OrderPlaceModel model)
        {
            var order = new Order()
            {
                CustomerId = model.CustomerId,
                Status = "Ordered",
                Date = DateTime.Now,
                TotalPrice = 0,
                
            };
            orepo.Create(order);
            foreach (var item in model.Products)
            {
                var orderDetail = new ProductOrder()
                {
                    ProductId = item.Id,
                    Price = item.Price, 
                    OrderId = order.Id
                };
                porepo.Create(orderDetail);
            }
            return true;
        }
        public List<Order> Get()
        {
            var data=orepo.Get();
            return mapper.Map<List<Order>>(data);
        }
    }
}
