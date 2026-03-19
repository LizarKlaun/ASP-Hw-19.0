using ASP_Hw_19._0.Application.Products.Queries;
using ASP_Hw_19._0.Domain;
using ASP_Hw_19._0.Infrastructure.Data;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace ASP_Hw_19._0.Application.Products.Handlers
{
    public class GetProductByIdHandler : IRequestHandler<GetProductByIdQuery, Product?>
    {
        private readonly AppDbContext _context;

        public GetProductByIdHandler(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Product?> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == request.Id, cancellationToken);
        }
    }
}
