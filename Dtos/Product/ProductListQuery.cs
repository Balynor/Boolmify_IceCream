    using Boolmify.Models;

    namespace Boolmify.Dtos.Product;

    public class ProductListQuery
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        //moratab sazi : price_asc | price_desc | most_viewed | best_selling
        public string?  Sort { get; set; }

        public decimal?  MinPrice { get; set; }
        public decimal?  MaxPrice { get; set; }
        //noe chideman
        public ArrangementType? Arrangement { get; set; }
    }