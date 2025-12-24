using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProductService.Domain;

namespace ProductService.Application.Interfaces
{
    public interface IProductEventPublisher
    {
        void Publish(int productId, string name, decimal price);
    }
}
